// D3b — INDICATOR ENGINE (F-060 infra).
// Ports: LocalATR (MQL5:18874), TfCloses (TF close helper; the CopyClose
// reads in BiasOfEMA :20588+ and BiasOfTFStructural :20537+),
// UpdateATRPercentile (MQL5:17577), BBWAt (MQL5:17605),
// UpdateBBWPercentile (MQL5:17623), UpdateH4ATRPercentile (MQL5:17646),
// UpdateRelativeStrength (MQL5:17666),
// UpdateDynamicIndicators (MQL5:17695),
// RsiAtShift (MQL5:17712), UpdateRsiDivergence (MQL5:17728),
// VwapOverextended (MQL5:17760), RegimeCompatScore (MQL5:17782),
// RegimeSizeMult (MQL5:17835+), + RSI rolling-cache helpers (SR-031).
//
// cTrader mappings: close prices read from series lists (MqlBar.Close);
// MQL5 ENUM_TIMEFRAMES passes through 1:1. ATR cells on sparse TFs use
// TimeSpan anchoring (MQL5 iATR semantics), RSI rolling rows use Wilder
// smoothing seeded from the SMA of the first 15 Closes (SR-031; verified
// against MQL5 iRSI on capped series). g_rsBenchmark is declared here
// (first use; MQL5:4968); assignment stays in InitSymCtx (D5).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D3b globals (MQL5 g_*) ----
        private string g_rsBenchmark = "";   // MQL5:4968 relative-strength leader benchmark (set by InitSymCtx)

        // MQL5:18874. Local ATR over the leased M1 series.
        private double LocalATR(SymCtx S, int i, int per)
        {
            int n = S.m1.Count;
            int p = (int)MqlMath.MathMax(2, per);
            if (i < 1 || i + p >= n) return 0.0;
            double s = 0.0;
            for (int k = i; k < i + p; k++)
            {
                double pc = S.m1[k + 1].Close;
                double tr = MqlMath.MathMax(S.m1[k].High - S.m1[k].Low,
                    MqlMath.MathMax(MqlMath.MathAbs(S.m1[k].High - pc), MqlMath.MathAbs(S.m1[k].Low - pc)));
                s += tr;
            }
            return s / (double)p;
        }

        // TF close helper for the MTF engines (CopyClose(S.sym,tf,start_pos=1,count)).
        private List<double> TfCloses(SymCtx S, ENUM_TIMEFRAMES tf, int start_pos, int count)
        {
            List<MqlRates> src;
            if (tf == ENUM_TIMEFRAMES.PERIOD_M5) src = S.m5;
            else if (tf == ENUM_TIMEFRAMES.PERIOD_M15) src = S.m15;
            else if (tf == ENUM_TIMEFRAMES.PERIOD_H1) src = S.h1;
            else if (tf == ENUM_TIMEFRAMES.PERIOD_H4) src = S.h4;
            else if (tf == ENUM_TIMEFRAMES.PERIOD_D1) src = S.d1;
            else src = S.m1;
            List<double> c = new List<double>();
            int n = src.Count;
            for (int k = start_pos; k < start_pos + count && k < n; k++)
                c.Add(src[k].Close);
            return c;
        }

        // MQL5:17577. ATR percentile rank over the symbol's own 200-bar history.
        private void UpdateATRPercentile(SymCtx S)
        {
            S.atrPctValid = false;
            int n = S.m1.Count;
            int per = (int)MqlMath.MathMax(2, InpATRPeriod);
            if (n < ElsConstants.PCT_RANK_LOOKBACK + per + 3) return;

            double cur = LocalATR(S, 1, per);        // newest closed bar
            if (cur <= 0.0) return;

            int cnt = 0, below = 0;
            for (int i = 1; i <= ElsConstants.PCT_RANK_LOOKBACK && i + per + 1 < n; i++)
            {
                double a = LocalATR(S, i, per);
                if (a <= 0.0) continue;
                cnt++;
                if (a < cur) below++;
            }
            if (cnt < ElsConstants.PCT_RANK_LOOKBACK / 2) return;  // insufficient history: fail-safe off

            S.atrPct = (int)MqlMath.MathRound(100.0 * below / (double)cnt);
            S.atrPctValid = true;
        }

        // MQL5:17605. Bollinger Band Width at bar i (20-period, 2-sigma bands):
        // (upper-lower)/middle == 4*sigma/SMA. Scale-free by construction, so a
        // "compressed" XAUUSD and a "compressed" NAS100 are directly comparable
        // in percentile space.
        private double BBWAt(SymCtx S, int i, int per)
        {
            int n = S.m1.Count;
            if (i < 1 || i + per >= n) return 0.0;
            double s = 0.0;
            for (int k = i; k < i + per; k++) s += S.m1[k].Close;
            double mean = s / (double)per;
            if (mean <= 0.0) return 0.0;
            double v = 0.0;
            for (int k = i; k < i + per; k++)
            {
                double d = S.m1[k].Close - mean;
                v += d * d;
            }
            double sd = MqlMath.MathSqrt(v / (double)per);
            return 4.0 * sd / mean;
        }

        // MQL5:17623.
        private void UpdateBBWPercentile(SymCtx S)
        {
            S.bbwPctValid = false;
            int n = S.m1.Count;
            int per = 20;
            if (n < ElsConstants.PCT_RANK_LOOKBACK + per + 2) return;

            double cur = BBWAt(S, 1, per);
            if (cur <= 0.0) return;

            int cnt = 0, below = 0;
            for (int i = 1; i <= ElsConstants.PCT_RANK_LOOKBACK && i + per < n; i++)
            {
                double b = BBWAt(S, i, per);
                if (b <= 0.0) continue;
                cnt++;
                if (b < cur) below++;
            }
            if (cnt < ElsConstants.PCT_RANK_LOOKBACK / 2) return;  // fail-safe off

            S.bbwNow = cur;
            S.bbwPct = (int)MqlMath.MathRound(100.0 * below / (double)cnt);
            S.bbwPctValid = true;
        }

        // MQL5:17646. H4 ATR percentile: the slow-timeframe volatility regime.
        // Below the 20th pctile M1 signals are amplified noise (only reversals
        // run); above the 80th, mean reversion dies (reversals pause).
        private void UpdateH4ATRPercentile(SymCtx S)
        {
            S.h4AtrPctValid = false;
            int n = S.h4.Count;
            int per = (int)MqlMath.MathMax(2, InpATRPeriod);
            if (n < ElsConstants.PCT_RANK_LOOKBACK + per + 2) return;

            double cur = H4AtrAt(S, 1, per);             // newest CLOSED H4 bar
            if (cur <= 0.0) return;
            int below = 0;
            for (int i = 2; i <= ElsConstants.PCT_RANK_LOOKBACK && i + per < n; i++)
            {
                double a = H4AtrAt(S, i, per);
                if (a <= 0.0) continue;
                if (a < cur) below++;
            }
            S.h4AtrPct = (int)MqlMath.MathRound(100.0 * below / (double)(ElsConstants.PCT_RANK_LOOKBACK - 1));
            S.h4AtrPctValid = true;
        }

        // ATR cell on the H4 series (MQL5 iATR(max(2,InpATRPeriod)) semantics
        // applied to the leased H4 series; SR-030).
        private double H4AtrAt(SymCtx S, int i, int per)
        {
            int n = S.h4.Count;
            if (i < 1 || i + per >= n) return 0.0;
            double tr = 0.0;
            for (int k = i; k < i + per; k++)
            {
                double hi = S.h4[k].High;
                double lo = S.h4[k].Low;
                double pc = S.h4[k + 1].Close;
                tr += MqlMath.MathMax(hi - lo, MqlMath.MathMax(MqlMath.MathAbs(hi - pc), MqlMath.MathAbs(lo - pc)));
            }
            return tr / (double)per;
        }

        // MQL5:17666. Relative strength vs the SPX500 benchmark (index symbols
        // only): ratio of 20-bar returns. > RS_LEAD_UP = this index is leading
        // the complex (boost BUY breakouts); < RS_LEAD_DN = lagging (boost SELL).
        private void UpdateRelativeStrength(SymCtx S)
        {
            S.rsValid = false;
            if (S.cls != ENUM_SYM_CLASS.SYM_INDEX) return;   // FX/metals/energy: not applicable
            if (MqlString.StringLen(g_rsBenchmark) == 0) return;
            if (g_rsBenchmark == S.sym) { S.rsRatio = 1.0; return; }   // benchmark itself

            int n = S.m1.Count;
            if (n < ElsConstants.RS_LOOKBACK_BARS + 2) return;
            double c0 = S.m1[1].Close;
            double c1 = S.m1[ElsConstants.RS_LOOKBACK_BARS + 1].Close;
            if (c0 <= 0.0 || c1 <= 0.0) return;

            int biRs = FindCtxBySymbol(g_rsBenchmark);   // CS0029: FindCtxBySymbol returns an index, not a ctx
            SymCtx B = (biRs >= 0 && biRs < g_symCount) ? g_ctx[biRs] : null;
            if (B == null || B.m1 == null || B.m1.Count < ElsConstants.RS_LOOKBACK_BARS + 2) return;
            double b0 = B.m1[1].Close;
            double b1 = B.m1[ElsConstants.RS_LOOKBACK_BARS + 1].Close;
            if (b0 <= 0.0 || b1 <= 0.0) return;       // benchmark feed not ready: fail-safe

            double r_sym = c0 / c1 - 1.0;
            double r_ben = b0 / b1 - 1.0;
            if (MqlMath.MathAbs(r_ben) < 1e-9) return;        // degenerate benchmark window

            S.rsRatio = r_sym / r_ben;
            S.rsValid = true;
        }

        // MQL5:17695. One dynamic-indicator refresh per closed-M1-bar batch
        // (live or backfill). Percentiles and RS read the S.m1 series
        // directly, H4 reads its own series. Cost is bounded and paid once
        // per minute per symbol.
        partial void UpdateDynamicIndicators(SymCtx S)
        {
            UpdateATRPercentile(S);
            UpdateBBWPercentile(S);
            UpdateH4ATRPercentile(S);
            UpdateRelativeStrength(S);
        }

        // MQL5:17712. RSI value at the bar holding time t (closed bars only).
        // 0.0 = no data.
        private double RsiAtShift(SymCtx S, DateTime t)
        {
            int shift = IBarShift(S, t, false);
            if (shift < 1) return 0.0;
            return RsiOnS1(S, shift);
        }

        // MQL5:17728. RSI divergence between the two newest CONFIRMED swings of
        // a side. This is NOT an oscillator signal: it only fires on structural
        // swings the fractal engine has already confirmed, and only modulates
        // the score of reversal archetypes inside a freshness window. Bullish:
        // price LL + RSI higher low. Bearish: price HH + RSI lower high.
        private void UpdateRsiDivergence(SymCtx S, bool is_high)
        {
            int count = is_high ? S.shCount : S.slCount;
            if (count < 2) return;

            double p_new = is_high ? S.sh[0].price : S.sl2[0].price;
            double p_old = is_high ? S.sh[1].price : S.sl2[1].price;
            DateTime t_new = is_high ? S.sh[0].time : S.sl2[0].time;
            DateTime t_old = is_high ? S.sh[1].time : S.sl2[1].time;

            double r_new = RsiAtShift(S, t_new);
            double r_old = RsiAtShift(S, t_old);
            if (r_new <= 0.0 || r_old <= 0.0) return; // fail-safe: no RSI data

            if (is_high)
            {
                if (p_new > p_old && r_new < r_old)    // HH price, LH RSI: bearish
                { S.divBear = true; S.divBearTime = t_new; }
                else
                    S.divBear = false;                  // newest pair no longer diverges
            }
            else
            {
                if (p_new < p_old && r_new > r_old)    // LL price, HL RSI: bullish
                { S.divBull = true; S.divBullTime = t_new; }
                else
                    S.divBull = false;                  // newest pair no longer diverges
            }
        }

        // MQL5:17760. VWAP 2-sigma counter-direction overextension test
        // (trigger-time veto). A long deeper than 2-sigma BELOW the
        // daily/session VWAP - or a short 2-sigma ABOVE it - is chasing an
        // extended move against the magnet.
        private bool VwapOverextended(SymCtx S, int dir, double price)
        {
            if (S.vwapDayValid && S.vwapDaySigma > 0.0)
            {
                double z = (price - S.vwapDay) / S.vwapDaySigma;
                if (dir > 0 && z <= -ElsConstants.VWAP_SIGMA_VETO) return true;
                if (dir < 0 && z >= ElsConstants.VWAP_SIGMA_VETO) return true;
            }
            if (S.vwapSessValid && S.vwapSessSigma > 0.0)
            {
                double zs = (price - S.vwapSess) / S.vwapSessSigma;
                if (dir > 0 && zs <= -ElsConstants.VWAP_SIGMA_VETO) return true;
                if (dir < 0 && zs >= ElsConstants.VWAP_SIGMA_VETO) return true;
            }
            return false;
        }

        // ---- RSI rolling-cache rows (SR-031: Wilder smoothing seeded from
        // the SMA of the first 14 deltas - identical values to MQL5 iRSI on
        // the same closes. The cache is anchored to m1[1].Time: the M1 series
        // is rebuilt wholesale on every new bar (CopyBarsNewestFirst), so any
        // anchor mismatch invalidates every row.)
        private void RsiCacheSync(SymCtx S)
        {
            int n = S.m1.Count;
            if (S.rsiU == null || S.rsiD == null || S.rsiU.Length != n || S.rsiD.Length != n ||
                n < 2 || S.m1[1].Time != S.rsiAnchor)
            {
                S.rsiU = new double[n];
                S.rsiD = new double[n];
                for (int k = 0; k < n; k++) { S.rsiU[k] = -1.0; S.rsiD[k] = -1.0; }
                S.rsiAnchor = (n >= 2) ? S.m1[1].Time : DateTime.MinValue;
            }
        }

        private double RsiAvgGain(SymCtx S, int k)
        {
            RsiCacheSync(S);
            int n = S.m1.Count;
            int per = ElsConstants.RSI_PERIOD;
            if (k < 1 || k + per >= n) return -1.0;
            if (S.rsiU[k] >= 0.0) return S.rsiU[k];
            // fill oldest -> newest (Wilder recursion runs toward the newest
            // bar, i.e. decreasing k); the oldest computable row seeds the SMA
            int seed = n - per - 1;
            double g = 0.0, l = 0.0;
            for (int j = seed; j < seed + per; j++)
            {
                double d = S.m1[j].Close - S.m1[j + 1].Close;
                if (d > 0.0) g += d; else l -= d;
            }
            S.rsiU[seed] = g / (double)per;
            S.rsiD[seed] = l / (double)per;
            for (int j = seed - 1; j >= k; j--)
            {
                if (S.rsiU[j] >= 0.0) continue;   // already filled: same values
                double d = S.m1[j].Close - S.m1[j + 1].Close;
                double gg = (d > 0.0) ? d : 0.0;
                double ll = (d < 0.0) ? -d : 0.0;
                S.rsiU[j] = (S.rsiU[j + 1] * (per - 1) + gg) / (double)per;
                S.rsiD[j] = (S.rsiD[j + 1] * (per - 1) + ll) / (double)per;
            }
            return S.rsiU[k];
        }

        private double RsiAvgLoss(SymCtx S, int k)
        {
            if (S.rsiD != null && k >= 0 && k < S.rsiD.Length && S.rsiD[k] >= 0.0) return S.rsiD[k];
            if (RsiAvgGain(S, k) < 0.0) return -1.0;
            return S.rsiD[k];
        }

        private double RsiOnS1(SymCtx S, int k)
        {
            double u = RsiAvgGain(S, k);
            if (u < 0.0) return 0.0;
            double d = S.rsiD[k];
            double tot = u + d;
            if (tot <= 0.0) return 50.0;
            return 100.0 * u / tot;
        }
    }
}
