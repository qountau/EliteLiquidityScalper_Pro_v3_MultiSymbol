// D3b — STRUCTURE ENGINE (F-060; SECTIONS 21-24 + v4.1 P3).
// Ports: PushSwing (MQL5:17941), ConfirmSwings (MQL5:18018),
// UpdateSweepLiquidity (MQL5:18039), UpdateStructureOnBar (MQL5:18096),
// RefreshStructureRefs (MQL5:18130), ClassifyBreak (MQL5:18165),
// StructureBreakPublish (MQL5:18183), ClosesBeyondLevel (MQL5:18233),
// FreshestSweepId (MQL5:18249), StructureBreakEngine (MQL5:18264),
// ChochConfirmedRecently (MQL5:18343).
// Helpers: IBarShift (MQL5 iBarShift over S.m1).
//
// cTrader mappings:
//  iBarShift(sym, PERIOD_M1, t, exact) -> IBarShift(S, t, exact): exact search
//    over S.m1 (index 0 = forming, as in MQL5); exact=false falls back to the
//    nearest bar by absolute time distance (ties -> newer bar). All D3b call
//    sites pass M1 bar times from the same series, so the fallback path is
//    effectively unreachable; it exists for post-reload anchor safety.
//  MQL5 struct value-copy shifts (S.sh[k] = S.sh[k+1]) become reference-array
//    shifts: every slot still holds a distinct object after the shift (right-
//    shift rotates references + fresh insert; left-remove leaves the stale
//    duplicate beyond count, unreachable until overwritten). Verified safe;
//    no Clone needed on these paths (see header note, audited D3b).
//  Print(a, b, ...) -> _log.Print(concat) (MQL5 Print concatenates args).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5 iBarShift(S.sym, PERIOD_M1, t, exact) over the S.m1 series.
        private int IBarShift(SymCtx S, DateTime t, bool exact = true)
        {
            int n = S.m1.Count;
            for (int k = 0; k < n; k++)
                if (S.m1[k].Time == t) return k;
            if (exact) return -1;
            int best = -1;
            long bestDt = 0;
            for (int k = 0; k < n; k++)
            {
                long dt = MqlMath.MathAbs(S.m1[k].Time.Ticks - t.Ticks);
                if (best < 0 || dt < bestDt) { best = k; bestDt = dt; }
            }
            return best;
        }

        // MQL5:17941. SECTION 21: SWING DETECTION (closed bars only, no repaint).
        private void PushSwing(SymCtx S, bool is_high, DateTime t, double price,
            double eq_tol)
        {
            SwingPoint arr_new = new SwingPoint();
            arr_new.time = t;
            arr_new.price = price;
            arr_new.consumed = false;
            arr_new.touches = 1;

            int count = is_high ? S.shCount : S.slCount;
            int MAXN = ElsConstants.MAX_SWINGS;
            if (count >= MAXN)
            {
                // C2 fix (v3.10): the store used to drop the OLDEST swing
                // unconditionally - on a choppy symbol 64 slots can fill well
                // inside the InpLiquidityMaxAge (240-bar) validity window,
                // silently discarding unconsumed liquidity levels. Now the
                // oldest DEAD swing (consumed, or older than the validity
                // window) is evicted first; only when every slot holds a live
                // level is the oldest dropped - and the forced drop counted.
                int victim = -1;
                for (int k = MAXN - 1; k >= 0; k--)        // oldest first
                {
                    bool us = is_high ? S.sh[k].consumed : S.sl2[k].consumed;
                    if (us) { victim = k; break; }
                }
                if (victim < 0)
                    for (int k = MAXN - 1; k >= 0; k--)
                    {
                        DateTime st = is_high ? S.sh[k].time : S.sl2[k].time;
                        if (AgeBars(st, t) > InpLiquidityMaxAge) { victim = k; break; }
                    }
                if (victim >= 0)
                {
                    for (int k = victim; k < MAXN - 1; k++)   // remove, keep order
                        if (is_high) S.sh[k] = S.sh[k + 1]; else S.sl2[k] = S.sl2[k + 1];
                    count = MAXN - 1;
                }
                else
                {
                    for (int k = 0; k < MAXN - 1; k++)        // drop oldest
                        if (is_high) S.sh[k] = S.sh[k + 1]; else S.sl2[k] = S.sl2[k + 1];
                    count = MAXN - 1;
                    S.evictedSwings++;
                    DiagLog(ElsConstants.DIAG_WARN, S.sym, "swing store full of live levels - forced drop, total " +
                        MqlString.IntegerToString(S.evictedSwings));
                }
            }
            // shift right, insert at front
            for (int k = count; k > 0; k--)
                if (is_high) S.sh[k] = S.sh[k - 1]; else S.sl2[k] = S.sl2[k - 1];
            if (is_high) S.sh[0] = arr_new;
            else S.sl2[0] = arr_new;

            // equal highs/lows: cluster significance (both levels gain a touch)
            if (eq_tol > 0.0)
            {
                for (int k = 1; k < count + 1 && k < MAXN; k++)
                {
                    double p = is_high ? S.sh[k].price : S.sl2[k].price;
                    bool us = is_high ? S.sh[k].consumed : S.sl2[k].consumed;
                    if (us) continue;
                    if (MqlMath.MathAbs(p - price) <= eq_tol)
                    {
                        if (is_high) { S.sh[k].touches++; S.sh[0].touches = 2; }
                        else { S.sl2[k].touches++; S.sl2[0].touches = 2; }
                        break;
                    }
                }
            }
            if (is_high) S.shCount = count + 1;
            else S.slCount = count + 1;

            // v3.16: RSI divergence between the two newest confirmed swings
            UpdateRsiDivergence(S, is_high);
        }

        // MQL5:18018. 3-bar fractal centered on a CLOSED bar (center = i+1
        // while the engine processes bar i): bars i, i+1, i+2 all closed.
        private void ConfirmSwings(SymCtx S, int center, double atr_i)
        {
            int n = S.m1.Count;
            if (center < 1 || center + 1 >= n) return;

            double eq_tol = InpEqToleranceATR * atr_i;
            bool isH = (S.m1[center].High > S.m1[center - 1].High &&
                        S.m1[center].High > S.m1[center + 1].High);
            bool isL = (S.m1[center].Low < S.m1[center - 1].Low &&
                        S.m1[center].Low < S.m1[center + 1].Low);
            if (isH) PushSwing(S, true, S.m1[center].Time, S.m1[center].High, eq_tol);
            if (isL) PushSwing(S, false, S.m1[center].Time, S.m1[center].Low, eq_tol);
        }

        // MQL5:18039. SECTION 22: LIQUIDITY SWEEPS (BSL/SSL) + approach counting.
        // NEW-P fix: each level counts approaches over its OWN lifetime
        // (bars strictly after its confirmation), never a shared window.
        // Sweep = wick beyond level + close back on the origin side.
        // A close beyond the level consumes it (genuine break, BOS path).
        private void UpdateSweepLiquidity(SymCtx S, int i, double atr_i)
        {
            if (atr_i <= 0.0) return;
            double break_tol = 0.05 * atr_i;
            double appr_tol = InpEqToleranceATR * atr_i;
            DateTime bt = S.m1[i].Time;

            for (int k = 0; k < S.shCount; k++)
            {
                if (S.sh[k].consumed) continue;
                if (AgeBars(S.sh[k].time, bt) > InpLiquidityMaxAge) { S.sh[k].consumed = true; continue; }

                if (S.m1[i].High > S.sh[k].price + break_tol)
                {
                    S.sh[k].consumed = true;              // liquidity taken either way
                    if (S.m1[i].Close < S.sh[k].price)
                    {
                        double str = MqlMath.Clamp((S.m1[i].High - S.sh[k].price) / atr_i, 0.2, 3.0);
                        JournalEvent(S, ENUM_EVENT_TYPE.EV_SWEEP_BSL, -1, bt, InpSweepValidBars, S.sh[k].price, str, S.m1[i].High);
                        if (InpVerboseLogs)
                            _log.Print("ELS3 EVENT: " + S.sym + " BSL sweep @" + PriceToStr(S, S.sh[k].price) +
                                " wick=" + PriceToStr(S, S.m1[i].High) + " strength=" + MqlString.DoubleToString(str, 2));
                    }
                }
                else if (S.m1[i].High >= S.sh[k].price - appr_tol)
                    S.sh[k].touches++;                   // approach toward this level
            }

            for (int k = 0; k < S.slCount; k++)
            {
                if (S.sl2[k].consumed) continue;
                if (AgeBars(S.sl2[k].time, bt) > InpLiquidityMaxAge) { S.sl2[k].consumed = true; continue; }

                if (S.m1[i].Low < S.sl2[k].price - break_tol)
                {
                    S.sl2[k].consumed = true;
                    if (S.m1[i].Close > S.sl2[k].price)
                    {
                        double str = MqlMath.Clamp((S.sl2[k].price - S.m1[i].Low) / atr_i, 0.2, 3.0);
                        JournalEvent(S, ENUM_EVENT_TYPE.EV_SWEEP_SSL, +1, bt, InpSweepValidBars, S.sl2[k].price, str, S.m1[i].Low);
                        if (InpVerboseLogs)
                            _log.Print("ELS3 EVENT: " + S.sym + " SSL sweep @" + PriceToStr(S, S.sl2[k].price) +
                                " wick=" + PriceToStr(S, S.m1[i].Low) + " strength=" + MqlString.DoubleToString(str, 2));
                    }
                }
                else if (S.m1[i].Low <= S.sl2[k].price + appr_tol)
                    S.sl2[k].touches++;
            }
        }

        // MQL5:18096. SECTION 23: MARKET STRUCTURE - BOS / CHoCH (fixes NEW-M).
        // structState is a PERSISTENT directional bias: set on a break,
        // cleared ONLY by a confirmed opposing break. It never auto-expires
        // after 45 minutes like the v1 flags. Recency for scoring purposes
        // is carried separately by freshEvt* (event freshness).
        private void UpdateStructureOnBar(SymCtx S, int i)
        {
            double c = S.m1[i].Close;
            double eps = S.point;
            DateTime bt = S.m1[i].Time;

            if (S.lastSHvalid && c > S.lastSHprice + eps)
            {
                bool choch = (S.structState == ENUM_STRUCT_DIR.STRUCT_BEAR);
                JournalEvent(S, choch ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_BOS_UP, +1, bt, 15, S.lastSHprice, 1.0, 0.0);
                S.freshEvtDir = 1;
                S.freshEvtTime = bt;
                S.freshIsChoch = choch;
                S.structState = ENUM_STRUCT_DIR.STRUCT_BULL;
                if (InpVerboseLogs)
                    _log.Print("ELS3 EVENT: " + S.sym + " " + (choch ? "CHoCH" : "BOS") +
                        " UP through " + PriceToStr(S, S.lastSHprice));
            }
            if (S.lastSLvalid && c < S.lastSLprice - eps)
            {
                bool choch = (S.structState == ENUM_STRUCT_DIR.STRUCT_BULL);
                JournalEvent(S, choch ? ENUM_EVENT_TYPE.EV_CHOCH_DN : ENUM_EVENT_TYPE.EV_BOS_DN, -1, bt, 15, S.lastSLprice, 1.0, 0.0);
                S.freshEvtDir = -1;
                S.freshEvtTime = bt;
                S.freshIsChoch = choch;
                S.structState = ENUM_STRUCT_DIR.STRUCT_BEAR;
                if (InpVerboseLogs)
                    _log.Print("ELS3 EVENT: " + S.sym + " " + (choch ? "CHoCH" : "BOS") +
                        " DOWN through " + PriceToStr(S, S.lastSLprice));
            }
        }

        // MQL5:18130. Refresh structure reference levels after each bar: the
        // newest unbroken swing above / below the latest close.
        private void RefreshStructureRefs(SymCtx S, double c)
        {
            for (int k = 0; k < S.shCount; k++)
                if (S.sh[k].price <= c) S.sh[k].consumed = true;
            for (int k = 0; k < S.slCount; k++)
                if (S.sl2[k].price >= c) S.sl2[k].consumed = true;

            S.lastSHvalid = false;
            for (int k = 0; k < S.shCount; k++)
                if (!S.sh[k].consumed && S.sh[k].price > c)
                { S.lastSHprice = S.sh[k].price; S.lastSHtime = S.sh[k].time; S.lastSHvalid = true; break; }

            S.lastSLvalid = false;
            for (int k = 0; k < S.slCount; k++)
                if (!S.sl2[k].consumed && S.sl2[k].price < c)
                { S.lastSLprice = S.sl2[k].price; S.lastSLtime = S.sl2[k].time; S.lastSLvalid = true; break; }
        }

        // MQL5:18165. v4.1 PATCH 3 - STRUCTURE BREAK CLASSIFIER.
        private ENUM_BREAK_QUALITY ClassifyBreak(double close, double level, double atr,
            int closesBeyond, bool priorLiqEvent, bool priorOppBias)
        {
            if (atr <= 0.0) return ENUM_BREAK_QUALITY.BREAK_FAILED;
            double dist = MqlMath.MathAbs(close - level) / atr;
            if (dist < InpBreakMinDistATR) return ENUM_BREAK_QUALITY.BREAK_WEAK_BOS;
            if (dist < InpBreakStrongATR * 0.5) return ENUM_BREAK_QUALITY.BREAK_VALID_BOS;
            if (priorOppBias && priorLiqEvent)
            {
                if (closesBeyond >= InpChochConfirmBars && dist >= InpBreakStrongATR)
                    return ENUM_BREAK_QUALITY.BREAK_CONFIRMED_CHOCH;
                if (closesBeyond >= 1) return ENUM_BREAK_QUALITY.BREAK_POTENTIAL_CHOCH;
            }
            if (dist >= InpBreakStrongATR) return ENUM_BREAK_QUALITY.BREAK_STRONG_BOS;
            return ENUM_BREAK_QUALITY.BREAK_VALID_BOS;
        }

        // MQL5:18183.
        private void StructureBreakPublish(SymCtx S, int dir, ENUM_STRUCT_LEVEL lvl,
            ENUM_BREAK_QUALITY qual, DateTime t,
            double level, double close, double atr,
            int closesBeyond, ulong assocSweepId, int bar)
        {
            if (S.sbreakCount >= ElsConstants.STRUCT_BREAK_CAP)
            {
                int victim = -1;
                for (int k = 0; k < S.sbreakCount; k++)
                    if (!S.sbreak[k].active) { victim = k; break; }
                if (victim < 0) victim = 0;
                for (int k = victim; k < S.sbreakCount - 1; k++) S.sbreak[k] = S.sbreak[k + 1];
                S.sbreakCount--;
            }
            StructureBreak b = new StructureBreak();
            b.break_id = S.sbreakNextId++;
            b.dir = dir;
            b.level = lvl;
            b.quality = qual;
            b.time = t;
            b.level_broken = level;
            b.break_distance_atr = (atr > 0.0) ? MqlMath.MathAbs(close - level) / atr : 0.0;
            b.break_body_atr = (atr > 0.0 && bar >= 1) ? MqlMath.MathAbs(close - S.m1[bar].Open) / atr : 0.0;
            b.assoc_sweep_id = assocSweepId;
            // v4.31 [audit-3b]: at publish only the break bar itself has closed
            // beyond the level, so a fresh record is NEVER accepted yet - the
            // per-bar forward-close engine in StructureBreakEngine grants
            // acceptance on later bars. closesBeyond here is the forward count
            // anchored at the break bar (= 1, the break close itself).
            b.accepted = false;
            b.closes_beyond = MqlMath.MathMax(1, closesBeyond);
            b.active = true;
            S.sbreak[S.sbreakCount++] = b;
            S.sbreakTotal++;
            if (qual == ENUM_BREAK_QUALITY.BREAK_CONFIRMED_CHOCH)
            {
                S.chochConfirmedTotal++;
                DiagLog(ElsConstants.DIAG_TRADE, S.sym, MqlString.StringFormat(
                    "CHoCH CONFIRMED dir=%s level=%s dist=%.2fATR closesBeyond=%d",
                    (dir > 0 ? "BULL" : "BEAR"),
                    PriceToStr(S, level),
                    b.break_distance_atr, closesBeyond));
            }
        }

        // MQL5:18233. Enumerate closes beyond a level over the N closed bars
        // ENDING at from_bar (from_bar itself included). from_bar anchors the
        // count to the processed bar so a backfill replay sees the same closes
        // a live pass would (no future-bar leak).
        private int ClosesBeyondLevel(SymCtx S, int dir, double level, int lookback,
            int from_bar)
        {
            int cnt = 0;
            int n = S.m1.Count;
            int fb = (from_bar >= 1) ? from_bar : 1;
            for (int k = fb; k < fb + lookback && k < n; k++)
            {
                if (dir > 0 && S.m1[k].Close > level) cnt++;
                if (dir < 0 && S.m1[k].Close < level) cnt++;
            }
            return cnt;
        }

        // MQL5:18249. Find freshest sweep id in the same direction (for chain
        // linkage). `now` is the processed bar's own time so replays stay
        // deterministic.
        private ulong FreshestSweepId(SymCtx S, int dir, int lookback, DateTime now)
        {
            ulong best = 0;
            DateTime newest = Unix0;
            for (int m = 0; m < S.swTrackCount; m++)
            {
                if (S.swTrack[m].dir != dir) continue;
                if (AgeBars(S.swTrack[m].tSweep, now) > lookback) continue;
                if (S.swTrack[m].tSweep > newest) { newest = S.swTrack[m].tSweep; best = (ulong)S.swTrack[m].id; }
            }
            return best;
        }

        // MQL5:18264. Per-bar driver: classify the freshly journalled break
        // (if any), then upgrade recent breaks as further closes beyond
        // accumulate.
        private void StructureBreakEngine(SymCtx S, int i, double atr)
        {
            if (!InpStructBreakEngineOn || atr <= 0.0) return;
            int n = S.m1.Count;
            if (i < 1 || i >= n) return;
            DateTime bt = S.m1[i].Time;

            // 1) fresh break this bar -> publish a classified record. The broken
            //    level is read from the PRE-bar swing references (RefreshStructureRefs
            //    has not consumed this bar's break yet at this point in the pass).
            if (S.freshEvtTime == bt && S.freshEvtDir != 0)
            {
                int dir = S.freshEvtDir;
                double level = (dir > 0) ? S.lastSHprice : S.lastSLprice;
                if (level <= 0.0) level = (dir > 0 ? S.m1[i].Close - 0.05 * atr : S.m1[i].Close + 0.05 * atr);
                double close = S.m1[i].Close;
                int cb = ClosesBeyondLevel(S, dir, level, 3, i);
                bool priorOpp = S.freshIsChoch;
                ulong swId = FreshestSweepId(S, dir, 8, bt);
                bool priorLiq = (swId > 0);

                ENUM_BREAK_QUALITY q = ClassifyBreak(close, level, atr, cb, priorLiq, priorOpp);
                StructureBreakPublish(S, dir, ENUM_STRUCT_LEVEL.STRUCT_LEVEL_INTERNAL, q, bt,
                    level, close, atr, cb, swId, i);
            }

            // 2) v4.31 [audit-3b]: ACCEPTANCE ENGINE - every active record
            //    (BOS records included; the v4.30 loop skipped anything that
            //    was not POTENTIAL_CHOCH, so BOS acceptance never updated)
            //    is re-scored each bar by counting CONSECUTIVE closes beyond
            //    the level from the break bar FORWARD to the processed bar.
            //    The v4.30 count looked at bars i..i+2 (the break bar and the
            //    two bars BEFORE it, which closed below the level) so the
            //    publish-time count was always 1 and `accepted` was always
            //    false - the BREAKOUT archetype was effectively dead. A single
            //    close back on the broken side voids acceptance for the record
            //    (reclaimed); a fresh run of closes beyond still counts, but
            //    `reclaimed` stays latched (user-specified semantics).
            int acceptWindow = MqlMath.MathMax(6, InpBrkAcceptMinCloses + 2);
            for (int k = S.sbreakCount - 1; k >= 0; k--)
            {
                if (!S.sbreak[k].active) continue;
                if (AgeBars(S.sbreak[k].time, bt) > acceptWindow) break;   // newest first: rest is older
                int bShift = IBarShift(S, S.sbreak[k].time, false);
                if (bShift < i) bShift = i;              // safety: never look before the processed bar
                int consec = 0;
                bool reclaimed = false;
                for (int j = bShift; j >= i; j--)         // oldest -> newest, break bar -> now
                {
                    if (j < 1 || j >= n) continue;
                    bool b = (S.sbreak[k].dir > 0) ? (S.m1[j].Close > S.sbreak[k].level_broken)
                                                  : (S.m1[j].Close < S.sbreak[k].level_broken);
                    if (b) consec++;
                    else { reclaimed = true; consec = 0; }
                }
                S.sbreak[k].closes_beyond = consec;      // FORWARD consecutive closes beyond
                S.sbreak[k].accepted = (!reclaimed && consec >= InpBrkAcceptMinCloses);
                // confirmation upgrade rides the same forward count
                if (S.sbreak[k].quality == ENUM_BREAK_QUALITY.BREAK_POTENTIAL_CHOCH && !reclaimed &&
                    consec >= InpChochConfirmBars)
                {
                    S.sbreak[k].quality = ENUM_BREAK_QUALITY.BREAK_CONFIRMED_CHOCH;
                    S.chochConfirmedTotal++;
                    DiagLog(ElsConstants.DIAG_TRADE, S.sym, MqlString.StringFormat(
                        "CHoCH CONFIRMED dir=%s level=%s closesBeyond=%d (upgrade)",
                        (S.sbreak[k].dir > 0 ? "BULL" : "BEAR"),
                        PriceToStr(S, S.sbreak[k].level_broken), consec));
                }
            }
        }

        // MQL5:18343. v4.20 [P0-2]: public helper - classified CHoCH in the given
        // direction within maxAgeBars. When confirmation is REQUIRED only
        // BREAK_CONFIRMED_CHOCH qualifies: a POTENTIAL break can never satisfy
        // InpChochRequireConfirm=true again (the v4.10 acceptance bug, where
        // the config said "require confirmed" while the path also accepted
        // POTENTIAL). Without the break registry the raw journalled CHoCH is
        // confirmed by counting closes beyond its level (deterministic,
        // closed bars only) - require-confirm works in BOTH engine modes.
        private bool ChochConfirmedRecently(SymCtx S, int dir, int maxAgeBars,
            bool requireConfirmed)
        {
            DateTime now = TimeCurrent();
            for (int k = S.sbreakCount - 1; k >= 0; k--)
            {
                if (!S.sbreak[k].active || S.sbreak[k].dir != dir) continue;
                if (requireConfirmed)
                {
                    if (S.sbreak[k].quality != ENUM_BREAK_QUALITY.BREAK_CONFIRMED_CHOCH) continue;
                }
                else
                {
                    if (S.sbreak[k].quality != ENUM_BREAK_QUALITY.BREAK_CONFIRMED_CHOCH &&
                        S.sbreak[k].quality != ENUM_BREAK_QUALITY.BREAK_POTENTIAL_CHOCH) continue;
                }
                if (AgeBars(S.sbreak[k].time, now) > maxAgeBars) continue;
                return true;
            }
            if (requireConfirmed && !InpStructBreakEngineOn)
            {
                // registry OFF: confirm the raw journalled CHoCH by closes beyond
                // its own level (InpChochConfirmBars closes = confirmed).
                MarketEvent che;
                if (FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, now, maxAgeBars, out che))
                {
                    int cb = ClosesBeyondLevel(S, dir, che.level, InpChochConfirmBars + 1, 1);
                    return (cb >= InpChochConfirmBars);
                }
            }
            return false;
        }
    }
}
