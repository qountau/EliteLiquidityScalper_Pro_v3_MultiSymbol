// D3 — VOLUME ENGINE (F-040; SECTION 19).
// Ports: UpdateVolumeWindow (MQL5:17476), VolumeRegimeOf (MQL5:17492),
// VolumeRegimeToString (MQL5:30796), UpdateVWAP (MQL5:17577).
//
// cTrader mappings: none (pure logic). S.m1 is a List<MqlRates> (D2), so
// ArraySize -> Count; TickVolume is long -> double cast as in MQL5.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:17476. SECTION 19: VOLUME ENGINE (fixes K2 / NEW-K; section 12).
        // Regime is derived from the LAST CLOSED BAR's actual tick volume
        // against the rolling mean of prior closed bars, PER SYMBOL. No
        // in-progress tick counters exist anywhere in this EA.
        private void UpdateVolumeWindow(SymCtx S, int shift)
        {
            if (shift < 0 || shift >= S.m1.Count) return;
            double v = (double)S.m1[shift].TickVolume;

            S.volWindow[S.volWinIdx] = v;
            S.volWinIdx = (S.volWinIdx + 1) % ElsConstants.VOL_WINDOW;
            if (S.volWinCount < ElsConstants.VOL_WINDOW) S.volWinCount++;

            double s = 0.0;
            for (int i = 0; i < S.volWinCount; i++) s += S.volWindow[i];
            S.volAvg = (S.volWinCount > 0) ? s / S.volWinCount : 0.0;
            S.volRatio = (S.volAvg > 0.5) ? (v / S.volAvg) : 1.0;
            S.volRegime = VolumeRegimeOf(S.volRatio);
        }

        // MQL5:17492.
        private ENUM_VOLUME_REGIME VolumeRegimeOf(double r)
        {
            if (r > InpVolExtremeRatio) return ENUM_VOLUME_REGIME.VOL_EXTREME;
            if (r >= InpVolElevatedRatio) return ENUM_VOLUME_REGIME.VOL_ELEVATED;
            if (r < InpVolThinRatio) return ENUM_VOLUME_REGIME.VOL_THIN;
            return ENUM_VOLUME_REGIME.VOL_NORMAL;
        }

        // MQL5:30796.
        private string VolumeRegimeToString(ENUM_VOLUME_REGIME r)
        {
            switch (r)
            {
                case ENUM_VOLUME_REGIME.VOL_THIN: return "THIN";
                case ENUM_VOLUME_REGIME.VOL_NORMAL: return "NORMAL";
                case ENUM_VOLUME_REGIME.VOL_ELEVATED: return "ELEVATED";
                case ENUM_VOLUME_REGIME.VOL_EXTREME: return "EXTREME";
            }
            return "?";
        }

        // MQL5:17577. VWAP accumulation on one closed bar. Typical price x tick
        // volume; the daily anchor resets at the bar's server midnight, the
        // session anchor at each kill-zone open (g_vwapSessEpoch). Sigma is the
        // volume-weighted standard deviation around the VWAP itself.
        private void UpdateVWAP(SymCtx S, int i)
        {
            int n = S.m1.Count;
            if (i < 1 || i >= n) return;

            double tp = (S.m1[i].High + S.m1[i].Low + S.m1[i].Close) / 3.0;
            double v = (double)S.m1[i].TickVolume;
            if (v <= 0.0) v = 1.0;
            DateTime bt = S.m1[i].Time;

            // daily anchor reset (server midnight of the closed bar)
            DateTime dkey = DayKeyOf(bt);
            if (dkey != S.vwapDayAnchor)
            {
                S.vwapDayAnchor = dkey;
                S.vwapPV = 0.0; S.vwapVV = 0.0; S.vwapPV2 = 0.0;
            }

            // session anchor reset at each kill-zone open
            if (g_vwapSessEpoch > Unix0)
            {
                if (bt >= g_vwapSessEpoch && S.vwapSessAnchor != g_vwapSessEpoch)
                {
                    S.vwapSessAnchor = g_vwapSessEpoch;
                    S.vwapSessPV = 0.0; S.vwapSessVV = 0.0; S.vwapSessPV2 = 0.0;
                }
            }
            else if (S.vwapSessAnchor != Unix0)
            {
                S.vwapSessAnchor = Unix0;            // no epoch observed yet: clear stale
                S.vwapSessPV = 0.0; S.vwapSessVV = 0.0; S.vwapSessPV2 = 0.0;
            }

            // daily sums (always)
            S.vwapPV += tp * v;
            S.vwapVV += v;
            S.vwapPV2 += tp * tp * v;
            if (S.vwapVV > 0.0)
            {
                S.vwapDay = S.vwapPV / S.vwapVV;
                double var2 = S.vwapPV2 / S.vwapVV - S.vwapDay * S.vwapDay;
                S.vwapDaySigma = (var2 > 0.0) ? MqlMath.MathSqrt(var2) : 0.0;
                S.vwapDayValid = true;
            }

            // session sums (bars at/after the current kill-zone epoch only)
            if (S.vwapSessAnchor > Unix0 && bt >= S.vwapSessAnchor)
            {
                S.vwapSessPV += tp * v;
                S.vwapSessVV += v;
                S.vwapSessPV2 += tp * tp * v;
                if (S.vwapSessVV > 0.0)
                {
                    S.vwapSess = S.vwapSessPV / S.vwapSessVV;
                    double vs2 = S.vwapSessPV2 / S.vwapSessVV - S.vwapSess * S.vwapSess;
                    S.vwapSessSigma = (vs2 > 0.0) ? MqlMath.MathSqrt(vs2) : 0.0;
                    S.vwapSessValid = true;
                }
            }
        }
    }
}
