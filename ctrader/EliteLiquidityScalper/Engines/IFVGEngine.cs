// D4c — IFVG v5.00 ADAPTIVE INVERSION ENGINE (F-062; §34).
// Ports MQL5:11511-13255: per-class profiles (IFVG_ClassOf/ProfileFor/
// ClassName/SessionQuality/Pf*), small math (§3b), host-compat helpers
// (§2b: PDOK/PoolSig/HTFFVGConfl/FloorBump), regime box (§4), move anatomy
// (§5), quality scorers (§6), trap detector (§7), registry (§8), parent
// hook (§9), lifecycle (§10), scoring (§11), subtype/size/exit (§12),
// candidate generator (§13: AC_DetectIFVG), supervision (§14), learner
// (§15), report (§17).
// Shared, NEVER duplicated here (dup-method gate): IFVG_Clamp (MQL5:11765),
// AC_SpikeBar (MQL5:11498), AC_ifvgImpulsive (MQL5:11862) — all live in
// ACDetectEngine.cs (D4b).
// IFVG_ST_* are MQL5 #defines (MQL5:4161-4166), not enum members — kept as
// consts here for the same reason.
// Seams implemented: IFVG_Update/IFVG_UpdateRegime (BarPassEngine.cs),
// IFVG_OnParentInvalidated (ZoneEngine.cs).
// DEFERRED (own phases, never stubs): g_pos/g_posCount SYNC from cTrader
// Positions (D5+ execution registry; until then CountOpenBookSameDir reads
// an empty book = correct cold-start behaviour), SuperviseLive/OnTradeClosed
// HOST CALLERS (D8 manage/close path), VizWalkIFVG (D9), StringSplitByCount +
// g_profileMismatch (D10 OnInit), FVGR shadow globals (FVG archetype phase).
//
// cTrader mappings: MQL5 datetime-0 -> Unix0 (SR-036); M1 bounds ->
// S.m1.Count (D4b rule); (datetime)seconds arithmetic -> AddSeconds;
// (int)datetime -> (int)MqlTime.ToUnix; StringFind>=0 -> Contains.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- IFVG record states: MQL5 #defines (MQL5:4161-4166) ----
        private const int IFVG_ST_INVERTED = 0;   // far-edge close confirmed, stabilizing
        private const int IFVG_ST_ARMED    = 1;   // eligible: fast route / awaiting the retest
        private const int IFVG_ST_RETEST   = 2;   // price is back inside the flipped zone
        private const int IFVG_ST_CONSUMED = 3;   // traded (confirmed fill)
        private const int IFVG_ST_INVALID  = 4;   // double inversion / premise dead
        private const int IFVG_ST_EXPIRED  = 5;   // aged out

        // ---- v4.47-4.97 lifetime counters (MQL5:11255-11261) ----
        private int g_ifvgN     = 0;   // lifetime confirmed inversions
        private int g_ifvgArmN  = 0;   // candidates armed (live + shadow)
        private int g_ifvgFillN = 0;   // confirmed fills (any route)
        private int g_ifvgFastN = 0;   // fast-route fills
        private int g_ifvgRetN  = 0;   // retest-route fills
        private int g_ifvgShDet = 0;   // shadow: inversions detected
        private int g_ifvgShArm = 0;   // shadow: qualified hypothetical entries
        // ---- v4.49 pro-gate telemetry (MQL5:11263-11273) ----
        private int g_ifvgGateFast  = 0;   // fast-route demotions to shadow (retrace-first)
        private int g_ifvgGateSpike = 0;   // live blocks: inversion bar is a news spike
        private int g_ifvgGateSweep = 0;   // live blocks: no causal sweep edge
        private int g_ifvgGateChoch = 0;   // live blocks: no same-direction CHoCH proof
        private int g_ifvgGateKZ    = 0;   // live blocks: outside killzone windows
        private int g_ifvgGateCF    = 0;   // live blocks: confluence count below floor
        private int g_ifvgGateFloor = 0;   // live blocks: adaptive learned-edge floor bump
        private int g_ifvgGateLoc   = 0;   // live blocks: weak location (minor pool, no HTF-FVG)
        private int g_ifvgGateImp   = 0;   // live blocks: drift-through (not impulsive)
        // ---- v4.56 soft-gate telemetry (MQL5:11479-11481) ----
        private int g_ifvgGateSweepSoft = 0;   // soft passes without a causal sweep
        private int g_ifvgGateKZSoft    = 0;   // soft passes outside killzone
        private int g_ifvgGateCFSoft    = 0;   // soft passes one notch below confluence
        // ---- v5 veto telemetry (MQL5:11522-11540) ----
        private int g_ifvg5VetoMetal    = 0;   // v4.99 [V99-3]: metal-class stand-downs
        private int g_ifvg5VetoNeedle   = 0;   // needle not rejected -> refused
        private int g_ifvg5VetoAbsorb   = 0;   // absorption bar -> refused
        private int g_ifvg5VetoDrift    = 0;   // drift-through -> refused
        private int g_ifvg5VetoExhaust  = 0;   // over-extended -> refused
        private int g_ifvg5VetoSpread   = 0;   // cost stress stand-down
        private int g_ifvg5VetoFeed     = 0;   // feed broken -> no new risk
        private int g_ifvg5VetoLate     = 0;   // reaction late (MFE already travelled)
        private int g_ifvg5VetoSecondary = 0;  // second/third retest refused
        private int g_ifvg5VetoQBreak   = 0;   // live quality break abandon
        private int g_ifvg5QBreakSeen   = 0;   // records whose composite fell under the break floor
        private int g_ifvg5VetoPortDir  = 0;   // same-direction concurrency limit
        private int g_ifvg5TrapFade     = 0;   // TRAP_FADE candidates armed
        private int g_ifvg5TrapSeen     = 0;   // trap signatures detected at inversion
        private int[] g_ifvg5SubArmed;         // armed per subtype [6]
        private int g_ifvg5ExcExit      = 0;   // excursion exits fired
        private int[] g_ifvg5FillBySub;        // fills per subtype [6]
        private double[] g_ifvg5RBySub;        // realized R per subtype (fed by host close handler)
        private int g_ifvg5FeedBad      = 0;   // symbols classified synthetic/broken
        // ---- per-symbol v5 caches (MQL5:11544-11547) ----
        private RegimeBox[] g_ifvgReg;
        private double[,] g_ifvgSprHist;   // ring of spread/ATR samples [MAX_SYMBOLS,64]
        private int[] g_ifvgSprHead;
        private int[] g_ifvgSprCount;
        // ---- learned edge store, bounded + shrunk (MQL5:11550-11555) ----
        private double[] g_ifvg5LearnW;
        private int[] g_ifvg5LearnN;
        private double[] g_ifvg5LearnSessW;
        private int[] g_ifvg5LearnSessN;
        private double g_ifvg5MetaW = 0.50;
        private int g_ifvg5MetaN = 0;
        // ---- subtype attribution table, bounded + self-recycling (MQL5:11559-11561) ----
        private int[] g_ifvgSubMapZone;
        private int[] g_ifvgSubMapSub;
        private int g_ifvgSubMapHead = 0;
        // ---- F7 cooldown (MQL5:11336-11337; owned here, D7 must not redeclare) ----
        private int g_awIfvgCoolBlk = 0;       // [F7]: IFVG re-entry cooldown blocks
        private DateTime[] g_ifvgLossUntil;    // [F7]: per-symbol IFVG cooldown expiry
        // ---- book-position registry: OWNED BY LedgerEngine (D5b). ----

        // Called once from ModuleInitD4; object arrays allocate per slot (SR-034).
        private void IFVG_ModuleInit()
        {
            int mx = ElsConstants.MAX_SYMBOLS;
            g_ifvg5SubArmed = new int[6];
            g_ifvg5FillBySub = new int[6];
            g_ifvg5RBySub = new double[6];
            g_ifvgReg = new RegimeBox[mx];
            for (int i = 0; i < mx; i++) g_ifvgReg[i] = new RegimeBox();
            g_ifvgSprHist = new double[mx, 64];
            g_ifvgSprHead = new int[mx];
            g_ifvgSprCount = new int[mx];
            g_ifvg5LearnW = new double[ElsConstants.IFVG_LBUCKETS];
            g_ifvg5LearnN = new int[ElsConstants.IFVG_LBUCKETS];
            g_ifvg5LearnSessW = new double[4];
            g_ifvg5LearnSessN = new int[4];
            g_ifvgSubMapZone = new int[ElsConstants.IFVG_SUBMAP_SLOTS];
            g_ifvgSubMapSub = new int[ElsConstants.IFVG_SUBMAP_SLOTS];
            g_ifvgLossUntil = new DateTime[mx];
            // (g_pos/g_posCount allocated by Ledger_ModuleInit — D5b owns the registry.)
        }

        // MQL5:11769. (IFVG_Clamp lives in ACDetectEngine.cs — shared.)
        private double IFVG_Lerp(double a, double b, double t)
        { return a + (b - a) * IFVG_Clamp(t, 0.0, 1.0); }

        // MQL5:11772.
        private double IFVG_SafeDiv(double a, double b, double fallback)
        { return (MqlMath.MathAbs(b) > 1e-12) ? (a / b) : fallback; }

        // MQL5:11776. Sigmoid maps unbounded evidence into 0..1 without cliff edges.
        private double IFVG_Sig(double x)
        { return 1.0 / (1.0 + MqlMath.MathExp(-IFVG_Clamp(x, -12.0, 12.0))); }

        // MQL5:11780. Bayesian-flavoured shrinkage: 3 fills must not beat 40.
        private double IFVG_ShrunkEdge(double wins, int n, int minN)
        {
            double priorW = (double)MqlMath.MathMax(2, minN);
            return (wins + 0.5 * priorW) / ((double)n + priorW);
        }

        // MQL5:11786. Exponential-decay accumulator (recent fills matter more).
        private double IFVG_DecayAccum(double prev, double add, int halfLife)
        {
            double lam = MqlMath.MathPow(0.5, 1.0 / (double)MqlMath.MathMax(2, halfLife));
            return prev * lam + add;
        }

        // MQL5:11792. Mean bar range over p closed bars ending AFTER bar i.
        private double IFVG_ATR(SymCtx S, int i, int period)
        {
            int p = (period > 1) ? period : 14;
            if (i < 0) return 0.0;
            double sum = 0.0; int n = 0;
            for (int k = i + 1; k <= i + p && k < S.m1.Count; k++)
            { sum += (S.m1[k].High - S.m1[k].Low); n++; }
            return (n > 0) ? sum / (double)n : 0.0;
        }

        // MQL5:11802.
        private double IFVG_CandleATR(SymCtx S)
        { return IFVG_ATR(S, 1, InpATRPeriod); }

        // MQL5:11600. Host adapter: the EA's own SymClassOf already resolves the
        // family (substring, broker-suffix tolerant). The profiles layer only
        // adds the FX major/cross split on top of it.
        private ENUM_IFVG_CLASS IFVG_ClassOf(string sym)
        {
            string s = sym.ToUpperInvariant();
            // synthetics BEFORE indices: "Volatility 75 Index" contains "INDEX"
            if (s.Contains("VOLATILITY") || s.Contains("BOOM") ||
                s.Contains("CRASH") || s.Contains("STEP") ||
                s.Contains("JUMP") || s.Contains("RANGE BREAK") ||
                s.Contains("DRILL") || s.Contains("SYNTH") ||
                s.Contains("V10") || s.Contains("V25") ||
                s.Contains("V50") || s.Contains("V75") ||
                s.Contains("V100"))
                return ENUM_IFVG_CLASS.IFC_SYNTH;
            if (s.Contains("BTC") || s.Contains("ETH") ||
                s.Contains("XRP") || s.Contains("LTC") ||
                s.Contains("SOL") || s.Contains("CRYPTO"))
                return ENUM_IFVG_CLASS.IFC_CRYPTO;
            if (s.Contains("XAU") || s.Contains("GOLD") ||
                s.Contains("XAG") || s.Contains("SILVER") ||
                s.Contains("XPT") || s.Contains("XPD"))
                return ENUM_IFVG_CLASS.IFC_METAL;
            if (s.Contains("US30") || s.Contains("DJ30") ||
                s.Contains("NAS") || s.Contains("US100") ||
                s.Contains("SPX") || s.Contains("US500") ||
                s.Contains("GER") || s.Contains("DAX") ||
                s.Contains("UK100") || s.Contains("FTSE") ||
                s.Contains("JP225") || s.Contains("NIKKEI") ||
                s.Contains("HK50") || s.Contains("AUS200") ||
                s.Contains("INDEX"))
                return ENUM_IFVG_CLASS.IFC_INDEX;
            // FX: 6 letters (optional broker suffix), USD on either side = major
            string @base = s;
            int cut = @base.IndexOf('.');
            if (cut > 0) @base = @base.Substring(0, cut);
            while (@base.Length > 6)
            {
                char ch = @base[@base.Length - 1];
                if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z') || ch == '_')
                    @base = @base.Substring(0, @base.Length - 1);
                else break;
            }
            if (@base.Length == 6)
            {
                string q = @base.Substring(3, 3);
                string b2 = @base.Substring(0, 3);
                bool bMajor = (b2 == "EUR" || b2 == "GBP" || b2 == "USD" || b2 == "JPY" ||
                               b2 == "CHF" || b2 == "AUD" || b2 == "NZD" || b2 == "CAD");
                bool qMajor = (q == "USD" || q == "JPY" || q == "CHF" || q == "CAD" ||
                               q == "AUD" || q == "NZD");
                if (bMajor && qMajor && (b2 == "USD" || q == "USD")) return ENUM_IFVG_CLASS.IFC_FX_MAJOR;
                if (bMajor && qMajor) return ENUM_IFVG_CLASS.IFC_FX_CROSS;
            }
            return ENUM_IFVG_CLASS.IFC_OTHER;
        }

        // MQL5:11668. The profiles. Read them as "how this class misbehaves".
        private IFVGProfile IFVG_ProfileFor(string sym)
        {
            IFVGProfile p = new IFVGProfile();
            p.cls = IFVG_ClassOf(sym);
            switch (p.cls)
            {
                case ENUM_IFVG_CLASS.IFC_FX_MAJOR:
                    p.sprCeilX = 1.00; p.sizeX = 1.00; p.armZX = 1.00; p.minQX = 1.00;
                    p.slBufX = 1.00; p.trapMult = 1.00; p.expiryX = 1.00; p.tpR = 1.6;
                    break;
                case ENUM_IFVG_CLASS.IFC_FX_CROSS:
                    p.sprCeilX = 1.35; p.sizeX = 0.85; p.armZX = 1.10; p.minQX = 1.05;
                    p.slBufX = 1.15; p.trapMult = 1.05; p.expiryX = 1.15; p.tpR = 1.8;
                    break;
                case ENUM_IFVG_CLASS.IFC_METAL:
                    p.sprCeilX = 1.25; p.sizeX = 0.90; p.armZX = 1.20; p.minQX = 1.10;
                    p.slBufX = 1.30; p.trapMult = 1.35; p.expiryX = 0.90; p.tpR = 2.0;
                    break;
                case ENUM_IFVG_CLASS.IFC_INDEX:
                    p.sprCeilX = 1.40; p.sizeX = 0.85; p.armZX = 1.15; p.minQX = 1.10;
                    p.slBufX = 1.25; p.trapMult = 1.20; p.expiryX = 0.85; p.tpR = 2.2;
                    break;
                case ENUM_IFVG_CLASS.IFC_SYNTH:
                    p.sprCeilX = 2.60; p.sizeX = 0.65; p.armZX = 1.35; p.minQX = 1.15;
                    p.slBufX = 1.50; p.trapMult = 1.60; p.expiryX = 1.20; p.tpR = 1.4;
                    break;
                case ENUM_IFVG_CLASS.IFC_CRYPTO:
                    p.sprCeilX = 1.80; p.sizeX = 0.70; p.armZX = 1.30; p.minQX = 1.15;
                    p.slBufX = 1.45; p.trapMult = 1.45; p.expiryX = 1.10; p.tpR = 2.0;
                    break;
                default:   // IFC_OTHER
                    p.sprCeilX = 1.30; p.sizeX = 0.75; p.armZX = 1.20; p.minQX = 1.10;
                    p.slBufX = 1.30; p.trapMult = 1.25; p.expiryX = 1.00; p.tpR = 1.6;
                    break;
            }
            return p;
        }

        // MQL5:11702.
        private string IFVG_ClassName(int c)
        {
            switch (c)
            {
                case (int)ENUM_IFVG_CLASS.IFC_FX_MAJOR: return "FX-MAJ";
                case (int)ENUM_IFVG_CLASS.IFC_FX_CROSS: return "FX-X";
                case (int)ENUM_IFVG_CLASS.IFC_METAL: return "METAL";
                case (int)ENUM_IFVG_CLASS.IFC_INDEX: return "INDEX";
                case (int)ENUM_IFVG_CLASS.IFC_SYNTH: return "SYNTH";
                case (int)ENUM_IFVG_CLASS.IFC_CRYPTO: return "CRYPTO";
            }
            return "OTHER";
        }

        // MQL5:11720. Advisory: the session window in which this class actually
        // pays. For the entry-regime filter, NOT a hard gate. Returns 0..1.
        private double IFVG_SessionQuality(SymCtx S, int hour)
        {
            IFVGProfile p = IFVG_ProfileFor(S.sym);
            switch (p.cls)
            {
                case ENUM_IFVG_CLASS.IFC_FX_MAJOR:
                case ENUM_IFVG_CLASS.IFC_FX_CROSS:
                    if (hour >= 7 && hour < 11) return 1.00;   // London open
                    if (hour >= 12 && hour < 16) return 1.00;  // overlap
                    if (hour >= 16 && hour < 19) return 0.85;  // NY
                    if (hour >= 11 && hour < 12) return 0.80;
                    if (hour >= 19 && hour < 22) return 0.55;
                    return 0.35;                                // Asia dead zone
                case ENUM_IFVG_CLASS.IFC_METAL:
                    if (hour >= 12 && hour < 17) return 1.00;
                    if (hour >= 7 && hour < 12) return 0.85;
                    if (hour >= 17 && hour < 20) return 0.70;
                    return 0.45;
                case ENUM_IFVG_CLASS.IFC_INDEX:
                    if (hour >= 13 && hour < 16) return 1.00;  // cash open
                    if (hour >= 16 && hour < 20) return 0.90;
                    return 0.30;                                // dead outside cash
                case ENUM_IFVG_CLASS.IFC_SYNTH:
                case ENUM_IFVG_CLASS.IFC_CRYPTO:
                    return 0.80;                                // 24/7: flat quality
                default:
                    return 0.60;
            }
        }

        // MQL5:11754-11760. The seven profile hooks (always armed: the
        // monolithic host has no include boundary).
        private double IFVG_PfSprCeilX(SymCtx S) { return IFVG_ProfileFor(S.sym).sprCeilX; }
        private double IFVG_PfSizeX(SymCtx S) { return IFVG_ProfileFor(S.sym).sizeX; }
        private double IFVG_PfSlBufX(SymCtx S) { return IFVG_ProfileFor(S.sym).slBufX; }
        private double IFVG_PfTrapX(SymCtx S) { return IFVG_ProfileFor(S.sym).trapMult; }
        private double IFVG_PfMinQX(SymCtx S) { return IFVG_ProfileFor(S.sym).minQX; }
        private double IFVG_PfExpiryX(SymCtx S) { return IFVG_ProfileFor(S.sym).expiryX; }
        private string IFVG_PfName(SymCtx S) { return IFVG_ClassName((int)IFVG_ProfileFor(S.sym).cls); }

        // MQL5:11810. Premium/discount with the v5 dead-band: the exact middle
        // of the range is where the worst reversals live.
        private bool AC_ifvgPDOK(SymCtx S, int dir, double entry)
        {
            if (entry <= 0.0) return false;
            double hi = S.m1[1].High, lo = S.m1[1].Low;
            for (int k = 2; k <= 60 && k < S.m1.Count; k++)
            {
                if (S.m1[k].High > hi) hi = S.m1[k].High;
                if (S.m1[k].Low < lo) lo = S.m1[k].Low;
            }
            if (hi <= lo) return false;
            double mid = 0.5 * (hi + lo);
            double band = 0.06 * (hi - lo);
            return (dir > 0) ? (entry < mid - band) : (entry > mid + band);
        }

        // MQL5:11826. Significance of the swept liquidity pool, 0..1.
        private double AC_ifvgPoolSig(SymCtx S, ulong pool_id)
        {
            if (pool_id == 0) return 0.0;
            int pk = LiquidityFindById(S, pool_id);
            if (pk < 0) return 0.25;
            double sig = 0.40;
            if (S.liq[pk].tier == ENUM_LIQ_TIER.LIQ_TIER_2_SESSION) sig = 0.75;
            if (S.liq[pk].tier == ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL) sig = 1.00;
            ENUM_LIQ_KIND kk = S.liq[pk].kind;
            if (kk == ENUM_LIQ_KIND.LIQ_KIND_PDH || kk == ENUM_LIQ_KIND.LIQ_KIND_PDL ||
                kk == ENUM_LIQ_KIND.LIQ_KIND_PWH || kk == ENUM_LIQ_KIND.LIQ_KIND_PWL)
                sig = 1.00;
            else if (kk == ENUM_LIQ_KIND.LIQ_KIND_ASIA_H || kk == ENUM_LIQ_KIND.LIQ_KIND_ASIA_L ||
                     kk == ENUM_LIQ_KIND.LIQ_KIND_EQH || kk == ENUM_LIQ_KIND.LIQ_KIND_EQL)
                sig = MqlMath.MathMax(sig, 0.75);
            return IFVG_Clamp(sig, 0.0, 1.0);
        }

        // MQL5:11843. HTF-FVG confluence (the "sandwich"): unchanged semantics.
        private bool SMC15_HTFFVGConfl(SymCtx S, double zLo, double zHi, int dir)
        {
            if (!InpSMC15_Enable || dir == 0) return false;
            int si = SMC15_StateIndex(S.sym);
            if (si < 0 || SMC15_states[si].fvgCount <= 0) return false;
            double tol = SMC15_states[si].atrTF * InpIFVGHTFFVGTolATR;
            if (tol <= 0.0) tol = 4.0 * CandATR(S);
            for (int k = 0; k < SMC15_states[si].fvgCount; k++)
            {
                if (SMC15_states[si].fvgDir[k] != dir) continue;
                if (SMC15_states[si].fvgHi[k] <= SMC15_states[si].fvgLo[k]) continue;
                if ((zHi + tol >= SMC15_states[si].fvgLo[k]) && (zLo - tol <= SMC15_states[si].fvgHi[k]))
                    return true;
            }
            return false;
        }

        // MQL5:11882. Learned-edge floor bump: v5 blends the per-route edge
        // with the per-SUBTYPE macro floor, bounded by InpIFVGAdaptFloor.
        private double AC_ifvgFloorBump(SymCtx S, int arch, int route)
        {
            if (InpIFVGAdaptFloor <= 0.0) return 0.0;
            double edge = AC_LearnedRoute(S, arch, route);
            return InpIFVGAdaptFloor * IFVG_Clamp((0.5 - edge) / 0.5, 0.0, 1.0);
        }

        // MQL5:11893. Kaufman efficiency ratio over n bars ending at i.
        private double IFVG_Efficiency(SymCtx S, int i, int n)
        {
            if (i < 1) return 0.0;
            int bars = (int)MqlMath.MathMin(n, i);
            double hi = -1e18, lo = 1e18, path = 0.0;
            for (int k = i; k < i + bars && k < S.m1.Count; k++)
            {
                if (S.m1[k].High > hi) hi = S.m1[k].High;
                if (S.m1[k].Low < lo) lo = S.m1[k].Low;
                if (k + 1 < S.m1.Count) path += MqlMath.MathAbs(S.m1[k].Close - S.m1[k + 1].Close);
            }
            if (hi <= lo || path <= 0.0) return 0.0;
            return IFVG_Clamp((hi - lo) / path, 0.0, 1.0);
        }

        // MQL5:11911. Wick asymmetry: the cheapest honest read on hidden pressure.
        private double IFVG_WickBias(SymCtx S, int i, int n)
        {
            double up = 0.0, dn = 0.0;
            for (int k = i; k < i + n && k < S.m1.Count; k++)
            {
                double rng = S.m1[k].High - S.m1[k].Low;
                if (rng <= 0.0) continue;
                double bodyHi = MqlMath.MathMax(S.m1[k].Open, S.m1[k].Close);
                double bodyLo = MqlMath.MathMin(S.m1[k].Open, S.m1[k].Close);
                up += IFVG_Clamp((S.m1[k].High - bodyHi) / rng, 0.0, 1.0);
                dn += IFVG_Clamp((bodyLo - S.m1[k].Low) / rng, 0.0, 1.0);
            }
            double tot = up + dn;
            return (tot > 0.0) ? IFVG_Clamp((up - dn) / tot, -1.0, 1.0) : 0.0;
        }

        // MQL5:11927.
        private int IFVG_SessionBucket(DateTime t)
        {
            int h = t.Hour;
            if (h >= 0 && h < 7) return 0;    // Asia
            if (h >= 7 && h < 12) return 1;   // London
            if (h >= 12 && h < 16) return 2;  // Overlap
            if (h >= 16 && h < 21) return 3;  // NY
            return 0;                          // late NY folds into Asia character
        }

        // MQL5:11937.
        private ENUM_IFVG_FEED IFVG_ClassifyFeed(SymCtx S)
        {
            if (!InpIFVGFeedDoctor) return ENUM_IFVG_FEED.IFVG_FEED_CLEAN;
            double atr = IFVG_ATR(S, 1, InpATRPeriod);
            if (atr <= 0.0) return ENUM_IFVG_FEED.IFVG_FEED_NA;
            double spr = IFVG_SafeDiv(S.tick.Ask - S.tick.Bid, atr, 1.0);
            double wb = MqlMath.MathAbs(IFVG_WickBias(S, 1, 30));
            if (spr > 0.60) return ENUM_IFVG_FEED.IFVG_FEED_BROKEN;
            if (spr > InpIFVGSynthSprATR * 1.6 && wb > 0.30) return ENUM_IFVG_FEED.IFVG_FEED_BROKEN;
            if (spr > InpIFVGSynthSprATR && wb > 0.22) return ENUM_IFVG_FEED.IFVG_FEED_SYNTH;
            return ENUM_IFVG_FEED.IFVG_FEED_CLEAN;
        }

        // MQL5:11951.
        private double IFVG_SpreadPercentile(int si, double sprATR)
        {
            int cnt = (int)MqlMath.MathMin(g_ifvgSprCount[si], 64);
            if (cnt < 8) return 50.0;
            int below = 0;
            for (int k = 0; k < cnt; k++)
                if (g_ifvgSprHist[si, k] < sprATR) below++;
            return 100.0 * (double)below / (double)cnt;
        }

        // MQL5:11961.
        private void IFVG_PushSpread(int si, double sprATR)
        {
            int h = g_ifvgSprHead[si];
            g_ifvgSprHist[si, h] = sprATR;
            g_ifvgSprHead[si] = (h + 1) % 64;
            if (g_ifvgSprCount[si] < 64) g_ifvgSprCount[si]++;
        }

        // MQL5:11971. Portfolio heat from the host book state
        // (consecutive-loss ladder + day R are the EA's own circuit breakers);
        // neutral when unavailable.
        private double IFVG_PortfolioHeat(SymCtx S)
        {
            if (g_consecLosses >= InpConsecL2V60) return 0.90;
            if (g_consecLosses >= InpConsecL1V60) return 0.70;
            if (InpDayLossCapRV66 < 0.0 && g_daySumRV66 <= InpDayLossCapRV66 * 0.5) return 0.85;
            double dayUse = 0.0;
            if (InpDayLossCapRV66 < 0.0)
                dayUse = IFVG_Clamp(g_daySumRV66 / InpDayLossCapRV66, 0.0, 1.0);
            return IFVG_Clamp(MqlMath.MathMax((double)g_consecLosses / (double)MqlMath.MathMax(1, InpConsecL2V60), dayUse), 0.0, 1.0);
        }

        // MQL5:11982.
        private bool IFVG_PortfolioBleeding(SymCtx S)
        {
            return (IFVG_PortfolioHeat(S) > 0.80);
        }

        // MQL5:11987. Seam declared in BarPassEngine.cs (partial void, no modifier).
        partial void IFVG_UpdateRegime(SymCtx S, int i)
        {
            int si = S.selfIdx;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return;
            RegimeBox b = new RegimeBox();
            double atr = IFVG_ATR(S, i, InpATRPeriod);
            double spr = S.tick.Ask - S.tick.Bid;
            if (atr <= 0.0 || spr < 0.0) return;              // leave last known box
            b.atr = atr;
            b.spreadATR = IFVG_SafeDiv(spr, atr, 1.0);
            if (b.spreadATR > 0.0) IFVG_PushSpread(si, b.spreadATR);
            b.spreadPct = IFVG_SpreadPercentile(si, b.spreadATR);
            b.econStress = (b.spreadATR > InpIFVGStressSprATR);
            b.invEff = IFVG_Efficiency(S, i, 20);
            b.er20 = b.invEff;
            b.wickBias = IFVG_WickBias(S, i, 30);
            b.feed = IFVG_ClassifyFeed(S);
            b.session = IFVG_SessionBucket(S.m1[i].Time);
            b.inKZ = SMC15_InKillZone();
            // ATR percentile inside the symbol's own 240-bar history.
            double sum = 0.0; int n = 0;
            for (int k = i + 1; k <= i + 240 && k < S.m1.Count; k++)
            { sum += (S.m1[k].High - S.m1[k].Low); n++; }
            double refATR = (n > 0) ? sum / (double)n : atr;
            b.atrPct = 100.0 * IFVG_Clamp(IFVG_SafeDiv(atr, MqlMath.MathMax(refATR, 1e-9), 1.0) / 1.8, 0.0, 1.0);
            b.rangeATR = IFVG_SafeDiv(MqlMath.MathAbs(S.m1[i].High - S.m1[i].Low), atr, 0.0);
            // HTF bias: the host's own M15 EMA model (htfBias/htfStrength).
            b.htfBias = (int)S.htfBias;
            b.trendScoreM15 = IFVG_Clamp(S.htfStrength / 3.0, 0.0, 1.0);
            if ((int)b.htfBias == 0) b.trendScoreM15 *= 0.5;
            b.portBleed = IFVG_PortfolioBleeding(S);
            b.portHeat = IFVG_PortfolioHeat(S);
            b.stamp = S.m1[i].Time;
            g_ifvgReg[si] = b;
            if (b.feed == ENUM_IFVG_FEED.IFVG_FEED_BROKEN || b.feed == ENUM_IFVG_FEED.IFVG_FEED_SYNTH) g_ifvg5FeedBad = 1;
        }

        // MQL5:12040. Move anatomy: the measurement everything reasons from.
        private IfvgMove IFVG_AnalyzeMove(SymCtx S, int i, int dir, double atr,
                                          double zLo, double zHi)
        {
            IfvgMove m = new IfvgMove();
            if (atr <= 0.0 || i < 1) return m;
            double rng = S.m1[i].High - S.m1[i].Low;
            double body = MqlMath.MathAbs(S.m1[i].Close - S.m1[i].Open);
            m.bodyR = IFVG_SafeDiv(body, rng, 0.0);
            m.rangeATR = IFVG_SafeDiv(rng, atr, 0.0);
            m.bodyATR = IFVG_SafeDiv(body, atr, 0.0);
            m.util = (dir > 0) ? IFVG_SafeDiv(S.m1[i].Close - S.m1[i].Low, rng, 0.5)
                               : IFVG_SafeDiv(S.m1[i].High - S.m1[i].Close, rng, 0.5);
            m.util = IFVG_Clamp(m.util, 0.0, 1.0);
            // Absorption = the bar TRAVELLED but did not HOLD. Body dominance is
            // primary (a 1.5xATR bar with a 5% body is somebody's exit liquidity).
            m.absorb = IFVG_Clamp(0.65 * (1.0 - m.bodyR) + 0.35 * (1.0 - m.util), 0.0, 1.0) *
                       IFVG_Clamp(m.rangeATR / 0.8, 0.0, 1.0);
            // pre-move drift: a single dominant print is a decision.
            int db = MqlMath.MathMax(1, InpIFVGImpDriftBars);
            double net = MqlMath.MathAbs(S.m1[i].Close - S.m1[MqlMath.MathMin(i + db, S.m1.Count - 1)].Open);
            m.preDriftATR = IFVG_SafeDiv(net, atr, 0.0);
            m.driftBars = 1;
            for (int k = i; k < i + db && k < S.m1.Count - 1; k++)
            {
                double r2 = S.m1[k].High - S.m1[k].Low;
                if (r2 > 0.0 && MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open) / r2 < 0.35) m.driftBars++;
            }
            // POLARITY: dir > 0 = bullish inversion, break UP through zHi, the
            // raid that can trap us is the UPPER wick beyond zHi (not the lower).
            if (dir > 0)
                m.wickATR = IFVG_SafeDiv(MqlMath.MathMax(0.0, S.m1[i].High - zHi), atr, 0.0);
            else
                m.wickATR = IFVG_SafeDiv(MqlMath.MathMax(0.0, zLo - S.m1[i].Low), atr, 0.0);
            double span = MqlMath.MathMax(zHi - zLo, atr * 0.05);
            m.needleFrac = IFVG_Clamp(m.wickATR * atr / span, 0.0, 3.0);
            // volume z-score, degrading to range z when the feed has no volume
            {
                double s = 0.0, s2 = 0.0; int nn = 0;
                for (int k = i + 1; k <= i + 30 && k < S.m1.Count; k++)
                {
                    double v = (double)S.m1[k].TickVolume;
                    if (v <= 0.0) v = S.m1[k].High - S.m1[k].Low;
                    s += v; s2 += v * v; nn++;
                }
                if (nn > 4)
                {
                    double mu = s / nn;
                    double sd = MqlMath.MathSqrt(MqlMath.MathMax(s2 / nn - mu * mu, 1e-9));
                    double v = (double)S.m1[i].TickVolume;
                    if (v <= 0.0) v = rng;
                    m.volZ = IFVG_Clamp((v - mu) / sd, -4.0, 4.0);
                }
            }
            return m;
        }

        // MQL5:12100. 6a. qInversion: was the close-through a DECISION or an accident?
        private double IFVG_QInversion(IfvgMove m, RegimeBox b)
        {
            double sBody = IFVG_Sig((m.bodyR - 0.55) * 6.0);              // body dominance
            double sUtil = IFVG_Sig((m.util - 0.62) * 6.0);               // close quality
            double sSize = IFVG_Sig((m.bodyATR - 0.55) * 2.6);            // BODY size, never range
            double sVol = IFVG_Sig((m.volZ - 0.10) * 1.6);               // participation
            double sDrift = IFVG_Sig((1.15 - m.preDriftATR) * 1.4 +
                                     (6.0 - (double)m.driftBars) * 0.22); // single-print bonus
            double s = 0.34 * sBody + 0.21 * sUtil + 0.20 * sSize +
                       0.13 * sVol + 0.12 * sDrift;
            // A close-through with no BODY is not a decision: multiplicative
            // prerequisite, not a term in a sum.
            s *= IFVG_Lerp(0.55, 1.0, IFVG_Clamp(m.bodyR / 0.55, 0.0, 1.0));
            // In a chop regime the same numbers mean less.
            double dis = IFVG_Lerp(0.72, 1.0, b.invEff);
            return IFVG_Clamp(s * dis, 0.0, 1.0);
        }

        // MQL5:12119. 6b. qLocation: was this where reversals are EXPECTED?
        private double IFVG_QLocation(SymCtx S, int ri, RegimeBox b, out bool htfConfl,
                                      out double poolSig)
        {
            poolSig = AC_ifvgPoolSig(S, S.ifvgs[ri].pool_id);
            htfConfl = SMC15_HTFFVGConfl(S, S.ifvgs[ri].z_low, S.ifvgs[ri].z_high, S.ifvgs[ri].dir);
            double mid = 0.5 * (S.ifvgs[ri].z_low + S.ifvgs[ri].z_high);
            bool pdOK = AC_ifvgPDOK(S, S.ifvgs[ri].dir, mid);
            double s = 0.42 * poolSig
                     + 0.30 * (htfConfl ? 1.0 : 0.0)
                     + 0.16 * (pdOK ? 1.0 : 0.0)
                     + 0.12 * IFVG_Clamp(1.0 - IFVG_SafeDiv((double)AgeBars(S.ifvgs[ri].t_inversion, TimeCurrent()),
                                                            (double)MqlMath.MathMax(1, InpIFVGMaxAgeBars), 1.0), 0.0, 1.0);
            double dis = IFVG_Lerp(0.85, 1.0, b.trendScoreM15);
            return IFVG_Clamp(s * dis, 0.0, 1.0);
        }

        // MQL5:12136. 6c. qReaction: is the retest being DEFENDED?
        private double IFVG_QReaction(SymCtx S, int ri, int i, double atr)
        {
            double holdRatio = IFVG_Clamp(IFVG_SafeDiv((double)S.ifvgs[ri].holdBars,
                                                       (double)MqlMath.MathMax(1, S.ifvgs[ri].retestBars), 0.0), 0.0, 1.0);
            double penQ = IFVG_Clamp(1.0 - IFVG_SafeDiv(S.ifvgs[ri].retestPen,
                          IFVG_Clamp(InpIFVGRetMaxPenPct / 100.0, 0.1, 1.0), 1.0), 0.0, 1.0);
            double rej = 0.0;
            if (S.ifvgs[ri].dir > 0)
                rej = IFVG_Clamp(IFVG_SafeDiv(S.m1[i].Close - S.m1[i].Low,
                          MqlMath.MathMax(S.m1[i].High - S.m1[i].Low, 1e-9), 0.5), 0.0, 1.0);
            else
                rej = IFVG_Clamp(IFVG_SafeDiv(S.m1[i].High - S.m1[i].Close,
                          MqlMath.MathMax(S.m1[i].High - S.m1[i].Low, 1e-9), 0.5), 0.0, 1.0);
            double s = 0.36 * holdRatio + 0.30 * penQ + 0.22 * rej + 0.12 * 1.0;
            double latePen = IFVG_Clamp(IFVG_SafeDiv(S.ifvgs[ri].rMax, MqlMath.MathMax(0.1, InpIFVGLateR), 0.0), 0.0, 1.0);
            s *= IFVG_Lerp(1.0, 0.62, latePen);
            return IFVG_Clamp(s, 0.0, 1.0);
        }

        // MQL5:12159. Trap detector: the fake-out hunter. (dir kept for
        // signature fidelity; the MQL5 body reasons from m/b only.)
        private ENUM_IFVG_TRAP IFVG_DetectTrap(SymCtx S, IfvgMove m, RegimeBox b,
                                               int dir, out double score)
        {
            score = 0.0;
            if (!InpIFVGTrapEnable) return ENUM_IFVG_TRAP.IFVG_TRAP_NONE;
            double trapX = IFVG_PfTrapX(S);   // [P-R3] synthetics print phantom raids: scale up
            // ORDER IS DELIBERATE: absorption is the MOST specific label and it
            // can co-occur with every other signature, so it is tested first.
            // 1. ABSORPTION: travelled far, held almost none.
            if (m.absorb > InpIFVGAbsorbVeto && m.rangeATR > 0.9 * trapX && m.bodyR < 0.20)
            {
                score = IFVG_Clamp(m.absorb + 0.10 * IFVG_Clamp(m.volZ / 2.0, 0.0, 1.0), 0.0, 1.0);
                if (score >= InpIFVGTrapMinScore) return ENUM_IFVG_TRAP.IFVG_TRAP_ABSORB;
            }
            // 2. NEEDLE: raided beyond the edge, body came back.
            if (m.wickATR > InpIFVGTrapWickMult * 0.25 * trapX &&
                m.util < 0.55 && m.bodyR < 0.55 &&
                m.wickATR >= 1.5 * MqlMath.MathMax(m.bodyATR, 0.01))
            {
                score = IFVG_Clamp(0.52 + 0.28 * IFVG_Clamp(m.wickATR / (InpIFVGTrapWickMult * 2.0), 0.0, 1.0)
                                        + 0.20 * IFVG_Clamp(m.volZ / 2.0, 0.0, 1.0), 0.0, 1.0);
                if (score >= InpIFVGTrapMinScore) return ENUM_IFVG_TRAP.IFVG_TRAP_NEEDLE;
            }
            // 3. DRIFT: many small bodies, low efficiency.
            if (m.driftBars >= 2 && m.bodyR < 0.45 && b.invEff < 0.35)
            {
                score = IFVG_Clamp(0.56 + 0.24 * (1.0 - b.invEff) +
                                   0.20 * IFVG_Clamp((double)(m.driftBars - 2) / 4.0, 0.0, 1.0), 0.0, 1.0);
                if (score >= InpIFVGTrapMinScore) return ENUM_IFVG_TRAP.IFVG_TRAP_DRIFT;
            }
            // 4. EXHAUSTION: the move already spent its range.
            if (m.preDriftATR > 2.2 && m.rangeATR < 0.9)
            {
                score = IFVG_Clamp(0.56 + 0.34 * IFVG_Clamp((m.preDriftATR - 2.2) / 2.0, 0.0, 1.0), 0.0, 1.0);
                if (score >= InpIFVGTrapMinScore) return ENUM_IFVG_TRAP.IFVG_TRAP_EXHAUST;
            }
            // 5. CHOP: two-way traffic. Not a single bar, a tape.
            if (b.invEff < 0.18 && m.bodyR < 0.40)
            {
                score = IFVG_Clamp(0.56 + 0.34 * IFVG_Clamp((0.18 - b.invEff) / 0.18, 0.0, 1.0), 0.0, 1.0);
                if (score >= InpIFVGTrapMinScore) return ENUM_IFVG_TRAP.IFVG_TRAP_CHOP;
            }
            return ENUM_IFVG_TRAP.IFVG_TRAP_NONE;
        }

        // MQL5:12206.
        private string IFVG_TrapName(int t)
        {
            switch (t)
            {
                case (int)ENUM_IFVG_TRAP.IFVG_TRAP_NEEDLE: return "NEEDLE";
                case (int)ENUM_IFVG_TRAP.IFVG_TRAP_ABSORB: return "ABSORB";
                case (int)ENUM_IFVG_TRAP.IFVG_TRAP_DRIFT: return "DRIFT";
                case (int)ENUM_IFVG_TRAP.IFVG_TRAP_EXHAUST: return "EXHAUST";
                case (int)ENUM_IFVG_TRAP.IFVG_TRAP_CHOP: return "CHOP";
                case (int)ENUM_IFVG_TRAP.IFVG_TRAP_SQUEEZE: return "SQUEEZE";
            }
            return "-";
        }

        // MQL5:12220.
        private string IFVG_SubName(int s)
        {
            switch (s)
            {
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_SWEEP_REVERSAL: return "SWEEPREV";
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_HTF_SANDWICH: return "HTFSAND";
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TREND_CONT: return "TRENDCONT";
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_RANGE_FADE: return "RANGEFADE";
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TRAP_FADE: return "TRAPFADE";
            }
            return "MINOR";
        }

        // MQL5:12234.
        private int IFVG_FindByParent(SymCtx S, int parent_id)
        {
            for (int k = 0; k < S.ifvgCount; k++)
                if (S.ifvgs[k].parent_zone_id == parent_id) return k;
            return -1;
        }

        // Value-copy: IFVGRecord is a C# class (reference); the MQL5 struct
        // copies on assignment, so the registry shift + insert copy field by
        // field. All 49 fields are value types (no heap fields).
        private void IFVG_CopyRec(IFVGRecord dst, IFVGRecord src)
        {
            dst.id = src.id; dst.parent_zone_id = src.parent_zone_id; dst.dir = src.dir;
            dst.z_low = src.z_low; dst.z_high = src.z_high;
            dst.t_inversion = src.t_inversion; dst.expiry = src.expiry; dst.state = src.state;
            dst.closeATR = src.closeATR; dst.invATR = src.invATR; dst.impulse = src.impulse;
            dst.inv_low = src.inv_low; dst.inv_high = src.inv_high;
            dst.parentQ = src.parentQ; dst.parent_kind = src.parent_kind;
            dst.retestPen = src.retestPen; dst.retestBars = src.retestBars; dst.holdBars = src.holdBars;
            dst.t_retest = src.t_retest; dst.retestExtreme = src.retestExtreme;
            dst.reactScore = src.reactScore; dst.conf = src.conf; dst.route_done = src.route_done;
            dst.traded = src.traded;
            dst.disp_id = src.disp_id; dst.sweep_id = src.sweep_id; dst.pool_id = src.pool_id;
            dst.qInversion = src.qInversion; dst.qLocation = src.qLocation;
            dst.qReaction = src.qReaction; dst.qComposite = src.qComposite;
            dst.trap = src.trap; dst.trapScore = src.trapScore; dst.subtype = src.subtype;
            dst.rMax = src.rMax; dst.volZ = src.volZ; dst.preDriftATR = src.preDriftATR;
            dst.gapATR = src.gapATR; dst.dispRatio = src.dispRatio;
            dst.tTrapBar = src.tTrapBar; dst.trapCount = src.trapCount;
            dst.failedBreakouts = src.failedBreakouts; dst.reclaimBars = src.reclaimBars;
            dst.affirmBars = src.affirmBars; dst.stabilityBars = src.stabilityBars;
            dst.barsLive = src.barsLive; dst.barsLiveStamp = src.barsLiveStamp;
            dst.flips = src.flips; dst.sizeX = src.sizeX; dst.exitMode = src.exitMode;
            dst.entryRef = src.entryRef; dst.slRef = src.slRef; dst.tpRef = src.tpRef;
        }

        // MQL5:12241. Eviction prefers the WORST record, not merely the oldest
        // terminal one.
        private void IFVG_Add(SymCtx S, IFVGRecord r)
        {
            int cap = (int)IFVG_Clamp((double)InpIFVGMaxRecords, 4.0, (double)ElsConstants.IFVG_MAX);
            while (S.ifvgCount >= cap)
            {
                int victim = -1;
                double worst = 1e9;
                for (int k = 0; k < S.ifvgCount; k++)
                {
                    bool terminal = (S.ifvgs[k].state == IFVG_ST_CONSUMED ||
                                     S.ifvgs[k].state == IFVG_ST_INVALID ||
                                     S.ifvgs[k].state == IFVG_ST_EXPIRED);
                    double cost = terminal ? -1.0 : (100.0 - S.ifvgs[k].qComposite * 100.0
                                                           + (double)S.ifvgs[k].route_done);
                    if (cost < worst) { worst = cost; victim = k; }
                }
                if (victim < 0) victim = 0;
                for (int k = victim; k < S.ifvgCount - 1; k++) IFVG_CopyRec(S.ifvgs[k], S.ifvgs[k + 1]);
                S.ifvgCount--;
            }
            r.id = ++S.ifvgIdNext;
            IFVG_CopyRec(S.ifvgs[S.ifvgCount], r);
            S.ifvgCount++;
        }

        // MQL5:12269. Seam declared in ZoneEngine.cs (partial void, no modifier).
        partial void IFVG_OnParentInvalidated(SymCtx S, int k, DateTime bt, int i)
        {
            if (!InpEnableIFVG) return;
            if (k < 0 || k >= S.zoneCount) return;
            if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_FVG) return;
            if (IFVG_FindByParent(S, S.zones[k].id) >= 0) return;
            int age = AgeBars(S.zones[k].created, bt);
            if (age > InpIFVGMaxAgeBars) return;

            double atr = IFVG_ATR(S, i, InpATRPeriod);
            if (atr <= 0.0) return;
            RegimeBox b = g_ifvgReg[S.selfIdx];
            if (b.stamp <= Unix0) { IFVG_UpdateRegime(S, i); b = g_ifvgReg[S.selfIdx]; }

            int fdir = -S.zones[k].dir;
            double zLo = S.zones[k].z_low, zHi = S.zones[k].z_high;
            double through = (S.zones[k].dir < 0) ? (S.m1[i].Close - zHi) : (zLo - S.m1[i].Close);

            // cost gate at birth: never register an inversion the spread eats.
            // [P-R3] the ceiling is per-class: a synthetic's own spread budget is
            // 2.6x an FX major's (the profile layer), so the engine keeps working
            // on Boom/Crash instead of standing down permanently.
            if (b.spreadATR > InpIFVGMaxSpreadATR * IFVG_PfSprCeilX(S)) return;
            // the far-edge close must clear COST, not just a fraction of ATR.
            double needATR = MqlMath.MathMax(InpIFVGMinCloseATR, b.spreadATR * 1.6);
            if (through < needATR * atr) return;

            IfvgMove m = IFVG_AnalyzeMove(S, i, fdir, atr, zLo, zHi);

            IFVGRecord r = new IFVGRecord();
            r.parent_zone_id = S.zones[k].id;
            r.dir = fdir;
            r.z_low = zLo;
            r.z_high = zHi;
            r.t_inversion = bt;
            // Expiry adapts: fast clean print keeps a short leash, slow one
            // gets the time its own volatility says it needs.
            int expBars = InpIFVGExpiryBars;
            expBars = (int)MqlMath.MathRound(IFVG_Clamp((double)expBars *
                       IFVG_Lerp(1.35, 0.70, b.invEff) * IFVG_Lerp(0.95, 1.10, b.atrPct / 100.0) *
                       IFVG_PfExpiryX(S),
                       8.0, (double)(InpIFVGExpiryBars * 2)));
            r.expiry = bt.AddSeconds((double)expBars * ElsConstants.SECONDS_PER_M1);
            r.state = IFVG_ST_INVERTED;
            r.closeATR = through / atr;
            r.invATR = MqlMath.MathAbs(S.m1[i].Close - S.m1[i].Open) / atr;
            r.impulse = AC_ifvgImpulsive(S, i, atr, InpIFVGImpDriftBars);  // shared measure kept
            r.inv_low = S.m1[i].Low;
            r.inv_high = S.m1[i].High;
            r.parentQ = (S.zones[k].quality_score > 0.0) ? S.zones[k].quality_score : 0.5;
            r.parent_kind = S.zones[k].fvg_kind;
            r.volZ = m.volZ;
            r.preDriftATR = m.preDriftATR;
            r.gapATR = IFVG_SafeDiv(zHi - zLo, atr, 0.0);
            r.dispRatio = IFVG_SafeDiv(MqlMath.MathAbs(S.m1[i].Close - S.m1[i].Open), MqlMath.MathMax(zHi - zLo, 1e-9), 0.0);

            // ---- causal edges: exactly the v4.97 chain, unchanged -----------
            r.disp_id = 0; r.sweep_id = 0; r.pool_id = 0;
            int di = DisplacementFindIndex(S, bt, fdir);
            if (di >= 0)
            {
                r.disp_id = S.disps[di].disp_id;
                if (S.disps[di].assoc_sweep_id > 0) r.sweep_id = S.disps[di].assoc_sweep_id;
            }
            if (r.disp_id == 0 && S.zones[k].origin_disp_id > 0)
            {
                for (int dk = 0; dk < S.dispCount; dk++)
                    if (S.disps[dk].active && S.disps[dk].disp_id == S.zones[k].origin_disp_id)
                    {
                        r.disp_id = S.disps[dk].disp_id;
                        if (r.sweep_id == 0 && S.disps[dk].assoc_sweep_id > 0)
                            r.sweep_id = S.disps[dk].assoc_sweep_id;
                        break;
                    }
            }
            if (r.sweep_id > 0)
                for (int mk = 0; mk < S.swTrackCount; mk++)
                    if ((ulong)S.swTrack[mk].id == r.sweep_id)
                    { r.pool_id = S.swTrack[mk].pool_id; break; }

            // ---- v5 quality + trap state ------------------------------------
            r.qInversion = IFVG_QInversion(m, b);
            // (qLocation is re-derived lazily at arm time because pools retire)
            double qLoc0 = IFVG_Clamp(0.45 * AC_ifvgPoolSig(S, r.pool_id) + 0.55 * (r.parentQ), 0.0, 1.0);
            r.qLocation = qLoc0;
            r.qReaction = 0.0;
            r.qComposite = IFVG_Clamp(0.55 * r.qInversion + 0.45 * qLoc0, 0.0, 1.0);
            double trapSc = 0.0;
            r.trap = (int)IFVG_DetectTrap(S, m, b, fdir, out trapSc);
            r.trapScore = trapSc;
            if (r.trap != (int)ENUM_IFVG_TRAP.IFVG_TRAP_NONE) { r.tTrapBar = bt; r.trapCount = 1; g_ifvg5TrapSeen++; }

            IFVG_Add(S, r);
            g_ifvgN++;
            if (InpIFVGShadowOnly) g_ifvgShDet++;
            if (InpVerboseLogs)
                DiagLog(ElsConstants.DIAG_INFO, S.sym, MqlString.StringFormat(
                   "IFVG %s parent#%d [%s,%s] close=%.2fATR qI=%.2f qL=%.2f trap=%s eff=%.2f spr=%.3fATR%s",
                   (fdir > 0 ? "BULL" : "BEAR"), r.parent_zone_id,
                   PriceToStr(S, zLo), PriceToStr(S, zHi), r.closeATR,
                   r.qInversion, r.qLocation, IFVG_TrapName(r.trap),
                   b.invEff, b.spreadATR, (InpIFVGShadowOnly ? " (shadow)" : "")));
        }

        // MQL5:12376. Lifecycle (v5: excursion, failed-breakout, flips).
        // Seam declared in BarPassEngine.cs (partial void, no modifier).
        partial void IFVG_Update(SymCtx S, int i)
        {
            if (!InpEnableIFVG) return;
            if (S.ifvgCount <= 0) return;
            DateTime bt = S.m1[i].Time;
            RegimeBox b = g_ifvgReg[S.selfIdx];
            // The regime box must exist before the engine reads it; a box of
            // zeros says "everything is fine", which is a lie.
            if (b.stamp <= Unix0 || b.atr <= 0.0)
            {
                IFVG_UpdateRegime(S, i);
                b = g_ifvgReg[S.selfIdx];
                if (b.atr <= 0.0) b.atr = IFVG_ATR(S, i, InpATRPeriod);
                if (b.atr <= 0.0) return;
            }

            for (int k = 0; k < S.ifvgCount; k++)
            {
                if (S.ifvgs[k].state == IFVG_ST_CONSUMED || S.ifvgs[k].state == IFVG_ST_INVALID ||
                    S.ifvgs[k].state == IFVG_ST_EXPIRED) continue;
                if (bt <= S.ifvgs[k].t_inversion) continue;
                if (bt > S.ifvgs[k].expiry) { S.ifvgs[k].state = IFVG_ST_EXPIRED; continue; }
                S.ifvgs[k].stabilityBars++;

                // ---- excursion in R (the number that decides "is this late?")
                double atr = MqlMath.MathMax(b.atr, 1e-9);
                double buf = InpSLBufferATR * atr * IFVG_PfSlBufX(S);
                double sl = (S.ifvgs[k].dir > 0) ? MqlMath.MathMin(S.ifvgs[k].z_low, S.ifvgs[k].inv_low) - buf
                                                 : MqlMath.MathMax(S.ifvgs[k].z_high, S.ifvgs[k].inv_high) + buf;
                double risk = MqlMath.MathMax(MqlMath.MathAbs(S.m1[i].Close - sl), atr * 0.25);
                double fav = (S.ifvgs[k].dir > 0) ? (S.m1[i].High - S.ifvgs[k].z_high) : (S.ifvgs[k].z_low - S.m1[i].Low);
                double trvl = IFVG_Clamp(IFVG_SafeDiv(MqlMath.MathMax(0.0, fav), risk, 0.0), 0.0, 5.0);
                if (trvl > S.ifvgs[k].rMax) S.ifvgs[k].rMax = trvl;

                // ---- failed breakout hunter: poke beyond the near edge and close
                // back inside = the level rejected a second time (trap-fade fuel
                // and stop geometry material).
                bool pokeOutNear = (S.ifvgs[k].dir > 0) ? (S.m1[i].High > S.ifvgs[k].z_high) : (S.m1[i].Low < S.ifvgs[k].z_low);
                bool closedBack = (S.ifvgs[k].dir > 0) ? (S.m1[i].Close < S.ifvgs[k].z_high) : (S.m1[i].Close > S.ifvgs[k].z_low);
                if (pokeOutNear && closedBack && S.ifvgs[k].state != IFVG_ST_INVERTED)
                {
                    S.ifvgs[k].trapCount++;
                    S.ifvgs[k].tTrapBar = bt;
                    if (S.ifvgs[k].dir > 0)
                        S.ifvgs[k].retestExtreme = (S.ifvgs[k].retestExtreme > 0.0) ? MqlMath.MathMax(S.ifvgs[k].retestExtreme, S.m1[i].High)
                                                                                   : S.m1[i].High;
                    else
                        S.ifvgs[k].retestExtreme = (S.ifvgs[k].retestExtreme > 0.0) ? MqlMath.MathMin(S.ifvgs[k].retestExtreme, S.m1[i].Low)
                                                                                   : S.m1[i].Low;
                    S.ifvgs[k].reclaimBars++;
                }
                // ---- stabilization
                if (S.ifvgs[k].state == IFVG_ST_INVERTED)
                {
                    if (AgeBars(S.ifvgs[k].t_inversion, bt) >= MqlMath.MathMax(1, InpIFVGStabilizeBars))
                    {
                        S.ifvgs[k].state = IFVG_ST_ARMED;
                        if (InpIFVGProModel && InpIFVGRetraceFirst && !InpIFVGShadowOnly)
                        {
                            g_ifvgGateFast++;
                            if (InpVerboseLogs)
                                DiagLog(ElsConstants.DIAG_INFO, S.sym, MqlString.StringFormat(
                                   "IFVG FAST->SHADOW p#%d (retrace-first)", S.ifvgs[k].parent_zone_id));
                        }
                    }
                    continue;
                }
                // ---- hard premise death: close back through the OPPOSITE edge.
                if (S.ifvgs[k].dir > 0 && S.m1[i].Close < S.ifvgs[k].z_low) { S.ifvgs[k].state = IFVG_ST_INVALID; continue; }
                if (S.ifvgs[k].dir < 0 && S.m1[i].Close > S.ifvgs[k].z_high) { S.ifvgs[k].state = IFVG_ST_INVALID; continue; }

                // ---- v5 quality-break telemetry (teeth live in the supervisor)
                if (InpIFVGQRouter && S.ifvgs[k].state == IFVG_ST_RETEST)
                {
                    double qR = IFVG_QReaction(S, k, i, atr);
                    double qc = IFVG_Clamp(0.45 * S.ifvgs[k].qInversion + 0.30 * S.ifvgs[k].qLocation + 0.25 * qR, 0.0, 1.0);
                    S.ifvgs[k].qReaction = qR;
                    S.ifvgs[k].qComposite = qc;
                    if (qc < InpIFVGQBreak) g_ifvg5QBreakSeen++;
                }

                // ---- contact / retest handling
                bool contact = (S.m1[i].Low <= S.ifvgs[k].z_high && S.m1[i].High >= S.ifvgs[k].z_low);
                if (contact)
                {
                    double span = S.ifvgs[k].z_high - S.ifvgs[k].z_low;
                    if (span > 0.0)
                    {
                        double pen = (S.ifvgs[k].dir > 0) ? (S.ifvgs[k].z_high - S.m1[i].Low) / span
                                                          : (S.m1[i].High - S.ifvgs[k].z_low) / span;
                        S.ifvgs[k].retestPen = IFVG_Clamp(pen, 0.0, 1.0);
                    }
                    if (S.ifvgs[k].state == IFVG_ST_ARMED)
                    {
                        // PRIMARY retest flag: only the first touch may score.
                        S.ifvgs[k].flips++;
                        S.ifvgs[k].state = IFVG_ST_RETEST;
                        S.ifvgs[k].t_retest = bt;
                        S.ifvgs[k].retestBars = 0;
                        S.ifvgs[k].holdBars = 0;
                        S.ifvgs[k].retestExtreme = (S.ifvgs[k].dir > 0) ? S.m1[i].Low : S.m1[i].High;
                    }
                    S.ifvgs[k].retestBars++;
                    bool hold = (S.ifvgs[k].dir > 0) ? (S.m1[i].Close > S.ifvgs[k].z_high)
                                                     : (S.m1[i].Close < S.ifvgs[k].z_low);
                    if (hold) S.ifvgs[k].holdBars++;
                    if (S.ifvgs[k].dir > 0)
                        S.ifvgs[k].retestExtreme = (S.ifvgs[k].retestExtreme > 0.0) ? MqlMath.MathMin(S.ifvgs[k].retestExtreme, S.m1[i].Low)
                                                                                   : S.m1[i].Low;
                    else
                        S.ifvgs[k].retestExtreme = (S.ifvgs[k].retestExtreme > 0.0) ? MqlMath.MathMax(S.ifvgs[k].retestExtreme, S.m1[i].High)
                                                                                   : S.m1[i].High;
                    S.ifvgs[k].reactScore = 100.0 * IFVG_Clamp(IFVG_SafeDiv((double)S.ifvgs[k].holdBars,
                                                     (double)MqlMath.MathMax(1, S.ifvgs[k].retestBars), 0.0), 0.0, 1.0);
                    S.ifvgs[k].qReaction = IFVG_QReaction(S, k, i, atr);
                }
                // ---- back outside without dying: allow a re-arm so a healthy
                // record can be re-offered (the router still enforces primary-only)
                else if (S.ifvgs[k].state == IFVG_ST_RETEST && S.ifvgs[k].retestBars > 0)
                {
                    bool leftZone = (S.ifvgs[k].dir > 0) ? (S.m1[i].Low > S.ifvgs[k].z_high) : (S.m1[i].High < S.ifvgs[k].z_low);
                    if (leftZone && S.ifvgs[k].holdBars >= 1)
                    {
                        S.ifvgs[k].state = IFVG_ST_ARMED;      // possible 2nd touch
                        S.ifvgs[k].retestBars = 0;
                        S.ifvgs[k].holdBars = 0;
                    }
                }
            }
        }

        // MQL5:12510.
        private double IFVG_LearnBucketKey(SymCtx S, int subtype)
        {
            RegimeBox b = g_ifvgReg[S.selfIdx];
            int feed = (b.feed == ENUM_IFVG_FEED.IFVG_FEED_SYNTH || b.feed == ENUM_IFVG_FEED.IFVG_FEED_BROKEN) ? 1
                     : ((S.sym.Contains("XAU") || S.sym.Contains("XAG")) ? 2 : 0);
            return (double)(feed * 8 + (int)IFVG_Clamp((double)subtype, 0.0, 5.0));
        }

        // MQL5:12518.
        private double IFVG_LearnedEdge(SymCtx S, int subtype)
        {
            int key = (int)IFVG_LearnBucketKey(S, subtype);
            if (key < 0 || key >= ElsConstants.IFVG_LBUCKETS) return 0.5;
            double e = IFVG_ShrunkEdge(g_ifvg5LearnW[key], g_ifvg5LearnN[key], InpIFVGLearnMinN);
            if (InpIFVGSessionLearn)
            {
                int sb = g_ifvgReg[S.selfIdx].session;
                if (sb >= 0 && sb < 4)
                {
                    double es = IFVG_ShrunkEdge(g_ifvg5LearnSessW[sb], g_ifvg5LearnSessN[sb], InpIFVGLearnMinN);
                    e = 0.72 * e + 0.28 * es;
                }
            }
            return IFVG_Clamp(e, 0.0, 1.0);
        }

        // MQL5:12535. Scoring: common confidence, quality-driven.
        private double IFVG_Score(SymCtx S, int ri, int route, double atr, double ext)
        {
            if (ri < 0 || ri >= S.ifvgCount) return 0.0;
            RegimeBox b = g_ifvgReg[S.selfIdx];
            ACEvidence e = new ACEvidence();

            // --- structure: graded, HTF agreement pays
            bool bearStruct = (S.structState == (S.ifvgs[ri].dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BEAR : ENUM_STRUCT_DIR.STRUCT_BULL));
            bool bullStruct = (S.structState == (S.ifvgs[ri].dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BULL : ENUM_STRUCT_DIR.STRUCT_BEAR));
            e.structural = bearStruct ? 0.25 : (bullStruct ? 1.0 : 0.55);
            if (InpIFVGSweepBonus)
            {
                if (S.ifvgs[ri].sweep_id > 0) e.structural = MqlMath.MathMin(1.0, e.structural + 0.15);
                MarketEvent chq = null;
                if (FindEvent(S, S.ifvgs[ri].dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, S.ifvgs[ri].dir, TimeCurrent(), 8, out chq))
                    e.structural = MqlMath.MathMin(1.0, e.structural + 0.10);
            }
            if ((int)b.htfBias == S.ifvgs[ri].dir) e.structural = MqlMath.MathMin(1.0, e.structural + 0.10);
            if ((int)b.htfBias == -S.ifvgs[ri].dir) e.structural = MqlMath.MathMax(0.0, e.structural - 0.08);

            // --- displacement: the inversion bar + the quality of the move
            e.displacement = 0.40 * IFVG_Clamp(S.ifvgs[ri].closeATR / 0.5, 0.0, 1.0)
                           + 0.32 * IFVG_Clamp(S.ifvgs[ri].invATR / 1.2, 0.0, 1.0)
                           + 0.28 * IFVG_Clamp(S.ifvgs[ri].qInversion, 0.0, 1.0);

            // --- setup quality: parent + freshness + GAP QUALITY
            double fresh = 1.0 - IFVG_Clamp(IFVG_SafeDiv((double)AgeBars(S.ifvgs[ri].t_inversion, TimeCurrent()),
                                                          (double)MqlMath.MathMax(1, InpIFVGExpiryBars), 0.0), 0.0, 1.0);
            double gapQ = IFVG_Sig((IFVG_SafeDiv(S.ifvgs[ri].gapATR / MqlMath.MathMax(S.ifvgs[ri].dispRatio, 0.05), 1.0, 0.0) - 1.0) * 1.2);
            e.setupQ = 0.48 * IFVG_Clamp(S.ifvgs[ri].parentQ, 0.0, 1.0) + 0.27 * fresh + 0.25 * gapQ;

            // --- timing: route-dependent, downgraded when the reaction is LATE
            e.timing = (route == ElsConstants.AC_RT_FAST) ? 0.85 : (route == ElsConstants.AC_RT_STD ? 0.90 : 0.55);
            double late = IFVG_Clamp(IFVG_SafeDiv(S.ifvgs[ri].rMax, MqlMath.MathMax(0.1, InpIFVGLateR), 0.0), 0.0, 1.0);
            e.timing *= IFVG_Lerp(1.0, 0.55, late);

            // --- extension: room left
            double maxPen = IFVG_Clamp(InpIFVGRetMaxPenPct / 100.0, 0.10, 1.00);
            e.extension = (route == ElsConstants.AC_RT_FAST)
                          ? IFVG_Clamp(1.0 - ext / MqlMath.MathMax(0.10, InpIFVGFastMaxExtATR), 0.0, 1.0)
                          : (0.5 + 0.5 * IFVG_Clamp(1.0 - S.ifvgs[ri].retestPen / maxPen, 0.0, 1.0));

            // --- economics: cost AND volatility cheapness
            e.economics = AC_EconScore(S);
            if (b.econStress)
                e.economics *= IFVG_Lerp(1.0, InpIFVGSprSizeFloorX,
                                         IFVG_Clamp((b.spreadATR - InpIFVGStressSprATR) /
                                                    MqlMath.MathMax(InpIFVGMaxSpreadATR - InpIFVGStressSprATR, 0.01), 0.0, 1.0));

            // --- learned: subtype-conditioned with shrinkage
            e.learned = 0.65 * IFVG_LearnedEdge(S, S.ifvgs[ri].subtype) + 0.35 * ArchBaseRate(ENUM_ARCHETYPE.ARCH_IFVG);

            FP_BlendTiming(ref e.timing, FP_FlowComponent(S, S.ifvgs[ri].dir));

            return AC_Confidence(e);
        }

        // MQL5:12595.
        private int IFVG_ResolveSubtype(SymCtx S, int ri, double poolSig, bool htfConfl,
                                        RegimeBox b)
        {
            // 1. a printed trap that has since been reclaimed = the strongest class
            if (InpIFVGTrapEnable && S.ifvgs[ri].trap != (int)ENUM_IFVG_TRAP.IFVG_TRAP_NONE &&
                (S.ifvgs[ri].trapCount >= 1 || S.ifvgs[ri].holdBars >= 1) &&
                S.ifvgs[ri].stabilityBars >= InpIFVGMinStableBars)
                return (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TRAP_FADE;
            // 2. major pool swept + flip = the video's headline setup
            if (poolSig >= InpIFVGPoolMin) return (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_SWEEP_REVERSAL;
            // 3. M1 inversion sitting on a doctrine-TF gap = the sandwich
            if (htfConfl) return (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_HTF_SANDWICH;
            // 4. inversion agreeing with HTF bias = continuation flavour
            if ((int)b.htfBias == S.ifvgs[ri].dir && b.trendScoreM15 >= 0.45) return (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TREND_CONT;
            // 5. at a proven range edge with low efficiency = fade
            if (b.invEff < 0.32 && S.ifvgs[ri].parentQ >= 0.55) return (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_RANGE_FADE;
            return (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_MINOR;
        }

        // MQL5:12615. Size composition: one auditable function, ten labelled factors.
        private double IFVG_ComposeSize(SymCtx S, int subtype, double quality,
                                        double awSoftX, RegimeBox b, double atr,
                                        double riskDist, double conf)
        {
            double x = 1.0;
            // (a) subtype prior: proven classes get size, MINOR pays its own bill
            switch (subtype)
            {
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TRAP_FADE: x *= 1.10; break;
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_SWEEP_REVERSAL: x *= 1.00; break;
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_HTF_SANDWICH: x *= 0.95; break;
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TREND_CONT: x *= 0.90; break;
                case (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_RANGE_FADE: x *= 0.85; break;
                default: x *= 0.70; break;   // MINOR
            }
            // (b) confidence: linear from the floor, hard-capped
            double cf = IFVG_Clamp(IFVG_SafeDiv(conf - 0.40, 0.45, 0.0), 0.0, 1.0);
            x *= IFVG_Lerp(0.72, 1.15, cf);
            // (c) quality: the whole point of the router
            x *= IFVG_Lerp(0.70, 1.10, IFVG_Clamp(quality, 0.0, 1.0));
            // (d) soft-gate evidence (v4.56 carry-over)
            x *= awSoftX;
            // (e) cost stress
            if (b.econStress)
                x *= IFVG_Lerp(1.0, InpIFVGSprSizeFloorX,
                               IFVG_Clamp((b.spreadATR - InpIFVGStressSprATR) /
                                          MqlMath.MathMax(InpIFVGMaxSpreadATR - InpIFVGStressSprATR, 0.01), 0.0, 1.0));
            // (f) volatility scaler: R-constant risk across instruments
            if (InpIFVGVolScaler)
            {
                double stopATR = IFVG_SafeDiv(riskDist, MqlMath.MathMax(atr, 1e-9), 1.0);
                x *= IFVG_Clamp(MqlMath.MathSqrt(InpIFVGVolRefATR / MqlMath.MathMax(stopATR, 0.25)), 0.55, 1.30);
            }
            // (g) session character
            if (!b.inKZ) x *= IFVG_Lerp(InpIFVGSessionMinX, 1.0, IFVG_Clamp(b.atrPct / 100.0, 0.0, 1.0));
            // (h) portfolio state
            if (b.portBleed) x *= InpIFVGBleedSizeX;
            x *= IFVG_Lerp(1.0, 0.80, IFVG_Clamp(b.portHeat, 0.0, 1.0));
            // (i) feed caution
            if (b.feed == ENUM_IFVG_FEED.IFVG_FEED_SYNTH) x *= 0.85;
            if (b.feed == ENUM_IFVG_FEED.IFVG_FEED_BROKEN) x = 0.0;
            // (j) learned edge, shrinkage-safe
            double le = IFVG_LearnedEdge(S, subtype);
            x *= IFVG_Lerp(0.75, 1.15, IFVG_Clamp((le - 0.35) / 0.35, 0.0, 1.0));
            return IFVG_Clamp(x, 0.0, 1.60);
        }

        // MQL5:12663. Map a subtype to its exit profile.
        private int IFVG_PickExitMode(SymCtx S, int ri, int subtype, RegimeBox b)
        {
            int dir = S.ifvgs[ri].dir;
            if (b.invEff < 0.28) return (int)ENUM_IFVG_EXITMODE.IFVG_EXIT_SCALP_1R;
            if (subtype == (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TRAP_FADE || subtype == (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_MINOR) return (int)ENUM_IFVG_EXITMODE.IFVG_EXIT_SCALP_1R;
            if (b.invEff > 0.45 && (int)b.htfBias == dir) return (int)ENUM_IFVG_EXITMODE.IFVG_EXIT_RUNNER;
            return (int)ENUM_IFVG_EXITMODE.IFVG_EXIT_STANDARD;
        }

        // MQL5:12673. Exit profile -> target R multiples (the single source of truth).
        private double IFVG_ExitR(int exitMode, int stage)
        {
            switch (exitMode)
            {
                case (int)ENUM_IFVG_EXITMODE.IFVG_EXIT_SCALP_1R:
                    return (stage <= 1) ? 1.00 : 1.45;
                case (int)ENUM_IFVG_EXITMODE.IFVG_EXIT_RUNNER:
                    return (stage <= 1) ? 1.60 : 2.90;
            }
            return (stage <= 1) ? 1.50 : 2.40;
        }

        // MQL5:12688.
        private int IFVG_CountOpenBookSameDir(SymCtx S, int dir)
        {
            int n = 0;
            for (int i = 0; i < g_posCount; i++)
                if (g_pos[i].arch == ENUM_ARCHETYPE.ARCH_IFVG && g_pos[i].dir == dir) n++;
            return n;
        }

        // MQL5:12696. Candidate generator (host-facing entry point).
        private bool AC_DetectIFVG(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            if (!(InpACEnable && InpACRebuiltDetectors && InpEnableIFVG)) return false;
            int si = S.selfIdx;
            int arch = (int)ENUM_ARCHETYPE.ARCH_IFVG;
            RegimeBox b = g_ifvgReg[si];
            if (b.stamp <= Unix0 || b.atr <= 0.0)
            {
                // never judge a symbol on an empty box: build it now
                IFVG_UpdateRegime(S, 1);
                b = g_ifvgReg[si];
            }

            // ---- book-level stand-downs -------------------------------------
            if (b.feed == ENUM_IFVG_FEED.IFVG_FEED_BROKEN) { g_ifvg5VetoFeed++; return false; }
            if (b.spreadATR > InpIFVGMaxSpreadATR * IFVG_PfSprCeilX(S)) { g_ifvg5VetoSpread++; return false; }
            if (now < g_ifvgLossUntil[si]) { g_awIfvgCoolBlk++; return false; }   // v4.66/F7 cooldown
            if (IFVG_CountOpenBookSameDir(S, dir) >= InpIFVGMaxOpenSameDir)
            { g_ifvg5VetoPortDir++; return false; }

            // ---- route-latch self-heal (unchanged contract) ------------------
            for (int k = 0; k < S.ifvgCount; k++)
            {
                if (S.ifvgs[k].route_done == 0 || S.ifvgs[k].traded) continue;
                bool live = false;
                for (int q = 0; q < S.candCount; q++)
                    if (S.cands[q].arch == ENUM_ARCHETYPE.ARCH_IFVG && S.cands[q].state == ENUM_CAND_STATE.CAND_ACTIVE &&
                        S.cands[q].src_zone_id == S.ifvgs[k].parent_zone_id &&
                        S.cands[q].dir == S.ifvgs[k].dir) { live = true; break; }
                if (!live) S.ifvgs[k].route_done = 0;
            }

            double atr = (b.atr > 0.0) ? b.atr : IFVG_CandleATR(S);
            if (atr <= 0.0) { AC_Near(si, arch, ElsConstants.AC_NR_IFVGSTATE); return false; }

            // ---- selection pass: score every eligible record on its own terms
            int best = -1, bestRoute = 0, bestSub = (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_MINOR;
            double bestConf = 0.0, bestQ = 0.0, bestPool = 0.0;
            bool bestHtf = false;

            for (int k = 0; k < S.ifvgCount; k++)
            {
                if (S.ifvgs[k].dir != dir || S.ifvgs[k].traded || S.ifvgs[k].route_done != 0) continue;
                if (S.ifvgs[k].state != IFVG_ST_ARMED && S.ifvgs[k].state != IFVG_ST_RETEST) continue;

                // survival requirement before ANY live risk (phantom-print guard)
                if (S.ifvgs[k].stabilityBars < InpIFVGMinStableBars) { AC_Near(si, arch, ElsConstants.AC_NR_IFVGSTATE); continue; }

                // secondary-touch refusal: the third pass is where reversals die.
                if (InpIFVGPrimaryOnly && S.ifvgs[k].flips > 1)
                { g_ifvg5VetoSecondary++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGSTATE); continue; }

                double ext = (dir > 0) ? (S.m1[1].Close - S.ifvgs[k].z_high) / atr
                                        : (S.ifvgs[k].z_low - S.m1[1].Close) / atr;

                // ---- quality recompute (pools retire, reactions evolve) ----
                bool htfC = false; double poolSig = 0.0;
                double qLoc = IFVG_QLocation(S, k, b, out htfC, out poolSig);
                double qRea = (S.ifvgs[k].state == IFVG_ST_RETEST) ? IFVG_QReaction(S, k, 1, atr) : 0.0;
                double q = IFVG_Clamp(InpIFVGInvWeight * S.ifvgs[k].qInversion +
                                      InpIFVGLocWeight * qLoc +
                                      InpIFVGOppWeight * (S.ifvgs[k].state == IFVG_ST_RETEST ? qRea : 0.55), 0.0, 1.0);
                S.ifvgs[k].qLocation = qLoc;
                S.ifvgs[k].qReaction = qRea;
                S.ifvgs[k].qComposite = q;

                // ---- trap routing: a trap is a REASON, never an automatic skip
                if (S.ifvgs[k].trap == (int)ENUM_IFVG_TRAP.IFVG_TRAP_NEEDLE && InpIFVGNeedleVeto)
                {
                    // a needle the market has NOT immediately rejected: we would
                    // be the exit liquidity. Require a reclaim bar first.
                    if (S.ifvgs[k].holdBars < 1 && S.ifvgs[k].reclaimBars < 1)
                    { g_ifvg5VetoNeedle++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); continue; }
                }
                if (S.ifvgs[k].trap == (int)ENUM_IFVG_TRAP.IFVG_TRAP_ABSORB && S.ifvgs[k].trapScore > InpIFVGAbsorbVeto)
                { g_ifvg5VetoAbsorb++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); continue; }
                if (S.ifvgs[k].trap == (int)ENUM_IFVG_TRAP.IFVG_TRAP_DRIFT && !InpIFVGTrapEnable)
                { g_ifvg5VetoDrift++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); continue; }
                if (S.ifvgs[k].trap == (int)ENUM_IFVG_TRAP.IFVG_TRAP_EXHAUST && S.ifvgs[k].rMax > InpIFVGLateR)
                { g_ifvg5VetoExhaust++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); continue; }

                // ---- late-reaction guard (chase trap)
                if (S.ifvgs[k].rMax >= InpIFVGLateR && S.ifvgs[k].state == IFVG_ST_RETEST)
                { g_ifvg5VetoLate++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); continue; }

                // ---- v4.99 [V99-3]: metals stand-down - measured, not punitive
                if (InpIFVGMetalOff && S.cls == ENUM_SYM_CLASS.SYM_METAL)
                { g_ifvg5VetoMetal++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); continue; }
                // ---- quality floor: subtype-aware, class-scaled [P-R3]
                double floorQ = ((S.ifvgs[k].trap != (int)ENUM_IFVG_TRAP.IFVG_TRAP_NONE) ? InpIFVGQTrapFloor : InpIFVGQFloor)
                                * IFVG_PfMinQX(S);
                if (InpIFVGQRouter && q < floorQ) { AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); continue; }

                // ---- resolve plan class once per record
                if (S.ifvgs[k].subtype <= 0) S.ifvgs[k].subtype = IFVG_ResolveSubtype(S, k, poolSig, htfC, b);
                int sub = S.ifvgs[k].subtype;

                // ---- ROUTE A (fast, inversion close)
                if (!(InpIFVGProModel && InpIFVGRetraceFirst) &&
                    S.ifvgs[k].state == IFVG_ST_ARMED && AgeBars(S.ifvgs[k].t_inversion, now) <= InpIFVGFastMaxBars)
                {
                    if (ext > InpIFVGFastMaxExtATR) { AC_Near(si, arch, ElsConstants.AC_NR_IFVGEXT); continue; }
                    double conf = IFVG_Score(S, k, ElsConstants.AC_RT_FAST, atr, ext);
                    if (conf >= InpIFVGFastMinScore && AC_EconScore(S) >= 0.50 && conf > bestConf)
                    {
                        best = k; bestConf = conf; bestRoute = ElsConstants.AC_RT_FAST; bestSub = sub;
                        bestQ = q; bestPool = poolSig; bestHtf = htfC;
                    }
                }

                // ---- ROUTE B (retest with confirmed hold)
                int minHoldSTD = MqlMath.MathMax(1, InpIFVGRetestMinHold);
                if (S.ifvgs[k].state == IFVG_ST_RETEST && S.ifvgs[k].reactScore >= InpZoneReactMin &&
                    S.ifvgs[k].holdBars >= minHoldSTD)
                {
                    double conf = IFVG_Score(S, k, ElsConstants.AC_RT_STD, atr, ext);
                    if (conf >= InpIFVGRetestMinScore && conf > bestConf)
                    {
                        best = k; bestConf = conf; bestRoute = ElsConstants.AC_RT_STD; bestSub = sub;
                        bestQ = q; bestPool = poolSig; bestHtf = htfC;
                    }
                }
                // ---- ROUTE B-slow (confirm on touch, needs hold evidence too)
                else if (S.ifvgs[k].state == IFVG_ST_RETEST && S.ifvgs[k].retestBars >= 1 &&
                         S.ifvgs[k].holdBars >= MqlMath.MathMax(1, InpIFVGSlowHoldBars))
                {
                    double conf = IFVG_Score(S, k, ElsConstants.AC_RT_SLOW, atr, ext);
                    if (conf >= InpIFVGRetestMinScore + 0.05 && conf > bestConf)
                    {
                        best = k; bestConf = conf; bestRoute = ElsConstants.AC_RT_SLOW; bestSub = sub;
                        bestQ = q; bestPool = poolSig; bestHtf = htfC;
                    }
                }
            }

            if (best < 0) { AC_Near(si, arch, ElsConstants.AC_NR_IFVGSTATE); return false; }

            //================================================================
            // v5 GATE CHAIN. Same order as v4.97 (cheap-to-expensive), but the
            // outputs are QUALITY + SIZE, not booleans, wherever that is safe.
            //================================================================
            int cfCount = 0;
            double awSoftX = 1.0, awConfBonus = 0.0;

            if (InpIFVGProModel && !InpIFVGShadowOnly)
            {
                // (1) news-spike veto: kept HARD.
                int invAge = AgeBars(S.ifvgs[best].t_inversion, now);
                if (AC_SpikeBar(S, invAge, atr, SynSpikeMult(S, InpIFVGSpikeATR), true))
                {
                    g_ifvgGateSpike++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ);
                    if (InpVerboseLogs) DiagLog(ElsConstants.DIAG_INFO, S.sym, "IFVG GATE spike: inversion bar is news noise");
                    return false;
                }
                // (2) causal sweep: three-state, unchanged semantics
                if (S.ifvgs[best].sweep_id == 0)
                {
                    if (InpIFVGSweepMode == ENUM_IFVG_GATE_MODE.IFVG_GATE_HARD)
                    { g_ifvgGateSweep++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); return false; }
                    if (InpIFVGSweepMode == ENUM_IFVG_GATE_MODE.IFVG_GATE_SOFT)
                    {
                        g_ifvgGateSweepSoft++;
                        awSoftX *= InpIFVGSoftSizeX;
                    }
                }
                else awConfBonus += InpIFVGSweepBonusConf;

                // (3) location: now a QUALITY input, veto only when truly absent
                {
                    bool htfC = false; double poolSig = 0.0;
                    IFVG_QLocation(S, best, b, out htfC, out poolSig);
                    bool locOK = true;
                    if (InpIFVGHTFFVGReq) locOK = htfC;
                    else if (InpIFVGLocationGate) locOK = (poolSig >= InpIFVGPoolMin) || htfC;
                    if (!locOK)
                    {
                        // a TRAP_FADE setup at high quality trades WITHOUT venue
                        // confluence - its edge is the failed raid, not the level.
                        if (!(bestSub == (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TRAP_FADE && bestQ >= InpIFVGQTrapFloor + 0.10))
                        {
                            g_ifvgGateLoc++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); return false;
                        }
                        awSoftX *= 0.85;
                    }
                }
                // (4) impulsiveness: graded instead of pass/fail.
                if (InpIFVGImpulsiveReq && S.ifvgs[best].impulse < InpIFVGImpulsMin)
                {
                    double shortfall = IFVG_Clamp((InpIFVGImpulsMin - S.ifvgs[best].impulse) / InpIFVGImpulsMin, 0.0, 1.0);
                    if (shortfall > 0.55 && S.ifvgs[best].trap == (int)ENUM_IFVG_TRAP.IFVG_TRAP_NONE)
                    {
                        g_ifvgGateImp++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); return false;
                    }
                    awSoftX *= IFVG_Lerp(1.0, 0.65, shortfall);
                }
                // (5) CHoCH: hard when required, but a TRAP_FADE has its own proof
                if (InpIFVGRequireChoch && bestSub != (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TRAP_FADE)
                {
                    MarketEvent chP = null;
                    if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, now, 12, out chP))
                    { g_ifvgGateChoch++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); return false; }
                }
                // (6) killzone: three-state, unchanged
                if (InpSMC15_Enable && !SMC15_InKillZone())
                {
                    if (InpIFVGKZMode == ENUM_IFVG_GATE_MODE.IFVG_GATE_HARD)
                    { g_ifvgGateKZ++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); return false; }
                    if (InpIFVGKZMode == ENUM_IFVG_GATE_MODE.IFVG_GATE_SOFT)
                    {
                        g_ifvgGateKZSoft++;
                        awSoftX = MqlMath.MathMin(awSoftX, InpIFVGSoftSizeX);
                    }
                }
                else if (InpSMC15_Enable) awConfBonus += InpIFVGKZBonusConf;

                // (7) confluence of 6
                if (S.ifvgs[best].sweep_id > 0) cfCount++;
                { MarketEvent chC = null; if (FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, now, 12, out chC)) cfCount++; }
                if (S.ifvgs[best].invATR >= InpDispBodyATR) cfCount++;
                if (S.structState == (dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BULL : ENUM_STRUCT_DIR.STRUCT_BEAR)) cfCount++;
                if (InpSMC15_Enable && SMC15_InKillZone()) cfCount++;
                if (AC_ifvgPDOK(S, dir, (bestRoute == ElsConstants.AC_RT_SLOW)
                                ? ((dir > 0) ? S.ifvgs[best].z_high : S.ifvgs[best].z_low) : S.m1[1].Close)) cfCount++;
                if (cfCount < MqlMath.MathMax(1, InpIFVGConflMin))
                {
                    if (cfCount == MqlMath.MathMax(1, InpIFVGConflMin) - 1)
                    { g_ifvgGateCFSoft++; awSoftX = MqlMath.MathMin(awSoftX, 0.85); }
                    else
                    { g_ifvgGateCF++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); return false; }
                }
                else if (cfCount >= 4) awConfBonus += 0.02 * (cfCount - 3);

                // (8) evidence folds in, then the learned + meta floor
                bestConf = IFVG_Clamp(bestConf + awConfBonus, 0.0, 1.0);
                double bump = AC_ifvgFloorBump(S, arch, bestRoute);
                // meta floor: raise the entry bar while the archetype bleeds
                if (InpIFVGSessionLearn && g_ifvg5MetaN >= InpIFVGLearnMinN)
                {
                    double meta = IFVG_ShrunkEdge(g_ifvg5MetaW, g_ifvg5MetaN, InpIFVGLearnMinN);
                    if (meta < 0.50) bump += IFVG_Clamp((0.50 - meta) * 2.0, 0.0, InpIFVGMetaFloor);
                }
                if (bump > 0.0)
                {
                    double fl = (bestRoute == ElsConstants.AC_RT_FAST) ? InpIFVGFastMinScore : InpIFVGRetestMinScore;
                    // quality buys its way past a temporarily high floor
                    double credit = IFVG_Lerp(0.0, 0.10, IFVG_Clamp((bestQ - 0.5) / 0.5, 0.0, 1.0));
                    if (bestConf + credit < fl + bump)
                    { g_ifvgGateFloor++; AC_Near(si, arch, ElsConstants.AC_NR_IFVGQ); return false; }
                }
            }

            //================================================================
            // BUILD THE CANDIDATE - plan geometry comes from the SUBTYPE
            //================================================================
            InitCandidate(c, ENUM_ARCHETYPE.ARCH_IFVG, dir);
            double buf = InpSLBufferATR * atr * IFVG_PfSlBufX(S);
            // vol-adaptive buffer: a synthetic's "0.15 ATR" is not an FX pair's
            if (b.feed == ENUM_IFVG_FEED.IFVG_FEED_SYNTH || b.feed == ENUM_IFVG_FEED.IFVG_FEED_BROKEN) buf *= 1.45;
            if (b.econStress) buf *= 1.20;

            c.src_zone_id = S.ifvgs[best].parent_zone_id;
            c.src_zone_high = S.ifvgs[best].z_high;
            c.src_zone_low = S.ifvgs[best].z_low;
            c.chain_id = (int)MqlTime.ToUnix(S.ifvgs[best].t_inversion);
            c.zone_q = bestConf;
            c.disp_id = S.ifvgs[best].disp_id;
            c.sweep_id = S.ifvgs[best].sweep_id;
            c.pool_id = S.ifvgs[best].pool_id;
            c.react_score = S.ifvgs[best].reactScore;

            double riskDist = 0.0;
            if (bestRoute == ElsConstants.AC_RT_FAST)
            {
                c.entry_ref = S.m1[1].Close;
                c.trig = ENUM_TRIG.TRIG_MARKET;
                c.trig_level = c.entry_ref;
                c.route = ElsConstants.AC_RT_FAST;
                c.sl_struct = (dir > 0) ? MqlMath.MathMin(S.ifvgs[best].z_low, S.ifvgs[best].inv_low) - buf
                                         : MqlMath.MathMax(S.ifvgs[best].z_high, S.ifvgs[best].inv_high) + buf;
            }
            else
            {
                double swing = S.ifvgs[best].retestExtreme;
                if (bestRoute == ElsConstants.AC_RT_STD)
                {
                    c.entry_ref = S.m1[1].Close;
                    c.trig = ENUM_TRIG.TRIG_MARKET;
                    c.trig_level = c.entry_ref;
                    c.route = ElsConstants.AC_RT_STD;
                }
                else
                {
                    c.entry_ref = (dir > 0) ? S.ifvgs[best].z_high : S.ifvgs[best].z_low;
                    c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                    c.trig_level = c.entry_ref;
                    c.route = ElsConstants.AC_RT_SLOW;
                }
                // v5 stop geometry: past the flip zone AND the retest swing AND
                // (when a failed breakout printed) past that print.
                double baseLo = (dir > 0) ? MqlMath.MathMin(S.ifvgs[best].z_low, (swing > 0.0 ? swing : S.ifvgs[best].z_low)) - buf
                                          : MqlMath.MathMax(S.ifvgs[best].z_high, (swing > 0.0 ? swing : S.ifvgs[best].z_high)) + buf;
                if (S.ifvgs[best].trapCount > 0 && S.ifvgs[best].retestExtreme > 0.0)
                {
                    if (dir > 0) baseLo = MqlMath.MathMin(baseLo, S.ifvgs[best].retestExtreme - buf);
                    else baseLo = MqlMath.MathMax(baseLo, S.ifvgs[best].retestExtreme + buf);
                }
                c.sl_struct = baseLo;
            }
            riskDist = MqlMath.MathAbs(c.entry_ref - c.sl_struct);
            // hard sanity: never risk less than the spread x 2 nor more than 3.5 ATR.
            double minRisk = MqlMath.MathMax((S.tick.Ask - S.tick.Bid) * 2.0, atr * 0.18);
            if (riskDist < minRisk)
            {
                c.sl_struct = c.entry_ref - (double)dir * minRisk;
                riskDist = minRisk;
            }
            if (riskDist > atr * 3.5)
            {
                c.sl_struct = c.entry_ref - (double)dir * atr * 3.5;
                riskDist = atr * 3.5;
            }

            if (!SetCommonTargets(S, c, true)) { AC_Near(si, arch, ElsConstants.AC_NR_RR); return false; }

            // ---- v5 exit geometry by subtype + regime ------------------------
            // SetCommonTargets() owns target placement; the engine publishes the
            // exit PROFILE and R multiples - the record keeps the planned first
            // target for the flight recorder and the supervisor.
            S.ifvgs[best].exitMode = IFVG_PickExitMode(S, best, bestSub, b);

            c.invalidation = c.sl_struct;

            int ttl = (bestRoute == ElsConstants.AC_RT_FAST) ? MqlMath.MathMax(3, InpCandLifeBars / 3)
                      : (bestRoute == ElsConstants.AC_RT_STD ? MqlMath.MathMax(6, InpCandLifeBars / 2)
                                                             : MqlMath.MathMax(4, InpRetestLifeBars));
            // a slow tape deserves a longer leash, a hot one does not
            ttl = (int)MqlMath.MathRound((double)ttl * IFVG_Lerp(1.30, 0.80, b.atrPct / 100.0));
            c.expires = now.AddSeconds((double)ttl * ElsConstants.SECONDS_PER_M1);

            // ---- size composition -------------------------------------------
            double sizeX = IFVG_ComposeSize(S, bestSub, bestQ, awSoftX, b, atr, riskDist, bestConf);
            sizeX *= IFVG_PfSizeX(S);
            // [P-R3] session advisory (never a gate): trade when this class pays
            double sq = IFVG_SessionQuality(S, now.Hour);
            sizeX *= IFVG_Clamp(0.55 + 0.55 * sq, 0.55, 1.10);
            sizeX = IFVG_Clamp(sizeX, 0.0, 1.60);
            c.aware_sizeX = sizeX;
            S.ifvgs[best].sizeX = sizeX;
            S.ifvgs[best].entryRef = c.entry_ref;
            S.ifvgs[best].slRef = c.sl_struct;
            S.ifvgs[best].tpRef = c.entry_ref + (double)dir * riskDist * IFVG_ExitR(S.ifvgs[best].exitMode, 1);

            c.note = MqlString.StringFormat(
               "IFVG[%s,%s] p#%d %s/%s q=%.2f qI=%.2f qL=%.2f qR=%.2f trap=%s(%d) rMax=%.2f " +
               "cf=%d/6 conf=%.2f psig=%.2f%s spr=%.3fATR sz=%.2f %s%s",
               PriceToStr(S, S.ifvgs[best].z_low), PriceToStr(S, S.ifvgs[best].z_high), S.ifvgs[best].parent_zone_id,
               IFVG_SubName(bestSub), IFVG_PfName(S), bestQ, S.ifvgs[best].qInversion, S.ifvgs[best].qLocation, S.ifvgs[best].qReaction,
               IFVG_TrapName(S.ifvgs[best].trap), S.ifvgs[best].trapCount, S.ifvgs[best].rMax,
               cfCount, bestConf, bestPool, (bestHtf ? "+HTF" : ""),
               b.spreadATR, sizeX, AC_RouteStr(bestRoute),
               (InpIFVGShadowOnly ? " (shadow)" : ""));

            if (InpIFVGShadowOnly)
            {
                g_ifvgShArm++;
                DiagLog(ElsConstants.DIAG_INFO, S.sym, MqlString.StringFormat(
                   "IFVG SHADOW %s %s %s conf=%.2f entry=%s sl=%s rr=%.2f ttl=%dmin",
                   (dir > 0 ? "BUY" : "SELL"), IFVG_SubName(bestSub), AC_RouteStr(bestRoute),
                   bestConf, PriceToStr(S, c.entry_ref), PriceToStr(S, c.sl_struct), c.rr, ttl));
                return false;
            }

            S.ifvgs[best].route_done = bestRoute;
            S.ifvgs[best].conf = bestConf;
            // remember the subtype for close-time attribution (bounded table)
            g_ifvgSubMapZone[g_ifvgSubMapHead] = S.ifvgs[best].parent_zone_id;
            g_ifvgSubMapSub[g_ifvgSubMapHead] = bestSub;
            g_ifvgSubMapHead = (g_ifvgSubMapHead + 1) % ElsConstants.IFVG_SUBMAP_SLOTS;
            g_ifvgArmN++;
            g_ifvg5SubArmed[(int)IFVG_Clamp((double)bestSub, 0.0, 5.0)]++;
            if (bestSub == (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_TRAP_FADE) g_ifvg5TrapFade++;
            return true;
        }

        // MQL5:13079. Exit supervision (called from the manage loop):
        // 0 = hold, -1 = close now (premise dead), +1 = trail hard.
        private int IFVG_SuperviseLive(SymCtx S, int ri, double entry, double slInit,
                                       double atr)
        {
            if (!InpEnableIFVG || !InpIFVGExcursionExit) return 0;
            if (ri < 0 || ri >= S.ifvgCount) return 0;
            if (atr <= 0.0) return 0;

            double risk = MqlMath.MathMax(MqlMath.MathAbs(entry - slInit), atr * 0.15);
            double px = (S.ifvgs[ri].dir > 0) ? S.tick.Bid : S.tick.Ask;
            // count CLOSED M1 bars, not manage passes: DeadBars=12 must mean 12
            // minutes, not 12 seconds of the 1 Hz housekeeping loop.
            if (!InpIFVGShadowOnly && S.m1[1].Time > S.ifvgs[ri].barsLiveStamp)
            {
                S.ifvgs[ri].barsLiveStamp = S.m1[1].Time;
                S.ifvgs[ri].barsLive++;
            }

            // Everything measured in R of the ACTUAL stop.
            double favR = IFVG_SafeDiv((S.ifvgs[ri].dir > 0) ? (px - entry) : (entry - px), risk, 0.0);
            double affirmR = IFVG_SafeDiv(InpIFVGAffirmATR * atr, risk, 1.0);
            double doubtR = IFVG_SafeDiv(InpIFVGDoubtATR * atr, risk, 1.0);

            // AFFIRMATION: the flip has to pay something, quickly.
            if (favR >= affirmR)
            {
                S.ifvgs[ri].affirmBars++;
                return (favR > 1.2 * MqlMath.MathMax(affirmR, 0.35)) ? 1 : 0;   // +1 = trail hard
            }

            // DOUBT: enough adverse travel, no affirmation yet.
            if (S.ifvgs[ri].barsLive >= InpIFVGSuperGraceBars && favR <= -doubtR &&
                S.ifvgs[ri].affirmBars == 0)
            { g_ifvg5ExcExit++; return -1; }

            // QUALITY BREAK: the retest that admitted us was not defended.
            if (InpIFVGQBreakExit && InpIFVGQRouter && S.ifvgs[ri].qComposite > 0.0 &&
                S.ifvgs[ri].qComposite < InpIFVGQBreak && favR < affirmR * 0.80)
            { g_ifvg5ExcExit++; g_ifvg5VetoQBreak++; return -1; }   // SR-054: CS0414 counter now incremented at its evident site (sibling veto pattern)

            // TIME DOUBT: dead capital after N bars.
            if (InpIFVGDeadBars > 0 && S.ifvgs[ri].barsLive >= InpIFVGDeadBars &&
                MqlMath.MathAbs(favR) < affirmR * 0.6)
            { g_ifvg5ExcExit++; return -1; }

            return 0;
        }

        // MQL5:13129. Feed-forward learner (host feeds this on close).
        private void IFVG_LearnOnClose(SymCtx S, int subtype, double rMultiple, bool isWin)
        {
            int key = (int)IFVG_LearnBucketKey(S, subtype);
            if (key < 0 || key >= ElsConstants.IFVG_LBUCKETS) return;
            g_ifvg5LearnW[key] = IFVG_DecayAccum(g_ifvg5LearnW[key], isWin ? 1.0 : 0.0, InpIFVGLearnHalfLife);
            double dn = IFVG_DecayAccum(0.0, 1.0, InpIFVGLearnHalfLife);
            g_ifvg5LearnN[key] = (int)MqlMath.MathRound(g_ifvg5LearnN[key] * (1.0 - dn) + 1.0);
            int sb = g_ifvgReg[S.selfIdx].session;
            if (sb >= 0 && sb < 4)
            {
                g_ifvg5LearnSessW[sb] = IFVG_DecayAccum(g_ifvg5LearnSessW[sb], isWin ? 1.0 : 0.0, InpIFVGLearnHalfLife);
                g_ifvg5LearnSessN[sb] = (int)MqlMath.MathRound(g_ifvg5LearnSessN[sb] * (1.0 - dn) + 1.0);
            }
            // book-level meta rate
            g_ifvg5MetaW = IFVG_DecayAccum(g_ifvg5MetaW * (double)g_ifvg5MetaN, isWin ? 1.0 : 0.0, InpIFVGLearnHalfLife);
            g_ifvg5MetaN = (int)MqlMath.MathRound(g_ifvg5MetaN * (1.0 - dn) + 1.0);
            // realized R per subtype telemetry
            int ss = (int)IFVG_Clamp((double)subtype, 0.0, 5.0);
            g_ifvg5RBySub[ss] += rMultiple;
            g_ifvg5FillBySub[ss]++;
            g_ifvgFillN++;
            // per-symbol cooldown after a loss (v4.66/F7 carry-over, v5 minutes)
            if (!isWin && rMultiple < 0.0 && S.selfIdx >= 0 && S.selfIdx < ElsConstants.MAX_SYMBOLS)
                g_ifvgLossUntil[S.selfIdx] = TimeCurrent().AddSeconds((double)MqlMath.MathMax(1, InpIFVGCoolMinV5) * 60.0);
        }

        // MQL5:13157. Host-facing: call from the trade-close handler. Resolves
        // the subtype itself from the bounded attribution table.
        private void IFVG_OnTradeClosed(SymCtx S, int parentZoneId, double rMultiple)
        {
            int sub = (int)ENUM_IFVG_SUBTYPE.IFVG_SUB_MINOR;
            for (int k = 0; k < ElsConstants.IFVG_SUBMAP_SLOTS; k++)
                if (g_ifvgSubMapZone[k] == parentZoneId && g_ifvgSubMapZone[k] != 0)
                { sub = g_ifvgSubMapSub[k]; break; }
            IFVG_LearnOnClose(S, sub, rMultiple, rMultiple > 0.0);
        }

        // MQL5:13167. Host helper for the entry-regime filter: is this feed usable?
        private bool IFVG_FeedUsable(SymCtx S)
        {
            RegimeBox b = g_ifvgReg[S.selfIdx];
            if (b.stamp <= Unix0) return true;                      // not scanned yet
            return (b.feed != ENUM_IFVG_FEED.IFVG_FEED_BROKEN);
        }

        // MQL5:13175. Host helper: how much should the book shrink on this symbol now?
        private double IFVG_BookRiskX(SymCtx S)
        {
            RegimeBox b = g_ifvgReg[S.selfIdx];
            double x = 1.0;
            if (b.spreadATR > InpIFVGStressSprATR)
                x *= IFVG_Lerp(1.0, InpIFVGSprSizeFloorX,
                               IFVG_Clamp((b.spreadATR - InpIFVGStressSprATR) /
                                          MqlMath.MathMax(InpIFVGMaxSpreadATR - InpIFVGStressSprATR, 0.01), 0.0, 1.0));
            if (b.portBleed) x *= InpIFVGBleedSizeX;
            x *= IFVG_Lerp(1.0, 0.80, IFVG_Clamp(b.portHeat, 0.0, 1.0));
            if (b.feed == ENUM_IFVG_FEED.IFVG_FEED_SYNTH) x *= 0.85;
            if (b.feed == ENUM_IFVG_FEED.IFVG_FEED_BROKEN) x *= 0.0;
            return IFVG_Clamp(x, 0.0, 1.0);
        }

        // MQL5:13193. Report.
        private void IFVG_DeinitReport()
        {
            if (!InpEnableIFVG) return;
            string tail = InpIFVGShadowOnly ? MqlString.StringFormat(" shadowQualified=%d", g_ifvgShArm) : "";
            string vtrap = MqlString.StringFormat(
               " v5[needle=%d absorb=%d drift=%d exhaust=%d late=%d secondary=%d spread=%d feed=%d dirCap=%d qbreakSeen=%d excExits=%d metalOff=%d qBreakVeto=%d feedBad=%d]",
               g_ifvg5VetoNeedle, g_ifvg5VetoAbsorb, g_ifvg5VetoDrift, g_ifvg5VetoExhaust,
               g_ifvg5VetoLate, g_ifvg5VetoSecondary, g_ifvg5VetoSpread, g_ifvg5VetoFeed,
               g_ifvg5VetoPortDir, g_ifvg5QBreakSeen, g_ifvg5ExcExit, g_ifvg5VetoMetal,
               g_ifvg5VetoQBreak, g_ifvg5FeedBad);   // SR-054: read the two CS0414 counters (increment sites above / RegimeBoxSync)
            string vsub = " subtypes[";
            for (int k = 0; k < 6; k++)
                vsub += MqlString.StringFormat("%s %dx/%.2fR ", IFVG_SubName(k), g_ifvg5FillBySub[k], g_ifvg5RBySub[k]);
            vsub += MqlString.StringFormat("] trapFade=%d trapsSeen=%d coolBlk=%d",
                                           g_ifvg5TrapFade, g_ifvg5TrapSeen, g_awIfvgCoolBlk);
            if (InpIFVGProModel)
                tail += MqlString.StringFormat(" gates[fast->shadow=%d spike=%d sweep=%d loc=%d imp=%d choch=%d kz=%d cf=%d floor=%d]",
                                               g_ifvgGateFast, g_ifvgGateSpike, g_ifvgGateSweep, g_ifvgGateLoc,
                                               g_ifvgGateImp, g_ifvgGateChoch, g_ifvgGateKZ, g_ifvgGateCF, g_ifvgGateFloor);
            DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.StringFormat(
               "IFVG v5 %s: inversions=%d armed=%d fills=%d (fast=%d retest=%d)%s%s%s",
               (InpIFVGShadowOnly ? "SHADOW" : "LIVE"),
               g_ifvgN, g_ifvgArmN, g_ifvgFillN, g_ifvgFastN, g_ifvgRetN, tail, vtrap, vsub));
        }
    }
}
