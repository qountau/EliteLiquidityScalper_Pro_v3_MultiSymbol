// D3 — SPREAD ENGINE (F-050; SECTION 18).
// Ports: UpdateSpreadState (MQL5:17341), RefreshSpreadPercentile (MQL5:17388),
// SpreadHardBlocked (MQL5:17425).
//
// cTrader mappings: GetTickCount/TimeCurrent via Clock.cs (SR-028); the MQL5
// StringFormat "%.0f"/"%.1f"/"%d" verbs are reproduced with invariant-culture
// fixed-point formatting (MqlString.DoubleToString / IntegerToString).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:17341. SECTION 18: SPREAD ENGINE (fixes K4; section 13) - per
        // symbol. Everything is measured in the SYMBOL'S OWN POINTS
        // ((ask-bid)/S.point). An index spread of 300 points and a EURUSD
        // spread of 8 points are both "30 points" in their own scale, so
        // every comparison (vs baseline, vs SL, vs cap) is scale-free.
        private void UpdateSpreadState(SymCtx S)
        {
            if (S.point <= 0.0) return;
            S.spreadPts = (S.tick.Ask - S.tick.Bid) / S.point;

            if (S.spreadTicks < InpSpreadWarmupTicks)
            {
                // warm-up: fast convergence toward the live spread level
                if (S.spreadBase <= 0.0) S.spreadBase = MqlMath.MathMax(S.spreadPts, 1.0);
                else S.spreadBase += (S.spreadPts - S.spreadBase) * 0.20;
                S.spreadTicks++;
            }
            else
                S.spreadBase += (S.spreadPts - S.spreadBase) * 0.01;   // slow EMA baseline

            S.spreadSpike = (S.spreadBase > 0.0 &&
                S.spreadPts > S.spreadBase * MqlMath.MathMax(1.5, InpSpreadSpikeMult));

            // v3.16 + v4.31 [audit-5]: percentile ring. Ring WRITES are gated to
            // ~1 Hz WALL-CLOCK (GetTickCount) regardless of the caller's cadence:
            // the v4.30 code wrote one sample per SymPass, so fast-scan mode
            // (250 ms timer) and busy per-tick passes sampled the ring 4x+ faster
            // than documented and silently shortened its effective history. The
            // live spread measurement itself (spreadPts above) still refreshes
            // every pass so entry-time spread checks are never stale.
            uint ringNowMs = GetTickCount();
            if (S.spreadLastSampleMs == 0 || ringNowMs - S.spreadLastSampleMs >= 900)
            {
                S.spreadRing[S.spreadRingIdx] = S.spreadPts;
                S.spreadRingIdx = (S.spreadRingIdx + 1) % ElsConstants.SPREAD_RING_SIZE;
                if (S.spreadRingCount < ElsConstants.SPREAD_RING_SIZE) S.spreadRingCount++;
                S.spreadLastSampleMs = ringNowMs;
            }
            if ((TimeCurrent() - S.spreadSortStamp).TotalSeconds >= ElsConstants.SPREAD_SORT_SEC)
                RefreshSpreadPercentile(S);
        }

        // MQL5:17388. v3.16: percentile rank of the current spread against the
        // symbol's own ring history (ties count half). 500 elements,
        // insertion-free: sort a copy, binary-scan the rank. Neutral (50th)
        // while the ring warms up.
        private void RefreshSpreadPercentile(SymCtx S)
        {
            S.spreadSortStamp = TimeCurrent();
            if (S.spreadRingCount < ElsConstants.SPREAD_RANK_MIN)
            {
                S.spreadPctile = 50.0;
                return;
            }
            double[] tmp = new double[S.spreadRingCount];
            for (int i = 0; i < S.spreadRingCount; i++) tmp[i] = S.spreadRing[i];
            Array.Sort(tmp);

            double cur = S.spreadPts;
            int lo = 0, hi = S.spreadRingCount;
            while (lo < hi)                         // first index with tmp[idx] >= cur
            {
                int mid = (lo + hi) / 2;
                if (tmp[mid] < cur) lo = mid + 1; else hi = mid;
            }
            int below = lo;
            int ties = 0;
            while (lo + ties < S.spreadRingCount && MqlMath.MathAbs(tmp[lo + ties] - cur) < 1e-9) ties++;

            double rank = below + 0.5 * ties;
            S.spreadPctile = 100.0 * rank / (double)S.spreadRingCount;
        }

        // MQL5:17425. Hard spread block (v3.16 percentile + v4.51 always-on
        // cost veto). The absolute cap and the 97th-percentile rank are genuine
        // kill gates (broker stress); a spread in the 85th-97th percentile is
        // only blocked OUTSIDE core hours. v4.51 [G9]: the %-of-SL cost test is
        // no longer a warmup-only legacy guard - it ALWAYS runs, against the
        // FLOORED sl distance preflight passes in. bt6 forensics: 33 entries
        // died <2min at 0% WR (-18.43, 47% of the total loss) on 2.6-5.5 pip
        // stops vs 1.3-2.2 spreads (33-45% of risk one way) because the warmed
        // percentile yardstick let tight-SL geometries through. With the 5x
        // spread floor ([D9]) the veto is mathematically redundant when the
        // floor binds (spread/SL <= 20%) - it fires on plan->fill spikes and
        // floor-off configurations, not on healthy setups.
        private bool SpreadHardBlocked(SymCtx S, double sl_distance_price, ref string why)
        {
            if (S.spreadBase <= 0.0) return false;       // not warmed up yet

            // kill gate 1: absolute cap (auto-scales per symbol: 4x baseline or 20 pts)
            double cap_pts = (InpMaxSpreadAbsPts > 0)
                ? (double)InpMaxSpreadAbsPts
                : MqlMath.MathMax(S.spreadBase * 4.0, 20.0);
            if (S.spreadPts > cap_pts)
            {
                why = "spread " + MqlString.DoubleToString(S.spreadPts, 0) +
                    " pts > cap " + MqlString.DoubleToString(cap_pts, 0) + " pts";
                return true;
            }

            if (S.spreadRingCount >= ElsConstants.SPREAD_RANK_MIN)
            {
                int pct = (int)MqlMath.MathRound(S.spreadPctile);
                // kill gate 2: extreme percentile of the symbol's own history
                if (pct >= ElsConstants.SPREAD_PCT_HARD)
                {
                    why = "spread " + MqlString.IntegerToString(pct) + "th pctile (broker stress)";
                    return true;
                }
                // kill gate 3: elevated percentile outside the liquid hours
                if (pct >= ElsConstants.SPREAD_PCT_OFFHRS && g_sessQuality != ENUM_SESSION_QUALITY.SESSION_CORE)
                {
                    why = "spread " + MqlString.IntegerToString(pct) + "th pctile (off-hours)";
                    return true;
                }
                // normal for THIS symbol: v4.51 [G9] falls through to the
                // always-on cost gate below (no early pass).
            }

            // v4.51 [G9]: share-of-SL cost veto - ALWAYS active (was warmup-only).
            // The preflight passes the FLOORED sl distance, so a healthy floor
            // makes this a spike-catcher, not a funnel starver.
            if (sl_distance_price > 0.0)
            {
                double spread_price = S.spreadPts * S.point;
                double pct = spread_price / sl_distance_price * 100.0;
                if (pct > InpMaxSpreadPctOfSL)
                {
                    why = "spread " + MqlString.DoubleToString(pct, 1) +
                        "% of SL > " + MqlString.DoubleToString(InpMaxSpreadPctOfSL, 1) + "%";
                    return true;
                }
            }
            return false;
        }
    }
}
