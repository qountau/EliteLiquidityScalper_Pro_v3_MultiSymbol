// D3b — REGIME + MTF CONTEXT ENGINES (F-060 infra; Modules 11/13 + §27).
// Ports: UpdateFastSlowState (MQL5:20419), EfficiencyRatio (MQL5:20437),
// UpdateRegimeEngine (MQL5:20454), RegimeToString (MQL5:22732),
// BiasOfTFStructural (MQL5:20537), BiasOfEMA (MQL5:20588),
// UpdateMTFContext (MQL5:20607), UpdateHTF (MQL5:18719),
// NearestLiquidityTarget (MQL5:18767).
//
// cTrader mappings: S.regime/regimeCand are int-typed (codegen) while REGIME_*
// are enums -> explicit (int) casts. MQL5 `(double)enum` becomes
// `(double)(int)enum` (C# has no direct enum->double cast). CopyClose reads
// go through TfCloses (IndicatorEngine.cs).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D3b TF leases (SR-030; leased in CtxCreateHandles, copied in UpdateMarketData) ----
        private Bars[] _cBarsM5;
        private Bars[] _cBarsH1;
        private Bars[] _cBarsD1;

        private void D3bEnsureTfBars()
        {
            if (_cBarsM5 == null) _cBarsM5 = new Bars[ElsConstants.MAX_SYMBOLS];
            if (_cBarsH1 == null) _cBarsH1 = new Bars[ElsConstants.MAX_SYMBOLS];
            if (_cBarsD1 == null) _cBarsD1 = new Bars[ElsConstants.MAX_SYMBOLS];
        }

        // D3b (SR-030): non-fatal per-TF copy mirroring the MQL5 M15 block -
        // short/missing history only degrades consumers to soft-neutral.
        private void RefreshTfSeries(SymCtx S, int si, Bars[] leases, int want, List<MqlRates> dest,
            ref DateTime lastBar, ref bool newFlag, string diag, int minBars)
        {
            Bars b = (si >= 0 && si < ElsConstants.MAX_SYMBOLS && leases != null) ? leases[si] : null;
            if (b != null && b.Count > 0)
            {
                DateTime t = b.LastBar.OpenTime;
                if (t != lastBar || dest.Count < minBars)
                {
                    if (!CopyBarsNewestFirst(b, want, dest) || dest.Count < minBars)
                        S.lastDiag = diag;
                    else
                        newFlag = true;
                }
            }
            else
                S.lastDiag = diag;
        }

        // MQL5:20419.
        private void UpdateFastSlowState(SymCtx S, int i, double atr_i)
        {
            if (atr_i <= 0.0) return;
            int n = S.m1.Count;
            if (i < 1 || i >= n) return;
            double r = (S.m1[i].High - S.m1[i].Low) / atr_i;   // scale-free range
            if (S.fastRange <= 0.0)
            {
                S.fastRange = r;
                S.slowRange = r;
                return;                                          // seed on first bar
            }
            S.fastRange += (r - S.fastRange) * (2.0 / 6.0);    // ~5-bar fast layer
            S.slowRange += (r - S.slowRange) * (2.0 / 101.0);  // ~100-bar baseline
        }

        // MQL5:20437. Kaufman-style directional efficiency over the window
        // ENDING at bar i: |net move| / path length. 1.0 = perfectly
        // directional, 0 = churn.
        private double EfficiencyRatio(SymCtx S, int i, int len)
        {
            int n = S.m1.Count;
            if (i < 1 || i + len >= n) return 0.0;
            double net = MqlMath.MathAbs(S.m1[i].Close - S.m1[i + len].Close);
            double path = 0.0;
            for (int k = i; k < i + len; k++)
                path += MqlMath.MathAbs(S.m1[k].Close - S.m1[k + 1].Close);
            return (path > 0.0) ? MqlMath.Clamp(net / path, 0.0, 1.0) : 0.0;
        }

        // MQL5:20454. --- [R] regime engine with hysteresis (Module 13) ---
        // TRENDING / RANGING / EXPANSION / CONTRACTION / TRANSITION from
        // efficiency ratio, ATR + BBW percentiles and the fast/slow ratio.
        // A candidate regime must persist InpRegimePersistBars closed bars
        // before the switch is accepted; a pending switch (>= ConfStart
        // bars) raises the threshold posture without flipping the label.
        private void UpdateRegimeEngine(SymCtx S, int i)
        {
            if (!InpRegimeEnable) return;
            int n = S.m1.Count;
            if (i < 1 || i + 21 >= n) return;

            // ---- component scores (0..1 each; fail-safe neutral) ----
            double er = EfficiencyRatio(S, i, 20);
            bool structPers = (S.structState != ENUM_STRUCT_DIR.STRUCT_NEUTRAL);
            double sTrend = MqlMath.Clamp(er / 0.35, 0.0, 1.0) * (structPers ? 1.0 : 0.60);
            double sRange = MqlMath.Clamp((0.15 - er) / 0.15, 0.0, 1.0);
            double sExp = 0.0, sCon = 0.0;
            if (S.atrPctValid)
            {
                if (S.atrPct > 70) sExp += MqlMath.Clamp((S.atrPct - 70) / 25.0, 0.0, 1.0);
                if (S.atrPct < 30) sCon += MqlMath.Clamp((30 - S.atrPct) / 25.0, 0.0, 1.0);
            }
            if (S.bbwPctValid)
            {
                if (S.bbwPct > 80) sExp += 0.5 * MqlMath.Clamp((S.bbwPct - 80) / 15.0, 0.0, 1.0);
                if (S.bbwPct < 20) sCon += 0.5 * MqlMath.Clamp((20 - S.bbwPct) / 15.0, 0.0, 1.0);
            }
            if (S.slowRange > 0.05)
            {
                double fr = S.fastRange / S.slowRange;
                if (fr > 1.30) sExp += 0.5 * MqlMath.Clamp((fr - 1.30) / 0.50, 0.0, 1.0);
                if (fr < 0.80) sCon += 0.5 * MqlMath.Clamp((0.80 - fr) / 0.40, 0.0, 1.0);
            }
            sExp = MqlMath.Clamp(sExp, 0.0, 1.0);
            sCon = MqlMath.Clamp(sCon, 0.0, 1.0);

            // ---- raw classification (argmax, TRENDING wins its ties) ----
            int raw;
            if (sTrend >= sRange && sTrend >= sExp && sTrend >= sCon) raw = (int)ENUM_REGIME.REGIME_TRENDING;
            else if (sExp >= sRange && sExp >= sCon) raw = (int)ENUM_REGIME.REGIME_EXPANSION;
            else if (sCon >= sRange) raw = (int)ENUM_REGIME.REGIME_CONTRACTION;
            else raw = (int)ENUM_REGIME.REGIME_RANGING;
            double mx = MqlMath.MathMax(MqlMath.MathMax(sTrend, sRange), MqlMath.MathMax(sExp, sCon));

            // ---- hysteresis ----
            if (raw == S.regime)
            {
                S.regimeCand = raw;
                S.regimeCandBars = 0;
                S.regimeBars++;
                S.regimePending = false;
                S.regimeConf = 100.0 * mx;
            }
            else
            {
                if (raw == S.regimeCand) S.regimeCandBars++;
                else { S.regimeCand = raw; S.regimeCandBars = 1; }
                // v4.56 [P4]: a confirmed switch ALSO needs classification
                // confidence >= 55% - the v4.55 regime engine flipped TREND<->
                // CONTRACT with "100% confidence" 30 minutes apart (~45 flips per
                // symbol per day); persist=12 + this gate cuts the chatter that
                // fed the environment modifier and regime sizing.
                if (S.regimeCandBars >= InpRegimePersistBars && (100.0 * mx) >= 55.0)
                {
                    S.regime = raw;                        // confirmed switch
                    S.regimeBars = 0;
                    S.regimePending = false;
                    S.regimeConf = 100.0 * mx;
                    if (i == 1)                                   // live bar only: no backfill spam
                        DiagLog(ElsConstants.DIAG_SYS, S.sym, "regime -> " + RegimeToString(raw) +
                            " (conf " + MqlString.DoubleToString(S.regimeConf, 0) + "%)");
                }
                else
                {
                    S.regimePending = (S.regimeCandBars >= InpRegimeConfStart);
                    S.regimeConf = 100.0 * S.regimeCandBars / (double)MqlMath.MathMax(1, InpRegimePersistBars);
                }
            }
        }

        // MQL5:22732.
        private string RegimeToString(int r)
        {
            switch (r)
            {
                case (int)ENUM_REGIME.REGIME_TRENDING: return "TREND";
                case (int)ENUM_REGIME.REGIME_RANGING: return "RANGE";
                case (int)ENUM_REGIME.REGIME_EXPANSION: return "EXPAND";
                case (int)ENUM_REGIME.REGIME_CONTRACTION: return "CONTRACT";
                case (int)ENUM_REGIME.REGIME_TRANSITION: return "TRANSITION";
            }
            return "?";
        }

        // MQL5:20537. v4.20 [MTF]: STRUCTURAL bias on a higher timeframe.
        // Fractal swing breaks - price above the newest confirmed swing high =
        // bullish structure, below the newest swing low = bearish, inside the
        // range = neutral (no structural permission) - are now the PRIMARY
        // representation of HTF market structure. The EMA model stays as the
        // AUXILIARY confirmation: agreement strengthens the bias, disagreement
        // dilutes it, and weak structure plus an EMA veto returns neutral.
        // Reads CLOSED TF bars only (start_pos=1) - non-repainting.
        private int BiasOfTFStructural(SymCtx S, ENUM_TIMEFRAMES tf, out double strength)
        {
            strength = 0.0;
            List<double> c = TfCloses(S, tf, 1, ElsConstants.MTF_COPY_BARS);
            int got = c.Count;
            if (got < 12) return 0;                          // fail-safe neutral

            // newest confirmed 3-bar fractal high / low over the closed closes
            double pH = 0.0, pL = 0.0;
            bool hasH = false, hasL = false;
            for (int i = 1; i + 1 < got; i++)
            {
                if (!hasH && c[i] > c[i - 1] && c[i] > c[i + 1])
                { pH = c[i]; hasH = true; }
                if (!hasL && c[i] < c[i - 1] && c[i] < c[i + 1])
                { pL = c[i]; hasL = true; }
                if (hasH && hasL) break;
            }
            if (!hasH || !hasL) return 0;                    // no structure: neutral

            // TF noise unit: mean absolute close-to-close move over the window
            double noise = 0.0;
            for (int i = 0; i + 1 < got; i++) noise += MqlMath.MathAbs(c[i] - c[i + 1]);
            noise /= (double)(got - 1);
            if (noise <= 0.0) return 0;

            int bias = 0;
            if (c[0] > pH) bias = +1;                   // upside break in force
            else if (c[0] < pL) bias = -1;                   // downside break in force
            else
                return 0;                                    // inside the swing range
            double dist = (bias > 0) ? (c[0] - pH) : (pL - c[0]);
            strength = MqlMath.Clamp(dist / (4.0 * noise), 0.0, 1.0);

            // EMA auxiliary: agreement strengthens, disagreement dilutes
            int ema = BiasOfEMA(S, tf);
            if (ema == bias) strength = MqlMath.Clamp(strength + 0.25, 0.0, 1.0);
            else if (ema != 0) strength = MqlMath.Clamp(strength - 0.25, 0.0, 1.0);
            if (strength < 0.15 && ema != 0 && ema != bias)
                bias = 0;                                    // weak structure + EMA veto
            return bias;
        }

        // MQL5:20588. --- [T] multi-timeframe context engine (Module 11) ---
        // v4.20: H4/H1/M5 bias is STRUCTURAL first (fractal BOS via
        // BiasOfTFStructural) with the EMA(9/21) model as auxiliary /
        // tiebreak; M15 keeps its EMA model with a structural tiebreak;
        // M1 reuses the persistent structure state. Refreshes are throttled
        // per timeframe (adaptive computation frequency): the slow frames are
        // re-read at most every 900/300/60 seconds.
        private int BiasOfEMA(SymCtx S, ENUM_TIMEFRAMES tf)
        {
            List<double> c = TfCloses(S, tf, 1, ElsConstants.MTF_COPY_BARS);
            int got = c.Count;
            if (got < 12) return 0;                            // fail-safe neutral (thin TF history)
            double kF = 2.0 / (InpHTFEMAFast + 1.0);
            double kS = 2.0 / (InpHTFEMASlow + 1.0);
            double ef = c[got - 1], es = ef;                  // oldest of what actually copied
            for (int i = got - 2; i >= 0; i--)                 // oldest -> newest CLOSED
            {
                ef += (c[i] - ef) * kF;
                es += (c[i] - es) * kS;
            }
            if (ef > es && c[0] > es) return 1;
            if (ef < es && c[0] < es) return -1;
            return 0;
        }

        // MQL5:20607.
        partial void UpdateMTFContext(SymCtx S)
        {
            if (!InpMTFEnable)
            {
                S.mtfAlign = 0.0; S.mtfAlignAbs = 0.0; S.mtfConflict = false;
                return;
            }
            DateTime now = TimeCurrent();
            // v4.20 [MTF]: structure PRIMARY, EMA tiebreak - on every frame
            if ((now - S.mtfH4Stamp).TotalSeconds >= ElsConstants.MTF_H4_THR_SEC)
            {
                S.mtfH4Stamp = now;
                if (InpMTFStructBias)
                {
                    double st4 = 0.0;
                    int b4 = BiasOfTFStructural(S, ENUM_TIMEFRAMES.PERIOD_H4, out st4);
                    if (b4 == 0) b4 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_H4);       // EMA tiebreak
                    S.biasH4 = b4;
                }
                else
                    S.biasH4 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_H4);
                S.biasH4Valid = true;
            }
            if ((now - S.mtfH1Stamp).TotalSeconds >= ElsConstants.MTF_H1_THR_SEC)
            {
                S.mtfH1Stamp = now;
                if (InpMTFStructBias)
                {
                    double st1 = 0.0;
                    int b1 = BiasOfTFStructural(S, ENUM_TIMEFRAMES.PERIOD_H1, out st1);
                    if (b1 == 0) b1 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_H1);
                    S.biasH1 = b1;
                }
                else
                    S.biasH1 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_H1);
                S.biasH1Valid = true;
            }
            if ((now - S.mtfM5Stamp).TotalSeconds >= ElsConstants.MTF_M5_THR_SEC)
            {
                S.mtfM5Stamp = now;
                if (InpMTFStructBias)
                {
                    double st5 = 0.0;
                    int b5 = BiasOfTFStructural(S, ENUM_TIMEFRAMES.PERIOD_M5, out st5);
                    if (b5 == 0) b5 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_M5);
                    S.biasM5 = b5;
                }
                else
                    S.biasM5 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_M5);
                S.biasM5Valid = true;
            }

            // weighted hierarchy: higher TF = directional permission,
            // lower TF = timing. Neutral frames dilute alignment (no vote).
            double wsum = 0.0, bsum = 0.0;
            if (S.biasH4Valid) { wsum += InpBiasH4Weight; bsum += InpBiasH4Weight * (double)S.biasH4; }
            if (S.biasH1Valid) { wsum += InpBiasH1Weight; bsum += InpBiasH1Weight * (double)S.biasH1; }
            if (S.htfFresh) { wsum += InpBiasM15Weight; bsum += InpBiasM15Weight * (double)(int)S.htfBias; }
            if (S.biasM5Valid) { wsum += InpBiasM5Weight; bsum += InpBiasM5Weight * (double)S.biasM5; }
            if (S.structState != ENUM_STRUCT_DIR.STRUCT_NEUTRAL)
            { wsum += InpBiasM1Weight; bsum += InpBiasM1Weight * (double)(int)S.structState; }

            S.mtfAlign = (wsum > 0.0) ? 100.0 * bsum / wsum : 0.0;
            S.mtfAlignAbs = MqlMath.MathAbs(S.mtfAlign);
            S.mtfConflict = (S.biasH4Valid && S.biasH4 != 0 &&
                S.structState != ENUM_STRUCT_DIR.STRUCT_NEUTRAL &&
                S.biasH4 != (int)S.structState);
        }

        // MQL5:18719. SECTION 27: HTF BIAS - M15 EMAs with CORRECT CHRONOLOGY.
        // K6 fix: EMA is accumulated oldest -> newest over CLOSED bars
        // (index n-1 down to 1). #4 fix: bias goes NEUTRAL (soft) when the
        // M15 feed is stale, instead of feeding stale data into decisions.
        private void UpdateHTF(SymCtx S)
        {
            int n = S.m15.Count;
            if (n < InpHTFEMASlow + 5 || n < 10)
            {
                S.htfFresh = false;
                S.htfBias = ENUM_HTF_BIAS.HTF_NEUTRAL;
                return;
            }

            double kF = 2.0 / (InpHTFEMAFast + 1.0);
            double kS = 2.0 / (InpHTFEMASlow + 1.0);
            double ef = 0.0, es = 0.0;
            bool seeded = false;
            for (int i = n - 1; i >= 1; i--)               // oldest -> newest CLOSED bar
            {
                double c = S.m15[i].Close;
                if (!seeded) { ef = c; es = c; seeded = true; continue; }
                ef += (c - ef) * kF;
                es += (c - es) * kS;
            }
            if (!seeded) { S.htfFresh = false; return; }

            double c1 = S.m15[1].Close;
            ENUM_HTF_BIAS bias = ENUM_HTF_BIAS.HTF_NEUTRAL;
            if (ef > es && c1 > es) bias = ENUM_HTF_BIAS.HTF_BULL;
            else if (ef < es && c1 < es) bias = ENUM_HTF_BIAS.HTF_BEAR;

            // v4.20 [MTF]: M15 setup structure - when the EMA model is neutral,
            // the fractal-structure engine breaks the tie (structure primary,
            // EMA auxiliary - the same contract as H4/H1/M5).
            if (bias == ENUM_HTF_BIAS.HTF_NEUTRAL && InpMTFStructBias)
            {
                double stM15 = 0.0;
                int bM15 = BiasOfTFStructural(S, ENUM_TIMEFRAMES.PERIOD_M15, out stM15);
                if (bM15 > 0) bias = ENUM_HTF_BIAS.HTF_BULL;
                else if (bM15 < 0) bias = ENUM_HTF_BIAS.HTF_BEAR;
            }

            double denom = (S.atr15 > 0.0) ? S.atr15 : S.point * 10.0;
            S.htfStrength = MqlMath.MathMin(3.0, MqlMath.MathAbs(ef - es) / denom);

            long age = (long)(TimeCurrent() - S.m15[1].Time).TotalSeconds;
            S.htfFresh = (age >= 0 && age < 25 * 60);
            S.htfBias = S.htfFresh ? bias : ENUM_HTF_BIAS.HTF_NEUTRAL;  // stale => neutral, never hard-block
        }

        // MQL5:18767. Nearest unconsumed opposing liquidity level (TP2 candidate anchor).
        private double NearestLiquidityTarget(SymCtx S, int dir, double from_price)
        {
            double best = 0.0;
            if (dir > 0)
            {
                for (int k = 0; k < S.shCount; k++)
                    if (!S.sh[k].consumed && S.sh[k].price > from_price)
                    {
                        if (best == 0.0 || S.sh[k].price < best) best = S.sh[k].price;
                    }
            }
            else
            {
                for (int k = 0; k < S.slCount; k++)
                    if (!S.sl2[k].consumed && S.sl2[k].price < from_price)
                    {
                        if (best == 0.0 || S.sl2[k].price > best) best = S.sl2[k].price;
                    }
            }
            return best;
        }
    }
}
