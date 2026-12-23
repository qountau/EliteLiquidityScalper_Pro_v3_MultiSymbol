// D3b — DISPLACEMENT + SWEEP-TRACK ENGINES (F-060; SECTION 24 + v4.1 P4 + sweep FSM).
// Ports: UpdateDisplacement (MQL5:18379), DisplacementQualityAt (MQL5:22027),
// DisplacementStructuralScore (MQL5:22102), DisplacementPublish (MQL5:22134),
// DisplacementFindIndex (MQL5:22174), UpdateSweepTracking (MQL5:21731).
//
// cTrader mappings: pure logic. SweepTrack.state/lastCls are int-typed in
// SymCtx (codegen) while SWST_*/SWCLS_* are enums -> every comparison and
// assignment carries an explicit (int) cast (CS0266 audit, SR-025).
// MQL5 `SweepTrack tk; tk = S.swTrack[m]; ... S.swTrack[m] = tk;` value-copy
// discipline: with C# reference semantics the local aliases the slot, but
// every mutation path ends in the explicit write-back and nothing reads the
// slot mid-loop, so behavior is identical (audited D3b).
// Globals g_swpTermAcc/Fail/Exp (MQL5:11300-11302) are declared here (first
// use); their reset lives in BrkInitReset (D8, MQL5:9661-9680), not in init.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D3b globals (MQL5 g_*) ----
        private int g_swpTermAcc = 0;     // MQL5:11300 sweep tracks resolved: accepted continuation
        private int g_swpTermFail = 0;    // MQL5:11301 sweep tracks resolved: failed reclaim
        private int g_swpTermExp = 0;     // MQL5:11302 sweep tracks resolved: expired undecided

        // MQL5:18379. SECTION 24: DISPLACEMENT DETECTION.
        private int UpdateDisplacement(SymCtx S, int i, double atr_i)
        {
            if (atr_i <= 0.0) return 0;
            double body = MqlMath.MathAbs(S.m1[i].Close - S.m1[i].Open);
            double range = S.m1[i].High - S.m1[i].Low;
            if (body < InpDispBodyATR * atr_i || range <= 0.0) return 0;

            int dir = (S.m1[i].Close > S.m1[i].Open) ? 1 : -1;
            double mid = (S.m1[i].High + S.m1[i].Low) * 0.5;
            double str = MqlMath.Clamp(body / atr_i, 0.5, 4.0);
            JournalEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, dir, S.m1[i].Time, 8, mid, str, S.m1[i].Open);
            if (InpVerboseLogs)
                _log.Print("ELS3 EVENT: " + S.sym + " displacement " + (dir > 0 ? "UP" : "DN") +
                    " strength=" + MqlString.DoubleToString(str, 2));
            return dir;
        }

        // MQL5:22027. Momentum-only displacement grade 0..100.
        private double DisplacementQualityAt(SymCtx S, int k)
        {
            int n = S.m1.Count;
            if (k < 1 || k + 6 >= n) return 50.0;         // fail-safe neutral
            double atr = LocalATR(S, k, InpATRPeriod);
            if (atr <= 0.0) return 50.0;

            double body = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
            double range = S.m1[k].High - S.m1[k].Low;
            if (range <= 0.0) return 20.0;
            if (!InpDispQualityEnable) return 50.0;

            double q = 0.0;
            // 1) body vs ATR (25)
            q += 25.0 * MqlMath.Clamp(body / atr / 2.0, 0.0, 1.0);
            // 2) body/range conviction (15)
            q += 15.0 * MqlMath.Clamp(body / range, 0.0, 1.0);
            // 3) close location in range (10)
            double locUp = (S.m1[k].Close - S.m1[k].Low) / range;
            double locDn = (S.m1[k].High - S.m1[k].Close) / range;
            double closeLoc = MqlMath.MathMax(locUp, locDn);
            q += 10.0 * MqlMath.Clamp((closeLoc - 0.5) / 0.5, 0.0, 1.0);
            // 4) range expansion vs the prior 5-bar median (15)
            double med = 0.0;
            int mc = 0;
            for (int j = k + 1; j <= k + 5 && j < n; j++)
            { med += (S.m1[j].High - S.m1[j].Low); mc++; }
            if (mc > 0) med /= (double)mc;
            if (med > 0.0)
                q += 15.0 * MqlMath.Clamp((range / med) / InpDispRangeExpMin, 0.0, 1.0);
            // 5) consecutive directional candles (10)
            int dirK = (S.m1[k].Close > S.m1[k].Open) ? 1 : -1;
            int run = 1;
            for (int j = k + 1; j <= k + 3 && j < n; j++)
            {
                int dj = (S.m1[j].Close > S.m1[j].Open) ? 1 : -1;
                if (dj == dirK) run++; else break;
            }
            q += 10.0 * MqlMath.Clamp(run / 3.0, 0.0, 1.0);
            // 6) volume vs the rolling average (10)
            if (S.volAvg > 0.5)
                q += 10.0 * MqlMath.Clamp((double)S.m1[k].TickVolume / S.volAvg / 2.0, 0.0, 1.0);
            // 7) counter-wick asymmetry (10): clean closes near the extreme
            double wUp = S.m1[k].High - MqlMath.MathMax(S.m1[k].Close, S.m1[k].Open);
            double wDn = MqlMath.MathMin(S.m1[k].Close, S.m1[k].Open) - S.m1[k].Low;
            double counter = (dirK > 0) ? wUp / range : wDn / range;
            q += 10.0 * MqlMath.Clamp((0.40 - counter) / 0.40, 0.0, 1.0);
            // 8) structural consequence (15): displacement that CHANGED something
            if (S.freshEvtTime == S.m1[k].Time) q += 8.0;
            for (int z2 = 0; z2 < S.zoneCount; z2++)
                if (S.zones[z2].created == S.m1[k].Time) { q += 7.0; break; }

            return MqlMath.Clamp(q, 0.0, 100.0);
        }

        // MQL5:22102. v4.1 PATCH 4 - structural-consequence grade 0..100.
        private double DisplacementStructuralScore(SymCtx S, int dir, DateTime t, double atr)
        {
            if (atr <= 0.0) return 0.0;
            double s = 0.0;
            int tB = IBarShift(S, t, false);
            if (tB >= 1)
            {
                // 1) sweep in the same implied direction within 6 bars BEFORE the
                //    displacement (same bar counts - raid + reclaim in one candle):
                //    the displacement is the post-raid reclaim move
                for (int m = 0; m < S.swTrackCount; m++)
                {
                    if (S.swTrack[m].dir != dir) continue;
                    int sB = IBarShift(S, S.swTrack[m].tSweep, false);
                    if (sB >= tB && sB - tB <= 6) { s += 40.0; break; }
                }
                // 2) FVG zone at the displacement bar (the displacement created
                //    the imbalance) or up to 3 bars older (interaction with a
                //    fresh gap = continuation context)
                for (int k = 0; k < S.zoneCount; k++)
                {
                    if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[k].dir != dir) continue;
                    int fB = IBarShift(S, S.zones[k].created, false);
                    if (fB >= tB && fB - tB <= 3) { s += 30.0; break; }
                }
                // 3) the displacement bar broke structure in its own direction
                //    (journalled fact, not a live-only comparison)
                if (S.freshEvtTime == t && S.freshEvtDir == dir) s += 30.0;
            }
            return MqlMath.Clamp(s, 0.0, 100.0);
        }

        // MQL5:22134. v4.1 PATCH 4 - DISPLACEMENT EVENT REGISTRY publisher.
        private void DisplacementPublish(SymCtx S, int dir, int i, double atr)
        {
            if (atr <= 0.0) return;
            if (S.dispCount >= ElsConstants.DISP_EVENT_CAP)
            {
                int victim = -1;
                for (int k = 0; k < S.dispCount; k++)
                    if (!S.disps[k].active) { victim = k; break; }
                if (victim < 0) victim = 0;
                for (int k = victim; k < S.dispCount - 1; k++) S.disps[k] = S.disps[k + 1];
                S.dispCount--;
            }
            DisplacementEvent ev = new DisplacementEvent();
            ev.disp_id = S.dispNextId++;
            ev.dir = dir;
            ev.time = S.m1[i].Time;
            ev.body_atr = MqlMath.MathAbs(S.m1[i].Close - S.m1[i].Open) / atr;
            ev.range_atr = (S.m1[i].High - S.m1[i].Low) / atr;
            double rg = S.m1[i].High - S.m1[i].Low;
            ev.body_range_ratio = (rg > 0.0) ? MqlMath.MathAbs(S.m1[i].Close - S.m1[i].Open) / rg : 0.0;
            ev.close_location = (rg > 0.0) ? (S.m1[i].Close - S.m1[i].Low) / rg : 0.5;
            ev.momentum_score = DisplacementQualityAt(S, i);
            ev.structural_score = DisplacementStructuralScore(S, dir, ev.time, atr);
            ev.composite_score = MqlMath.Clamp(0.55 * ev.momentum_score + 0.45 * ev.structural_score, 0.0, 100.0);
            ev.assoc_sweep_id = FreshestSweepId(S, dir, 8, S.m1[i].Time);
            ev.active = true;
            // v4.20 [P1-9]: stamp the event-graph parent onto the zones this
            // displacement created (same bar, same direction): zone -> disp edge
            for (int zk = 0; zk < S.zoneCount; zk++)
                if (S.zones[zk].created == ev.time && S.zones[zk].dir == dir &&
                    S.zones[zk].origin_disp_id == 0)
                    S.zones[zk].origin_disp_id = ev.disp_id;
            S.disps[S.dispCount++] = ev;
            S.dispTotal++;
        }

        // MQL5:22174. Index of the published displacement at time t in
        // direction dir (-1 = not registered).
        private int DisplacementFindIndex(SymCtx S, DateTime t, int dir)
        {
            for (int k = S.dispCount - 1; k >= 0; k--)
            {
                if (!S.disps[k].active) continue;
                if (S.disps[k].dir != dir) continue;
                if (S.disps[k].time != t) continue;
                return k;
            }
            return -1;
        }

        // MQL5:21731. Sweep-track FSM: prune terminal tracks, adopt freshly
        // journalled sweeps, advance every live track with this bar's facts.
        private void UpdateSweepTracking(SymCtx S, int i)
        {
            if (!InpSweepFSMEnable) return;
            int n = S.m1.Count;
            if (i < 1 || i >= n) return;
            DateTime bt = S.m1[i].Time;
            double atr = LocalATR(S, i, InpATRPeriod);
            if (atr <= 0.0) return;
            int window = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);

            // ---- 1) prune terminal tracks past their horizon ----
            for (int m = S.swTrackCount - 1; m >= 0; m--)
            {
                if (S.swTrack[m].state >= (int)ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED &&
                    AgeBars(S.swTrack[m].tSweep, bt) > window + 5)
                {
                    // v4.57 [USER-G]: terminal outcome ledger - every tracked sweep
                    // counts its resolution exactly once (expiry is counted at its
                    // own transition below, so it is NOT recounted here).
                    if (S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED) g_swpTermAcc++;
                    else if (S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_FAILED) g_swpTermFail++;
                    for (int q = m; q < S.swTrackCount - 1; q++) S.swTrack[q] = S.swTrack[q + 1];
                    S.swTrackCount--;
                }
            }

            // ---- 2) adopt freshly journalled sweeps (this bar or the prior) ----
            for (int k = 0; k < ElsConstants.MAX_EVENTS; k++)
            {
                if (!S.events[k].active) continue;
                ENUM_EVENT_TYPE et = S.events[k].type;
                if (et != ENUM_EVENT_TYPE.EV_SWEEP_BSL && et != ENUM_EVENT_TYPE.EV_SWEEP_SSL) continue;
                DateTime evt = S.events[k].time;
                if (evt > bt) continue;                    // not yet journalled here
                if ((bt - evt).TotalSeconds > 2 * ElsConstants.SECONDS_PER_M1) continue;   // adoption window
                bool tracked = false;
                for (int m = 0; m < S.swTrackCount; m++)
                    if (S.swTrack[m].tSweep == evt &&
                        MqlMath.MathAbs(S.swTrack[m].level - S.events[k].level) <= S.point)
                    { tracked = true; break; }
                if (tracked) continue;

                if (S.swTrackCount >= ElsConstants.MAX_SWEEP_TRACK)
                {
                    int victim = -1;
                    for (int m = 0; m < S.swTrackCount; m++)
                        if (S.swTrack[m].state >= (int)ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED) { victim = m; break; }
                    if (victim < 0)
                    {
                        victim = 0;
                        for (int m = 1; m < S.swTrackCount; m++)
                            if (S.swTrack[m].tSweep < S.swTrack[victim].tSweep) victim = m;
                    }
                    for (int m = victim; m < S.swTrackCount - 1; m++) S.swTrack[m] = S.swTrack[m + 1];
                    S.swTrackCount--;
                }

                // deterministic creation-time facts only (no live reads):
                // pierce magnitude + significance from the replayable swing store
                double depthATR = S.events[k].strength;
                bool signif = false;
                double tol = 0.15 * atr;
                for (int m = 0; m < S.shCount && !signif; m++)
                    if (S.sh[m].touches >= 2 && MqlMath.MathAbs(S.sh[m].price - S.events[k].level) <= tol) signif = true;
                for (int m = 0; m < S.slCount && !signif; m++)
                    if (S.sl2[m].touches >= 2 && MqlMath.MathAbs(S.sl2[m].price - S.events[k].level) <= tol) signif = true;

                // v4.20 [P1-9]: link the raid to the registry pool it took -
                // the explicit pool -> sweep edge of the event graph.
                ulong poolLink = 0;
                if (InpLiqRegistryOn)
                {
                    for (int pk = 0; pk < S.liqCount; pk++)
                    {
                        if (!S.liq[pk].active) continue;
                        if (MqlMath.MathAbs(S.liq[pk].price - S.events[k].level) <= 0.15 * atr)
                        { poolLink = S.liq[pk].pool_id; break; }
                    }
                }

                SweepTrack tk = new SweepTrack();
                tk.id = ++S.swNextId;
                tk.pool_id = poolLink;                 // v4.20: graph edge
                tk.state = (int)ENUM_SWEEP_STATE.SWST_RAIDED;
                tk.dir = S.events[k].dir;
                tk.level = S.events[k].level;
                tk.wick = S.events[k].aux;
                tk.depthATR = depthATR;
                tk.sweepQ = MqlMath.Clamp(0.45 * MqlMath.Clamp(depthATR / 2.0, 0.0, 1.0) + (signif ? 0.55 : 0.0), 0.0, 1.0);
                tk.liqClassW = signif ? 1.0 : 0.35;
                tk.tSweep = evt;
                tk.closesBeyond = 0;
                tk.consecBeyond = 0;
                tk.maxBeyondATR = 0.0;
                tk.tReclaim = Unix0;
                tk.reclaimATR = 0.0;
                tk.dispOpp = false;
                tk.microBOS = false;
                tk.lastCls = (int)ENUM_SWEEP_CLASS.SWCLS_NONE;
                S.swTrack[S.swTrackCount++] = tk;
            }

            // ---- 3) advance every live track with this bar's facts ----
            for (int m = 0; m < S.swTrackCount; m++)
            {
                SweepTrack tk = S.swTrack[m];            // written back below
                if (tk.state >= (int)ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED) continue;   // terminal
                if (AgeBars(tk.tSweep, bt) > window) { tk.state = (int)ENUM_SWEEP_STATE.SWST_EXPIRED; g_swpTermExp++; S.swTrack[m] = tk; continue; }

                double c = S.m1[i].Close;
                bool beyond, insideBack;
                if (tk.dir > 0) { beyond = (c < tk.level); insideBack = (c > tk.level + ElsConstants.SWST_RECLAIM_ATR * atr); }
                else { beyond = (c > tk.level); insideBack = (c < tk.level - ElsConstants.SWST_RECLAIM_ATR * atr); }

                if (beyond)
                {
                    tk.closesBeyond++;
                    tk.consecBeyond++;
                    double dist = MqlMath.MathAbs(c - tk.level) / atr;
                    if (dist > tk.maxBeyondATR) tk.maxBeyondATR = dist;
                }
                else if (!insideBack)
                    tk.consecBeyond = 0;                 // neutral bar resets runs

                if (insideBack)
                {
                    if (tk.tReclaim == Unix0 && tk.state == (int)ENUM_SWEEP_STATE.SWST_RAIDED)
                    {
                        tk.tReclaim = bt;
                        tk.state = (int)ENUM_SWEEP_STATE.SWST_RECLAIM_PENDING;
                        tk.reclaimATR = MqlMath.MathAbs(c - tk.level) / atr;
                    }
                    else if (tk.reclaimATR < MqlMath.MathAbs(c - tk.level) / atr)
                        tk.reclaimATR = MqlMath.MathAbs(c - tk.level) / atr;
                }

                // evidence flags from the journalled event store (bar-time anchor)
                MarketEvent evx;
                if (!tk.dispOpp &&
                    FindEvent(S, tk.dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, tk.dir, bt, 8, out evx) &&
                    evx.time > tk.tSweep)
                    tk.dispOpp = true;
                if (!tk.microBOS)
                {
                    if (FindEvent(S, tk.dir > 0 ? ENUM_EVENT_TYPE.EV_BOS_UP : ENUM_EVENT_TYPE.EV_BOS_DN, tk.dir, bt, 15, out evx) &&
                        evx.time > tk.tSweep)
                        tk.microBOS = true;
                    else if (FindEvent(S, tk.dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, tk.dir, bt, 15, out evx) &&
                        evx.time > tk.tSweep)
                        tk.microBOS = true;
                }

                // state transitions (guarded, monotonic where required)
                if (tk.state == (int)ENUM_SWEEP_STATE.SWST_RECLAIM_PENDING && (tk.dispOpp || tk.microBOS))
                    tk.state = (int)ENUM_SWEEP_STATE.SWST_RECLAIM_CONFIRMED;
                if (tk.state == (int)ENUM_SWEEP_STATE.SWST_RECLAIM_CONFIRMED && insideBack &&
                    MqlMath.MathAbs(c - tk.level) >= ElsConstants.SWST_REACT_ATR * atr)
                    tk.state = (int)ENUM_SWEEP_STATE.SWST_REACTION_CONFIRMED;
                if (tk.state <= (int)ENUM_SWEEP_STATE.SWST_RECLAIM_PENDING &&
                    tk.closesBeyond >= InpBOAcceptCloses &&
                    tk.maxBeyondATR >= ElsConstants.SWST_BEYOND_ATR)
                    tk.state = (int)ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED;
                if (tk.state >= (int)ENUM_SWEEP_STATE.SWST_RECLAIM_CONFIRMED && tk.state <= (int)ENUM_SWEEP_STATE.SWST_REACTION_CONFIRMED &&
                    beyond && MqlMath.MathAbs(c - tk.level) >= ElsConstants.SWST_FAIL_ATR * atr)
                    tk.state = (int)ENUM_SWEEP_STATE.SWST_FAILED;

                S.swTrack[m] = tk;                       // write back
            }
        }
    }
}
