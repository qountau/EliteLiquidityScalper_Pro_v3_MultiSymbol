// D4a — SETUP ARCHETYPES + DETECTION ORCHESTRATOR (F-061a; §32/§33).
// Ports: DetectSweepReversal (MQL5:22973), DetectFVGRetest (MQL5:23128),
// DetectOBRejection (MQL5:23258), DetectBreakout (MQL5:23378),
// DetectChochReversal (MQL5:23498), DetectSessionDisplacement (MQL5:23585),
// DetectAllCandidates (MQL5:23703).
// Six INDEPENDENT detection paths; each composes events inside temporal
// windows, per symbol. FVG/BREAKOUT/CHOCH route through the AC rebuilt
// detectors (each falls back to legacy unless InpACEnable &&
// InpACRebuiltDetectors); D4c adds ARCH_IFVG (v5 engine), D4d ARCH_VA_REV.
// Until then those cases stay false (documented sequencing, never a crash).
//
// cTrader mappings: (int)sw.time -> (int)MqlTime.ToUnix; ZoneObject locals
// alias the store slot (read-only after selection; live-slot writes go by id).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:22973. 1. Liquidity sweep reversal (v3.18 quality-gated).
        private bool DetectSweepReversal(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            if (S.m1.Count < 3) return false;
            int siSr = S.selfIdx;
            MarketEvent sw;
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_SWEEP_SSL : ENUM_EVENT_TYPE.EV_SWEEP_BSL, dir, now, InpSweepValidBars, out sw))
            { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPNOEVT); return false; }

            // v4.0 [M3]: sweep -> reclaim classification (WAIT semantics on
            // AMBIGUOUS; fail-open when no track exists yet).
            SweepClassOut scl = new SweepClassOut();
            scl.cls = (int)ENUM_SWEEP_CLASS.SWCLS_NONE; scl.revP = 0.0; scl.accP = 0.0;
            if (InpSweepFSMEnable && SweepClassify(S, dir, scl))
            {
                if (scl.cls == (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT)
                {
                    S.lastReject = ENUM_REJECT.REJ_STRUCTURE;
                    S.lastRejectTime = TimeCurrent();
                    AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPCLS);
                    return false;
                }
                if (scl.cls == (int)ENUM_SWEEP_CLASS.SWCLS_AMBIGUOUS) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPCLS); return false; }
            }

            if (InpSweepRequireKZ && g_sessQuality != ENUM_SESSION_QUALITY.SESSION_CORE) return false;

            if (sw.strength < InpSweepMinWickATR) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPMAG); return false; }
            if (sw.strength > InpSweepMaxDepthATR) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPMAG); return false; }

            double pierce = MqlMath.MathAbs(sw.aux - sw.level);
            if (pierce > 0.0)
            {
                double curClose = (S.m1.Count > 1) ? S.m1[1].Close : 0.0;
                if (curClose > 0.0)
                {
                    double reclaimPct = 100.0 * ((sw.dir > 0) ? (curClose - sw.aux) / pierce
                                                              : (sw.aux - curClose) / pierce);
                    if (reclaimPct < InpSweepCloseBackPct) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPCB); return false; }
                }
            }

            if (InpSweepRequireSignif && !SweepIsSignificant(S, sw, CandATR(S)))
            { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPSIG); return false; }

            // v4.30 [P0-B]: AUTHORITATIVE sweep quality (FSM track owns the
            // event; legacy engine only as the no-track fail-safe).
            int trIdx = -1;
            for (int sq = 0; sq < S.swTrackCount; sq++)
                if (S.swTrack[sq].tSweep == sw.time &&
                    MqlMath.MathAbs(S.swTrack[sq].level - sw.level) <= S.point)
                { trIdx = sq; break; }
            double swQ;
            if (trIdx >= 0 && InpSweepFSMEnable)
                swQ = SweepTrackQuality(S, S.swTrack[trIdx]);
            else
                swQ = SweepQualityScore(S, sw);
            // v4.57 [USER-G]: moderate-quality sweeps are PRICED, not rejected.
            bool swSoftQ = false;
            if (swQ < InpSweepQualityFloor)
            {
                if (InpSweepSoftQ && swQ >= InpSweepQualityFloor - InpSweepSoftQBand)
                    swSoftQ = true;
                else { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPQ); return false; }
            }

            if (!SweepDisplacementConfirmed(S, sw, dir)) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPDISP); return false; }

            MarketEvent dp, ch;
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, dir, now, 8, out dp)) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPDISP); return false; }
            if (dp.time < sw.time) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPDISP); return false; }
            if (AgeBars(sw.time, dp.time) > 6) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPDISP); return false; }

            bool has_choch = FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, now, 10, out ch);
            ZoneObject z;
            bool has_zone = false;
            ENUM_ZONE_TYPE zt = ENUM_ZONE_TYPE.ZONE_FVG;
            if (GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, dir, InpFVGExpiryBars, now, out z)) { has_zone = true; zt = ENUM_ZONE_TYPE.ZONE_FVG; }
            else if (GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, dir, InpOBExpiryBars, now, out z)) { has_zone = true; zt = ENUM_ZONE_TYPE.ZONE_OB; }
            if (!has_choch && !has_zone) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPCONF); return false; }

            InitCandidate(c, ENUM_ARCHETYPE.ARCH_SWEEP_REV, dir);
            if (swSoftQ) { c.aware_sizeX = InpSweepSoftQX; g_swpSoftQ++; }
            double atr = CandATR(S);
            double buf = InpSLBufferATR * atr;
            c.sl_struct = (dir > 0) ? (sw.aux - buf) : (sw.aux + buf);

            c.chain_id = (int)MqlTime.ToUnix(sw.time);
            c.sw_class = (InpSweepFSMEnable && scl.cls != (int)ENUM_SWEEP_CLASS.SWCLS_NONE) ? scl.cls : (int)ENUM_SWEEP_CLASS.SWCLS_NONE;
            c.zone_q = swQ;
            if (trIdx >= 0)
            {
                c.sweep_id = (ulong)S.swTrack[trIdx].id;
                c.pool_id = S.swTrack[trIdx].pool_id;
            }
            {
                int dIdxSr = DisplacementFindIndex(S, dp.time, dir);
                if (dIdxSr >= 0) c.disp_id = S.disps[dIdxSr].disp_id;
            }
            if (has_choch)
                for (int bk = S.sbreakCount - 1; bk >= 0; bk--)
                    if (S.sbreak[bk].active && S.sbreak[bk].dir == dir &&
                        AgeBars(S.sbreak[bk].time, now) <= 12)
                    { c.break_id = S.sbreak[bk].break_id; break; }

            if (has_zone)
            {
                c.entry_ref = (dir > 0) ? z.z_high : z.z_low;
                c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                c.trig_level = c.entry_ref;
            }
            else
            {
                c.entry_ref = dp.level;
                c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                c.trig_level = dp.level;
            }

            if (!SetCommonTargets(S, c, false)) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_RR); return false; }
            c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("sweep@%s wick=%s disp=%sATR q=%s%s",
                PriceToStr(S, sw.level), PriceToStr(S, sw.aux), MqlString.DoubleToString(dp.strength, 1),
                MqlString.DoubleToString(swQ, 2), has_zone ? (zt == ENUM_ZONE_TYPE.ZONE_FVG ? " +FVG" : " +OB") : "");
            return true;
        }

        // MQL5:23128. 2. FVG retest continuation (v3.18 quality-gated).
        // Enters only on a CONFIRMED rejection: a RETESTED zone whose ACTIVE
        // retest happened within the last 2 bars -> market-on-confirmation.
        private bool DetectFVGRetest(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            if (S.m1.Count < 3) return false;
            ZoneObject z = null;
            int max_age = (int)MqlMath.MathMin(InpFVGExpiryBars, InpFVGMaxAgeBars);

            bool found = false;
            for (int k = 0; k < S.zoneCount; k++)
            {
                if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[k].dir != dir) continue;
                if (S.zones[k].state != ENUM_ZONE_STATE.ZONE_RETESTED) continue;
                if (AgeBars(S.zones[k].created, now) > max_age) continue;
                if (AgeBars(ActiveRetestTime(S.zones[k]), now) > 2) continue;
                if (!found || S.zones[k].created > z.created) { z = S.zones[k]; found = true; }
            }
            if (!found) return false;

            double reactS = -1.0;
            int rt = (ActiveRetestTime(z) > Unix0) ? IBarShift(S, ActiveRetestTime(z), false) : 1;
            if (InpZoneReactEngine)
                reactS = MqlMath.MathMax(ZoneReactionScore(S, z, dir, rt),
                                         ZoneReactionScore(S, z, dir, 1));
            else if (InpFVGRequireReaction)
            {
                if (!FVGRetestResponseAt(S, z, dir, rt) && !FVGRetestResponseAt(S, z, dir, 1))
                    return false;
            }

            double fvgQ = FVGQualityScore(S, z, dir, reactS);
            for (int zi = 0; zi < S.zoneCount; zi++)
                if (S.zones[zi].id == z.id) { S.zones[zi].quality_score = fvgQ; break; }
            if (fvgQ < InpFVGQualityFloor) return false;

            if (InpFVGRequireHTFAlign && (int)S.htfBias != (int)ENUM_HTF_BIAS.HTF_NEUTRAL && (int)S.htfBias != dir) return false;
            if (InpZoneReactEngine && InpFVGRequireReaction && reactS < InpZoneReactMin) return false;
            if (!FVGFillDepthValid(S, z, dir, fvgQ, reactS)) return false;
            if ((int)S.structState == (dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BEAR : (int)ENUM_STRUCT_DIR.STRUCT_BULL)) return false;

            InitCandidate(c, ENUM_ARCHETYPE.ARCH_FVG_RETEST, dir);
            double atr = CandATR(S);
            double buf = InpSLBufferATR * atr;

            c.src_zone_id = z.id;
            c.src_zone_high = z.z_high;
            c.src_zone_low = z.z_low;
            c.chain_id = (int)MqlTime.ToUnix(z.created);
            c.zone_q = fvgQ;
            c.react_score = reactS;
            c.disp_id = z.origin_disp_id;
            if (c.disp_id > 0)
                for (int dk = 0; dk < S.dispCount; dk++)
                    if (S.disps[dk].active && S.disps[dk].disp_id == c.disp_id)
                    {
                        if (S.disps[dk].assoc_sweep_id > 0)
                        {
                            c.sweep_id = S.disps[dk].assoc_sweep_id;
                            for (int mk = 0; mk < S.swTrackCount; mk++)
                                if ((ulong)S.swTrack[mk].id == c.sweep_id)
                                { c.pool_id = S.swTrack[mk].pool_id; break; }
                        }
                        break;
                    }
            for (int bk = 0; bk < S.sbreakCount; bk++)
                if (S.sbreak[bk].active && S.sbreak[bk].dir == dir)
                {
                    long dsecB = (long)(S.sbreak[bk].time - z.created).TotalSeconds;
                    if (dsecB >= -3 * (long)ElsConstants.SECONDS_PER_M1 && dsecB <= 8 * (long)ElsConstants.SECONDS_PER_M1)
                    { c.break_id = S.sbreak[bk].break_id; break; }
                }

            c.entry_ref = S.m1[1].Close;
            c.trig = ENUM_TRIG.TRIG_MARKET;
            c.trig_level = c.entry_ref;

            if (fvgQ >= 0.60)
                c.sl_struct = (dir > 0) ? (0.5 * (z.z_low + z.z_high) - buf)
                                        : (0.5 * (z.z_low + z.z_high) + buf);
            else
                c.sl_struct = (dir > 0) ? (z.z_low - buf) : (z.z_high + buf);

            if (!SetCommonTargets(S, c, false)) return false;

            // v3.18 [A4] + v4.20: quality- AND reaction-adaptive TTL.
            int ttlBars = (int)(InpRetestLifeBars * (0.7 + 0.4 * fvgQ + 0.2 * MqlMath.Clamp(reactS / 100.0, 0.0, 1.0)));
            c.expires = now.AddSeconds(ttlBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("FVG[%s,%s] q=%s react=%s re#%s age=%sbars",
                PriceToStr(S, z.z_low), PriceToStr(S, z.z_high),
                MqlString.DoubleToString(fvgQ, 2), MqlString.DoubleToString(reactS, 0),
                MqlString.IntegerToString(z.retest_count), MqlString.IntegerToString(AgeBars(z.created, now)));
            return true;
        }

        // MQL5:23258. 3. Order-block rejection (v4.20 [P1-7] quality engine).
        // ONE confirmed-reaction pipeline shared with FVG: retest -> shared
        // reaction score -> adaptive penetration -> quality floor -> MARKET
        // entry with quality-adaptive SL and TTL. The v3.18 raw-touch path
        // (arming a TOUCH trigger on a FRESH OB) is REMOVED.
        private bool DetectOBRejection(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            ZoneObject z = null;
            int max_age = InpOBExpiryBars;

            // newest RETESTED OB inside the confirmation window (a FRESH OB
            // has no retest reaction to confirm; older retests are stale).
            bool found = false;
            for (int k = 0; k < S.zoneCount; k++)
            {
                if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_OB || S.zones[k].dir != dir) continue;
                if (S.zones[k].state != ENUM_ZONE_STATE.ZONE_RETESTED) continue;
                if (AgeBars(S.zones[k].created, now) > max_age) continue;
                if (AgeBars(ActiveRetestTime(S.zones[k]), now) > 2) continue;
                if (!found || S.zones[k].created > z.created) { z = S.zones[k]; found = true; }
            }
            if (!found) return false;

            // v4.30 [P0-A/#5]: ACTIVE retest bar + reaction-first ordering.
            double reactS = -1.0;
            int rt = (ActiveRetestTime(z) > Unix0) ? IBarShift(S, ActiveRetestTime(z), false) : 1;
            if (InpZoneReactEngine)
                reactS = MqlMath.MathMax(ZoneReactionScore(S, z, dir, rt),
                                         ZoneReactionScore(S, z, dir, 1));
            else if (InpOBRequireReaction)
            {
                if (!FVGRetestResponseAt(S, z, dir, rt) && !FVGRetestResponseAt(S, z, dir, 1))
                    return false;
            }

            double obQ = OBQualityScore(S, z, dir, reactS);
            for (int zi = 0; zi < S.zoneCount; zi++)
                if (S.zones[zi].id == z.id) { S.zones[zi].quality_score = obQ; break; }
            if (obQ < InpOBQualityFloor) return false;

            // v4.20 [P1-6]: reaction threshold (SAME threshold FVG uses).
            if (InpZoneReactEngine && InpOBRequireReaction && reactS < InpZoneReactMin) return false;
            // adaptive penetration window (shared engine, OB quality).
            if (!FVGFillDepthValid(S, z, dir, obQ, reactS)) return false;
            // opposed M1 structure: genuine danger condition.
            if ((int)S.structState == (dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BEAR : (int)ENUM_STRUCT_DIR.STRUCT_BULL)) return false;

            InitCandidate(c, ENUM_ARCHETYPE.ARCH_OB_REJECT, dir);
            double atr = CandATR(S);
            double buf = InpSLBufferATR * atr;

            c.src_zone_id = z.id;
            c.src_zone_high = z.z_high;
            c.src_zone_low = z.z_low;
            c.chain_id = (int)MqlTime.ToUnix(z.created);
            c.zone_q = obQ;
            c.react_score = reactS;
            c.disp_id = z.origin_disp_id;
            // v4.30 [P1-G]: the zone's OWN origin chain is authoritative.
            if (c.disp_id > 0)
                for (int dk = 0; dk < S.dispCount; dk++)
                    if (S.disps[dk].active && S.disps[dk].disp_id == c.disp_id)
                    {
                        if (S.disps[dk].assoc_sweep_id > 0)
                        {
                            c.sweep_id = S.disps[dk].assoc_sweep_id;
                            for (int mk = 0; mk < S.swTrackCount; mk++)
                                if ((ulong)S.swTrack[mk].id == c.sweep_id)
                                { c.pool_id = S.swTrack[mk].pool_id; break; }
                        }
                        break;
                    }
            for (int bk = 0; bk < S.sbreakCount; bk++)
                if (S.sbreak[bk].active && S.sbreak[bk].dir == dir)
                {
                    long dsecB = (long)(S.sbreak[bk].time - z.created).TotalSeconds;
                    if (dsecB >= -3 * (long)ElsConstants.SECONDS_PER_M1 && dsecB <= 8 * (long)ElsConstants.SECONDS_PER_M1)
                    { c.break_id = S.sbreak[bk].break_id; break; }
                }

            // market entry AFTER the confirmed rejection - never a touch order.
            c.entry_ref = S.m1[1].Close;
            c.trig = ENUM_TRIG.TRIG_MARKET;
            c.trig_level = c.entry_ref;

            // quality-adaptive SL (mirrors the FVG engine).
            if (obQ >= 0.60)
                c.sl_struct = (dir > 0) ? (0.5 * (z.z_low + z.z_high) - buf)
                                        : (0.5 * (z.z_low + z.z_high) + buf);
            else
                c.sl_struct = (dir > 0) ? (z.z_low - buf) : (z.z_high + buf);

            if (!SetCommonTargets(S, c, false)) return false;

            // quality- and reaction-adaptive TTL (same formula as FVG).
            int ttlBars = (int)(InpRetestLifeBars * (0.7 + 0.4 * obQ + 0.2 * MqlMath.Clamp(reactS / 100.0, 0.0, 1.0)));
            c.expires = now.AddSeconds(ttlBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("OB[%s,%s] q=%s react=%s re#%s confirmed",
                PriceToStr(S, z.z_low), PriceToStr(S, z.z_high),
                MqlString.DoubleToString(obQ, 2), MqlString.DoubleToString(reactS, 0),
                MqlString.IntegerToString(z.retest_count));
            return true;
        }

        // MQL5:23378. 4. BOS breakout continuation (v4.30 [P1-F]:
        // acceptance IS the setup definition). BOS + displacement +
        // liquidity break + ACCEPTANCE (shared breakout-acceptance engine
        // or the structure-break registry's own record). A raid the FSM
        // re-classed as REVERSAL can never produce a breakout candidate.
        private bool DetectBreakout(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            MarketEvent bos;
            MarketEvent dp;
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_BOS_UP : ENUM_EVENT_TYPE.EV_BOS_DN, dir, now, 10, out bos)) return false;
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, dir, now, 10, out dp)) return false;
            int apart = (int)MqlMath.MathAbs((double)(((long)MqlTime.ToUnix(dp.time) - (long)MqlTime.ToUnix(bos.time)) / (long)ElsConstants.SECONDS_PER_M1));
            if (apart > 3) return false;
            if (S.structState != (dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BULL : ENUM_STRUCT_DIR.STRUCT_BEAR)) return false;

            // ---- v4.30 [P1-F]: ACCEPTANCE EVIDENCE (required, not a bonus) ----
            ulong brkId = 0, swId = 0, poolId = 0, dispId = 0;
            int brkCloses = 0;
            bool brkAccepted = false;
            double accP = 0.0;

            // displacement registry edge for the breakout leg.
            {
                int diBk = DisplacementFindIndex(S, dp.time, dir);
                if (diBk >= 0) dispId = S.disps[diBk].disp_id;
            }
            // structure-break registry record for this BOS.
            for (int bk = 0; bk < S.sbreakCount; bk++)
                if (S.sbreak[bk].active && S.sbreak[bk].dir == dir)
                {
                    long dsec = (long)(S.sbreak[bk].time - bos.time).TotalSeconds;
                    if (dsec >= -3 * (long)ElsConstants.SECONDS_PER_M1 && dsec <= 3 * (long)ElsConstants.SECONDS_PER_M1)
                    {
                        brkId = S.sbreak[bk].break_id;
                        brkCloses = S.sbreak[bk].closes_beyond;
                        brkAccepted = S.sbreak[bk].accepted;
                        break;
                    }
                }
            // sweep FSM: the raid of the liquidity this break consumed
            // (a bullish break raids BUY-SIDE liquidity above -> track dir = -dir).
            bool accFSM = false;
            if (InpSweepFSMEnable)
            {
                int winBk = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);
                int bestBk = -1;
                for (int m = 0; m < S.swTrackCount; m++)
                {
                    if (S.swTrack[m].dir != -dir) continue;
                    if (S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_NONE || S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_EXPIRED) continue;
                    if (AgeBars(S.swTrack[m].tSweep, now) > winBk) continue;
                    if (MqlMath.MathAbs(S.swTrack[m].level - bos.level) > 0.35 * CandATR(S)) continue;
                    if (bestBk < 0 || S.swTrack[m].tSweep > S.swTrack[bestBk].tSweep) bestBk = m;
                }
                if (bestBk >= 0)
                {
                    swId = (ulong)S.swTrack[bestBk].id;
                    poolId = S.swTrack[bestBk].pool_id;
                    SweepClassOut sclBk = new SweepClassOut();
                    sclBk.cls = (int)ENUM_SWEEP_CLASS.SWCLS_NONE; sclBk.revP = 0.0; sclBk.accP = 0.0;
                    // v4.31 [audit-3b]: the verdict consumes the LEVEL-MATCHED
                    // track (bestBk), never the freshest unrelated raid.
                    if (SweepClassify(S, -dir, sclBk, bestBk))
                    {
                        accP = sclBk.accP;
                        if (sclBk.cls == (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT) accFSM = true;
                        if (sclBk.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) return false;
                        if (sclBk.accP >= 100.0 * MqlMath.Clamp(InpBrkAcceptMinP, 0.0, 1.0)) accFSM = true;
                    }
                    // hard facts (authoritative even when AMBIGUOUS).
                    if (S.swTrack[bestBk].consecBeyond >= InpBrkAcceptMinCloses &&
                        S.swTrack[bestBk].maxBeyondATR >= 0.30 &&
                        S.swTrack[bestBk].tReclaim == Unix0)
                        accFSM = true;
                    if (S.swTrack[bestBk].tReclaim > Unix0) accFSM = false;
                }
            }
            // acceptance verdict: FSM evidence OR the registry break record.
            bool accepted = accFSM || (brkAccepted && brkCloses >= InpBrkAcceptMinCloses);
            if (!accepted) return false;

            InitCandidate(c, ENUM_ARCHETYPE.ARCH_BREAKOUT, dir);
            double atr = CandATR(S);
            double buf = InpSLBufferATR * atr;
            c.entry_ref = dp.level;
            c.chain_id = (int)MqlTime.ToUnix(bos.time);
            c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
            c.trig_level = dp.level;

            // v4.30 [P1-G]: the full event graph rides the candidate explicitly.
            c.pool_id = poolId;
            c.sweep_id = swId;
            c.disp_id = dispId;
            c.break_id = brkId;
            c.zone_q = 0.50 + 0.50 * MqlMath.Clamp(accP / 100.0, 0.0, 1.0);
            // an FVG the breakout leg created (explicit origin edge).
            if (dispId > 0 && InpEventGraphOn)
                for (int zk = 0; zk < S.zoneCount; zk++)
                    if (S.zones[zk].origin_disp_id == dispId && S.zones[zk].dir == dir &&
                        S.zones[zk].state != ENUM_ZONE_STATE.ZONE_FILLED && S.zones[zk].state != ENUM_ZONE_STATE.ZONE_EXPIRED)
                    {
                        c.src_zone_id = S.zones[zk].id;
                        c.src_zone_high = S.zones[zk].z_high;
                        c.src_zone_low = S.zones[zk].z_low;
                        break;
                    }

            double bbase;
            if (dir > 0)
                bbase = (S.lastSLvalid && S.lastSLprice < dp.level) ? S.lastSLprice : dp.aux;
            else
                bbase = (S.lastSHvalid && S.lastSHprice > dp.level) ? S.lastSHprice : dp.aux;
            c.sl_struct = bbase - (double)dir * buf;

            if (!SetCommonTargets(S, c, true)) return false;
            c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("BOS@%s disp=%sATR accept=%s closes=%s%s",
                PriceToStr(S, bos.level), MqlString.DoubleToString(dp.strength, 1),
                MqlString.DoubleToString(accP, 0), MqlString.IntegerToString(brkCloses),
                poolId > 0 ? " +pool" : "");
            return true;
        }

        // MQL5:23498. 5. CHoCH reversal. A strictly CONFIRMED classified
        // CHoCH (when required) + reaction zone; authoritative event-graph
        // edges (break record, preceding raid, confirming displacement).
        private bool DetectChochReversal(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            // v4.20 [P0-2]: STRICTLY CONFIRMED classified CHoCH (POTENTIAL
            // never qualifies) when confirmation is required.
            if (InpChochRequireConfirm)
                if (!ChochConfirmedRecently(S, dir, 10, true)) return false;
            MarketEvent ch;
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, now, 10, out ch)) return false;

            ZoneObject z = null;
            bool has_zone = false;
            if (GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, dir, InpFVGExpiryBars, now, out z) && z.created >= ch.time)
                has_zone = true;
            else if (GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, dir, InpOBExpiryBars, now, out z) && z.created >= ch.time)
                has_zone = true;

            InitCandidate(c, ENUM_ARCHETYPE.ARCH_CHOCH_REV, dir);
            double atr = CandATR(S);
            double buf = InpSLBufferATR * atr;

            if (has_zone)
            {
                c.entry_ref = (dir > 0) ? z.z_high : z.z_low;
                c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                c.trig_level = c.entry_ref;
            }
            else
            {
                c.entry_ref = S.m1[1].Close;
                c.trig = ENUM_TRIG.TRIG_MARKET;
                c.trig_level = c.entry_ref;
            }

            if (has_zone)
            {
                c.src_zone_id = z.id;
                c.src_zone_high = z.z_high;
                c.src_zone_low = z.z_low;
            }
            c.chain_id = (int)MqlTime.ToUnix(ch.time);

            // v4.30 [P1-G]: AUTHORITATIVE event-graph edges.
            for (int bk = S.sbreakCount - 1; bk >= 0; bk--)
                if (S.sbreak[bk].active && S.sbreak[bk].dir == dir &&
                    AgeBars(S.sbreak[bk].time, now) <= 10)
                { c.break_id = S.sbreak[bk].break_id; break; }
            {
                int winCh = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);
                for (int m = S.swTrackCount - 1; m >= 0; m--)
                    if (S.swTrack[m].dir == dir && S.swTrack[m].state != (int)ENUM_SWEEP_STATE.SWST_NONE &&
                        S.swTrack[m].state != (int)ENUM_SWEEP_STATE.SWST_EXPIRED &&
                        AgeBars(S.swTrack[m].tSweep, now) <= winCh)
                    { c.sweep_id = (ulong)S.swTrack[m].id; c.pool_id = S.swTrack[m].pool_id; break; }
            }
            if (c.sweep_id > 0)
                for (int dk = S.dispCount - 1; dk >= 0; dk--)
                    if (S.disps[dk].active && S.disps[dk].dir == dir &&
                        S.disps[dk].assoc_sweep_id == c.sweep_id)
                    { c.disp_id = S.disps[dk].disp_id; break; }
            if (c.disp_id == 0 && has_zone && z.origin_disp_id > 0)
                c.disp_id = z.origin_disp_id;
            if (has_zone && c.react_score <= 0.0)
                c.react_score = ZoneReactionScore(S, z, dir, 1);

            double cbase;
            if (dir > 0)
                cbase = S.lastSLvalid ? S.lastSLprice : ch.level - atr;
            else
                cbase = S.lastSHvalid ? S.lastSHprice : ch.level + atr;
            c.sl_struct = cbase - (double)dir * buf;

            if (!SetCommonTargets(S, c, false)) return false;
            c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("CHoCH@%s%s", PriceToStr(S, ch.level), has_zone ? " +zone" : " market");
            return true;
        }

        // MQL5:23585. 6. Session-open displacement (v4.20 [P1-8]). The ICT
        // composition: pre-session accumulation range, a manipulation raid
        // of a pre-session extreme, compression, directional context
        // (HTF/MTF agreement) and a quality-graded displacement.
        private bool DetectSessionDisplacement(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            MarketEvent so;
            MarketEvent dp;
            if (!FindEvent(S, ENUM_EVENT_TYPE.EV_SESS_CORE_OPEN, +1, now, 30, out so)) return false;
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, dir, now, 10, out dp)) return false;
            if (dp.time < so.time) return false;

            double atr = CandATR(S);
            if (atr <= 0.0) return false;
            int n = S.m1.Count;

            // ---- pre-session range (the accumulation leg before the open) ----
            int soB = IBarShift(S, so.time, false);
            if (soB < 1) return false;
            int preFrom = MqlMath.MathMin(n - 2, soB + MqlMath.MathMax(5, InpSessPreBars));
            double preHigh = 0.0, preLow = 1e18;
            for (int k = soB; k <= preFrom; k++)
            {
                if (k < 1 || k >= n) continue;
                if (S.m1[k].High > preHigh) preHigh = S.m1[k].High;
                if (S.m1[k].Low < preLow) preLow = S.m1[k].Low;
            }
            if (preHigh <= 0.0 || preLow >= 1e17 || preHigh <= preLow) return false;

            // ---- displacement quality (registry composite; fail-open 50) ----
            double dispQ = 50.0;
            int di = DisplacementFindIndex(S, dp.time, dir);
            if (di >= 0) dispQ = S.disps[di].composite_score;
            if (dispQ < InpSessDispQualMin) return false;

            // ---- manipulation leg: the move originated by raiding a pre-session extreme ----
            int dpB = IBarShift(S, dp.time, false);
            if (dpB < 1 || dpB >= n) return false;
            double raidExt = (dir > 0) ? MqlMath.MathMin(preLow, S.m1[dpB].Low)
                                       : MqlMath.MathMax(preHigh, S.m1[dpB].High);
            bool manipulation = (dir > 0) ? (raidExt < preLow - S.point)
                                          : (raidExt > preHigh + S.point);
            if (!manipulation)
                for (int k = MqlMath.MathMax(1, dpB); k <= MqlMath.MathMin(preFrom, dpB + 3); k++)
                {
                    if (k < 1 || k >= n) continue;
                    // v4.31 [audit-6]: the raid bar's OWN wick extreme is
                    // folded into raidExt (else the SL sits INSIDE the wick).
                    if (dir > 0 && S.m1[k].Low < preLow - S.point)
                    { manipulation = true; raidExt = MqlMath.MathMin(raidExt, S.m1[k].Low); break; }
                    if (dir < 0 && S.m1[k].High > preHigh + S.point)
                    { manipulation = true; raidExt = MqlMath.MathMax(raidExt, S.m1[k].High); break; }
                }

            // ---- compression: coiled pre-session range ----
            bool compression = (preHigh - preLow) <= 1.8 * atr;

            // ---- directional context: HTF / MTF agreement ----
            bool ctxAligned = ((int)S.htfBias == dir) ||
                              (InpMTFEnable && ((dir > 0 && S.mtfAlign >= 25.0) ||
                                                (dir < 0 && S.mtfAlign <= -25.0)));

            // a bare displacement is noise: require the manipulation leg OR
            // compression WITH directional agreement.
            if (!(manipulation || (compression && ctxAligned))) return false;

            InitCandidate(c, ENUM_ARCHETYPE.ARCH_SESS_DISP, dir);
            double buf = InpSLBufferATR * atr;
            c.entry_ref = dp.level;
            c.chain_id = (int)MqlTime.ToUnix(so.time);
            c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
            c.trig_level = dp.level;
            c.disp_id = (di >= 0) ? S.disps[di].disp_id : 0;
            c.zone_q = MqlMath.Clamp(dispQ / 100.0, 0.0, 1.0);

            // v4.30 [P1-G]: AUTHORITATIVE event-graph edges.
            {
                int winSd = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);
                for (int m = S.swTrackCount - 1; m >= 0; m--)
                    if (S.swTrack[m].dir == dir && S.swTrack[m].state != (int)ENUM_SWEEP_STATE.SWST_NONE &&
                        S.swTrack[m].state != (int)ENUM_SWEEP_STATE.SWST_EXPIRED &&
                        AgeBars(S.swTrack[m].tSweep, now) <= winSd)
                    { c.sweep_id = (ulong)S.swTrack[m].id; c.pool_id = S.swTrack[m].pool_id; break; }
            }
            for (int bk = S.sbreakCount - 1; bk >= 0; bk--)
                if (S.sbreak[bk].active && S.sbreak[bk].dir == dir &&
                    AgeBars(S.sbreak[bk].time, now) <= 10)
                { c.break_id = S.sbreak[bk].break_id; break; }
            if (InpLiqRegistryOn && manipulation && c.pool_id == 0)
                for (int pk = 0; pk < S.liqCount; pk++)
                    if (S.liq[pk].active && MqlMath.MathAbs(S.liq[pk].price - raidExt) <= 0.25 * atr)
                    { c.pool_id = S.liq[pk].pool_id; break; }

            // SL beyond the manipulation / pre-session extreme (structure first).
            double sbase;
            if (dir > 0)
                sbase = manipulation ? raidExt
                    : ((S.lastSLvalid && S.lastSLprice < dp.aux) ? S.lastSLprice : dp.aux);
            else
                sbase = manipulation ? raidExt
                    : ((S.lastSHvalid && S.lastSHprice > dp.aux) ? S.lastSHprice : dp.aux);
            c.sl_struct = sbase - (double)dir * buf;

            if (!SetCommonTargets(S, c, true)) return false;
            c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("sess-disp %sATR q=%s%s%s%s",
                MqlString.DoubleToString(dp.strength, 1), MqlString.DoubleToString(dispQ, 0),
                manipulation ? "+MANIP" : "",
                compression ? "+COMP" : "",
                ctxAligned ? "+ALIGN" : "");
            return true;
        }

        // MQL5:23703. SECTION 33: DETECTION ORCHESTRATOR (per symbol).
        // Runs on every M1 close of that symbol: lifecycle (expiry +
        // closed-bar structural invalidation), then per-arch/dir detection
        // -> shadow route -> score -> SMC15 doctrine pass -> threshold/tier
        // -> validate -> chain dedup -> arm. Rejections carry codes.
        // D6 repair (SR-044): was `private void` - a same-signature
        // non-partial twin of PassEngine's `partial void
        // DetectAllCandidates(SymCtx);` (CS0111). Body untouched.
        partial void DetectAllCandidates(SymCtx S)
        {
            DateTime now = TimeCurrent();

            // lifecycle: expire stale ACTIVE candidates + closed-bar
            // structural invalidation (the m1 guard is fail-safe only;
            // SymPass never calls detection without warmed history).
            for (int k = 0; k < S.candCount; k++)
            {
                if (S.cands[k].state == ENUM_CAND_STATE.CAND_ACTIVE && now > S.cands[k].expires)
                {
                    S.cands[k].state = ENUM_CAND_STATE.CAND_EXPIRED;
                    g_st.expired++;
                    TelemetryFinal(S, S.cands[k], "EXPIRED", ENUM_REJECT.REJ_EXPIRED);
                }
                if (S.cands[k].state == ENUM_CAND_STATE.CAND_ACTIVE && S.m1.Count >= 2)
                {
                    double px = (S.cands[k].dir > 0) ? S.m1[1].Low : S.m1[1].High;
                    if ((S.cands[k].dir > 0 && px < S.cands[k].invalidation) ||
                        (S.cands[k].dir < 0 && px > S.cands[k].invalidation))
                    {
                        S.cands[k].state = ENUM_CAND_STATE.CAND_INVALID;
                        g_st.invalidated++;
                        TelemetryFinal(S, S.cands[k], "INVALIDATED", ENUM_REJECT.REJ_INVALIDATED);
                    }
                }
            }

            g_drawDirty |= ElsConstants.DRAW_CANDS;
            int passChainId = 0;
            ENUM_TIER passChainTier = ENUM_TIER.TIER_NONE;
            for (int a = 1; a < ElsConstants.ARCH_COUNT; a++)
                for (int dd = 0; dd < 2; dd++)
                {
                    int dir = (dd == 0) ? 1 : -1;
                    ENUM_ARCHETYPE arch = (ENUM_ARCHETYPE)a;
                    if (!ArchEnabled(arch)) continue;
                    if (HasActiveCandidate(S, arch, dir)) continue;
                    if (now < S.coolUntil[a, dd]) continue;

                    SetupCandidate c = new SetupCandidate();
                    ClearCandidate(c);
                    bool ok = false;
                    switch (arch)
                    {
                        case ENUM_ARCHETYPE.ARCH_SWEEP_REV: ok = DetectSweepReversal(S, dir, now, c); break;
                        case ENUM_ARCHETYPE.ARCH_FVG_RETEST: ok = AC_DetectFVG(S, dir, now, c); break;         // v4.44 [AC-D]
                        case ENUM_ARCHETYPE.ARCH_OB_REJECT: ok = DetectOBRejection(S, dir, now, c); break;
                        case ENUM_ARCHETYPE.ARCH_BREAKOUT: ok = AC_DetectBreakout(S, dir, now, c); break;     // v4.44 [AC-D]
                        case ENUM_ARCHETYPE.ARCH_CHOCH_REV: ok = AC_DetectChoch(S, dir, now, c); break;       // v4.44 [AC-D]
                        case ENUM_ARCHETYPE.ARCH_SESS_DISP: ok = DetectSessionDisplacement(S, dir, now, c); break;
                        case ENUM_ARCHETYPE.ARCH_IFVG: ok = AC_DetectIFVG(S, dir, now, c); break;   // v5.00 [IFVG-R3]
                        case ENUM_ARCHETYPE.ARCH_VA_REV: ok = DetectVAReversal(S, dir, now, c); break;  // D4d (MQL5:23754)
                        default: ok = false; break;
                    }
                    if (!ok) continue;

                    g_st.detected++;
                    AC_FnRaw(S.selfIdx, (int)arch);
                    // v4.56 [P2.1]: FVG_RETEST shadow routing (must EARN live back).
                    if (arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST && InpFVGRShadowRoute && !g_fvgrLive)
                    {
                        FVGROnShadow(S, c, dir);
                        continue;
                    }
                    c.stage = (int)ENUM_CAND_STAGE.STAGE_QUALIFYING;
                    S.detToday++;

                    // ---- v4.20 [P0-1]: regime compatibility (NEVER a block) ----
                    double archCompat = RegimeCompatScore(S, arch);
                    if (archCompat < 0.70)
                        DiagLog(ElsConstants.DIAG_INFO, S.sym, ArchetypeToString(arch) +
                            (dir > 0 ? " BUY" : " SELL") +
                            MqlString.StringFormat(" regime-degraded compat=%s (score/threshold/size adjust)",
                                MqlString.DoubleToString(archCompat, 2)));

                    ScoreCandidate(S, c);

                    // ---- v3.15 hook 5a: SMC doctrine quality pass ----
                    // v4.0 [G]: the doctrine layer receives the ACTUAL
                    // originating zone when the archetype was built from one.
                    double zh15 = MqlMath.MathMax(c.entry_ref, c.sl_struct);
                    double zl15 = MqlMath.MathMin(c.entry_ref, c.sl_struct);
                    if (c.src_zone_id > 0)
                    {
                        ZoneObject sz15 = new ZoneObject();
                        if (GetZoneById(S, c.src_zone_id, out sz15))
                        {
                            zh15 = MqlMath.MathMax(sz15.z_high, sz15.z_low);
                            zl15 = MqlMath.MathMin(sz15.z_high, sz15.z_low);
                        }
                    }
                    SMC15_Gate g15 = SMC15_GateEntry(S.sym,
                        (dir > 0 ? SMC15_DIR.SMC15_LONG : SMC15_DIR.SMC15_SHORT),
                        c.entry_ref, zh15, zl15);
                    if (!g15.allowed)
                    {
                        g_st.rejections[(int)ENUM_REJECT.REJ_SCORE]++;
                        continue;
                    }
                    if (g15.scoreAdjust != 0.0)
                        c.score = MqlMath.Clamp(c.score + g15.scoreAdjust, 0.0, 100.0);
                    // 4.12 liquidity-pool RR: cap TP2 at the doctrine's nearest
                    // opposing pool when CLOSER than the engine target and still
                    // paying the RR floor (mode 1 = fixed engine RR, untouched).
                    if (g15.target > 0.0 && InpSMC15_RRMode != 1)
                    {
                        double risk15 = EffectiveSLDist(S, c.entry_ref, c.sl_struct);
                        if (risk15 > 0.0)
                        {
                            double rr15 = SMC15_RR(c.entry_ref, c.sl_struct, g15.target,
                                (dir > 0 ? SMC15_DIR.SMC15_LONG : SMC15_DIR.SMC15_SHORT));
                            double floor15 = (InpSMC15_RRMode == 2) ? InpMinRR : 1.0;
                            if (rr15 >= floor15 &&
                                ((c.dir > 0 && g15.target < c.tp2_target) ||
                                 (c.dir < 0 && g15.target > c.tp2_target)))
                            {
                                c.tp2_target = g15.target;
                                c.rr = MqlMath.MathAbs(c.tp2_target - c.entry_ref) / risk15;
                                if (InpSMC15_Verbose)
                                    _log.Print("ELS3 SMC15: " + S.sym + (c.dir > 0 ? " BUY" : " SELL") +
                                        " TP2 capped to liquidity pool " + MqlString.DoubleToString(g15.target, S.digits) +
                                        "  rr=" + MqlString.DoubleToString(c.rr, 2) +
                                        "  ifc=" + MqlString.DoubleToString(g15.ifcTarget, S.digits));
                            }
                        }
                    }

                    double thr = RequiredThreshold(arch, S);
                    c.tier = TierOf(c.score, thr);

                    if (c.tier == ENUM_TIER.TIER_NONE)
                    { g_st.rejections[(int)ENUM_REJECT.REJ_SCORE]++; AC_RejectCnt(S.selfIdx, (int)arch, ENUM_REJECT.REJ_SCORE); continue; }

                    AC_FnQual(S.selfIdx, (int)arch);
                    ENUM_REJECT rc = ValidateCandidate(S, c);
                    if (rc != ENUM_REJECT.REJ_NONE)
                    { g_st.rejections[(int)rc]++; AC_RejectCnt(S.selfIdx, (int)arch, rc); continue; }

                    // ---- v4.0 [C]: causal-chain dedup ----
                    // One market move = one primary setup per composition pass.
                    if (InpChainDedupEnable && c.chain_id > 0)
                    {
                        if (c.chain_id == passChainId && (int)passChainTier >= (int)c.tier && c.tier != ENUM_TIER.TIER_APLUS)
                        {
                            g_st.rejections[(int)ENUM_REJECT.REJ_DUPLICATE]++;
                            DiagLog(ElsConstants.DIAG_INFO, S.sym, ArchetypeToString(arch) +
                                (dir > 0 ? " BUY" : " SELL") +
                                " suppressed - same causal chain as this pass's primary");
                            continue;
                        }
                        passChainId = c.chain_id;
                        passChainTier = c.tier;
                    }

                    c.stage = (int)ENUM_CAND_STAGE.STAGE_ARMED;
                    ReplaceOrAddCandidate(S, c);
                    g_st.validated++;
                    AC_FnArmed(S.selfIdx, (int)arch);
                    TelemetryDetected(S, c, thr);
                    DiagLog(ElsConstants.DIAG_INFO, S.sym, ArchetypeToString(arch) +
                        (dir > 0 ? " BUY" : " SELL") +
                        " tier=" + TierToString(c.tier) +
                        " score=" + MqlString.DoubleToString(c.score, 1) +
                        " thr=" + MqlString.DoubleToString(thr, 1) +
                        " rr=" + MqlString.DoubleToString(c.rr, 2) +
                        " [" + c.note + "]");
                }
        }
    }
}
