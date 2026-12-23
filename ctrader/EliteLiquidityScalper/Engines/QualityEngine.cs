// D4a — ZONE QUALITY + REACTION ENGINES (F-061a; SECTION 29 v3.18/v4.20/v4.30).
// Ports: MTFAlignmentScore (MQL5:19649), ZoneApproachVelocity (MQL5:19671),
// ZonePremiumDiscount (MQL5:19697), ZoneOriginPoolQuality (MQL5:19709),
// ZoneBreakQuality (MQL5:19729), ZoneTargetLiqQuality (MQL5:19752),
// ArchBaseRate (MQL5:19778), FVGQualityScore (MQL5:19793),
// ActiveRetestTime (MQL5:19905), ZoneReactionScore (MQL5:19922),
// FVGRetestResponseAt (MQL5:19993), ZoneAdaptiveDepthWindow (MQL5:20062),
// FVGFillDepthValid (MQL5:20124), OBQualityScore (MQL5:20185), FP_BlendTiming
// (MQL5:8390, input-only logic - fully portable).
// FP sensor reads (FP_ScoreAdj/FP_ZoneReactBonus/FP_FlowComponent/
// FP_OppFlowStrength, MQL5:8348-8388) are NEUTRAL until the CFPEngine lands
// in D4c - the exact fail-open the MQL5 guards produce with no engine.
//
// cTrader mappings: pure logic. int/enum mixes (htfBias, structState,
// liq lifecycle) carry explicit (int) casts; iBarShift -> IBarShift(S,t).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:19649. v4.30 [P1-D]: UNIFIED multi-timeframe alignment score
        // (0..1). The SAME weighted H4/H1/M15/M5/M1 vote object the MTF engine
        // maintains. 0.5 = neutral; the vote sign resolves vs the direction.
        private double MTFAlignmentScore(SymCtx S, int dir)
        {
            if (!InpMTFEnable)
                return ((int)S.htfBias == dir) ? 1.0 : (((int)S.htfBias == (int)ENUM_HTF_BIAS.HTF_NEUTRAL) ? 0.5 : 0.0);
            double wsum = 0.0, bsum = 0.0;
            if (S.biasH4Valid) { wsum += InpBiasH4Weight; bsum += InpBiasH4Weight * (double)((int)S.biasH4 * dir); }
            if (S.biasH1Valid) { wsum += InpBiasH1Weight; bsum += InpBiasH1Weight * (double)((int)S.biasH1 * dir); }
            if (S.htfFresh) { wsum += InpBiasM15Weight; bsum += InpBiasM15Weight * (double)((int)S.htfBias * dir); }
            if (S.biasM5Valid) { wsum += InpBiasM5Weight; bsum += InpBiasM5Weight * (double)((int)S.biasM5 * dir); }
            if ((int)S.structState != (int)ENUM_STRUCT_DIR.STRUCT_NEUTRAL)
            { wsum += InpBiasM1Weight; bsum += InpBiasM1Weight * (double)((int)S.structState * dir); }
            if (wsum <= 0.0) return 0.5;
            return MqlMath.Clamp(0.5 + 0.5 * (bsum / wsum), 0.0, 1.0);
        }

        // MQL5:19671. v4.30 [P1-E]: TRUE approach velocity in ATR per bar.
        private double ZoneApproachVelocity(SymCtx S, ZoneObject z, int dir)
        {
            double atr = CandATR(S);
            if (atr <= 0.0) return 0.0;
            int n = S.m1.Count;
            DateTime rtT = ActiveRetestTime(z);
            if (rtT <= Unix0) return 0.0;
            int rb = IBarShift(S, rtT, false);
            if (rb < 1) rb = 1;
            int w = MqlMath.MathMax(3, InpZoneVelWinBars);
            int from = MqlMath.MathMin(n - 1, rb + w);
            if (from <= rb) return 0.0;
            double hi = S.m1[rb].High, lo = S.m1[rb].Low;
            for (int k = rb; k <= from; k++)
            {
                if (S.m1[k].High > hi) hi = S.m1[k].High;
                if (S.m1[k].Low < lo) lo = S.m1[k].Low;
            }
            double travel = (dir > 0) ? (hi - S.m1[rb].Low) : (S.m1[rb].High - lo);
            if (travel <= 0.0) return 0.0;
            return travel / ((double)(from - rb + 1) * atr);
        }

        // MQL5:19697. Premium/discount position of the zone inside the ACTIVE
        // swing range (discount demand for BUYs, premium supply for SELLs).
        private double ZonePremiumDiscount(SymCtx S, ZoneObject z, int dir)
        {
            if (!S.lastSHvalid || !S.lastSLvalid) return 0.5;
            double hi = S.lastSHprice, lo = S.lastSLprice;
            if (hi <= lo) return 0.5;
            double mid = 0.5 * (z.z_low + z.z_high);
            double loc = MqlMath.Clamp((mid - lo) / (hi - lo), 0.0, 1.0);
            return (dir > 0) ? MqlMath.Clamp(1.0 - loc, 0.0, 1.0) : MqlMath.Clamp(loc, 0.0, 1.0);
        }

        // MQL5:19709. Originating liquidity pool quality: the zone's OWN causal
        // chain zone -> displacement -> sweep -> pool (explicit registry ids).
        private double ZoneOriginPoolQuality(SymCtx S, ZoneObject z)
        {
            if (z.origin_disp_id == 0 || !InpLiqRegistryOn) return 0.5;
            ulong swId = 0;
            for (int dk = 0; dk < S.dispCount; dk++)
                if (S.disps[dk].active && S.disps[dk].disp_id == z.origin_disp_id)
                { swId = S.disps[dk].assoc_sweep_id; break; }
            if (swId == 0) return 0.5;
            ulong pid = 0;
            for (int mk = 0; mk < S.swTrackCount; mk++)
                if ((ulong)S.swTrack[mk].id == swId) { pid = S.swTrack[mk].pool_id; break; }
            if (pid == 0) return 0.5;
            for (int pk = 0; pk < S.liqCount; pk++)
                if (S.liq[pk].active && S.liq[pk].pool_id == pid)
                    return MqlMath.Clamp(S.liq[pk].liquidity_score / 100.0, 0.0, 1.0);
            return 0.5;
        }

        // MQL5:19729. Structure-break quality associated with the zone's origin
        // leg, graded on the registry's own classification scale.
        private double ZoneBreakQuality(SymCtx S, ZoneObject z, int dir)
        {
            for (int bk = 0; bk < S.sbreakCount; bk++)
            {
                if (!S.sbreak[bk].active || S.sbreak[bk].dir != dir) continue;
                long dsec = (long)(S.sbreak[bk].time - z.created).TotalSeconds;
                if (dsec < -3 * (long)ElsConstants.SECONDS_PER_M1 || dsec > 8 * (long)ElsConstants.SECONDS_PER_M1) continue;
                switch (S.sbreak[bk].quality)
                {
                    case ENUM_BREAK_QUALITY.BREAK_STRONG_BOS: return 0.80;
                    case ENUM_BREAK_QUALITY.BREAK_CONFIRMED_CHOCH: return 0.90;
                    case ENUM_BREAK_QUALITY.BREAK_POTENTIAL_CHOCH: return 0.65;
                    case ENUM_BREAK_QUALITY.BREAK_VALID_BOS: return 0.55;
                    case ENUM_BREAK_QUALITY.BREAK_WEAK_BOS: return 0.25;
                    default: return 0.10;
                }
            }
            return 0.5;
        }

        // MQL5:19752. Target-liquidity quality: the nearest live registry pool
        // on the zone's trade side beyond the zone (post-raid pools excluded).
        private double ZoneTargetLiqQuality(SymCtx S, ZoneObject z, int dir)
        {
            if (!InpLiqRegistryOn) return 0.5;
            double bestP = 0.0, bestQ = 0.0;
            bool has = false;
            for (int pk = 0; pk < S.liqCount; pk++)
            {
                if (!S.liq[pk].active) continue;
                if ((int)S.liq[pk].state >= (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED) continue;
                double p = S.liq[pk].price;
                bool ahead = (dir > 0) ? (p > z.z_high) : (p < z.z_low);
                if (!ahead) continue;
                if (!has || (dir > 0 ? (p < bestP) : (p > bestP)))
                {
                    bestP = p;
                    bestQ = MqlMath.Clamp(S.liq[pk].liquidity_score / 100.0, 0.0, 1.0);
                    has = true;
                }
            }
            return has ? bestQ : 0.4;
        }

        // MQL5:19778. Learned base rate of the archetype (pooled population).
        private double ArchBaseRate(ENUM_ARCHETYPE arch)
        {
            int a = (int)arch;
            if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return 0.5;
            int n = g_arch[a].trades;
            if (n < 24) return 0.5;
            return MqlMath.Clamp((double)g_arch[a].wins / (double)n, 0.0, 1.0);
        }

        // MQL5:19793. v3.18 [A1] + v4.30 [#5]: FVG quality engine, FULLY
        // INTEGRATED. Weights sum 1.00 (see MQL5 header).
        private double FVGQualityScore(SymCtx S, ZoneObject z, int dir, double reactScore = -1.0)
        {
            double atr = CandATR(S);
            if (atr <= 0.0) return 0.5;
            int n = S.m1.Count;
            int sc = IBarShift(S, z.created, false);
            if (sc < 1 || sc + 4 >= n) return 0.5;

            double q = 0.0;

            // 1) ORIGIN DISPLACEMENT EVENT (registry composite via explicit edge)
            bool haveDisp = false;
            if (z.origin_disp_id > 0)
                for (int dk = 0; dk < S.dispCount; dk++)
                    if (S.disps[dk].active && S.disps[dk].disp_id == z.origin_disp_id)
                    {
                        q += 0.22 * MqlMath.Clamp(S.disps[dk].composite_score / 100.0, 0.0, 1.0);
                        haveDisp = true;
                        break;
                    }
            if (!haveDisp)
            {
                double maxBody = 0.0;
                for (int k = sc; k <= sc + 3 && k < n; k++)
                {
                    double b = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
                    if (b > maxBody) maxBody = b;
                }
                double impScore = MqlMath.Clamp((maxBody / atr - InpFVGMinImpulseATR) / (2.0 * InpFVGMinImpulseATR), 0.0, 1.0);
                q += 0.14 * impScore;
            }

            // 2) freshness
            int age = AgeBars(z.created, TimeCurrent());
            double ageScore = 1.0 - MqlMath.Clamp((double)age / (double)MqlMath.MathMax(1, InpFVGMaxAgeBars), 0.0, 1.0);
            q += 0.13 * ageScore;

            // 3) UNIFIED MTF alignment
            q += 0.15 * MTFAlignmentScore(S, dir);

            // 4) volume at creation vs the running average
            if (S.volAvg > 0.5)
            {
                double volRatio = (double)S.m1[sc].TickVolume / S.volAvg;
                q += 0.05 * MqlMath.Clamp(volRatio - 1.0, 0.0, 1.0);
            }

            // 5) OB overlap
            for (int k = 0; k < S.zoneCount; k++)
            {
                if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_OB || S.zones[k].dir != dir) continue;
                if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                double lo = MqlMath.MathMax(z.z_low, S.zones[k].z_low);
                double hi = MqlMath.MathMin(z.z_high, S.zones[k].z_high);
                if (hi > lo)
                {
                    double span = z.z_high - z.z_low;
                    if (span > 0.0 && (hi - lo) / span > 0.30) { q += 0.06; break; }
                }
            }

            // 6) ATR percentile regime
            if (S.atrPctValid)
            {
                if (S.atrPct >= 40 && S.atrPct <= 85) q += 0.05;
                else if (S.atrPct < 20) q -= 0.05;
            }

            // 7) BBW compression = coiled spring
            if (S.bbwPctValid && S.bbwPct < ElsConstants.BBW_PCT_COMPRESS) q += 0.02;

            // 8) originating liquidity pool quality
            q += 0.08 * ZoneOriginPoolQuality(S, z);

            // 9) associated structure-break grade
            q += 0.05 * ZoneBreakQuality(S, z, dir);

            // 10) premium/discount location
            q += 0.06 * ZonePremiumDiscount(S, z, dir);

            // 11) target-liquidity quality
            q += 0.03 * ZoneTargetLiqQuality(S, z, dir);

            // 12) CURRENT reaction quality
            q += (reactScore >= 0.0) ? 0.07 * MqlMath.Clamp(reactScore / 100.0, 0.0, 1.0) : 0.035;

            // 13) learned archetype base rate
            q += 0.03 * ArchBaseRate(ENUM_ARCHETYPE.ARCH_FVG_RETEST);

            return MqlMath.Clamp(q, 0.0, 1.0);
        }

        // MQL5:19905. v4.30 [P0-A]: the ACTIVE retest time (last in-contact bar,
        // else last retest event start, else first retest).
        private DateTime ActiveRetestTime(ZoneObject z)
        {
            if (z.last_contact > Unix0) return z.last_contact;
            return (z.last_retest > Unix0) ? z.last_retest : z.retest_time;
        }

        // MQL5:19922. v4.20 [P1-6]: SHARED zone reaction engine (0..100).
        private double ZoneReactionScore(SymCtx S, ZoneObject z, int dir, int k)
        {
            int n = S.m1.Count;
            if (k < 1 || k + 1 >= n) return 0.0;
            double atr = CandATR(S);
            if (atr <= 0.0) return 50.0;

            double body = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
            double range = S.m1[k].High - S.m1[k].Low;
            if (range <= 0.0) return 0.0;
            double score = 0.0;

            // 1) rejection wick against the zone (30)
            double wick = (dir > 0) ? (MqlMath.MathMin(S.m1[k].Close, S.m1[k].Open) - S.m1[k].Low)
                                    : (S.m1[k].High - MqlMath.MathMax(S.m1[k].Close, S.m1[k].Open));
            double wickAtr = wick / atr;
            double wickBody = (body > 0.0) ? wick / body : (wick > 0.0 ? 3.0 : 0.0);
            score += ElsConstants.ZREACT_WICK_MAX * MqlMath.Clamp(wickAtr / 0.60, 0.0, 1.0) *
                     MqlMath.Clamp(wickBody / 1.50, 0.0, 1.0);

            // 2) engulfing of the prior bar (20)
            if (dir > 0 && S.m1[k].Close > S.m1[k].Open && S.m1[k + 1].Close < S.m1[k + 1].Open &&
                S.m1[k].Close > S.m1[k + 1].Open && S.m1[k].Open < S.m1[k + 1].Close)
                score += ElsConstants.ZREACT_ENGULF_MAX * MqlMath.Clamp(body / atr, 0.0, 1.0);
            if (dir < 0 && S.m1[k].Close < S.m1[k].Open && S.m1[k + 1].Close > S.m1[k + 1].Open &&
                S.m1[k].Close < S.m1[k + 1].Open && S.m1[k].Open > S.m1[k + 1].Close)
                score += ElsConstants.ZREACT_ENGULF_MAX * MqlMath.Clamp(body / atr, 0.0, 1.0);

            // 3) momentum close location (20)
            double closeFrac = (dir > 0) ? (S.m1[k].Close - S.m1[k].Low) / range
                                         : (S.m1[k].High - S.m1[k].Close) / range;
            score += ElsConstants.ZREACT_MOMENTUM_MAX * MqlMath.Clamp((closeFrac - 0.45) / 0.45, 0.0, 1.0) *
                     MqlMath.Clamp(body / (0.80 * atr), 0.0, 1.0);

            // 4) reaction velocity: close distance beyond the NEAR zone edge (15)
            double edge = (dir > 0) ? z.z_high : z.z_low;
            double away = (dir > 0) ? (S.m1[k].Close - edge) : (edge - S.m1[k].Close);
            score += ElsConstants.ZREACT_VELOCITY_MAX * MqlMath.Clamp(away / (0.50 * atr), 0.0, 1.0);

            // 5) follow-through on the NEXT closed bar (15)
            if (k - 1 >= 1)
            {
                double fbody = MqlMath.MathAbs(S.m1[k - 1].Close - S.m1[k - 1].Open);
                bool fDir = (dir > 0) ? (S.m1[k - 1].Close > S.m1[k - 1].Open)
                                      : (S.m1[k - 1].Close < S.m1[k - 1].Open);
                if (fDir) score += ElsConstants.ZREACT_FOLLOW_MAX * MqlMath.Clamp(fbody / (0.60 * atr), 0.0, 1.0);
            }

            if (z.time_inside_secs > 5 * ElsConstants.SECONDS_PER_M1) score *= 0.85;

            // v4.91 [FP]: footprint reaction proof (0 until the D4c sensor lands)
            if (InpFPZoneReactBoost)
            {
                double fpZ = FP_ZoneReactBonus(S, z, dir);
                if (fpZ > 0.0)
                {
                    score += fpZ;
                    g_fpZoneReactN++;
                }
            }

            return MqlMath.Clamp(score, 0.0, 100.0);
        }

        // MQL5:19993. v3.18 [A2] legacy boolean shapes - the explicit fallback
        // when the shared engine is switched off.
        private bool FVGRetestResponseAt(SymCtx S, ZoneObject z, int dir, int k)
        {
            int n = S.m1.Count;
            if (k < 1 || k + 1 >= n) return false;
            double atr = CandATR(S);
            if (atr <= 0.0) return true;

            double body = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
            double range = S.m1[k].High - S.m1[k].Low;
            if (range <= 0.0) return false;

            if (dir > 0)
            {
                double lowerWick = MqlMath.MathMin(S.m1[k].Close, S.m1[k].Open) - S.m1[k].Low;
                if (lowerWick >= 0.6 * body && lowerWick >= 0.25 * atr && S.m1[k].Close > z.z_low)
                    return true;
            }
            else
            {
                double upperWick = S.m1[k].High - MqlMath.MathMax(S.m1[k].Close, S.m1[k].Open);
                if (upperWick >= 0.6 * body && upperWick >= 0.25 * atr && S.m1[k].Close < z.z_high)
                    return true;
            }

            if (dir > 0)
            {
                if (S.m1[k].Close > S.m1[k].Open && S.m1[k + 1].Close < S.m1[k + 1].Open &&
                    S.m1[k].Close > S.m1[k + 1].Open && S.m1[k].Open < S.m1[k + 1].Close && body > 0.5 * atr)
                    return true;
            }
            else
            {
                if (S.m1[k].Close < S.m1[k].Open && S.m1[k + 1].Close > S.m1[k + 1].Open &&
                    S.m1[k].Close < S.m1[k + 1].Open && S.m1[k].Open > S.m1[k + 1].Close && body > 0.5 * atr)
                    return true;
            }

            double closeFrac = (dir > 0) ? (S.m1[k].Close - S.m1[k].Low) / range
                                         : (S.m1[k].High - S.m1[k].Close) / range;
            if (closeFrac >= 0.70 && body >= 0.60 * atr) return true;

            return false;
        }

        // MQL5:20062. v4.20 [P1-5]: ADAPTIVE penetration window. Bounded: min in
        // [10,40], max in [50,92], width >= 25.
        private void ZoneAdaptiveDepthWindow(SymCtx S, ZoneObject z, int dir,
            double quality, double reactScore, ref double minPct, ref double maxPct)
        {
            minPct = InpFVGMinDepthPct;
            maxPct = InpFVGMaxDepthPct;
            if (!InpFVGAdaptPen) return;
            double atr = CandATR(S);
            if (atr <= 0.0) return;

            double Q = MqlMath.Clamp(quality, 0.0, 1.0);
            minPct -= 10.0 * Q;
            maxPct -= 25.0 * (1.0 - Q);

            if (z.origin_disp_id > 0)
            {
                for (int k = 0; k < S.dispCount; k++)
                    if (S.disps[k].active && S.disps[k].disp_id == z.origin_disp_id)
                    {
                        if (S.disps[k].body_atr >= 2.0) maxPct += 5.0;
                        break;
                    }
            }

            {
                double velATR = ZoneApproachVelocity(S, z, dir);
                if (velATR > 0.0)
                {
                    double vn = MqlMath.Clamp(velATR / InpZoneVelRefATR, 0.0, 2.0);
                    if (vn >= 1.25) minPct += 6.0;
                    else if (vn >= 0.75) minPct += 2.0;
                    else if (vn <= 0.30) minPct -= 6.0;
                    else if (vn <= 0.55) minPct -= 2.0;
                }
                else if (ActiveRetestTime(z) > Unix0 && z.created > Unix0)
                {
                    int vel0 = AgeBars(z.created, ActiveRetestTime(z));
                    if (vel0 <= 3) minPct += 5.0;
                    else if (vel0 >= 15) minPct -= 5.0;
                }
            }

            if (z.retest_count >= 3 || z.event_bars >= 4) maxPct -= 10.0;
            if (reactScore >= 60.0) maxPct += 5.0;

            if (S.regime == (int)ENUM_REGIME.REGIME_RANGING) maxPct += 5.0;
            if (S.regime == (int)ENUM_REGIME.REGIME_EXPANSION) maxPct -= 10.0;
            if (S.atrPctValid)
            {
                if (S.atrPct > 85) maxPct -= 5.0;
                if (S.atrPct < 20) maxPct -= 5.0;
            }

            minPct = MqlMath.Clamp(minPct, 10.0, 40.0);
            maxPct = MqlMath.Clamp(maxPct, 50.0, 92.0);
            if (maxPct - minPct < 25.0) maxPct = MqlMath.MathMin(92.0, minPct + 25.0);
        }

        // MQL5:20124. v3.18 [A3] + v4.20 [P1-5]: fill-depth window on the
        // ACTIVE retest bar, ADAPTIVE.
        private bool FVGFillDepthValid(SymCtx S, ZoneObject z, int dir,
            double quality, double reactScore)
        {
            int n = S.m1.Count;
            if (n < 3) return true;
            double span = z.z_high - z.z_low;
            if (span <= 0.0) return false;

            int rt = (ActiveRetestTime(z) > Unix0) ? IBarShift(S, ActiveRetestTime(z), false) : 1;
            if (rt < 1 || rt >= n) rt = 1;

            double depthPct;
            if (dir > 0)
            {
                double low = S.m1[rt].Low;
                if (low > z.z_high) depthPct = 0.0;
                else if (low < z.z_low) depthPct = 100.0;
                else depthPct = (z.z_high - low) / span * 100.0;
            }
            else
            {
                double high = S.m1[rt].High;
                if (high < z.z_low) depthPct = 0.0;
                else if (high > z.z_high) depthPct = 100.0;
                else depthPct = (high - z.z_low) / span * 100.0;
            }

            double minPct = 0.0, maxPct = 0.0;
            ZoneAdaptiveDepthWindow(S, z, dir, quality, reactScore, ref minPct, ref maxPct);
            bool windowOk = (depthPct >= minPct && depthPct <= maxPct);
            if (!windowOk) return false;
            if (z.pen_class == ENUM_FVG_PEN_CLASS.FVG_PEN_INVALID) return false;
            if (z.closes_inside >= 3 && z.current_fill_ratio >= 0.60) return false;
            if (z.pen_class == ENUM_FVG_PEN_CLASS.FVG_PEN_ACCEPTANCE &&
                (!InpFVGAdaptPen || depthPct > maxPct)) return false;
            return true;
        }

        // MQL5:20185. v4.20 [P1-7] + v4.30 [#5]: OB quality engine, FULLY
        // INTEGRATED. Weights sum 1.00 (see MQL5 header).
        private double OBQualityScore(SymCtx S, ZoneObject z, int dir, double reactScore = -1.0)
        {
            double atr = CandATR(S);
            if (atr <= 0.0) return 0.5;
            int n = S.m1.Count;
            int sc = IBarShift(S, z.created, false);
            if (sc < 1 || sc + 1 >= n) return 0.5;

            double q = 0.0;

            // 1) ORIGIN DISPLACEMENT EVENT
            bool haveDispOb = false;
            {
                int dkOb = DisplacementFindIndex(S, z.created, dir);
                if (dkOb >= 0)
                {
                    q += 0.22 * MqlMath.Clamp(S.disps[dkOb].composite_score / 100.0, 0.0, 1.0);
                    haveDispOb = true;
                }
            }
            if (!haveDispOb)
            {
                double body = MqlMath.MathAbs(S.m1[sc].Close - S.m1[sc].Open);
                q += 0.14 * MqlMath.Clamp(body / (2.0 * atr), 0.0, 1.0);
            }

            // 2) freshness x mitigation
            int age = AgeBars(z.created, TimeCurrent());
            double fresh = 1.0 - MqlMath.Clamp((double)age / (double)MqlMath.MathMax(1, InpOBExpiryBars), 0.0, 1.0);
            fresh *= MqlMath.Clamp(1.0 - z.max_pen_pct * 0.6, 0.25, 1.0);
            q += 0.13 * fresh;

            // 3) UNIFIED MTF alignment
            q += 0.15 * MTFAlignmentScore(S, dir);

            // 4) volume at origin vs the running average
            if (S.volAvg > 0.5)
                q += 0.05 * MqlMath.Clamp((double)S.m1[sc].TickVolume / S.volAvg - 1.0, 0.0, 1.0);

            // 5) liquidity association: the block overlaps a registered pool
            if (InpLiqRegistryOn)
            {
                for (int k = 0; k < S.liqCount; k++)
                {
                    if (!S.liq[k].active) continue;
                    double lo = MqlMath.MathMax(z.z_low, S.liq[k].price - 0.15 * atr);
                    double hi = MqlMath.MathMin(z.z_high, S.liq[k].price + 0.15 * atr);
                    if (hi > lo) { q += 0.10; break; }
                }
            }

            // 6) structure association (graded registry break)
            q += 0.10 * ZoneBreakQuality(S, z, dir);

            // 7) premium/discount location
            q += 0.06 * ZonePremiumDiscount(S, z, dir);

            // 8) target-liquidity quality
            q += 0.03 * ZoneTargetLiqQuality(S, z, dir);

            // 9) ATR regime fit
            if (S.atrPctValid && S.atrPct >= 30 && S.atrPct <= 80) q += 0.04;

            // 10) CURRENT reaction quality
            q += (reactScore >= 0.0) ? 0.07 * MqlMath.Clamp(reactScore / 100.0, 0.0, 1.0) : 0.035;

            // 11) learned archetype base rate
            q += 0.03 * ArchBaseRate(ENUM_ARCHETYPE.ARCH_OB_REJECT);

            // 12) FVG-pair overlap
            for (int k = 0; k < S.zoneCount; k++)
            {
                if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[k].dir != dir) continue;
                if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                double lo = MqlMath.MathMax(z.z_low, S.zones[k].z_low);
                double hi = MqlMath.MathMin(z.z_high, S.zones[k].z_high);
                if (hi > lo)
                {
                    double span = z.z_high - z.z_low;
                    if (span > 0.0 && (hi - lo) / span > 0.30) { q += 0.02; break; }
                }
            }

            return MqlMath.Clamp(q, 0.0, 1.0);
        }

        // ---- FlowForge sensor reads: NEUTRAL until the D4c engine lands ----
        // (MQL5:8348-8388 return exactly these values with e == NULL.)
        private double FP_FlowComponent(SymCtx S, int dir) { return 0.5; }
        private double FP_ScoreAdj(SymCtx S, int dir) { return 0.0; }
        private double FP_ZoneReactBonus(SymCtx S, ZoneObject z, int dir) { return 0.0; }
        private double FP_OppFlowStrength(SymCtx S, int dir) { return 0.0; }

        // MQL5:8390. Bounded blend of the timing component with the flow
        // component. share in [0, 0.5]; neutral flow (0.5) leaves timing intact.
        private void FP_BlendTiming(ref double timing, double flow)
        {
            if (!InpFPEnable || InpFPTimingShare <= 0.0)
                return;
            double share = MqlMath.Clamp(InpFPTimingShare, 0.0, 0.5);
            timing = (1.0 - share) * timing + share * flow;
        }
    }
}
