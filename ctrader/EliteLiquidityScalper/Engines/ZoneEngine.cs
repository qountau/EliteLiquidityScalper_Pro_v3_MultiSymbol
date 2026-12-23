// D3b — ZONE ENGINE (F-060; SECTIONS 25-26 + v4.1 P2).
// Ports: AddZone (MQL5:18402), StampFVGOrigin (MQL5:18459),
// FVGClassifyKind (MQL5:18479), DetectNewFVG (MQL5:18503),
// DetectNewOB (MQL5:18540), UpdateZones (MQL5:18562), GetZone (MQL5:18699).
// Seams (owned by later drops): SMC15_OnZoneCreated (SMC15 doctrine, D8),
// IFVG_OnParentInvalidated (IFVG engine, D9) - both void, faithful call sites.
//
// cTrader mappings: GetZone's MQL5 `ZoneObject &out` value-copy becomes an
// explicit CloneZone so callers can never mutate the zone store through the
// returned reference (C# classes are reference types).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // Seams: implemented by their owning drops (calls compile away until then).
        // D6 repair (SR-044): was `int dir` - the DEF in SMC15Engine takes
        // SMC15_DIR, so this decl was a DIFFERENT overload with no impl and
        // the AddZone call below compiled away to a silent no-op (the
        // doctrine classification never ran at zone creation). MQL5 uses
        // int (MQL5:2738) but the port types the whole SMC15 chain as
        // SMC15_DIR; the seam now matches the chain exactly.
        partial void SMC15_OnZoneCreated(string sym, SMC15_DIR dir, double zoneHigh, double zoneLow);
        partial void IFVG_OnParentInvalidated(SymCtx S, int k, DateTime bt, int i);

        // MQL5:18402. Zone lifecycle: FRESH -> RETESTED -> FILLED/EXPIRED.
        private void AddZone(SymCtx S, ENUM_ZONE_TYPE zt, int dir, DateTime created,
            DateTime expiry, double zl, double zh)
        {
            if (S.zoneCount >= ElsConstants.MAX_ZONES)
            {
                int victim = -1;
                for (int k = 0; k < S.zoneCount; k++)
                    if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) { victim = k; break; }
                if (victim < 0) victim = 0;
                for (int k = victim; k < S.zoneCount - 1; k++) S.zones[k] = S.zones[k + 1];
                S.zoneCount--;
            }
            ZoneObject z = new ZoneObject();
            z.ztype = zt;
            z.dir = dir;
            z.created = created;
            z.expiry = expiry;
            z.z_low = zl;
            z.z_high = zh;
            z.state = ENUM_ZONE_STATE.ZONE_FRESH;
            z.retest_time = Unix0;
            z.retest_emitted = false;

            z.id = ++S.zoneIdNext;      // v4.0: stable zone identity
            z.origin_disp_id = 0;                  // v4.20: stamped by DisplacementPublish
            z.in_contact = false;              // v4.20: retest-event segmentation
            z.retest_count = 0;                  // v4.20: retest EVENT sequence
            z.last_retest = Unix0;
            z.last_contact = Unix0;                  // v4.31 [audit-3a]
            z.event_bars = 0;                  // v4.31 [audit-3a]
            z.touches = 0;                   // v4.0: lifecycle facts
            z.max_pen_pct = 0.0;
            z.closes_inside = 0;
            // v4.1 PATCH 2: FVG lifecycle + penetration state
            z.lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_FRESH;
            z.pen_class = ENUM_FVG_PEN_CLASS.FVG_PEN_NONE;
            z.quality_score = 0.0;
            z.freshness_score = 1.0;
            z.current_fill_ratio = 0.0;
            z.max_fill_ratio = 0.0;
            z.time_inside_secs = 0;
            z.fvg_kind = 0;                  // v4.47 [FVG-S]: classified by DetectNewFVG

            S.zones[S.zoneCount++] = z;
            SMC15_OnZoneCreated(S.sym, (dir > 0 ? SMC15_DIR.SMC15_LONG : SMC15_DIR.SMC15_SHORT), zh, zl);   // v3.15 hook 4: doctrine classification (T1/T2/T3, IDM, P/D)
        }

        // MQL5:18459. v4.31 [audit-3d]: FVG -> origin displacement edge. The
        // displacement that CREATES the gap is the MIDDLE candle (i+1) -
        // published one pass earlier, so DisplacementPublish's created ==
        // ev.time stamp almost never matched an FVG (it matches OBs, which
        // are stamped at the displacement bar itself) and FVG quality
        // silently fell back to the weak impulse heuristic with an empty
        // zone -> disp -> sweep -> pool chain. This stamps the edge DIRECTLY
        // at creation: middle candle first, the closing (third) candle as
        // fallback. ZeroMemory-based zones start with origin_disp_id = 0;
        // only a real registry event wins.
        private void StampFVGOrigin(SymCtx S, int i, int dir)
        {
            if (S.zoneCount <= 0) return;
            int zi = S.zoneCount - 1;                 // the zone AddZone just appended
            if (S.zones[zi].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[zi].dir != dir) return;
            if (S.zones[zi].origin_disp_id != 0) return;   // already stamped (authoritative)
            int di0 = DisplacementFindIndex(S, S.m1[i + 1].Time, dir);   // middle candle
            if (di0 < 0) di0 = DisplacementFindIndex(S, S.m1[i].Time, dir);   // third candle fallback
            if (di0 >= 0) S.zones[zi].origin_disp_id = S.disps[di0].disp_id;
        }

        // MQL5:18479. v4.47 [FVG-S]: classify a freshly created FVG as
        // continuation-kind or reversal-kind. A reversal-kind gap is CREATED
        // BY a counter-trend displacement that follows a liquidity raid
        // against the prevailing structure: its retest belongs to the
        // reversal hypothesis (CHOCH_REV already consumes zones created after
        // its break), never to continuation. Deterministic on closed-bar
        // state: structure + fresh same-direction sweep track + same-direction
        // CHoCH. The class is ALWAYS recorded (it rides the forensics); it is
        // only READ when InpFVGSplitRev=true, so false reproduces the v4.46
        // mixed population exactly.
        private void FVGClassifyKind(SymCtx S, int dir, DateTime bt)
        {
            if (S.zoneCount <= 0) return;
            int zi = S.zoneCount - 1;
            if (S.zones[zi].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[zi].dir != dir) return;
            S.zones[zi].fvg_kind = 0;
            bool structOpposed = (S.structState == (dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BEAR : ENUM_STRUCT_DIR.STRUCT_BULL));
            bool raidSame = false;
            int winS = MqlMath.MathMax(InpSweepValidBars, 8);
            for (int m = 0; m < S.swTrackCount; m++)
            {
                if (S.swTrack[m].dir != dir) continue;
                if (S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_NONE || S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_EXPIRED) continue;
                if (AgeBars(S.swTrack[m].tSweep, bt) > winS) continue;
                raidSame = true;
                break;
            }
            bool chochSame = false;
            MarketEvent chq;
            if (FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, bt, 8, out chq)) chochSame = true;
            if ((structOpposed && (raidSame || chochSame)) || (chochSame && raidSame))
                S.zones[zi].fvg_kind = 1;                        // reversal-created gap
        }

        // MQL5:18503.
        private void DetectNewFVG(SymCtx S, int i, double atr_i)
        {
            if (atr_i <= 0.0 || i + 2 >= S.m1.Count) return;
            DateTime bt = S.m1[i].Time;

            // bullish FVG: newer low above older high, middle candle bullish
            double gapU = S.m1[i].Low - S.m1[i + 2].High;
            if (gapU >= InpFVGMinGapATR * atr_i && S.m1[i + 1].Close > S.m1[i + 1].Open)
            {
                double zl = S.m1[i + 2].High, zh = S.m1[i].Low;
                AddZone(S, ENUM_ZONE_TYPE.ZONE_FVG, +1, bt, bt.AddSeconds((double)InpFVGExpiryBars * ElsConstants.SECONDS_PER_M1), zl, zh);
                StampFVGOrigin(S, i, +1);   // v4.31 [audit-3d]: middle-candle displacement edge
                FVGClassifyKind(S, +1, bt); // v4.47 [FVG-S]: continuation vs reversal kind
                JournalEvent(S, ENUM_EVENT_TYPE.EV_FVG_UP_CREATED, +1, bt, InpFVGExpiryBars, zh, MqlMath.Clamp(gapU / atr_i, 0.1, 3.0), zl);
                if (InpVerboseLogs)
                    _log.Print("ELS3 EVENT: " + S.sym + " bullish FVG [" + PriceToStr(S, zl) + "," + PriceToStr(S, zh) + "]");
            }

            // bearish FVG: newer high below older low, middle candle bearish
            double gapD = S.m1[i + 2].Low - S.m1[i].High;
            if (gapD >= InpFVGMinGapATR * atr_i && S.m1[i + 1].Close < S.m1[i + 1].Open)
            {
                double zl = S.m1[i].High, zh = S.m1[i + 2].Low;
                AddZone(S, ENUM_ZONE_TYPE.ZONE_FVG, -1, bt, bt.AddSeconds((double)InpFVGExpiryBars * ElsConstants.SECONDS_PER_M1), zl, zh);
                StampFVGOrigin(S, i, -1);   // v4.31 [audit-3d]: middle-candle displacement edge
                FVGClassifyKind(S, -1, bt); // v4.47 [FVG-S]: continuation vs reversal kind
                JournalEvent(S, ENUM_EVENT_TYPE.EV_FVG_DN_CREATED, -1, bt, InpFVGExpiryBars, zl, MqlMath.Clamp(gapD / atr_i, 0.1, 3.0), zh);
                if (InpVerboseLogs)
                    _log.Print("ELS3 EVENT: " + S.sym + " bearish FVG [" + PriceToStr(S, zl) + "," + PriceToStr(S, zh) + "]");
            }
        }

        // MQL5:18540. SECTION 26: ORDER BLOCK DETECTION.
        // OB = last opposite-color candle before a confirmed displacement.
        // Same zone state machine as FVG (mitigation = FILLED).
        private void DetectNewOB(SymCtx S, int i, int dir)
        {
            int n = S.m1.Count;
            for (int j = i + 1; j <= i + 6 && j < n; j++)
            {
                bool opposite = (dir > 0) ? (S.m1[j].Close < S.m1[j].Open)
                                          : (S.m1[j].Close > S.m1[j].Open);
                if (opposite)
                {
                    double zl = S.m1[j].Low, zh = S.m1[j].High;
                    DateTime bt = S.m1[i].Time;
                    AddZone(S, ENUM_ZONE_TYPE.ZONE_OB, dir, bt, bt.AddSeconds((double)InpOBExpiryBars * ElsConstants.SECONDS_PER_M1), zl, zh);
                    JournalEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_OB_UP_CREATED : ENUM_EVENT_TYPE.EV_OB_DN_CREATED, dir, bt,
                        InpOBExpiryBars, dir > 0 ? zh : zl, 1.0, dir > 0 ? zl : zh);
                    if (InpVerboseLogs)
                        _log.Print("ELS3 EVENT: " + S.sym + " " + (dir > 0 ? "bullish" : "bearish") + " OB [" +
                            PriceToStr(S, zl) + "," + PriceToStr(S, zh) + "]");
                    return;
                }
            }
        }

        // MQL5:18562.
        private void UpdateZones(SymCtx S, int i)
        {
            DateTime bt = S.m1[i].Time;
            g_drawDirty |= ElsConstants.DRAW_ZONES;      // v3.14: viz flag (zone state pass)
            for (int k = 0; k < S.zoneCount; k++)
            {
                if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                if (bt <= S.zones[k].created) continue;      // evaluation starts after creation bar
                if (bt > S.zones[k].expiry) { S.zones[k].state = ENUM_ZONE_STATE.ZONE_EXPIRED; if (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG) S.zones[k].lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_EXPIRED; continue; }

                // v4.0 [M6/M7] + v4.1 PATCH 2: contact tracking + explicit FVG
                // lifecycle and penetration classification. Interpretation (reaction
                // quality, adaptive penetration) still happens in the FVG engine at
                // detection time; this pass only accumulates facts, deterministically.
                if (S.m1[i].Low <= S.zones[k].z_high && S.m1[i].High >= S.zones[k].z_low)
                {
                    // v4.20 [P1-7]: retest EVENT segmentation - a contact after a
                    // bar fully OUTSIDE the zone is a NEW retest event (the first /
                    // second / third retest SEQUENCE), not just the first one. The
                    // first event is journalled by the FRESH->RETESTED flip below;
                    // subsequent events are journalled here.
                    if (!S.zones[k].in_contact)
                    {
                        S.zones[k].retest_count++;
                        S.zones[k].last_retest = bt;
                        // v4.31 [audit-3a]: dwell/absorption facts are PER-EVENT -
                        // a later retest must not inherit the earlier event's
                        // closes_inside / time_inside (that penalised every
                        // second retest as absorption + pushed pen_class to
                        // ACCEPTANCE on stale closes).
                        S.zones[k].closes_inside = 0;
                        S.zones[k].time_inside_secs = 0;
                        S.zones[k].event_bars = 0;
                        if (S.zones[k].retest_count >= 2)
                        {
                            ENUM_EVENT_TYPE t2 = (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG)
                                ? ((S.zones[k].dir > 0) ? ENUM_EVENT_TYPE.EV_FVG_UP_RETEST : ENUM_EVENT_TYPE.EV_FVG_DN_RETEST)
                                : ((S.zones[k].dir > 0) ? ENUM_EVENT_TYPE.EV_OB_UP_RETEST : ENUM_EVENT_TYPE.EV_OB_DN_RETEST);
                            JournalEvent(S, t2, S.zones[k].dir, bt, 10,
                                (S.zones[k].dir > 0) ? S.zones[k].z_high : S.zones[k].z_low,
                                1.0, (S.zones[k].dir > 0) ? S.zones[k].z_low : S.zones[k].z_high);
                        }
                    }
                    S.zones[k].in_contact = true;
                    S.zones[k].touches++;
                    S.zones[k].event_bars++;                 // v4.31 [audit-3a]: bars in THIS event
                    S.zones[k].last_contact = bt;            // v4.31 [audit-3a]: live dwell anchor
                    double zspan = S.zones[k].z_high - S.zones[k].z_low;
                    if (zspan > 0.0)
                    {
                        double pen = (S.zones[k].dir > 0)
                            ? (S.zones[k].z_high - S.m1[i].Low) / zspan
                            : (S.m1[i].High - S.zones[k].z_low) / zspan;
                        pen = MqlMath.Clamp(pen, 0.0, 1.0);
                        S.zones[k].current_fill_ratio = pen;
                        if (pen > S.zones[k].max_fill_ratio) S.zones[k].max_fill_ratio = pen;
                        if (pen > S.zones[k].max_pen_pct) S.zones[k].max_pen_pct = pen;
                    }
                    S.zones[k].time_inside_secs += ElsConstants.SECONDS_PER_M1;
                    if (S.m1[i].Close > S.zones[k].z_low && S.m1[i].Close < S.zones[k].z_high)
                        S.zones[k].closes_inside++;

                    // penetration classification
                    double p = S.zones[k].current_fill_ratio;
                    if (S.zones[k].closes_inside >= 3 && p >= 0.60)
                        S.zones[k].pen_class = ENUM_FVG_PEN_CLASS.FVG_PEN_ACCEPTANCE;
                    else if (p < 0.30) S.zones[k].pen_class = ENUM_FVG_PEN_CLASS.FVG_PEN_SHALLOW;
                    else if (p < 0.60) S.zones[k].pen_class = ENUM_FVG_PEN_CLASS.FVG_PEN_NORMAL;
                    else if (p < 0.85) S.zones[k].pen_class = ENUM_FVG_PEN_CLASS.FVG_PEN_DEEP;
                    else S.zones[k].pen_class = ENUM_FVG_PEN_CLASS.FVG_PEN_ACCEPTANCE;

                    // lifecycle transitions (FVG zones only)
                    if (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG)
                    {
                        if (S.zones[k].lifecycle == ENUM_FVG_LIFECYCLE.FVG_LC_FRESH)
                            S.zones[k].lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_APPROACHED;
                        if ((int)S.zones[k].lifecycle <= (int)ENUM_FVG_LIFECYCLE.FVG_LC_APPROACHED && p > 0.05)
                            S.zones[k].lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_RETESTING;
                        if (S.zones[k].lifecycle == ENUM_FVG_LIFECYCLE.FVG_LC_RETESTING && p >= 0.30)
                            S.zones[k].lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_REACTION_PEND;
                        if (S.zones[k].pen_class == ENUM_FVG_PEN_CLASS.FVG_PEN_ACCEPTANCE)
                            S.zones[k].lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_DEEP_MIT;
                        if (S.zones[k].pen_class == ENUM_FVG_PEN_CLASS.FVG_PEN_INVALID)
                            S.zones[k].lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_INVALID;
                    }
                    // v4.20 [P1-7]: freshness decay for BOTH zone kinds - OB
                    // freshness now exists on the same terms as FVG freshness
                    {
                        double decay = 1.0 / (1.0 + 0.35 * (double)S.zones[k].touches);
                        S.zones[k].freshness_score = MqlMath.Clamp(decay, 0.05, 1.0);
                    }
                }
                else
                    S.zones[k].in_contact = false;      // v4.20: bar fully outside the zone

                if (S.zones[k].dir > 0)
                {
                    // bullish zone: fill when close trades through the bottom
                    if (S.m1[i].Close < S.zones[k].z_low)
                    {
                        // v4.47 [IFVG]: record the inversion BEFORE the fill - the
                        // flipped-hypothesis registry observes the death of the parent
                        // on the same bar that produces it (closed candle only).
                        if (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG) IFVG_OnParentInvalidated(S, k, bt, i);
                        S.zones[k].state = ENUM_ZONE_STATE.ZONE_FILLED; if (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG) { S.zones[k].lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_INVALID; S.zones[k].pen_class = ENUM_FVG_PEN_CLASS.FVG_PEN_INVALID; } continue;
                    }
                    if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FRESH && S.m1[i].Low <= S.zones[k].z_high)
                    {
                        S.zones[k].state = ENUM_ZONE_STATE.ZONE_RETESTED;
                        S.zones[k].retest_time = bt;
                        ENUM_EVENT_TYPE t = (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG) ? ENUM_EVENT_TYPE.EV_FVG_UP_RETEST : ENUM_EVENT_TYPE.EV_OB_UP_RETEST;
                        JournalEvent(S, t, +1, bt, 10, S.zones[k].z_high, 1.0, S.zones[k].z_low);
                        if (InpVerboseLogs) _log.Print("ELS3 EVENT: " + S.sym + " retest " +
                            (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG ? "FVG" : "OB") + " UP");
                    }
                }
                else
                {
                    if (S.m1[i].Close > S.zones[k].z_high)
                    {
                        if (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG) IFVG_OnParentInvalidated(S, k, bt, i);   // v4.47 [IFVG]
                        S.zones[k].state = ENUM_ZONE_STATE.ZONE_FILLED; if (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG) { S.zones[k].lifecycle = ENUM_FVG_LIFECYCLE.FVG_LC_INVALID; S.zones[k].pen_class = ENUM_FVG_PEN_CLASS.FVG_PEN_INVALID; } continue;
                    }
                    if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FRESH && S.m1[i].High >= S.zones[k].z_low)
                    {
                        S.zones[k].state = ENUM_ZONE_STATE.ZONE_RETESTED;
                        S.zones[k].retest_time = bt;
                        ENUM_EVENT_TYPE t = (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG) ? ENUM_EVENT_TYPE.EV_FVG_DN_RETEST : ENUM_EVENT_TYPE.EV_OB_DN_RETEST;
                        JournalEvent(S, t, -1, bt, 10, S.zones[k].z_low, 1.0, S.zones[k].z_high);
                        if (InpVerboseLogs) _log.Print("ELS3 EVENT: " + S.sym + " retest " +
                            (S.zones[k].ztype == ENUM_ZONE_TYPE.ZONE_FVG ? "FVG" : "OB") + " DN");
                    }
                }
            }
        }

        // MQL5:18699. Newest valid zone of a given type/direction within age limit.
        private bool GetZone(SymCtx S, ENUM_ZONE_TYPE zt, int dir, int max_age_bars,
            DateTime now, out ZoneObject outZ)
        {
            outZ = null;
            bool found = false;
            for (int k = 0; k < S.zoneCount; k++)
            {
                if (S.zones[k].ztype != zt || S.zones[k].dir != dir) continue;
                if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                if (AgeBars(S.zones[k].created, now) > max_age_bars) continue;
                if (!found || S.zones[k].created > outZ.created) { outZ = CloneZone(S.zones[k]); found = true; }
            }
            return found;
        }

        private ZoneObject CloneZone(ZoneObject src)
        {
            ZoneObject c = new ZoneObject();
            c.ztype = src.ztype; c.dir = src.dir;
            c.created = src.created; c.expiry = src.expiry;
            c.z_low = src.z_low; c.z_high = src.z_high;
            c.state = src.state;
            c.retest_time = src.retest_time; c.retest_emitted = src.retest_emitted;
            c.id = src.id; c.origin_disp_id = src.origin_disp_id;
            c.in_contact = src.in_contact;
            c.retest_count = src.retest_count;
            c.last_retest = src.last_retest; c.last_contact = src.last_contact;
            c.event_bars = src.event_bars;
            c.touches = src.touches; c.max_pen_pct = src.max_pen_pct;
            c.closes_inside = src.closes_inside;
            c.lifecycle = src.lifecycle; c.pen_class = src.pen_class;
            c.quality_score = src.quality_score; c.freshness_score = src.freshness_score;
            c.current_fill_ratio = src.current_fill_ratio; c.max_fill_ratio = src.max_fill_ratio;
            c.time_inside_secs = src.time_inside_secs;
            c.fvg_kind = src.fvg_kind;
            return c;
        }
    }
}
