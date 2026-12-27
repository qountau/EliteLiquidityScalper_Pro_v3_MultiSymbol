// D4a — UNIFIED SCORE + THRESHOLD + CANDIDATE LIFECYCLE (F-061a; §29/30/31).
// Ports: BuildEventChain (MQL5:22194, TRUE port - replaces the mis-scoped
// StrategyDoor stub, SR-033), ApplyChainDiscount (MQL5:22282),
// EnvironmentModifier (MQL5:22303), ScoreCandidate (MQL5:18939),
// RequiredThreshold (MQL5:19248), TierOf (MQL5:19340), ValidateCandidate
// (MQL5:19541), SweepBandAdmit (MQL5:10016), HiScoreBandAdmit (MQL5:10036),
// TargetRoomOK (MQL5:22653), GetZoneById (MQL5:22722), SetCommonTargets
// (MQL5:19434), ClearCandidate (MQL5:19352), InitCandidate (MQL5:19594),
// HasActiveCandidate (MQL5:19382), ReplaceOrAddCandidate (MQL5:19393),
// ArchEnabled (MQL5:19413), TierToString/ArchetypeToString/RejectToString/
// ArchetypeShort (MQL5:30822-30894), OpModeToString/SweepClassToString
// (MQL5:22737-22749).
//
// cTrader mappings: MQL5 SetupCandidate value-copy (`S.cands[k] = c`) becomes
// CopyCandidate (field-by-field into the pre-created slot; the factors object
// is copied, never aliased). `int &chainId` -> ref int; `ulong &` -> out ulong.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:22194. Causal-chain composition: anchor on the freshest live
        // sweep track, then displacement (explicit edge, else temporal
        // coherence), structure break, zone. Returns the chain length 0..5.
        private int BuildEventChain(SymCtx S, int dir, DateTime now, ref int chainId,
            out ulong outPool, out ulong outSweep, out ulong outDisp, out ulong outBreak,
            out int outZone)
        {
            chainId = 0; outPool = 0; outSweep = 0; outDisp = 0; outBreak = 0; outZone = 0;
            if (!InpChainDedupEnable) return 0;

            int window = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);
            int best = -1;
            for (int m = 0; m < S.swTrackCount; m++)
            {
                if (S.swTrack[m].dir != dir) continue;
                if (S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_NONE || S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_EXPIRED) continue;
                if (AgeBars(S.swTrack[m].tSweep, now) > window) continue;
                if (best < 0 || S.swTrack[m].tSweep > S.swTrack[best].tSweep) best = m;
            }
            DateTime t0 = Unix0;
            if (best >= 0)
            {
                outSweep = (ulong)S.swTrack[best].id;
                outPool = S.swTrack[best].pool_id;
                t0 = S.swTrack[best].tSweep;
                chainId = (int)MqlTime.ToUnix(t0);
            }

            int dIdx = -1;
            for (int k = S.dispCount - 1; k >= 0; k--)
            {
                if (!S.disps[k].active || S.disps[k].dir != dir) continue;
                if (InpEventGraphOn && outSweep > 0 && S.disps[k].assoc_sweep_id == outSweep)
                { dIdx = k; break; }
                if (t0 > Unix0 && S.disps[k].time >= t0 && AgeBars(t0, S.disps[k].time) <= ElsConstants.CHAIN_MAX_SPREAD)
                { dIdx = k; break; }
                if (t0 <= Unix0 && AgeBars(S.disps[k].time, now) <= 8)
                { dIdx = k; break; }
            }
            if (dIdx >= 0)
            {
                outDisp = S.disps[dIdx].disp_id;
                if (chainId == 0) { t0 = S.disps[dIdx].time; chainId = (int)MqlTime.ToUnix(t0); }
            }

            for (int k = S.sbreakCount - 1; k >= 0; k--)
            {
                if (!S.sbreak[k].active || S.sbreak[k].dir != dir) continue;
                if (InpEventGraphOn && outSweep > 0 && S.sbreak[k].assoc_sweep_id == outSweep)
                { outBreak = S.sbreak[k].break_id; break; }
                if (t0 > Unix0 && S.sbreak[k].time >= t0 &&
                    AgeBars(t0, S.sbreak[k].time) <= ElsConstants.CHAIN_MAX_SPREAD)
                { outBreak = S.sbreak[k].break_id; break; }
            }

            if (InpEventGraphOn && outDisp > 0)
                for (int k = 0; k < S.zoneCount; k++)
                {
                    if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                    if (S.zones[k].dir != dir) continue;
                    if (S.zones[k].origin_disp_id == outDisp)
                    { outZone = S.zones[k].id; break; }
                }
            if (outZone == 0 && t0 > Unix0)
                for (int k = 0; k < S.zoneCount; k++)
                {
                    if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                    if (S.zones[k].dir != dir) continue;
                    if (S.zones[k].created >= t0 && AgeBars(t0, S.zones[k].created) <= ElsConstants.CHAIN_MAX_SPREAD)
                    { outZone = S.zones[k].id; break; }
                }

            int len = 0;
            if (outPool > 0) len++;
            if (outSweep > 0) len++;
            if (outDisp > 0) len++;
            if (outBreak > 0) len++;
            if (outZone > 0) len++;
            return len;
        }

        // MQL5:22282. Causal discount: the SAME market move must not earn
        // independent full budgets in five factor buckets. The strongest
        // chained factor keeps full weight; followers scale 75/60/50/50%.
        private void ApplyChainDiscount(ConfluenceFactors f, int chainLen)
        {
            if (chainLen < 2) return;
            double[] v = new double[5];
            v[0] = f.sweep; v[1] = f.displacement; v[2] = f.structure; v[3] = f.fvg; v[4] = f.ob;
            int[] idx = new int[5];
            idx[0] = 0; idx[1] = 1; idx[2] = 2; idx[3] = 3; idx[4] = 4;
            for (int a = 0; a < 4; a++)
                for (int b = a + 1; b < 5; b++)
                    if (v[idx[b]] > v[idx[a]]) { int tmp = idx[a]; idx[a] = idx[b]; idx[b] = tmp; }
            double[] disc = new double[5] { 1.00, 0.75, 0.60, 0.50, 0.50 };
            double[] nf = new double[5];
            for (int q = 0; q < 5; q++) nf[idx[q]] = v[idx[q]] * disc[q];
            f.sweep = nf[0]; f.displacement = nf[1]; f.structure = nf[2]; f.fvg = nf[3]; f.ob = nf[4];
        }

        // MQL5:22303. Environment modifier (Layer B): bounded [0.75..1.25]
        // multiplier from regime compatibility, session quality, volume regime,
        // spread percentile and the fast/slow guard.
        private double EnvironmentModifier(SymCtx S, ENUM_ARCHETYPE arch)
        {
            if (!InpEnvModifierEnable) return 1.0;
            double m = 1.0;
            if (InpRegimeEnable)
            {
                bool cont = (arch == ENUM_ARCHETYPE.ARCH_BREAKOUT || arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST || arch == ENUM_ARCHETYPE.ARCH_SESS_DISP);
                bool rev = (arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV || arch == ENUM_ARCHETYPE.ARCH_OB_REJECT ||
                            arch == ENUM_ARCHETYPE.ARCH_IFVG ||
                            arch == ENUM_ARCHETYPE.ARCH_VA_REV);
                switch ((ENUM_REGIME)S.regime)
                {
                    case ENUM_REGIME.REGIME_TRENDING: if (cont) m += 0.08; if (rev) m -= 0.06; break;
                    case ENUM_REGIME.REGIME_RANGING: if (rev) m += 0.08; if (cont) m -= 0.06; break;
                    case ENUM_REGIME.REGIME_EXPANSION: if (cont) m += 0.06; if (rev) m -= 0.10; break;
                    case ENUM_REGIME.REGIME_CONTRACTION: if (cont) m -= 0.08; if (rev) m -= 0.02; break;
                    case ENUM_REGIME.REGIME_TRANSITION: m -= 0.04; break;
                    default: break;
                }
                if (S.regimePending) m -= 0.04;
            }
            if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) m += 0.05;
            else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_LOW) m -= 0.05;
            if (S.volRegime == ENUM_VOLUME_REGIME.VOL_ELEVATED) m += 0.03;
            else if (S.volRegime == ENUM_VOLUME_REGIME.VOL_THIN) m -= 0.03;
            else if (S.volRegime == ENUM_VOLUME_REGIME.VOL_EXTREME) m -= 0.02;
            if (S.spreadRingCount >= ElsConstants.SPREAD_RANK_MIN)
            {
                if (S.spreadPctile >= 90) m -= 0.05;
                else if (S.spreadPctile >= 75) m -= 0.02;
                else if (S.spreadPctile <= 40) m += 0.03;
            }
            if (S.slowRange > 0.05)
            {
                double fr = S.fastRange / S.slowRange;
                if (fr > 1.5 && (arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV)) m -= 0.03;
                if (fr < 0.7 && arch == ENUM_ARCHETYPE.ARCH_BREAKOUT) m -= 0.03;
            }
            if (InpRegimeSoftGate)
            {
                double compatEnv = RegimeCompatScore(S, arch);
                if (compatEnv < 0.75)
                    m -= 0.10 * (1.0 - MqlMath.Clamp((compatEnv - 0.05) / 0.70, 0.0, 1.0));
            }
            return MqlMath.Clamp(m, ElsConstants.ENV_MOD_MIN_DFLT, ElsConstants.ENV_MOD_MAX_DFLT);
        }

        // MQL5:18939. SECTION 29: UNIFIED SCORE. Ten structural factors +
        // D2/D3/D4/D6 indicator confluence, causal-chain composition, VWAP,
        // FlowForge participation, archetype quality bonuses, M2/M3 sweep
        // cross-links, environment modifier, contextual expectancy.
        private void ScoreCandidate(SymCtx S, SetupCandidate c)
        {
            ConfluenceFactors f = new ConfluenceFactors();
            DateTime now = TimeCurrent();
            MarketEvent ev;

            // factor 1: aligned liquidity sweep, freshness- and magnitude-weighted
            if (FindEvent(S, c.dir > 0 ? ENUM_EVENT_TYPE.EV_SWEEP_SSL : ENUM_EVENT_TYPE.EV_SWEEP_BSL, c.dir, now, InpSweepValidBars, out ev))
            {
                double age_ratio = (double)AgeBars(ev.time, now) / (double)MqlMath.MathMax(1, InpSweepValidBars);
                double fresh = 1.0 - MqlMath.Clamp(age_ratio, 0.0, 1.0);
                double mag = MqlMath.Clamp(ev.strength / 3.0, 0.0, 1.0);
                f.sweep = 15.0 * (0.45 + 0.35 * fresh + 0.20 * mag);
            }

            // factor 2: aligned displacement (quality-weighted blend)
            if (FindEvent(S, c.dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, c.dir, now, 8, out ev))
            {
                double fresh = 1.0 - MqlMath.Clamp((double)AgeBars(ev.time, now) / 8.0, 0.0, 1.0);
                double mag = MqlMath.Clamp(ev.strength / 2.5, 0.0, 1.0);
                int di = DisplacementFindIndex(S, ev.time, c.dir);
                double dq = (di >= 0) ? S.disps[di].composite_score : 50.0;
                f.displacement = 15.0 * (0.35 + 0.25 * fresh + 0.15 * mag + 0.25 * (dq / 100.0));
            }

            // factor 3: structure (persistent aligned bias + fresh-break bonus)
            if ((int)S.structState == (c.dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BULL : (int)ENUM_STRUCT_DIR.STRUCT_BEAR))
            {
                f.structure = 8.0;
                if (S.freshEvtDir == c.dir && AgeBars(S.freshEvtTime, now) <= 15)
                    f.structure += S.freshIsChoch ? 7.0 : 5.0;
            }
            else if (S.structState == ENUM_STRUCT_DIR.STRUCT_NEUTRAL)
                f.structure = 3.0;

            // factor 4: aligned FVG zone (fresh preferred)
            ZoneObject z;
            if (GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, c.dir, InpFVGExpiryBars, now, out z))
            {
                double age_ratio = (double)AgeBars(z.created, now) / (double)MqlMath.MathMax(1, InpFVGExpiryBars);
                double fresh = 1.0 - MqlMath.Clamp(age_ratio, 0.0, 1.0);
                f.fvg = (z.state == ENUM_ZONE_STATE.ZONE_RETESTED ? 8.0 : 10.0) * (0.70 + 0.30 * fresh);
            }

            // factor 5: aligned OB zone
            if (GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, c.dir, InpOBExpiryBars, now, out z))
                f.ob = (z.state == ENUM_ZONE_STATE.ZONE_RETESTED) ? 10.0 : 6.0;

            // factor 6: HTF bias (soft: neutral still earns 4)
            if ((int)S.htfBias == c.dir) f.htf = 10.0 * (0.70 + 0.10 * MqlMath.Clamp(S.htfStrength, 0.0, 3.0));
            else if ((int)S.htfBias == (int)ENUM_HTF_BIAS.HTF_NEUTRAL) f.htf = 4.0;
            f.htf = MqlMath.MathMin(f.htf, 10.0);

            // factor 7: session quality (clock-scoped, shared)
            if (S.isSyn) f.session = 5.0;
            else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) f.session = 10.0;
            else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_EXTENDED) f.session = 7.0;
            else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_LOW) f.session = 3.0;
            else f.session = 0.0;

            // factor 8: volume regime
            if (S.volRegime == ENUM_VOLUME_REGIME.VOL_ELEVATED) f.volume = 8.0;
            else if (S.volRegime == ENUM_VOLUME_REGIME.VOL_NORMAL) f.volume = 5.0;
            else if (S.volRegime == ENUM_VOLUME_REGIME.VOL_EXTREME) f.volume = 4.0;
            else f.volume = 2.0;

            // factor 9: spread condition
            double rel = (S.spreadBase > 0.0) ? (S.spreadPts / S.spreadBase) : 1.0;
            if (rel <= 1.3) f.spread = 7.0;
            else if (rel <= MqlMath.MathMax(1.5, InpSpreadSpikeMult)) f.spread = 4.0;
            else f.spread = 1.0;

            // factor 10: dynamic-indicator confluence (v3.16 D1-D6)
            if (S.atrPctValid)
            {
                if (S.atrPct >= 30 && S.atrPct <= 80) f.volume += 2.0;
                else if (S.atrPct < 20 || S.atrPct > 90) f.volume -= 2.0;
                f.volume = MqlMath.Clamp(f.volume, 0.0, 8.0);
            }

            if (S.bbwPctValid)
            {
                if (S.bbwPct < ElsConstants.BBW_PCT_COMPRESS &&
                    (c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT || c.arch == ENUM_ARCHETYPE.ARCH_SESS_DISP))
                    f.structure += ElsConstants.BBW_BOOST_COMPRESS;
                if (S.bbwPct > ElsConstants.BBW_PCT_EXPAND && c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT)
                    f.structure -= ElsConstants.BBW_PENALTY_EXPAND;
            }

            if (S.divBull && c.dir > 0 && AgeBars(S.divBullTime, now) <= ElsConstants.RSI_DIV_FRESH_BARS)
            {
                if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV) f.sweep += ElsConstants.RSI_DIV_BOOST_SWP;
                else if (c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV) f.structure += ElsConstants.RSI_DIV_BOOST_REV;
            }
            if (S.divBear && c.dir < 0 && AgeBars(S.divBearTime, now) <= ElsConstants.RSI_DIV_FRESH_BARS)
            {
                if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV) f.sweep += ElsConstants.RSI_DIV_BOOST_SWP;
                else if (c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV) f.structure += ElsConstants.RSI_DIV_BOOST_REV;
            }

            if (S.rsValid && c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT)
            {
                if (c.dir > 0 && S.rsRatio >= ElsConstants.RS_LEAD_UP) f.structure += ElsConstants.RS_LEAD_BOOST;
                else if (c.dir < 0 && S.rsRatio <= ElsConstants.RS_LEAD_DN) f.structure += ElsConstants.RS_LEAD_BOOST;
            }

            // v4.0 [C]: causal-chain composition
            int chainId = 0;
            ulong gPool, gSweep, gDisp, gBreak;
            int gZone;
            int chainLen = BuildEventChain(S, c.dir, now, ref chainId, out gPool, out gSweep, out gDisp, out gBreak, out gZone);
            ApplyChainDiscount(f, chainLen);

            f.total = f.sweep + f.displacement + f.structure + f.fvg + f.ob
                    + f.htf + f.session + f.volume + f.spread;
            if (chainLen >= 2)
                f.total += ElsConstants.CHAIN_BONUS * MqlMath.MathMin(chainLen, 5);

            // [D1] VWAP position vs the daily magnet
            if (S.vwapDayValid && S.vwapDaySigma > 0.0 && S.m1.Count > 1)
            {
                double vz = (S.m1[1].Close - S.vwapDay) / S.vwapDaySigma;
                if ((c.dir > 0 && vz > 0.0) || (c.dir < 0 && vz < 0.0))
                    f.total += ElsConstants.VWAP_SCORE_ADJ;
                else if ((c.dir > 0 && vz < -ElsConstants.VWAP_SIGMA_NEUTRAL) ||
                         (c.dir < 0 && vz > ElsConstants.VWAP_SIGMA_NEUTRAL))
                    f.total -= ElsConstants.VWAP_SCORE_ADJ;
            }

            // v4.91 [FP]: FlowForge order-flow participation (neutral until D4c)
            double fpAdj = FP_ScoreAdj(S, c.dir);
            if (fpAdj != 0.0)
            {
                f.total += fpAdj;
                if (fpAdj > 0.0)
                    g_fpScoreAligned++;
                else
                    g_fpScoreOpposed++;
            }
            else
                g_fpScoreNeutral++;

            // v3.18: archetype-specific quality bonus (symmetric, zero at Q=0.5)
            if (c.arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST)
            {
                ZoneObject zq = null;   // CS0165: short-circuit && skips the out-assign; use is haveQ-gated so null never reads
                bool haveQ = (c.src_zone_id > 0 && GetZoneById(S, c.src_zone_id, out zq));
                if (!haveQ) haveQ = GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, c.dir, InpFVGMaxAgeBars, now, out zq);
                if (haveQ)
                {
                    double q = (c.zone_q > 0.0) ? c.zone_q : FVGQualityScore(S, zq, c.dir);
                    f.total += InpFVGQualityBoost * (2.0 * q - 1.0);
                }
            }
            else if (c.arch == ENUM_ARCHETYPE.ARCH_OB_REJECT)
            {
                ZoneObject zo = null;   // CS0165: short-circuit && skips the out-assign; use is haveO-gated so null never reads
                bool haveO = (c.src_zone_id > 0 && GetZoneById(S, c.src_zone_id, out zo));
                if (!haveO) haveO = GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, c.dir, InpOBExpiryBars, now, out zo);
                if (haveO)
                {
                    double q = (c.zone_q > 0.0) ? c.zone_q : OBQualityScore(S, zo, c.dir);
                    f.total += InpOBQualityBoost * (2.0 * q - 1.0);
                }
            }
            else if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV)
            {
                double q = c.zone_q;
                if (q <= 0.0 && c.sweep_id > 0)
                {
                    for (int mk = 0; mk < S.swTrackCount; mk++)
                        if ((ulong)S.swTrack[mk].id == c.sweep_id)
                        { q = SweepTrackQuality(S, S.swTrack[mk]); break; }
                }
                if (q <= 0.0)
                {
                    MarketEvent swq;
                    if (FindEvent(S, c.dir > 0 ? ENUM_EVENT_TYPE.EV_SWEEP_SSL : ENUM_EVENT_TYPE.EV_SWEEP_BSL, c.dir, now,
                                  InpSweepValidBars, out swq))
                        q = SweepQualityScore(S, swq);
                }
                if (q > 0.0)
                    f.total += InpSweepQualityBoost * (2.0 * q - 1.0);
            }
            else if (c.arch == ENUM_ARCHETYPE.ARCH_IFVG)
            {
                double q = c.zone_q;
                if (q > 0.0)
                    f.total += InpFVGQualityBoost * (2.0 * q - 1.0);
            }
            else if (c.arch == ENUM_ARCHETYPE.ARCH_VA_REV)
            {
                double q = c.zone_q;
                if (q > 0.0)
                    f.total += InpVPQualityBoostV97 * (2.0 * q - 1.0);
            }

            // v4.0 [M2/M3 cross-links]: shared sweep classification
            if (InpSweepFSMEnable)
            {
                SweepClassOut sclx = new SweepClassOut();
                if (SweepClassify(S, c.dir, sclx))
                {
                    if (c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT && sclx.cls == (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT) f.structure += 5.0;
                    if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV && sclx.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) f.sweep += 4.0;
                    if (c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV && sclx.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) f.sweep += 4.0;
                    if (c.arch == ENUM_ARCHETYPE.ARCH_IFVG && sclx.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) f.sweep += 4.0;
                    if (c.sw_class == (int)ENUM_SWEEP_CLASS.SWCLS_NONE) c.sw_class = sclx.cls;
                }
            }

            // v4.0 [E]: two-layer unified score
            double env = EnvironmentModifier(S, c.arch);
            f.total = MqlMath.Clamp(f.total * env, 0.0, 100.0);

            // v4.0 [P] + v4.20 [P2-10/11]: contextual expectancy, shrunk
            c.pre_adj_score = f.total;
            f.total += ContextualScoreAdj(S, c, f.total);
            f.total = MqlMath.Clamp(f.total, 0.0, 100.0);

            CopyFactors(c.factors, f);
            c.score = f.total;
            c.env_mod = env;
            if (chainLen >= 2)
            {
                c.chain_len = chainLen;
                if (chainId > 0) c.chain_id = chainId;
            }
            // v4.30 [P1-G]: AUTHORITATIVE graph attribution - detector-stamped
            // edges WIN; the graph walk fills only the gaps.
            if (c.pool_id == 0) c.pool_id = gPool;
            if (c.sweep_id == 0) c.sweep_id = gSweep;
            if (c.disp_id == 0) c.disp_id = gDisp;
            if (c.break_id == 0) c.break_id = gBreak;
            // --- POOL / HTF-liquidity intelligence (v4.92 [PoolTargets]) ---
            SetupLiqClass(S, c);
        }

        // MQL5:19248. REQUIRED THRESHOLD - the layered admission bar a
        // candidate's score must clear. Static session/regime/MTF/posture
        // layers plus the learned tuners (session expectancy, temporal
        // governor, probation), compatibility soft-gate, hard min/max clamp.
        private double RequiredThreshold(ENUM_ARCHETYPE arch, SymCtx S)
        {
            double t = (InpThresholdMode == ENUM_THR_MODE.THR_FIXED) ? InpBaseScore : g_thresholdNow;
            t += g_arch[(int)arch].thr_adj;   // bounded per-archetype adjustment
            if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) t -= 3.0;
            else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_LOW && InpSessionMode != ENUM_SESS_MODE.SESS_ANYTIME)
                t += 7.0;
            // v3.16 [D2]: ATR-percentile regime modulates the bar.
            if (S.atrPctValid)
            {
                if (S.atrPct > 70) t -= ElsConstants.ATR_THR_ADJ;
                else if (S.atrPct < 30) t += ElsConstants.ATR_THR_ADJ;
            }
            // v4.0 [R]: regime-aware threshold (selectivity, never prohibition).
            if (InpRegimeEnable)
            {
                bool cont = (arch == ENUM_ARCHETYPE.ARCH_BREAKOUT || arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST || arch == ENUM_ARCHETYPE.ARCH_SESS_DISP);
                bool rev = (arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV || arch == ENUM_ARCHETYPE.ARCH_OB_REJECT ||
                            arch == ENUM_ARCHETYPE.ARCH_IFVG || arch == ENUM_ARCHETYPE.ARCH_VA_REV);
                if (S.regime == (int)ENUM_REGIME.REGIME_TRENDING && cont) t -= 2.0;
                else if (S.regime == (int)ENUM_REGIME.REGIME_RANGING && rev) t -= 2.0;
                else if (S.regime == (int)ENUM_REGIME.REGIME_EXPANSION && rev) t += 2.0;
                else if (S.regime == (int)ENUM_REGIME.REGIME_CONTRACTION) t += 4.0;
                if (S.regimePending) t += 3.0;
            }
            // v4.0 [T]: multi-TF conflict raises the bar softly (never blocks).
            if (InpMTFEnable && S.mtfConflict && S.mtfAlignAbs < 40.0) t += 3.0;
            // v4.0 [P]: operating posture (aggressive / balanced / defensive).
            if (InpOpModeEnable)
            {
                if (g_opMode == (int)ENUM_OP_MODE.OPMODE_AGGRESSIVE) t += ElsConstants.OPMODE_THR_AGG;
                else if (g_opMode == (int)ENUM_OP_MODE.OPMODE_DEFENSIVE) t += ElsConstants.OPMODE_THR_DEF;
            }
            // A5 fix (v3.10): session realized expectancy nudges the bar
            // by at most +/- 2 once >= 12 closes exist. Always executed.
            int sq = (int)g_sessQuality;
            if (sq >= 0 && sq < 4 && g_sessTrades[sq] >= 12)
            {
                double expR = g_sessSumR[sq] / (double)g_sessTrades[sq];
                t -= MqlMath.Clamp(expR * 4.0, -2.0, 2.0);
            }
            // v4.42 [FIX-3]: learned temporal offset.
            t += TemporalGovOffset(S);
            // v4.42 [FIX-5]: post-pause probation.
            if (InpConsecProbation > 0 && g_probationLeft > 0)
                t += InpConsecProbThrAdj;
            if (InpSymConsecMax > 0 && S.selfIdx >= 0 && S.selfIdx < ElsConstants.MAX_SYMBOLS &&
                g_symProbation[S.selfIdx] > 0)
                t += InpConsecProbThrAdj;
            // A3 fix (v3.10): explicit London/NY overlap reward.
            if (InpOverlapThrBonus > 0.0 && SessOverlapActive())
                t -= InpOverlapThrBonus;
            // v4.20 [P0-1]: percentile compatibility raises the bar (bounded).
            if (InpRegimeSoftGate)
            {
                double compatThr = RegimeCompatScore(S, arch);
                if (compatThr < 0.75)
                    t += 6.0 * (1.0 - MqlMath.Clamp((compatThr - 0.05) / 0.70, 0.0, 1.0));
            }
            return MqlMath.Clamp(t, InpThresholdMin, InpThresholdMax);
        }

        // MQL5:19332 (TierOf). Score -> tier against the live threshold.
        private ENUM_TIER TierOf(double score, double thr)
        {
            if (score >= InpTierAPlusScore) return ENUM_TIER.TIER_APLUS;
            if (score >= thr) return ENUM_TIER.TIER_A;
            if (score >= thr - InpTierBOffset) return ENUM_TIER.TIER_B;
            if (score >= thr - InpTierWatchOffset) return ENUM_TIER.TIER_WATCH;
            return ENUM_TIER.TIER_NONE;
        }

        // MQL5:19542. VALIDATE - the execution-floor honesty gate. Floored
        // risk, absurdly-tight-stop veto, the ONE RR floor (Relief / late-fire /
        // sweep-band / hi-band admissions), target-room veto, geometry sanity.
        private ENUM_REJECT ValidateCandidate(SymCtx S, SetupCandidate c)
        {
            double risk = EffectiveSLDist(S, c.entry_ref, c.sl_struct);
            if (risk <= 0.0 || c.tp2_target <= 0.0) return ENUM_REJECT.REJ_STRUCTURE;
            double atr = CandATR(S);
            double spread_price = S.spreadPts * S.point;
            if (risk < MqlMath.MathMax(3.0 * spread_price, 0.25 * atr)) return ENUM_REJECT.REJ_SPREAD;
            // v4.43 [FIX-1]: the hard RR gate is the EXECUTION tolerance -
            // the SAME number preflight check 7 and the trade-plan gate enforce.
            double flCh7V68 = RRFloorFor(S);
            if (c.rr < flCh7V68 - 0.001)
            {
                // v4.56 [P1] relief + v4.62 [L1] late-fire + v4.64/v4.66 bands.
                if (!(InpRRReliefEnable && c.score >= InpRRReliefScore &&
                      c.rr >= InpRRReliefBand * flCh7V68) &&
                    !(c.lateFired && c.rr >= InpRRReliefBand * flCh7V68) &&
                    !SweepBandAdmit(c, c.rr, flCh7V68) &&
                    !HiScoreBandAdmit(c, c.rr, flCh7V68))
                    return ENUM_REJECT.REJ_RR;
                if (SweepBandAdmit(c, c.rr)) g_awSweepBandArm++;
                if (HiScoreBandAdmit(c, c.rr)) g_awHiBandArm++;
                g_awRRReliefArm++;
            }
            // v4.0 [X]: target-liquidity room (realistic RR).
            {
                string whyRoom = "";
                if (!TargetRoomOK(S, c, ref whyRoom))
                {
                    if (whyRoom != "")
                        DiagLog(ElsConstants.DIAG_INFO, S.sym, ArchetypeToString(c.arch) +
                            (c.dir > 0 ? " BUY" : " SELL") + " target-room veto: " + whyRoom);
                    return ENUM_REJECT.REJ_RR;
                }
            }
            if (c.dir > 0 && (c.sl_struct >= c.entry_ref || c.tp2_target <= c.entry_ref)) return ENUM_REJECT.REJ_STRUCTURE;
            if (c.dir < 0 && (c.sl_struct <= c.entry_ref || c.tp2_target >= c.entry_ref)) return ENUM_REJECT.REJ_STRUCTURE;
            return ENUM_REJECT.REJ_NONE;
        }

        // MQL5:10016. v4.64 [V64-3]: sweep-band admission - a scored sweep
        // whose RR lands in [InpSweepBandV64 x floor, floor) still admits.
        private bool SweepBandAdmit(SetupCandidate c, double rr, double floorV68)
        {
            double flSb = (floorV68 > 0.0) ? floorV68 : InpMinRRFloor;
            return (InpSweepBandV64 > 0.0 &&
                    c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV &&
                    c.score >= InpRRReliefScore &&
                    rr > 0.0 && rr < flSb &&
                    rr >= InpSweepBandV64 * flSb);
        }

        private bool SweepBandAdmit(SetupCandidate c, double rr)
        {
            return SweepBandAdmit(c, rr, 0.0);
        }

        // MQL5:10036. v4.66 [V66-3]: high-score band - STRICTLY incremental
        // to the v4.56 relief band (geometry BELOW it only, sweeps excluded).
        private bool HiScoreBandAdmit(SetupCandidate c, double rr, double floorV68)
        {
            double flHb = (floorV68 > 0.0) ? floorV68 : InpMinRRFloor;
            return (InpHiBandEnableV66 &&
                    InpHiBandRRV66 > 0.0 && InpHiBandRRV66 < 1.0 &&
                    c.arch != ENUM_ARCHETYPE.ARCH_SWEEP_REV &&
                    c.score >= InpHiBandScoreV66 &&
                    rr > 0.0 && rr < InpRRReliefBand * flHb &&
                    rr >= InpHiBandRRV66 * flHb);
        }

        private bool HiScoreBandAdmit(SetupCandidate c, double rr)
        {
            return HiScoreBandAdmit(c, rr, 0.0);
        }

        // v4.66 [V66-5/6/7] + v4.67 day-cap state. Clustered here (admission
        // gate) rather than D4State - same partial class, zero difference.
        private int g_dayKeyV66 = 0;         // MQL5: day key of the running daily book
        private double g_daySumRV66 = 0.0;   // MQL5: running daily realized R
        private bool g_dayCappedV66 = false; // MQL5: day cap tripped (entries halt)
        private int g_v67DayCapResets = 0;   // MQL5:10108 midnight resets (ex-init)

        // MQL5:10087. Day key YYYYMMDD in server time.
        private int DayKeyV66(DateTime t)
        {
            return t.Year * 10000 + t.Month * 100 + t.Day;
        }

        // MQL5:10094. v4.67 [V67-1]: day-cap midnight refresh. Runs at the
        // admission gate (and the close path in D7) so a capped day can
        // NEVER outlive its own midnight (the v4.66 deadlock died here).
        private void V67DayCapRefresh(DateTime nowT)
        {
            if (InpDayLossCapRV66 >= 0.0)
                return;
            int dkV67 = DayKeyV66(nowT);
            if (dkV67 != g_dayKeyV66)
            {
                bool wasCapped = g_dayCappedV66;
                double prevR = g_daySumRV66;
                int prevKey = g_dayKeyV66;
                g_dayKeyV66 = dkV67;
                g_daySumRV66 = 0.0;
                g_dayCappedV66 = false;
                if (prevKey != 0)
                    g_v67DayCapResets++;
                if (prevKey != 0 && wasCapped)
                    DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.StringFormat(
                        "v4.67 DAY CAP RESET: day %s closed at %sR (capped) - day %s begins clean, new entries re-enabled (the v4.66 deadlock died here)",
                        MqlString.IntegerToString(prevKey), MqlString.DoubleToString(prevR, 2), MqlString.IntegerToString(dkV67)));
            }
        }

        // MQL5:22647. TARGET ROOM - meaningful opposing liquidity inside
        // the TP leg below the room floor vetoes the setup, unless
        // trend-aligned regime or real displacement argues through it.
        private bool TargetRoomOK(SymCtx S, SetupCandidate c, ref string why)
        {
            why = "";
            if (!InpTargetRoomEnable) return true;
            double risk = MqlMath.MathAbs(c.entry_ref - c.sl_struct);
            if (risk <= 0.0 || c.tp2_target <= 0.0) return true;
            double atr = CandATR(S);
            double opp = 0.0;
            double oppQ = 0.0;
            int oppKind = -1;
            // v4.20 [P0-3]: ONE liquidity universe (registry + SMC15 pools).
            if (InpLiqRegistryOn && atr > 0.0)
            {
                for (int k = 0; k < S.liqCount; k++)
                {
                    if (!S.liq[k].active) continue;
                    if (S.liq[k].liquidity_score < InpLiqMinScoreTrade) continue;
                    if ((int)S.liq[k].state >= (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED) continue;
                    bool between = (c.dir > 0)
                        ? (S.liq[k].price > c.entry_ref && S.liq[k].price < c.tp2_target)
                        : (S.liq[k].price < c.entry_ref && S.liq[k].price > c.tp2_target);
                    if (!between) continue;
                    if (opp == 0.0 || MqlMath.MathAbs(S.liq[k].price - c.entry_ref) < MqlMath.MathAbs(opp - c.entry_ref))
                    {
                        opp = S.liq[k].price;
                        oppQ = S.liq[k].liquidity_score;
                        oppKind = (int)S.liq[k].kind;
                    }
                }
            }
            else
            {
                // fail-safe: legacy swing-hierarchy aggregates.
                if (c.dir > 0 && S.liqAboveBest > c.entry_ref && S.liqAboveBest < c.tp2_target &&
                    S.liqAboveQ >= ElsConstants.LIQ_QUAL_FLOOR + 15)
                { opp = S.liqAboveBest; oppQ = S.liqAboveQ; }
                if (c.dir < 0 && S.liqBelowBest > 0.0 && S.liqBelowBest < c.entry_ref &&
                    S.liqBelowBest > c.tp2_target && S.liqBelowQ >= ElsConstants.LIQ_QUAL_FLOOR + 15)
                { opp = S.liqBelowBest; oppQ = S.liqBelowQ; }
            }
            if (opp <= 0.0) return true;
            double roomR = MqlMath.MathAbs(opp - c.entry_ref) / risk;
            double needR = InpTargetMinRoomR * InpMinRR;
            if (roomR >= needR) return true;
            // continuation evidence: aligned trending regime OR real displacement.
            // SR-054 (CS0019): S.regime is int-stored ENUM_REGIME and
            // S.structState is ENUM_STRUCT_DIR-typed - cast both to int here
            // (house idiom, cf. ScoreEngine:206 / QualityEngine:414).
            bool evTrend = (InpRegimeEnable && S.regime == (int)ENUM_REGIME.REGIME_TRENDING &&
                            (int)S.structState == (c.dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BULL : (int)ENUM_STRUCT_DIR.STRUCT_BEAR));
            bool evDisp = (c.factors.displacement >= 10.0);
            if (evTrend || evDisp) return true;
            why = MqlString.StringFormat("opposing pool %s(q=%s) %s at %sR < %sR needed",
                (oppKind >= 0 ? LiqKindTag((ENUM_LIQ_KIND)oppKind) : "liq"),
                MqlString.DoubleToString(oppQ, 0), PriceToStr(S, opp),
                MqlString.DoubleToString(roomR, 2), MqlString.DoubleToString(needR, 2));
            return false;
        }

        // MQL5:22705. Zone identity lookup (doctrine receives the REAL zone).
        private bool GetZoneById(SymCtx S, int id, out ZoneObject z)
        {
            z = new ZoneObject();
            if (id <= 0) return false;
            for (int k = 0; k < S.zoneCount; k++)
                if (S.zones[k].id == id)
                { z = S.zones[k]; return true; }
            return false;
        }

        // MQL5:19434. COMMON TARGET MODEL. TP1 = 1R by construction; the RR
        // gate is evaluated against TP2. Quality-weighted ranker over the
        // pool registry, classic swing fail-safe, raw-anchor discovery
        // guard, volatility clamp, counter-VWAP cap. Success = a structural
        // target exists; tradability is decided downstream by Validate.
        private bool SetCommonTargets(SymCtx S, SetupCandidate c, bool allow_fallback)
        {
            // v4.43 [FIX-1]: ONE risk definition everywhere (floored stop).
            double risk_raw = MqlMath.MathAbs(c.entry_ref - c.sl_struct);
            double risk = EffectiveSLDist(S, c.entry_ref, c.sl_struct);
            if (risk <= 0.0) return false;
            double min_t = c.entry_ref + (double)c.dir * risk * InpMinRR;
            // v4.1 PATCH 1: quality-weighted target ranker.
            double atr = CandATR(S);
            double liq = 0.0;
            ulong tgtPoolId = 0;
            double tgtQual = 0.0;
            int tgtTier = 0;
            if (InpTargetRankerOn)
            {
                // v4.20 [P0-3]: strict first, then the relaxed registry pass.
                liq = LiquidityRankTarget(S, c.dir, c.entry_ref, (atr > 0.0 ? atr : 1.0),
                    risk * InpMinRR, 0.0, out tgtPoolId, out tgtQual, out tgtTier);
                if (liq <= 0.0)
                    liq = LiquidityRankTarget(S, c.dir, c.entry_ref, (atr > 0.0 ? atr : 1.0),
                        risk * InpMinRR, InpLiqMinScoreTrade, out tgtPoolId, out tgtQual, out tgtTier);
            }
            if (liq <= 0.0)
                liq = NearestLiquidityTarget(S, c.dir, min_t);
            // v4.43 discovery guard: retry the classic search at the raw
            // anchor before giving up (the honest RR below decides tradability).
            if (liq <= 0.0 && risk > risk_raw * 1.0000001)
                liq = NearestLiquidityTarget(S, c.dir, c.entry_ref + (double)c.dir * risk_raw * InpMinRR);
            S.liqLastTgtId = (int)tgtPoolId;
            S.liqLastTgtQual = tgtQual;
            c.target_pool_id = tgtPoolId;   // v4.30 [P1-G]: target edge on the graph
            if (liq <= 0.0)
            {
                if (!allow_fallback) return false;
                c.tp2_target = c.entry_ref + (double)c.dir * risk * 2.5;
            }
            else
                c.tp2_target = liq;
            // v3 dynamic target clamp: volatility-scaled ceiling.
            if (atr > 0.0)
            {
                double tp_max = c.entry_ref + (double)c.dir * InpMaxTPATR * atr;
                if (c.dir > 0 && c.tp2_target > tp_max) c.tp2_target = tp_max;
                if (c.dir < 0 && c.tp2_target < tp_max) c.tp2_target = tp_max;
            }
            // v3.16 [D1]: TP2 capped at the daily VWAP magnet for
            // counter-VWAP trades (only when the RR floor still holds).
            if (S.vwapDayValid)
            {
                bool counter_vwap = (c.dir > 0 && c.entry_ref < S.vwapDay && c.tp2_target > S.vwapDay) ||
                                    (c.dir < 0 && c.entry_ref > S.vwapDay && c.tp2_target < S.vwapDay);
                if (counter_vwap)
                {
                    double rr_cap = MqlMath.MathAbs(S.vwapDay - c.entry_ref) / risk;
                    if (rr_cap >= InpMinRR - 0.001)
                        c.tp2_target = S.vwapDay;
                }
            }
            c.rr = MqlMath.MathAbs(c.tp2_target - c.entry_ref) / risk;
            c.invalidation = c.sl_struct;
            return (c.tp2_target > 0.0);
        }

        // MQL5:19589. Fresh candidate: cleared shell + identity + birth stamp.
        private void InitCandidate(SetupCandidate c, ENUM_ARCHETYPE arch, int dir)
        {
            ClearCandidate(c);
            c.arch = arch;
            c.dir = dir;
            c.created = TimeCurrent();
        }

        // MQL5:19377. An ACTIVE same-key candidate already covers this slot.
        private bool HasActiveCandidate(SymCtx S, ENUM_ARCHETYPE arch, int dir)
        {
            for (int k = 0; k < S.candCount; k++)
                if (S.cands[k].arch == arch && S.cands[k].dir == dir &&
                    S.cands[k].state == ENUM_CAND_STATE.CAND_ACTIVE)
                    return true;
            return false;
        }

        // MQL5:19387. Admission into the per-symbol book: reuse a terminal
        // same-key slot, else any terminal slot, else append, else evict
        // the lowest-scored ACTIVE candidate (never silently dropped).
        private void ReplaceOrAddCandidate(SymCtx S, SetupCandidate c)
        {
            g_drawDirty |= ElsConstants.DRAW_CANDS;
            for (int k = 0; k < S.candCount; k++)
                if (S.cands[k].arch == c.arch && S.cands[k].dir == c.dir &&
                    S.cands[k].state != ENUM_CAND_STATE.CAND_ACTIVE)
                { S.cands[k] = c; return; }
            for (int k = 0; k < S.candCount; k++)
                if (S.cands[k].state != ENUM_CAND_STATE.CAND_ACTIVE)
                { S.cands[k] = c; return; }
            if (S.candCount < ElsConstants.MAX_CANDIDATES)
            { S.cands[S.candCount++] = c; return; }
            int worst = 0;
            for (int k = 1; k < S.candCount; k++)
                if (S.cands[k].score < S.cands[worst].score) worst = k;
            S.cands[worst] = c;
        }

        // MQL5:19409. Per-archetype master switch (inputs; VA_REV needs VP).
        private bool ArchEnabled(ENUM_ARCHETYPE arch)
        {
            switch (arch)
            {
                case ENUM_ARCHETYPE.ARCH_SWEEP_REV: return InpEnableSweepRev;
                case ENUM_ARCHETYPE.ARCH_FVG_RETEST: return InpEnableFVGRetest;
                case ENUM_ARCHETYPE.ARCH_OB_REJECT: return InpEnableOBReject;
                case ENUM_ARCHETYPE.ARCH_BREAKOUT: return InpEnableBreakout;
                case ENUM_ARCHETYPE.ARCH_CHOCH_REV: return InpEnableChochRev;
                case ENUM_ARCHETYPE.ARCH_SESS_DISP: return InpEnableSessDisp;
                case ENUM_ARCHETYPE.ARCH_IFVG: return InpEnableIFVG;
                case ENUM_ARCHETYPE.ARCH_VA_REV: return (InpVPEnableV97 && InpVPArchEnableV97);
                default: return false;
            }
        }

        // View-layer helpers (pure, no trading effect). RegimeToString lives
        // in RegimeMtfEngine.cs (D3b port of MQL5:22711) - not duplicated here.
        private string OpModeToString(int m)
        {
            if (m == (int)ENUM_OP_MODE.OPMODE_AGGRESSIVE) return "AGGRESSIVE";
            if (m == (int)ENUM_OP_MODE.OPMODE_DEFENSIVE) return "DEFENSIVE";
            return "BALANCED";
        }

        private string SweepClassToString(ENUM_SWEEP_CLASS c)
        {
            if (c == ENUM_SWEEP_CLASS.SWCLS_REVERSAL) return "REVERSAL";
            if (c == ENUM_SWEEP_CLASS.SWCLS_BREAKOUT) return "BREAKOUT";
            if (c == ENUM_SWEEP_CLASS.SWCLS_AMBIGUOUS) return "AMBIGUOUS";
            return "NONE";
        }

        // MQL5:30822.
        private string TierToString(ENUM_TIER t)
        {
            switch (t)
            {
                case ENUM_TIER.TIER_NONE: return "NONE";
                case ENUM_TIER.TIER_WATCH: return "WATCH";
                case ENUM_TIER.TIER_B: return "B";
                case ENUM_TIER.TIER_A: return "A";
                case ENUM_TIER.TIER_APLUS: return "A+";
            }
            return "?";
        }

        // MQL5:30835.
        private string ArchetypeToString(ENUM_ARCHETYPE a)
        {
            switch (a)
            {
                case ENUM_ARCHETYPE.ARCH_NONE: return "NONE";
                case ENUM_ARCHETYPE.ARCH_SWEEP_REV: return "SWEEP_REV";
                case ENUM_ARCHETYPE.ARCH_FVG_RETEST: return "FVG_RETEST";
                case ENUM_ARCHETYPE.ARCH_OB_REJECT: return "OB_REJECT";
                case ENUM_ARCHETYPE.ARCH_BREAKOUT: return "BREAKOUT";
                case ENUM_ARCHETYPE.ARCH_CHOCH_REV: return "CHOCH_REV";
                case ENUM_ARCHETYPE.ARCH_SESS_DISP: return "SESS_DISP";
                case ENUM_ARCHETYPE.ARCH_IFVG: return "IFVG";
                case ENUM_ARCHETYPE.ARCH_VA_REV: return "VA_REV";
            }
            return "?";
        }

        // MQL5:30852.
        private string RejectToString(ENUM_REJECT c)
        {
            switch (c)
            {
                case ENUM_REJECT.REJ_NONE: return "NONE";
                case ENUM_REJECT.REJ_SESSION: return "SESSION";
                case ENUM_REJECT.REJ_SPREAD: return "SPREAD";
                case ENUM_REJECT.REJ_VOLUME: return "VOLUME";
                case ENUM_REJECT.REJ_NEWS: return "NEWS";
                case ENUM_REJECT.REJ_SCORE: return "SCORE";
                case ENUM_REJECT.REJ_RR: return "RR";
                case ENUM_REJECT.REJ_HTF: return "HTF";
                case ENUM_REJECT.REJ_STRUCTURE: return "STRUCTURE";
                case ENUM_REJECT.REJ_LIQUIDITY: return "LIQUIDITY";
                case ENUM_REJECT.REJ_STATE: return "STATE";
                case ENUM_REJECT.REJ_DD: return "DD";
                case ENUM_REJECT.REJ_CONSEC: return "CONSEC";
                case ENUM_REJECT.REJ_MARGIN: return "MARGIN";
                case ENUM_REJECT.REJ_EXPOSURE: return "EXPOSURE";
                case ENUM_REJECT.REJ_DUPLICATE: return "DUPLICATE";
                case ENUM_REJECT.REJ_DAILY_LIMIT: return "DAILY_LIMIT";
                case ENUM_REJECT.REJ_CAMPAIGN: return "CAMPAIGN";
                case ENUM_REJECT.REJ_BROKER: return "BROKER";
                case ENUM_REJECT.REJ_EXECUTION: return "EXECUTION";
                case ENUM_REJECT.REJ_MARKET_CLOSED: return "MARKET_CLOSED";
                case ENUM_REJECT.REJ_EXPIRED: return "EXPIRED";
                case ENUM_REJECT.REJ_INVALIDATED: return "INVALIDATED";
                case ENUM_REJECT.REJ_AT_BAN: return "AT_BAN";
                case ENUM_REJECT.REJ_KILL: return "KILL";
            }
            return "?";
        }

        // MQL5:30880. Short fixed-width archetype tags for dashboard rows.
        private string ArchetypeShort(ENUM_ARCHETYPE a)
        {
            switch (a)
            {
                case ENUM_ARCHETYPE.ARCH_SWEEP_REV: return "SWP-REV";
                case ENUM_ARCHETYPE.ARCH_FVG_RETEST: return "FVG-RST";
                case ENUM_ARCHETYPE.ARCH_OB_REJECT: return "OB-REJ";
                case ENUM_ARCHETYPE.ARCH_BREAKOUT: return "BREAK";
                case ENUM_ARCHETYPE.ARCH_CHOCH_REV: return "CHOCH";
                case ENUM_ARCHETYPE.ARCH_SESS_DISP: return "SESS-D";
            }
            return "-";
        }

        // MQL5 assigns the factors struct by value; C# ConfluenceFactors is
        // a class, so the score breakdown is copied field-by-field into the
        // candidate's pre-created object (never aliased to the scratch one).
        private void CopyFactors(ConfluenceFactors dst, ConfluenceFactors src)
        {
            dst.sweep = src.sweep;
            dst.displacement = src.displacement;
            dst.structure = src.structure;
            dst.fvg = src.fvg;
            dst.ob = src.ob;
            dst.htf = src.htf;
            dst.session = src.session;
            dst.volume = src.volume;
            dst.spread = src.spread;
            dst.total = src.total;
        }
    }
}
