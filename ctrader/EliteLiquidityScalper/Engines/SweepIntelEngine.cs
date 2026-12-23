// D4a — SWEEP INTELLIGENCE (F-061a; SECTION 31b [M3] + v3.18 B1/B3/B4 + v4.30 P0-B).
// Ports: SweepClassify (MQL5:21907), SweepTrackQuality (MQL5:20286),
// SweepQualityScore (MQL5:20332), SweepIsSignificant (MQL5:19625),
// SweepDisplacementConfirmed (MQL5:20371), CandATR (MQL5:19602),
// SLFloorDist (MQL5:24262), EffectiveSLDist (MQL5:24282).
//
// cTrader mappings: pure logic. SweepTrack.state/lastCls and SweepClassOut.cls
// are int-typed (codegen) -> (int) casts on every enum comparison/assignment.
// iClose(sym,M1,1) -> S.m1[1].Close (guarded); iBarShift -> IBarShift(S,t).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:19602. The candidate ATR: live engine value, LocalATR fallback.
        private double CandATR(SymCtx S)
        {
            return (S.atr > 0.0) ? S.atr : LocalATR(S, 1, InpATRPeriod);
        }

        // MQL5:21907. Terminal classification of the freshest aligned sweep
        // track: REVERSAL / BREAKOUT / AMBIGUOUS with 0..100 component scores.
        // Returns false when no live track exists (fail-open: the caller falls
        // back to the legacy event-window composition).
        private bool SweepClassify(SymCtx S, int dir, SweepClassOut outp, int trackIdx = -1)
        {
            outp.cls = (int)ENUM_SWEEP_CLASS.SWCLS_NONE; outp.revP = 0.0; outp.accP = 0.0;
            DateTime now = TimeCurrent();
            int window = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);
            int best = trackIdx;   // v4.31 [audit-3b]: the CALLER'S authoritative
                                   // track (level-matched) wins when supplied.
            if (best < 0 || best >= S.swTrackCount)
            {
                best = -1;
                for (int m = 0; m < S.swTrackCount; m++)
                {
                    if (S.swTrack[m].dir != dir) continue;
                    if (S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_NONE || S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_EXPIRED) continue;
                    if (AgeBars(S.swTrack[m].tSweep, now) > window) continue;
                    if (best < 0 || S.swTrack[m].tSweep > S.swTrack[best].tSweep) best = m;
                }
            }
            else
            {
                if (S.swTrack[best].dir != dir ||
                    S.swTrack[best].state == (int)ENUM_SWEEP_STATE.SWST_NONE ||
                    S.swTrack[best].state == (int)ENUM_SWEEP_STATE.SWST_EXPIRED ||
                    AgeBars(S.swTrack[best].tSweep, now) > window)
                    return false;                       // stale caller link: no verdict
            }
            if (best < 0) return false;
            SweepTrack tk = S.swTrack[best];   // read-only below; no write-back needed

            double revP;
            switch ((ENUM_SWEEP_STATE)tk.state)
            {
                case ENUM_SWEEP_STATE.SWST_RAIDED: revP = 25.0; break;
                case ENUM_SWEEP_STATE.SWST_RECLAIM_PENDING: revP = 45.0; break;
                case ENUM_SWEEP_STATE.SWST_RECLAIM_CONFIRMED: revP = 70.0; break;
                case ENUM_SWEEP_STATE.SWST_REACTION_CONFIRMED: revP = 90.0; break;
                case ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED: revP = 5.0; break;
                case ENUM_SWEEP_STATE.SWST_FAILED: revP = 10.0; break;
                default: revP = 20.0; break;
            }
            int barsToReclaim = (tk.tReclaim > Unix0) ? AgeBars(tk.tSweep, tk.tReclaim) : 99;
            revP += 15.0 * tk.liqClassW + 20.0 * tk.sweepQ;
            if (tk.dispOpp) revP += 10.0;
            if (tk.microBOS) revP += 10.0;
            if (barsToReclaim <= 2) revP += 10.0;      // fast reclaim is informative
            else if (barsToReclaim <= 5) revP += 5.0;
            revP = MqlMath.Clamp(revP, 0.0, 100.0);

            double accP = 40.0 * MqlMath.Clamp(tk.closesBeyond / 4.0, 0.0, 1.0)
                        + 30.0 * MqlMath.Clamp(tk.maxBeyondATR / 1.0, 0.0, 1.0)
                        + 20.0 * MqlMath.Clamp(tk.consecBeyond / 3.0, 0.0, 1.0);
            if (tk.tReclaim <= Unix0) accP += 10.0;              // never even tried to reclaim
            accP = MqlMath.Clamp(accP, 0.0, 100.0);

            // v4.20 [P2-12]: learned context blend - the deterministic rule
            // scores are nudged by the rich contextual statistics (shrunk,
            // bounded +/- 12, fail-open below 60 combined samples).
            if (InpSweepLearnBlend && InpStatsRichOn)
            {
                int samples = 0;
                // v4.30 [P0-C]: SWEPT-side class. A dir>0 raid took SELL-SIDE
                // (below) liquidity - the statistics key is the class of the
                // liquidity actually raided, not the target side.
                int liqRev = -1;
                if (tk.pool_id > 0)
                    for (int pk = 0; pk < S.liqCount && liqRev < 0; pk++)
                        if (S.liq[pk].active && S.liq[pk].pool_id == tk.pool_id)
                            liqRev = PoolLiqClass(S.liq[pk]);
                if (liqRev < 0) liqRev = (dir > 0) ? S.liqBelowClass : S.liqAboveClass;
                int liqBo = (dir > 0) ? S.liqAboveClass : S.liqBelowClass;
                double eRev = RichCtxExpectancy(ENUM_ARCHETYPE.ARCH_SWEEP_REV, S.regime, (int)g_sessQuality, dir,
                                                liqRev, -1, -1, -1, ref samples);
                if (samples >= 60)
                {
                    revP += 12.0 * MqlMath.Clamp(eRev, -1.0, 1.0);
                    revP = MqlMath.Clamp(revP, 0.0, 100.0);
                }
                double eBo = RichCtxExpectancy(ENUM_ARCHETYPE.ARCH_BREAKOUT, S.regime, (int)g_sessQuality, dir,
                                               liqBo, -1, -1, -1, ref samples);
                if (samples >= 60)
                {
                    accP += 12.0 * MqlMath.Clamp(eBo, -1.0, 1.0);
                    accP = MqlMath.Clamp(accP, 0.0, 100.0);
                }
            }

            outp.revP = revP;
            outp.accP = accP;
            if (tk.state == (int)ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED || accP >= InpBOAcceptanceVeto)
                outp.cls = (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT;
            else if (revP >= 50.0 && accP <= InpBOAcceptanceVeto - 10.0)
                outp.cls = (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL;
            else
                outp.cls = (int)ENUM_SWEEP_CLASS.SWCLS_AMBIGUOUS;

            // journal classification CHANGES only (dedup, diagnostics channel)
            if (outp.cls != tk.lastCls)
            {
                S.swTrack[best].lastCls = outp.cls;
                DiagLog(ElsConstants.DIAG_INFO, S.sym, "sweep@" + PriceToStr(S, tk.level) +
                    " class=" + SweepClassToString((ENUM_SWEEP_CLASS)outp.cls) +
                    " rev=" + MqlString.DoubleToString(revP, 0) +
                    " acc=" + MqlString.DoubleToString(accP, 0));
            }
            return true;
        }

        // MQL5:20286. v4.30 [P0-B]: AUTHORITATIVE sweep quality from the FSM
        // track. Composition (sum 1.00): pierce 0.20, significance 0.20,
        // creation quality 0.15, reclaim evidence 0.20, consequence 0.15,
        // pool 0.10, with a -0.10 penalty for raids still unresolved.
        private double SweepTrackQuality(SymCtx S, SweepTrack tk)
        {
            double q = 0.0;
            q += 0.20 * MqlMath.Clamp(tk.depthATR / 2.0, 0.0, 1.0);
            q += 0.20 * tk.liqClassW;
            q += 0.15 * tk.sweepQ;
            if (tk.tReclaim > Unix0)
            {
                int barsToReclaim = AgeBars(tk.tSweep, tk.tReclaim);
                double speed = (barsToReclaim > 0)
                             ? MqlMath.Clamp(1.0 - (double)(barsToReclaim - 1) / 6.0, 0.0, 1.0)
                             : 1.0;
                double depth = MqlMath.Clamp(tk.reclaimATR / 0.50, 0.0, 1.0);
                q += 0.20 * MqlMath.Clamp(speed * (0.40 + 0.60 * depth), 0.0, 1.0);
            }
            if (tk.dispOpp) q += 0.09;
            if (tk.microBOS) q += 0.06;
            if (InpLiqRegistryOn && tk.pool_id > 0)
            {
                bool foundPool = false;
                for (int pk = 0; pk < S.liqCount; pk++)
                    if (S.liq[pk].active && S.liq[pk].pool_id == tk.pool_id)
                    {
                        q += 0.10 * MqlMath.Clamp(S.liq[pk].liquidity_score / 100.0, 0.0, 1.0);
                        foundPool = true;
                        break;
                    }
                if (!foundPool) q += 0.05;
            }
            else
                q += 0.05;
            if (tk.tReclaim <= Unix0 && tk.closesBeyond >= 2) q -= 0.10;
            return MqlMath.Clamp(q, 0.0, 1.0);
        }

        // MQL5:20332. v3.18 [B1]: sweep quality engine (no-track fail-safe).
        // 0..1 score: pierce 0.25, close-back 0.25, significance 0.25,
        // kill-zone timing 0.15, structure reclaim 0.10.
        private double SweepQualityScore(SymCtx S, MarketEvent sw)
        {
            if (sw.strength <= 0.0) return 0.5;
            double atr = CandATR(S);
            if (atr <= 0.0) return 0.5;

            double q = 0.0;
            q += 0.25 * MqlMath.Clamp(sw.strength / 2.0, 0.0, 1.0);

            double curClose = (S.m1.Count > 1) ? S.m1[1].Close : 0.0;
            double pierce = MqlMath.MathAbs(sw.aux - sw.level);
            if (curClose > 0.0 && pierce > 0.0)
            {
                double reclaim = (sw.dir > 0) ? (curClose - sw.aux) / pierce
                                              : (sw.aux - curClose) / pierce;
                q += 0.25 * MqlMath.Clamp(reclaim, 0.0, 1.0);
            }

            if (SweepIsSignificant(S, sw, atr)) q += 0.25;

            if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) q += 0.15;
            else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_EXTENDED) q += 0.07;

            if (sw.dir > 0 && S.lastSLvalid && sw.level < S.lastSLprice) q += 0.10;
            if (sw.dir < 0 && S.lastSHvalid && sw.level > S.lastSHprice) q += 0.10;

            return MqlMath.Clamp(q, 0.0, 1.0);
        }

        // MQL5:19625. v3.18 [B4]: is the swept level structurally significant?
        // Significant = within 0.15 ATR of any SMC15 liquidity pool or any M1
        // swing with 2+ touches (equal highs / lows).
        private bool SweepIsSignificant(SymCtx S, MarketEvent sw, double atr)
        {
            if (atr <= 0.0) return true;
            double tol = 0.15 * atr;
            int si = SMC15_StateIndex(S.sym);
            if (si >= 0 && si < SMC15_states.Count)
                for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++)
                {
                    double p = SMC15_states[si].pools[k].price;
                    if (p > 0.0 && MqlMath.MathAbs(p - sw.level) <= tol) return true;
                }
            for (int k = 0; k < S.shCount; k++)
                if (S.sh[k].touches >= 2 && MqlMath.MathAbs(S.sh[k].price - sw.level) <= tol) return true;
            for (int k = 0; k < S.slCount; k++)
                if (S.sl2[k].touches >= 2 && MqlMath.MathAbs(S.sl2[k].price - sw.level) <= tol) return true;
            return false;
        }

        // MQL5:20371. v3.18 [B3]: post-sweep displacement confirmation.
        // Within InpSweepConfirmBars bars after the sweep: a body >=
        // InpDispBodyATR x ATR in the trade direction closing beyond the
        // swept level by >= 0.10 ATR. Kills poke-through-and-drift-back.
        private bool SweepDisplacementConfirmed(SymCtx S, MarketEvent sw, int dir)
        {
            double atr = CandATR(S);
            if (atr <= 0.0) return false;

            int n = S.m1.Count;
            int swB = IBarShift(S, sw.time, false);
            if (swB < 1) return false;

            int back = MqlMath.MathMax(1, swB - InpSweepConfirmBars);
            for (int k = swB - 1; k >= back; k--)
            {
                if (k < 1 || k >= n) continue;
                bool dirOk = (dir > 0) ? (S.m1[k].Close > S.m1[k].Open)
                                       : (S.m1[k].Close < S.m1[k].Open);
                if (!dirOk) continue;
                double body = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
                if (body < InpDispBodyATR * atr) continue;
                if (dir > 0 && S.m1[k].Close > sw.level + 0.10 * atr) return true;
                if (dir < 0 && S.m1[k].Close < sw.level - 0.10 * atr) return true;
            }
            return false;
        }

        // MQL5:24262. Broker minimum-stop floor (ATR term + robust-spread term).
        private double SLFloorDist(SymCtx S)
        {
            if (!InpUseSLFloor) return 0.0;
            double floor_dist = 0.0;
            double atr = CandATR(S);
            if (InpSLFloorATRMult > 0.0 && atr > 0.0)
                floor_dist = MqlMath.MathMax(floor_dist, InpSLFloorATRMult * atr);
            // v4.79 [V79-1]: the spread term uses the ROBUST spread -
            // max(live, EMA base).
            if (InpSLFloorSpreadXV79 > 0.0)
            {
                double spread = S.tick.Ask - S.tick.Bid;
                if (S.spreadBase > 0.0) spread = MqlMath.MathMax(spread, S.spreadBase * S.point);
                if (spread > 0.0) floor_dist = MqlMath.MathMax(floor_dist, InpSLFloorSpreadXV79 * spread);
            }
            return floor_dist;
        }

        // MQL5:24282. v4.43 [FIX-1]: ONE risk definition everywhere.
        private double EffectiveSLDist(SymCtx S, double entry_est, double sl_struct)
        {
            double dist = MqlMath.MathAbs(entry_est - sl_struct);
            double fl = SLFloorDist(S);
            return (fl > dist) ? fl : dist;
        }
    }
}
