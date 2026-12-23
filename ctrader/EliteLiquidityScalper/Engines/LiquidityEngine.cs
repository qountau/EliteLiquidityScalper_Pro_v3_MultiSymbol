// D3b — LIQUIDITY ENGINE (F-061; Module 1 + v4.1 P1 registry).
// Ports: LiqClassOfSwing (MQL5:20679), LiqQualityOfSwing (MQL5:20712),
// UpdateLiquidityHierarchy (MQL5:20736), LiqKindTag (MQL5:20791),
// LiquidityFindSlot (MQL5:20809), LiquidityFindById (MQL5:20820),
// LiquidityAddOrBump (MQL5:20832), LiquidityRegistryRebuild (MQL5:20878),
// LiquidityRegistryRefresh (MQL5:20938), LiquidityRegistryEngine (MQL5:21083),
// LiquidityRankTarget (MQL5:21098), SMC15_StateIndex (MQL5:2319).
//
// cTrader mappings: none (pure logic). SMC15_states is a List<SMC15_Sym>
// (MQL5 auto-resizing array, MQL5:2200); only StateIndex (storage indexer)
// lives here - the SMC15 doctrine that FILLS pools lands in D8, so pools
// read 0.0 (slot unused) until then, exactly as in MQL5 before first update.
// NOTE: MQL5's local `base` (switch accumulator) is renamed `bs` - `base`
// is a reserved word in C# (SR-029).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D3b globals (MQL5 g_*) ----
        private List<SMC15_Sym> SMC15_states = new List<SMC15_Sym>();   // MQL5:2200 doctrine states (filled by D8)

        // MQL5:2319. Auto-vivifying doctrine-state indexer (storage only).
        private int SMC15_StateIndex(string sym)
        {
            int n = SMC15_states.Count;
            for (int i = 0; i < n; i++) if (SMC15_states[i].symbol == sym) return i;
            SMC15_Sym s = new SMC15_Sym();
            s.symbol = sym;
            s.lastTFBar = Unix0; s.lastHTFBar = Unix0; s.lastH1Bar = Unix0; s.dayStamp = 0;
            s.lastSwingHigh = 0.0; s.lastSwingHighT = Unix0; s.hasSwingHigh = false;
            s.lastSwingLow = 0.0; s.lastSwingLowT = Unix0; s.hasSwingLow = false;
            s.bosDir = 0; s.idmLevel = 0.0; s.idmValid = false;
            s.htfBias = (int)SMC15_BIAS.SMC15_BIAS_NONE; s.htfBosDir = 0;
            s.htfSwingHigh = 0.0; s.htfSwingHighT = Unix0; s.htfHasSwingHigh = false;
            s.htfSwingLow = 0.0; s.htfSwingLowT = Unix0; s.htfHasSwingLow = false;
            s.rangeHigh = 0.0; s.rangeLow = 0.0; s.rangeEQ = 0.0; s.rangeValid = false;
            s.asiaHigh = 0.0; s.asiaLow = 0.0; s.asiaValid = false;
            s.manipExtreme = 0.0; s.manipValid = false;
            s.atrTF = 0.0;
            for (int k = 0; k < ElsConstants.SMC15_FVG_MAX; k++)
            { s.fvgLo[k] = 0.0; s.fvgHi[k] = 0.0; s.fvgDir[k] = 0; s.fvgT[k] = Unix0; }
            s.fvgCount = 0;
            // SR-034 (D4a): MQL5 assigns struct COPIES per slot; aliasing one
            // instance corrupts all 8 slots on the first pool write.
            for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++) s.pools[k] = new SMC15_Pool();
            SMC15_states.Add(s);
            return n;
        }

        // MQL5:20679. Pure classifier against the bounded swing stores.
        private int LiqClassOfSwing(SymCtx S, bool isHigh, int k, double atr,
            double price, DateTime now_bar)
        {
            if (k < 0) return (int)ENUM_LIQ_CLASS.LIQ_INTERNAL;
            double p = isHigh ? S.sh[k].price : S.sl2[k].price;
            DateTime st = isHigh ? S.sh[k].time : S.sl2[k].time;
            int touches = isHigh ? S.sh[k].touches : S.sl2[k].touches;
            int age = AgeBars(st, now_bar);            // reference = the bar being processed
            if (touches >= InpLiqEqualTouches) return (int)ENUM_LIQ_CLASS.LIQ_EQUAL;          // EQH/EQL cluster
            double sep = MqlMath.MathAbs(price - p) / (atr > 0.0 ? atr : 1.0);
            bool extremeOld = false;
            if (age > ElsConstants.LIQ_EXT_AGE)
            {
                if (isHigh)
                {
                    double mx = 0.0;
                    for (int q = 0; q < S.shCount; q++)
                        if (!S.sh[q].consumed && S.sh[q].price > mx) mx = S.sh[q].price;
                    extremeOld = (p >= mx - S.point);
                }
                else
                {
                    double mn = 1e18;
                    for (int q = 0; q < S.slCount; q++)
                        if (!S.sl2[q].consumed && S.sl2[q].price < mn) mn = S.sl2[q].price;
                    extremeOld = (mn < 1e17 && p <= mn + S.point);
                }
            }
            if (sep >= InpLiqExtSwingATR || extremeOld) return (int)ENUM_LIQ_CLASS.LIQ_EXTERNAL;
            if (age <= ElsConstants.LIQ_SESS_AGE) return (int)ENUM_LIQ_CLASS.LIQ_SESSION;                  // young session level
            return (int)ENUM_LIQ_CLASS.LIQ_INTERNAL;
        }

        // MQL5:20712.
        private double LiqQualityOfSwing(SymCtx S, bool isHigh, int k,
            int liqClass, double atr, double price,
            DateTime now_bar)
        {
            if (k < 0) return 0.0;
            double p = isHigh ? S.sh[k].price : S.sl2[k].price;
            DateTime st = isHigh ? S.sh[k].time : S.sl2[k].time;
            int touches = isHigh ? S.sh[k].touches : S.sl2[k].touches;
            int age = AgeBars(st, now_bar);            // reference = the bar being processed
            double classW = 0.45;                                        // INTERNAL
            if (liqClass == (int)ENUM_LIQ_CLASS.LIQ_EXTERNAL) classW = 1.00;
            else if (liqClass == (int)ENUM_LIQ_CLASS.LIQ_EQUAL) classW = 0.90;
            else if (liqClass == (int)ENUM_LIQ_CLASS.LIQ_SESSION) classW = 0.75;
            double sep = (atr > 0.0) ? MqlMath.MathAbs(price - p) / atr : 0.0;
            double q = 40.0 * classW
                + 25.0 * MqlMath.Clamp(touches / 4.0, 0.0, 1.0)
                + 20.0 * (1.0 - MqlMath.Clamp((double)age / (double)MqlMath.MathMax(1, InpLiquidityMaxAge), 0.0, 1.0))
                + 15.0 * MqlMath.Clamp(sep / 3.0, 0.0, 1.0);
            return MqlMath.Clamp(q, 0.0, 100.0);
        }

        // MQL5:20736. Nearest significant liquidity above/below the closed-bar
        // close, with class and quality - the liquidity map consumed by the
        // target engine, the room check and the HUD/heartbeat view.
        private void UpdateLiquidityHierarchy(SymCtx S, int i, double atr_i)
        {
            if (!InpLiqHierarchyEnable) return;
            int n = S.m1.Count;
            if (i < 1 || i >= n) return;
            double price = S.m1[i].Close;

            S.liqAboveBest = 0.0; S.liqAboveClass = (int)ENUM_LIQ_CLASS.LIQ_INTERNAL; S.liqAboveQ = 0.0;
            S.liqBelowBest = 0.0; S.liqBelowClass = (int)ENUM_LIQ_CLASS.LIQ_INTERNAL; S.liqBelowQ = 0.0;

            int bestH = -1;
            for (int k = 0; k < S.shCount; k++)
            {
                if (S.sh[k].consumed || S.sh[k].price <= price) continue;
                if (bestH < 0 || S.sh[k].price < S.sh[bestH].price) bestH = k;
            }
            if (bestH >= 0)
            {
                S.liqAboveBest = S.sh[bestH].price;
                S.liqAboveClass = LiqClassOfSwing(S, true, bestH, atr_i, price, S.m1[i].Time);
                S.liqAboveQ = LiqQualityOfSwing(S, true, bestH, S.liqAboveClass, atr_i, price, S.m1[i].Time);
            }
            int bestL = -1;
            for (int k = 0; k < S.slCount; k++)
            {
                if (S.sl2[k].consumed || S.sl2[k].price >= price) continue;
                if (bestL < 0 || S.sl2[k].price > S.sl2[bestL].price) bestL = k;
            }
            if (bestL >= 0)
            {
                S.liqBelowBest = S.sl2[bestL].price;
                S.liqBelowClass = LiqClassOfSwing(S, false, bestL, atr_i, price, S.m1[i].Time);
                S.liqBelowQ = LiqQualityOfSwing(S, false, bestL, S.liqBelowClass, atr_i, price, S.m1[i].Time);
            }
        }

        // MQL5:20791.
        private string LiqKindTag(ENUM_LIQ_KIND k)
        {
            switch (k)
            {
                case ENUM_LIQ_KIND.LIQ_KIND_SWING_HIGH: return "SH";
                case ENUM_LIQ_KIND.LIQ_KIND_SWING_LOW: return "SL";
                case ENUM_LIQ_KIND.LIQ_KIND_EQH: return "EQH";
                case ENUM_LIQ_KIND.LIQ_KIND_EQL: return "EQL";
                case ENUM_LIQ_KIND.LIQ_KIND_PDH: return "PDH";
                case ENUM_LIQ_KIND.LIQ_KIND_PDL: return "PDL";
                case ENUM_LIQ_KIND.LIQ_KIND_PWH: return "PWH";
                case ENUM_LIQ_KIND.LIQ_KIND_PWL: return "PWL";
                case ENUM_LIQ_KIND.LIQ_KIND_ASIA_H: return "AH";
                case ENUM_LIQ_KIND.LIQ_KIND_ASIA_L: return "AL";
            }
            return "?";
        }

        // MQL5:20809.
        private int LiquidityFindSlot(SymCtx S, ENUM_LIQ_KIND kind, double price, double tol)
        {
            for (int i = 0; i < S.liqCount; i++)
            {
                if (!S.liq[i].active) continue;
                if (S.liq[i].kind != kind) continue;
                if (MqlMath.MathAbs(S.liq[i].price - price) <= tol) return i;
            }
            return -1;
        }

        // MQL5:20820.
        private int LiquidityFindById(SymCtx S, ulong pool_id)
        {
            if (pool_id == 0) return -1;
            for (int i = 0; i < S.liqCount; i++)
                if (S.liq[i].active && S.liq[i].pool_id == pool_id) return i;
            return -1;
        }

        // MQL5:20832. Register (or bump) one pool from a price level. A bump
        // only counts a NEWER source at this level (a fresh swing / changed
        // pool landing on an existing level = genuine cluster touch);
        // re-quotes of the same source are idempotent no-ops.
        private void LiquidityAddOrBump(SymCtx S, ENUM_LIQ_KIND kind, ENUM_LIQ_TIER tier,
            int dir, double price, DateTime t,
            int tf_sec, double base_score)
        {
            double tol = MqlMath.MathMax(3.0 * S.point, 1e-8);
            int slot = LiquidityFindSlot(S, kind, price, tol);
            if (slot >= 0)
            {
                if (t > S.liq[slot].last_touch_time)
                {
                    S.liq[slot].touches++;
                    S.liq[slot].cluster_size += 1.0;
                    S.liq[slot].last_touch_time = t;
                    if (S.liq[slot].cluster_size >= 2.0 && S.liq[slot].kind == ENUM_LIQ_KIND.LIQ_KIND_SWING_HIGH)
                        S.liq[slot].kind = ENUM_LIQ_KIND.LIQ_KIND_EQH;
                    if (S.liq[slot].cluster_size >= 2.0 && S.liq[slot].kind == ENUM_LIQ_KIND.LIQ_KIND_SWING_LOW)
                        S.liq[slot].kind = ENUM_LIQ_KIND.LIQ_KIND_EQL;
                }
                return;
            }
            if (S.liqCount >= ElsConstants.LIQ_POOL_CAP) return;
            LiquidityPool lp = new LiquidityPool();
            lp.pool_id = S.liqNextId++;
            lp.kind = kind;
            lp.tier = tier;
            lp.dir = dir;
            lp.price = price;
            lp.formed_time = t;
            lp.timeframe_sec = tf_sec;
            lp.touches = 1;
            lp.attacks = 0;
            lp.cluster_size = 1.0;
            lp.liquidity_score = base_score;
            lp.state = ENUM_LIQ_LIFECYCLE.LIQ_LC_ACTIVE;
            lp.last_touch_time = t;
            lp.external = (tier == ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL);
            lp.active = true;
            S.liq[S.liqCount++] = lp;
            S.liqTotalCreated++;
        }

        // MQL5:20878. Rebuild registry inputs from swing stores + SMC doctrine
        // pools. Idempotency: swings register at their confirmation pass
        // (centre bar i+1, the only swing ConfirmSwings can newly confirm
        // while processing bar i); doctrine pools re-register only when their
        // price changed.
        private void LiquidityRegistryRebuild(SymCtx S, int i, double atr)
        {
            if (!InpLiqRegistryOn || atr <= 0.0) return;
            int n = S.m1.Count;
            if (i < 1 || i >= n) return;
            DateTime bt = S.m1[i].Time;
            DateTime newSwingT = (i + 1 < n) ? S.m1[i + 1].Time : Unix0;   // fractal centre confirmed this pass
            bool first = (S.liqLastRegBar == Unix0);

            for (int k = 0; k < S.shCount; k++)
            {
                if (S.sh[k].consumed) continue;
                if (S.sh[k].price <= 0.0) continue;
                if (!first && S.sh[k].time != newSwingT) continue;        // already registered earlier
                ENUM_LIQ_TIER tr = ENUM_LIQ_TIER.LIQ_TIER_3_INTERNAL;
                if (S.sh[k].touches >= 2) tr = ENUM_LIQ_TIER.LIQ_TIER_2_SESSION;
                if (AgeBars(S.sh[k].time, bt) > ElsConstants.LIQ_EXT_AGE) tr = ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL;
                LiquidityAddOrBump(S, ENUM_LIQ_KIND.LIQ_KIND_SWING_HIGH, tr, +1, S.sh[k].price,
                    S.sh[k].time, 60, 45.0);
            }
            for (int k = 0; k < S.slCount; k++)
            {
                if (S.sl2[k].consumed) continue;
                if (S.sl2[k].price <= 0.0) continue;
                if (!first && S.sl2[k].time != newSwingT) continue;       // already registered earlier
                ENUM_LIQ_TIER tr = ENUM_LIQ_TIER.LIQ_TIER_3_INTERNAL;
                if (S.sl2[k].touches >= 2) tr = ENUM_LIQ_TIER.LIQ_TIER_2_SESSION;
                if (AgeBars(S.sl2[k].time, bt) > ElsConstants.LIQ_EXT_AGE) tr = ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL;
                LiquidityAddOrBump(S, ENUM_LIQ_KIND.LIQ_KIND_SWING_LOW, tr, -1, S.sl2[k].price,
                    S.sl2[k].time, 60, 45.0);
            }
            if (InpSMC15_Enable)
            {
                int si = SMC15_StateIndex(S.sym);
                if (si >= 0 && si < SMC15_states.Count)
                {
                    // SMC15 pool -> registry mapping (POOL_PDH=0..POOL_EQL=7;
                    // high-side pools are even, low-side odd)
                    ENUM_LIQ_KIND[] kMap = { ENUM_LIQ_KIND.LIQ_KIND_PDH, ENUM_LIQ_KIND.LIQ_KIND_PDL, ENUM_LIQ_KIND.LIQ_KIND_PWH, ENUM_LIQ_KIND.LIQ_KIND_PWL,
                                             ENUM_LIQ_KIND.LIQ_KIND_ASIA_H, ENUM_LIQ_KIND.LIQ_KIND_ASIA_L, ENUM_LIQ_KIND.LIQ_KIND_EQH, ENUM_LIQ_KIND.LIQ_KIND_EQL };
                    ENUM_LIQ_TIER[] tMap = { ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL, ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL, ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL, ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL,
                                             ENUM_LIQ_TIER.LIQ_TIER_2_SESSION, ENUM_LIQ_TIER.LIQ_TIER_2_SESSION, ENUM_LIQ_TIER.LIQ_TIER_2_SESSION, ENUM_LIQ_TIER.LIQ_TIER_2_SESSION };
                    int[] dMap = { 1, -1, 1, -1, 1, -1, 1, -1 };
                    for (int m = 0; m < ElsConstants.SMC15_POOL_SLOTS; m++)
                    {
                        double p = SMC15_states[si].pools[m].price;
                        if (p <= 0.0) continue;
                        if (!first && MqlMath.MathAbs(p - S.liqPoolPx[m]) <= S.point) continue;   // unchanged re-quote
                        S.liqPoolPx[m] = p;
                        LiquidityAddOrBump(S, kMap[m], tMap[m], dMap[m], p, bt,
                            (tMap[m] == ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL) ? 86400 : 3600,
                            (tMap[m] == ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL) ? 85.0 : 65.0);
                    }
                }
            }
            S.liqLastRegBar = bt;
        }

        // MQL5:20938. Refresh score + lifecycle per closed bar. Every anchor
        // is the processed bar's own time.
        private void LiquidityRegistryRefresh(SymCtx S, int i, double atr)
        {
            if (!InpLiqRegistryOn || atr <= 0.0) return;
            int n = S.m1.Count;
            if (i < 1 || i >= n) return;
            DateTime bt = S.m1[i].Time;
            double bid = S.m1[i].Close;
            double halfLife = MqlMath.MathMax(1.0, InpLiqDecayHalfLife);

            for (int k = 0; k < S.liqCount; k++)
            {
                if (!S.liq[k].active) continue;

                double bs;
                switch (S.liq[k].tier)
                {
                    case ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL: bs = 70.0; break;
                    case ENUM_LIQ_TIER.LIQ_TIER_2_SESSION: bs = 50.0; break;
                    case ENUM_LIQ_TIER.LIQ_TIER_3_INTERNAL: bs = 35.0; break;
                    default: bs = 20.0; break;
                }
                bs += MqlMath.MathMin(20.0, (S.liq[k].cluster_size - 1.0) * 6.0);
                bs += MqlMath.MathMin(10.0, (S.liq[k].touches - 1) * 2.0);
                double distAtr = MqlMath.MathAbs(bid - S.liq[k].price) / atr;
                if (distAtr > 40.0) bs *= 0.5;

                double ageH = (bt - S.liq[k].formed_time).TotalSeconds / 3600.0;
                double decay = MqlMath.MathPow(0.5, ageH / halfLife);
                S.liq[k].liquidity_score = MqlMath.Clamp(bs * decay, 0.0, 100.0);

                // ---- v4.20 [P0-4]: FULL pool lifecycle FSM --------------------
                // ACTIVE -> APPROACHED -> ATTACKED -> RAIDED (a CLOSE passes the
                // level) -> RECLAIM_PENDING -> RECLAIMED | BREAK_ACCEPTED;
                // deep acceptance anywhere -> CONSUMED; long idle -> EXPIRED.
                // The enum is finally as rich as the state machine that drives
                // it: a swept pool can no longer linger as a valid target.
                // Terminal states (RECLAIMED / BREAK_ACCEPTED / EXPIRED /
                // CONSUMED) stop transitioning; the trackable states advance on
                // the processed bar's own facts (replay-deterministic).
                if ((int)S.liq[k].state <= (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_ATTACKED || S.liq[k].state == ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED ||
                    S.liq[k].state == ENUM_LIQ_LIFECYCLE.LIQ_LC_RECLAIM_PEND)
                {
                    double bh = S.m1[i].High, bl = S.m1[i].Low, cl = S.m1[i].Close;
                    bool sideUp = (S.liq[k].dir > 0);
                    double pierce = sideUp ? (bh - S.liq[k].price) : (S.liq[k].price - bl);
                    bool closeBeyond = sideUp ? (cl > S.liq[k].price + ElsConstants.LIQ_RAID_CLOSE_ATR * atr)
                                              : (cl < S.liq[k].price - ElsConstants.LIQ_RAID_CLOSE_ATR * atr);
                    bool closeBack = sideUp ? (cl < S.liq[k].price - ElsConstants.LIQ_RECLAIM_ATR * atr)
                                            : (cl > S.liq[k].price + ElsConstants.LIQ_RECLAIM_ATR * atr);

                    if (S.liq[k].state == ENUM_LIQ_LIFECYCLE.LIQ_LC_ACTIVE && pierce >= -0.2 * atr)
                    { S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_APPROACHED; S.liq[k].last_touch_time = bt; }
                    if ((int)S.liq[k].state < (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_ATTACKED && pierce > 0.05 * atr)
                    { S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_ATTACKED; S.liq[k].attacks++; S.liq[k].last_attack_time = bt; }

                    // v4.31 [audit-4]: canonical WICK SWEEP. RAIDED used to require
                    // a CLOSE beyond the level, so a wick-pierce + close-back stayed
                    // ATTACKED forever - never RAIDED, never RECLAIMED, and still a
                    // valid target / obstruction (contradicting the lifecycle
                    // doctrine). A wick raid with the close back INSIDE the level is
                    // RAIDED -> RECLAIM_PENDING on the same bar; the sweep depth is
                    // the wick's, and later close-back bars advance the reclaim
                    // exactly as for a close-through raid.
                    bool closeInside = sideUp ? (cl < S.liq[k].price) : (cl > S.liq[k].price);
                    if (!closeBeyond && closeInside && pierce > 0.05 * atr &&
                        (int)S.liq[k].state < (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED)
                    {
                        S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED;
                        S.liq[k].raid_time = bt;
                        S.liq[k].sweep_depth_atr = pierce / atr;
                        S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_RECLAIM_PEND;
                        S.liq[k].reclaim_time = bt;
                        // v4.32 [recheck-A]: the wick bar itself is counted by the
                        // closeBack pass BELOW (exactly once). Seeding 1 here made the
                        // same bar count twice, so a single wick sweep reached
                        // RECLAIMED (LIQ_RECLAIM_BARS = 2) immediately - persistence
                        // collapsed from two bars to one. A deep close-back wick now
                        // counts 1; a shallow close-back wick counts 0 - identical to
                        // the close-through raid semantics.
                        S.liq[k].reclaim_bars = 0;
                    }

                    if (closeBeyond)
                    {
                        S.liq[k].closes_beyond++;
                        if ((int)S.liq[k].state < (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED)
                        {
                            S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED;
                            S.liq[k].raid_time = bt;
                            S.liq[k].sweep_depth_atr = MqlMath.MathAbs(cl - S.liq[k].price) / atr;
                        }
                        // deep acceptance = consumed liquidity, permanently
                        if (MqlMath.MathAbs(cl - S.liq[k].price) >= ElsConstants.LIQ_CONSUME_ATR * atr)
                            S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_CONSUMED;
                        // repeated closes beyond = accepted break.
                        // v4.32 [recheck-B]: the documented lifecycle fork is
                        // RAIDED -> RECLAIM_PENDING -> RECLAIMED | BREAK_ACCEPT, but
                        // acceptance only fired from state == RAIDED. Every
                        // wick-swept pool (routed straight into RECLAIM_PEND by the
                        // v4.31 wick fix) and every close-through pool that had
                        // already started reclaiming could NEVER register an accepted
                        // break - the FSM misreported genuine breaks as pending
                        // reclaims forever. Acceptance now fires from BOTH states.
                        else if ((S.liq[k].state == ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED ||
                            S.liq[k].state == ENUM_LIQ_LIFECYCLE.LIQ_LC_RECLAIM_PEND) &&
                            S.liq[k].closes_beyond >= InpBOAcceptCloses)
                            S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_BREAK_ACCEPT;
                        // v4.32 [recheck-B2]: a close back beyond the level breaks the
                        // reclaim run (the persistence counter must not survive a
                        // re-raid that has not yet accumulated acceptance).
                        else if (S.liq[k].state == ENUM_LIQ_LIFECYCLE.LIQ_LC_RECLAIM_PEND)
                            S.liq[k].reclaim_bars = 0;
                    }
                    else if ((int)S.liq[k].state >= (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED && (int)S.liq[k].state <= (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RECLAIM_PEND)
                    {
                        if (closeBack)
                        {
                            if (S.liq[k].state == ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED)
                            {
                                S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_RECLAIM_PEND;
                                S.liq[k].reclaim_time = bt;
                                S.liq[k].reclaim_bars = 1;
                            }
                            else
                            {
                                S.liq[k].reclaim_bars++;
                                if (S.liq[k].reclaim_bars >= ElsConstants.LIQ_RECLAIM_BARS)
                                    S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_RECLAIMED;
                            }
                        }
                        else if (S.liq[k].state == ENUM_LIQ_LIFECYCLE.LIQ_LC_RECLAIM_PEND)
                            S.liq[k].reclaim_bars = 0;      // persistence broken: reset
                    }
                }

                // long-idle pool expires
                if (AgeBars(S.liq[k].formed_time, bt) > InpLiquidityMaxAge * 4)
                {
                    S.liq[k].state = ENUM_LIQ_LIFECYCLE.LIQ_LC_EXPIRED;
                    S.liq[k].active = false;
                    S.liqTotalExpired++;
                }
            }
        }

        // MQL5:21083.
        private void LiquidityRegistryEngine(SymCtx S, int i, double atr)
        {
            LiquidityRegistryRebuild(S, i, atr);
            LiquidityRegistryRefresh(S, i, atr);
        }

        // MQL5:21098. Ranker: best opposing pool as a target for a trade in
        // `dir`. Quality-weighted with distance-decayed reachability; respects
        // the RR floor (minDistance_price = risk x MinRR) and the ATR ceiling.
        // v4.20 [P0-3]: the ranker is THE target authority. minScore overrides
        // the quality floor for the relaxed second pass (SetCommonTargets):
        // strict InpTargetRankMin first, then InpLiqMinScoreTrade, then the
        // classic nearest-swing fail-safe - one universe at every level.
        // Post-raid pools (RAIDED and beyond) are never targets: the raid
        // already collected the resting orders this level represented.
        private double LiquidityRankTarget(SymCtx S, int dir, double entry,
            double atr, double minDistance_price,
            double minScore,
            out ulong out_pool_id, out double out_quality, out int out_tier)
        {
            out_pool_id = 0; out_quality = 0.0; out_tier = (int)ENUM_LIQ_TIER.LIQ_TIER_3_INTERNAL;
            if (!InpTargetRankerOn || atr <= 0.0) return 0.0;
            double floorQ = (minScore > 0.0) ? minScore : InpTargetRankMin;
            double best = 0.0;
            double bestScore = -1.0;
            for (int k = 0; k < S.liqCount; k++)
            {
                if (!S.liq[k].active) continue;
                if (S.liq[k].liquidity_score < floorQ) continue;
                if ((int)S.liq[k].state >= (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED) continue;

                if (dir > 0 && S.liq[k].price <= entry + minDistance_price) continue;
                if (dir < 0 && S.liq[k].price >= entry - minDistance_price) continue;

                double dist = MqlMath.MathAbs(S.liq[k].price - entry);
                double distATR = dist / atr;
                if (distATR > InpTargetRankMaxATR) continue;

                double reach = 1.0 - MqlMath.Clamp((distATR - 2.0) / (InpTargetRankMaxATR - 2.0), 0.0, 1.0);
                double score = S.liq[k].liquidity_score * reach;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = S.liq[k].price;
                    out_pool_id = S.liq[k].pool_id;
                    out_quality = S.liq[k].liquidity_score;
                    out_tier = (int)S.liq[k].tier;
                }
            }
            return best;
        }
    }
}
