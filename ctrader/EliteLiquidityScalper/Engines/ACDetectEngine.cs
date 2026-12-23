// D4b — ADAPTIVE CORE REBUILT DETECTORS + EDGE BOOK (F-061b; §32/§33).
// Ports: AC_AK/AC_SessBucket/AC_RouteStr/AC_NearStr/AC_On (MQL5:8568-8641),
// AC_SymFunnelTotals (MQL5:8668), AC_I1..I4/AC_NodeAdd (MQL5:9068-9079),
// AC_EdgeEstimate/Target/Slew/SizeMult/PreferRoute/Decay/Update/Tick
// (MQL5:9081-9214), AC_OpposingBreakAccepted (MQL5:9580), AC_EconScore/
// AC_LearnedRoute/AC_Confidence (MQL5:9617-9660), BrkInitReset/HourParse/
// MeanTR/CompRatio/MeanTRAt/CompRatioPre/RVOLFeed/RVOLEvidence/FailSeen/
// FailMark/ZoneRankScore/TickMedian/BreakRVOL (MQL5:9661-9889),
// SynSpikeMult (MQL5:5706), AC_SpikeBar (MQL5:11498), IFVG_Clamp
// (MQL5:11765), AC_ifvgImpulsive (MQL5:11862), AC_BrkBuild (MQL5:10526),
// AC_FailedBreakInvalidate (MQL5:10614), AC_ChochScore (MQL5:10910),
// AC_DetectBreakout/Choch/FVG (MQL5:10678-11239).
// DetectAllCandidates routes ARCH_FVG_RETEST/ARCH_BREAKOUT/ARCH_CHOCH_REV
// through these; each falls back to the legacy detector unless
// InpACEnable && InpACRebuiltDetectors.
// AC_Funnel/FnRaw/FnQual/FnArmed/FnTrig/RejectCnt/Near live in D4State.cs;
// AC_Dedupe/ApplyActiveCap/resolved-name helpers live in MarketData.cs.
// DEFERRED (own phases, never stubs): AC_PersistOn/EdgeSave/Load/FunnelDump/
// PrintReadiness (D10 persistence/reporting), AC_RRTransient/OnSubmitV/Px*
// (D6 entry), AC_ExecQMult/PlanMode/SizeMode (D7 sizing), AC_RiskKnown/MaeR/
// MgmtRiskDist/OnRecovered/EdgeUpdate-feed callers + BrkOnCloseUpdate (D8
// close path), AC_ifvgFloorBump + the v5 inversion engine (D4c IFVG).
//
// cTrader mappings: g_acE* object arrays allocate per slot in AC_ModuleInit
// (SR-034); MQL5 datetime globals -> DateTime (Unix0 = unset); ArraySize on
// M1 -> S.m1.Count; BrkTickMedian sorts a List<double>.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- v4.44 ADAPTIVE CORE: edge-book + breakout-subsystem state ----
        private ACNode[] g_acE0;                              // MQL5:8538 global level [AC_AK_N]
        private ACNode[] g_acE1;                              // MQL5:8539 +class [AK_N*CLS_N]
        private ACNode[] g_acE2;                              // MQL5:8540 +symbol [AK_N*MAX]
        private ACNode[] g_acE3;                              // MQL5:8541 +regime [AK_N*MAX*RG_N]
        private ACNode[] g_acE4;                              // MQL5:8542 +session [AK_N*MAX*SS_N]
        private double[] g_acMult;                            // MQL5:8543 slewed symbol edge mult
        private DateTime g_acLastDecay;                       // MQL5:8555 last edge decay stamp
        private bool[] g_brkHourBlock;                        // MQL5:11276 hard-block mask (server h)
        private double[,] g_brkHourR;                         // MQL5:11277 learned R per (sym,hour)
        private int[,] g_brkHourN;                            // MQL5:11278 learned closes per (sym,hour)
        private double[,] g_rvolHist;                         // MQL5:11281 break-bar RVOL ring
        private int[] g_rvolHistN;                            // MQL5:11283 ring fill
        private int[] g_rvolHistIdx;                          // MQL5:11284 ring head
        private DateTime[] g_rvolLastT;                       // MQL5:11285 one sample per break event
        private ulong[,] g_brkFailDoneId;                     // MQL5:11286 processed fail-break ids
        private int[] g_brkFailDoneIdx;                       // MQL5:11287 dedup ring head
        private int[] g_brkConsecLoss;                        // MQL5:11483 breaker loss chain
        private DateTime[] g_brkSuspendUntil;                 // MQL5:11484 breaker suspension expiry
        private int g_brkFailEvt, g_brkFailDup, g_brkFailInval, g_brkFailSkip;
        private int g_brkReclN, g_brkRaidN;                   // MQL5:11292 reclaim / raid failures
        private int g_brkRVOLSoft, g_brkRVOLUnk, g_brkCompFuel;
        private int g_fvgRankEval, g_fvgRankSw;               // MQL5:11297 zone-ranking telemetry
        private int g_awRiskBlow;                             // MQL5:11303 losses over planned risk
        private double g_awRiskBlowMax;                       // MQL5:11304 worst loss/risk ratio
        private int g_brkHourBlockN, g_brkHourLearnN, g_brkRVOLN, g_brkCompN;
        private int g_brkStallN, g_brkBreakSusp, g_brkBreakBlk;
        private int g_brkSpikeVetoN, g_brkImpVetoN;           // MQL5:11270/11274 veto telemetry
        private int g_brkLvlMiss;                             // MQL5:11454 unattributed breaks
        // g_swpSoftQ lives in D4State.cs; g_swpTermAcc/Fail/Exp in
        // DisplacementEngine.cs; g_archHourR/N arrive with D7 sizing.

        // C#-only: heap allocation for the AC state above (SR-034 per-slot
        // news). Called once from ModuleInitD4; BrkInitReset is the MQL5
        // OnInit slice (MQL5:15072 calls it there).
        private void AC_ModuleInit()
        {
            int mx = ElsConstants.MAX_SYMBOLS;
            g_acE0 = new ACNode[ElsConstants.AC_AK_N];
            g_acE1 = new ACNode[ElsConstants.AC_AK_N * ElsConstants.AC_CLS_N];
            g_acE2 = new ACNode[ElsConstants.AC_AK_N * mx];
            g_acE3 = new ACNode[ElsConstants.AC_AK_N * mx * ElsConstants.AC_RG_N];
            g_acE4 = new ACNode[ElsConstants.AC_AK_N * mx * ElsConstants.AC_SS_N];
            for (int i = 0; i < g_acE0.Length; i++) g_acE0[i] = new ACNode();
            for (int i = 0; i < g_acE1.Length; i++) g_acE1[i] = new ACNode();
            for (int i = 0; i < g_acE2.Length; i++) g_acE2[i] = new ACNode();
            for (int i = 0; i < g_acE3.Length; i++) g_acE3[i] = new ACNode();
            for (int i = 0; i < g_acE4.Length; i++) g_acE4[i] = new ACNode();
            g_acMult = new double[ElsConstants.AC_AK_N * mx];
            g_brkHourBlock = new bool[24];
            g_brkHourR = new double[mx, 24];
            g_brkHourN = new int[mx, 24];
            g_rvolHist = new double[mx, ElsConstants.BRK_RVOL_HIST];
            g_rvolHistN = new int[mx];
            g_rvolHistIdx = new int[mx];
            g_rvolLastT = new DateTime[mx];
            g_brkFailDoneId = new ulong[mx, ElsConstants.BRK_FAIL_RING];
            g_brkFailDoneIdx = new int[mx];
            g_brkConsecLoss = new int[mx];
            g_brkSuspendUntil = new DateTime[mx];
            BrkInitReset();
        }

        // MQL5:8568.
        private bool AC_On()
        {
            return InpACEnable;
        }

        // MQL5:8573. Archetype x route -> edge-book key (slot 8 = VA_REV).
        private int AC_AK(int arch, int route)
        {
            int a = arch;
            if (a < 0) a = 0;
            if (a > 8) a = 8;
            int r = route;
            if (r < 0 || r >= ElsConstants.AC_RT_N) r = 0;
            return a * ElsConstants.AC_RT_N + r;
        }

        // MQL5:8583. GMT-hour session bucket for the edge book.
        private int AC_SessBucket()
        {
            int h = GmtNow().Hour;
            if (h >= 7 && h < 12) return 1;
            if (h >= 12 && h < 17) return 2;
            if (h >= 17 && h < 22) return 3;
            return 0;
        }

        // MQL5:8594.
        private string AC_RouteStr(int r)
        {
            switch (r)
            {
                case ElsConstants.AC_RT_FAST: return "FAST";
                case ElsConstants.AC_RT_RETEST: return "RETEST";
                case ElsConstants.AC_RT_EARLY: return "EARLY";
                case ElsConstants.AC_RT_SLOW: return "SLOW";
            }
            return "STD";
        }

        // MQL5:8606.
        private string AC_NearStr(int n)
        {
            switch (n)
            {
                case ElsConstants.AC_NR_NOEVENT: return "NO_EVENT";
                case ElsConstants.AC_NR_NOLINK: return "EVENTS_NOT_LINKED";
                case ElsConstants.AC_NR_STRUCT: return "STRUCT_OPPOSED";
                case ElsConstants.AC_NR_NOACCEPT: return "NOT_ACCEPTED";
                case ElsConstants.AC_NR_RECLAIM: return "RECLAIMED";
                case ElsConstants.AC_NR_SWEEPREV: return "SWEEP_REVERSAL";
                case ElsConstants.AC_NR_NOZONE: return "NO_ZONE";
                case ElsConstants.AC_NR_LOWSCORE: return "LOW_SCORE";
                case ElsConstants.AC_NR_OPPOSING: return "OPPOSING_BREAK";
                case ElsConstants.AC_NR_FVGQ: return "FVG_QUALITY";
                case ElsConstants.AC_NR_FVGREACT: return "FVG_REACTION";
                case ElsConstants.AC_NR_FVGDEPTH: return "FVG_FILL_DEPTH";
                case ElsConstants.AC_NR_FVGSTRUCT: return "FVG_STRUCT_OPPOSED";
                case ElsConstants.AC_NR_RR: return "RR_BELOW_NOMINAL";
                case ElsConstants.AC_NR_IFVGSTATE: return "IFVG_NO_RECORD";
                case ElsConstants.AC_NR_IFVGQ: return "IFVG_QUALITY";
                case ElsConstants.AC_NR_IFVGEXT: return "IFVG_EXTENDED";
                case ElsConstants.AC_NR_SWEEPNOEVT: return "SWEEP_NO_EVENT";
                case ElsConstants.AC_NR_SWEEPCLS: return "SWEEP_CLASSIFIED";
                case ElsConstants.AC_NR_SWEEPMAG: return "SWEEP_MAGNITUDE";
                case ElsConstants.AC_NR_SWEEPCB: return "SWEEP_CLOSEBACK";
                case ElsConstants.AC_NR_SWEEPSIG: return "SWEEP_SIGNIFICANCE";
                case ElsConstants.AC_NR_SWEEPQ: return "SWEEP_QUALITY";
                case ElsConstants.AC_NR_SWEEPDISP: return "SWEEP_DISPLACEMENT";
                case ElsConstants.AC_NR_SWEEPCONF: return "SWEEP_NO_CONFIRM";
                case ElsConstants.AC_NR_VALEVEL: return "VA_NO_LEVEL";
                case ElsConstants.AC_NR_VAAPPROACH: return "VA_APPROACH";
                case ElsConstants.AC_NR_VAEVIDENCE: return "VA_NO_EVIDENCE";
                case ElsConstants.AC_NR_VACONTROL: return "VA_NO_CONTROL";
            }
            return "?";
        }

        // MQL5:8668.
        private void AC_SymFunnelTotals(int si, out int raw, out int armed, out int plan, out int sent, out int fill)
        {
            raw = 0; armed = 0; plan = 0; sent = 0; fill = 0;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return;
            for (int a = 0; a < 9; a++)
            {
                raw += g_acFn[si, a, ElsConstants.AC_FN_RAW];
                armed += g_acFn[si, a, ElsConstants.AC_FN_ARMED];
                plan += g_acFn[si, a, ElsConstants.AC_FN_PLAN];
                sent += g_acFn[si, a, ElsConstants.AC_FN_SUBMIT];
                fill += g_acFn[si, a, ElsConstants.AC_FN_FILL];
            }
        }

        // MQL5:9068-9071. Edge-book index helpers.
        private int AC_I1(int ak, int cls) { return ak * ElsConstants.AC_CLS_N + cls; }
        private int AC_I2(int ak, int si) { return ak * ElsConstants.MAX_SYMBOLS + si; }
        private int AC_I3(int ak, int si, int r) { return (ak * ElsConstants.MAX_SYMBOLS + si) * ElsConstants.AC_RG_N + r; }
        private int AC_I4(int ak, int si, int s) { return (ak * ElsConstants.MAX_SYMBOLS + si) * ElsConstants.AC_SS_N + s; }

        // MQL5:9073.
        private void AC_NodeAdd(ACNode nd, bool reached, bool win, double R)
        {
            nd.n += 1.0;
            if (reached) nd.t1 += 1.0;
            if (win) nd.w += 1.0;
            nd.sr += R;
        }

        // MQL5:5706. Synthetic spike-bar relief on the shared spike multiple.
        private double SynSpikeMult(SymCtx S, double baseX)
        {
            if (!S.isSyn || InpSynSpikeReliefX <= 1.0) return baseX;
            return baseX * InpSynSpikeReliefX;
        }

        // MQL5:11765. IFVG-module clamp (local twin of MqlMath.Clamp; the
        // shared AC_ifvgImpulsive measure below uses it verbatim).
        private double IFVG_Clamp(double v, double lo, double hi)
        { return (v < lo) ? lo : ((v > hi) ? hi : v); }

        // MQL5:9081. Hierarchical edge estimate: global -> class -> symbol ->
        // regime/session offsets, all shrunk toward their parent (prior
        // InpACTP1Ref / 0R). Expectancy rides the same chain.
        private void AC_EdgeEstimate(int ak, int cls, int si, int rg, int ss, ACEst e)
        {
            double k = MqlMath.MathMax(1.0, InpACShrinkK);
            double pr = MqlMath.Clamp(InpACTP1Ref, 0.05, 0.95);
            int cc = (cls < 0) ? 0 : (cls >= ElsConstants.AC_CLS_N ? ElsConstants.AC_CLS_N - 1 : cls);
            int s2 = (si < 0) ? 0 : (si >= ElsConstants.MAX_SYMBOLS ? ElsConstants.MAX_SYMBOLS - 1 : si);
            int i1 = AC_I1(ak, cc);
            int i2 = AC_I2(ak, s2);
            int i3 = (rg >= 0 && rg < ElsConstants.AC_RG_N) ? AC_I3(ak, s2, rg) : -1;
            int i4 = (ss >= 0 && ss < ElsConstants.AC_SS_N) ? AC_I4(ak, s2, ss) : -1;
            double p0 = (g_acE0[ak].t1 + k * pr) / (g_acE0[ak].n + k);
            double p1 = (g_acE1[i1].t1 + k * p0) / (g_acE1[i1].n + k);
            double p2 = (g_acE2[i2].t1 + k * p1) / (g_acE2[i2].n + k);
            double p3 = (i3 >= 0) ? (g_acE3[i3].t1 + k * p2) / (g_acE3[i3].n + k) : p2;
            double p4 = (i4 >= 0) ? (g_acE4[i4].t1 + k * p2) / (g_acE4[i4].n + k) : p2;
            e.p = MqlMath.Clamp(p2 + (p3 - p2) + (p4 - p2), 0.02, 0.98);
            double n3 = (i3 >= 0) ? g_acE3[i3].n : 0.0;
            double n4 = (i4 >= 0) ? g_acE4[i4].n : 0.0;
            e.neff = g_acE2[i2].n + 0.5 * (n3 + n4);
            double sd = MqlMath.MathSqrt(e.p * (1.0 - e.p) / (e.neff + k + 1.0));
            e.pLcb = e.p - sd;
            double v0 = g_acE0[ak].sr / (g_acE0[ak].n + k);
            double v1 = (g_acE1[i1].sr + k * v0) / (g_acE1[i1].n + k);
            double v2 = (g_acE2[i2].sr + k * v1) / (g_acE2[i2].n + k);
            double v3 = (i3 >= 0) ? (g_acE3[i3].sr + k * v2) / (g_acE3[i3].n + k) : v2;
            double v4 = (i4 >= 0) ? (g_acE4[i4].sr + k * v2) / (g_acE4[i4].n + k) : v2;
            e.evr = MqlMath.Clamp(v2 + (v3 - v2) + (v4 - v2), -2.0, 3.0);
            e.evrUcb = e.evr + 0.9 / MqlMath.MathSqrt(e.neff + k + 1.0);
        }

        // MQL5:9112. Edge deficit -> size target: full size at no deficit,
        // down to InpACEdgeSizeFloor on deep proof of negative edge.
        private double AC_EdgeTarget(ACEst e)
        {
            double conf = e.neff / (e.neff + MqlMath.MathMax(1.0, InpACConfN));
            double refP = MqlMath.Clamp(InpACTP1Ref, 0.05, 0.95);
            double defP = MqlMath.Clamp((refP - e.pLcb) / MqlMath.MathMax(0.05, refP), 0.0, 1.0);
            double defE = MqlMath.Clamp((-0.05 - e.evrUcb) / 0.35, 0.0, 1.0);
            double deficit = 1.0 - (1.0 - 0.7 * defP) * (1.0 - defE);
            return 1.0 - (1.0 - MqlMath.Clamp(InpACEdgeSizeFloor, 0.2, 1.0)) * conf * deficit;
        }

        // MQL5:9122. Slew the stored symbol-level multiplier toward target:
        // fast down (-0.25), slow up (+0.06) per update.
        private void AC_EdgeSlew(int ak, int si, int cls)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return;
            ACEst e = new ACEst();
            AC_EdgeEstimate(ak, cls, si, -1, -1, e);
            double target = AC_EdgeTarget(e);
            int m = ak * ElsConstants.MAX_SYMBOLS + si;
            double cur = g_acMult[m];
            if (cur <= 0.0) cur = 1.0;
            cur += MqlMath.Clamp(target - cur, -0.25, 0.06);
            g_acMult[m] = MqlMath.Clamp(cur, MqlMath.Clamp(InpACEdgeSizeFloor, 0.2, 1.0), 1.0);
        }

        // MQL5:9135. Composed size multiplier: slewed base x regime/session
        // specific evidence (at most -20% from the specific leg).
        private double AC_EdgeSizeMult(int si, SymCtx S, SetupCandidate c)
        {
            if (!(InpACEnable && InpACEdge)) return 1.0;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 1.0;
            int ak = AC_AK((int)c.arch, c.route);
            double baseX = g_acMult[ak * ElsConstants.MAX_SYMBOLS + si];
            if (baseX <= 0.0) baseX = 1.0;
            ACEst e = new ACEst();
            AC_EdgeEstimate(ak, (int)S.cls, si, (int)S.regime, AC_SessBucket(), e);
            double t = AC_EdgeTarget(e);
            double specific = MqlMath.Clamp(1.0 - 0.5 * (1.0 - t), 0.80, 1.0);
            return MqlMath.Clamp(baseX * specific, MqlMath.Clamp(InpACEdgeSizeFloor, 0.2, 1.0) * 0.8, 1.0);
        }

        // MQL5:9149. Route advisor: prefer the alternate route when its edge
        // beats the default by 4pt with no worse lower bound; thin samples
        // explore deterministically (seeded by bar time, no RNG).
        private bool AC_PreferRoute(SymCtx S, int arch, int defRoute, int altRoute, DateTime barTime)
        {
            if (!(InpACEnable && InpACEdge)) return false;
            int si = S.selfIdx;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return false;
            ACEst ea = new ACEst(), ed = new ACEst();
            int rg = (int)S.regime;
            int ss = AC_SessBucket();
            AC_EdgeEstimate(AC_AK(arch, altRoute), (int)S.cls, si, rg, ss, ea);
            AC_EdgeEstimate(AC_AK(arch, defRoute), (int)S.cls, si, rg, ss, ed);
            if (ea.neff < 6.0)
            {
                long seed = ((long)MqlTime.ToUnix(barTime) / 60 + (long)si * 13 + (long)arch * 7) % 100;
                return (seed < (long)(MqlMath.Clamp(InpACExploreP, 0.0, 1.0) * 100.0));
            }
            return (ea.p >= ed.p + 0.04 && ea.pLcb >= ed.pLcb - 0.02);
        }

        // MQL5:9167. Half-life decay over the whole book (factor precomputed).
        private void AC_EdgeDecay(double f)
        {
            for (int i = 0; i < ElsConstants.AC_AK_N; i++)
            { g_acE0[i].n *= f; g_acE0[i].t1 *= f; g_acE0[i].w *= f; g_acE0[i].sr *= f; }
            for (int i = 0; i < ElsConstants.AC_AK_N * ElsConstants.AC_CLS_N; i++)
            { g_acE1[i].n *= f; g_acE1[i].t1 *= f; g_acE1[i].w *= f; g_acE1[i].sr *= f; }
            for (int i = 0; i < ElsConstants.AC_AK_N * ElsConstants.MAX_SYMBOLS; i++)
            { g_acE2[i].n *= f; g_acE2[i].t1 *= f; g_acE2[i].w *= f; g_acE2[i].sr *= f; }
            for (int i = 0; i < ElsConstants.AC_AK_N * ElsConstants.MAX_SYMBOLS * ElsConstants.AC_RG_N; i++)
            { g_acE3[i].n *= f; g_acE3[i].t1 *= f; g_acE3[i].w *= f; g_acE3[i].sr *= f; }
            for (int i = 0; i < ElsConstants.AC_AK_N * ElsConstants.MAX_SYMBOLS * ElsConstants.AC_SS_N; i++)
            { g_acE4[i].n *= f; g_acE4[i].t1 *= f; g_acE4[i].w *= f; g_acE4[i].sr *= f; }
        }

        // MQL5:9181. Record one completed trade into every applicable level.
        // (Called from the D8 close path; the learner read path is live now.)
        private void AC_EdgeUpdate(int ak, int cls, int si, int rg, int ss,
            bool reached, bool win, double R)
        {
            int cc = (cls < 0) ? 0 : (cls >= ElsConstants.AC_CLS_N ? ElsConstants.AC_CLS_N - 1 : cls);
            AC_NodeAdd(g_acE0[ak], reached, win, R);
            AC_NodeAdd(g_acE1[AC_I1(ak, cc)], reached, win, R);
            if (si >= 0 && si < ElsConstants.MAX_SYMBOLS)
            {
                AC_NodeAdd(g_acE2[AC_I2(ak, si)], reached, win, R);
                if (rg >= 0 && rg < ElsConstants.AC_RG_N) AC_NodeAdd(g_acE3[AC_I3(ak, si, rg)], reached, win, R);
                if (ss >= 0 && ss < ElsConstants.AC_SS_N) AC_NodeAdd(g_acE4[AC_I4(ak, si, ss)], reached, win, R);
                AC_EdgeSlew(ak, si, cc);
            }
        }

        // MQL5:9196. 2-minute cadence decay + re-slew of touched (ak,symbol)
        // cells. (Called from the D8 housekeeping tick.)
        private void AC_EdgeTick()
        {
            DateTime now = TimeCurrent();
            // MQL5 compares to datetime 0; default(DateTime) predates Unix0,
            // so <= keeps the first-call arm with identical behaviour.
            if (g_acLastDecay <= Unix0) { g_acLastDecay = now; return; }
            long dt = (long)(now - g_acLastDecay).TotalSeconds;
            if (dt < 120) return;
            g_acLastDecay = now;
            double hl = MqlMath.MathMax(1.0, InpACEdgeHalfLifeH) * 3600.0;
            AC_EdgeDecay(MqlMath.MathPow(0.5, (double)dt / hl));
            for (int si = 0; si < g_symCount && si < ElsConstants.MAX_SYMBOLS; si++)
                for (int ak = 0; ak < ElsConstants.AC_AK_N; ak++)
                    if (g_acE2[AC_I2(ak, si)].n > 0.5)
                        AC_EdgeSlew(ak, si, (int)g_ctx[si].cls);
        }

        // MQL5:9580. An accepted opposite break vetoes an early reversal.
        private bool AC_OpposingBreakAccepted(SymCtx S, int dir, DateTime now, int maxAgeBars)
        {
            for (int bk = 0; bk < S.sbreakCount; bk++)
            {
                if (!S.sbreak[bk].active || S.sbreak[bk].dir != -dir) continue;
                if (!S.sbreak[bk].accepted || S.sbreak[bk].closes_beyond < 2) continue;
                if (AgeBars(S.sbreak[bk].time, now) > maxAgeBars) continue;
                return true;
            }
            return false;
        }

        // MQL5:9617. Execution economics 0..1: spread in the symbol's OWN
        // running base units. 1.0 at or below normal, 0.0 at 3x base.
        private double AC_EconScore(SymCtx S)
        {
            double baseX = MqlMath.MathMax(1.0, S.spreadBase);
            double ratio = S.spreadPts / baseX;
            if (ratio <= 1.25) return 1.0;
            if (ratio >= 3.0) return 0.0;
            return MqlMath.Clamp((3.0 - ratio) / 1.75, 0.0, 1.0);
        }

        // MQL5:9629. Route-conditioned learned edge 0..1 (0.5 = neutral).
        private double AC_LearnedRoute(SymCtx S, int arch, int route)
        {
            if (!(InpACEnable && InpACEdge)) return 0.5;
            ACEst e = new ACEst();
            AC_EdgeEstimate(AC_AK(arch, route), (int)S.cls, S.selfIdx, (int)S.regime, AC_SessBucket(), e);
            if (e.neff < 6.0) return 0.5;
            return MqlMath.Clamp(e.p, 0.0, 1.0);
        }

        // MQL5:9641. ONE weighting table for every consumer: structural
        // 0.20, displacement 0.20, setupQ 0.15, timing 0.10, extension 0.15,
        // economics 0.10, learned 0.10.
        private double AC_Confidence(ACEvidence e)
        {
            e.structural = MqlMath.Clamp(e.structural, 0.0, 1.0);
            e.displacement = MqlMath.Clamp(e.displacement, 0.0, 1.0);
            e.setupQ = MqlMath.Clamp(e.setupQ, 0.0, 1.0);
            e.timing = MqlMath.Clamp(e.timing, 0.0, 1.0);
            e.extension = MqlMath.Clamp(e.extension, 0.0, 1.0);
            e.economics = MqlMath.Clamp(e.economics, 0.0, 1.0);
            e.learned = MqlMath.Clamp(e.learned, 0.0, 1.0);
            e.total = 0.20 * e.structural + 0.20 * e.displacement + 0.15 * e.setupQ
                    + 0.10 * e.timing + 0.15 * e.extension + 0.10 * e.economics
                    + 0.10 * e.learned;
            return e.total;
        }

        // MQL5:9661. Breakout-subsystem reset (OnInit slice; the static
        // October-fitted hour mask is superseded by the walk-forward book
        // unless InpV88HourWalkFwd is off).
        private void BrkInitReset()
        {
            for (int h = 0; h < 24; h++) g_brkHourBlock[h] = false;
            for (int a = 0; a < ElsConstants.MAX_SYMBOLS; a++)
            {
                g_brkConsecLoss[a] = 0;
                g_brkSuspendUntil[a] = Unix0;
                for (int h = 0; h < 24; h++)
                {
                    g_brkHourR[a, h] = 0.0;
                    g_brkHourN[a, h] = 0;
                }
            }
            g_brkHourBlockN = 0; g_brkHourLearnN = 0; g_brkRVOLN = 0; g_brkCompN = 0;
            g_brkStallN = 0; g_brkBreakSusp = 0; g_brkBreakBlk = 0;
            g_brkFailEvt = 0; g_brkFailDup = 0; g_brkFailInval = 0; g_brkFailSkip = 0;
            g_brkReclN = 0; g_brkRaidN = 0; g_brkRVOLSoft = 0; g_brkRVOLUnk = 0;
            g_brkCompFuel = 0; g_fvgRankEval = 0; g_fvgRankSw = 0; g_swpSoftQ = 0;
            g_swpTermAcc = 0; g_swpTermFail = 0; g_swpTermExp = 0;
            g_awRiskBlow = 0; g_awRiskBlowMax = 0.0;
            if (!InpV88HourWalkFwd)
                BrkHourParse();
        }

        // MQL5:9690. Parse "6-9,13-14" / "6,7" / "6" hour specs into the mask.
        private void BrkHourParse()
        {
            string spec = InpHourMaskV68;
            spec = spec.Trim();
            if (spec.Length == 0) return;
            string[] parts = spec.Split(',');
            for (int k = 0; k < parts.Length; k++)
            {
                string tok = parts[k].Trim();
                if (tok.Length == 0) continue;
                int dash = tok.IndexOf('-');
                if (dash > 0)
                {
                    int a = (int)MqlString.StringToInteger(tok.Substring(0, dash));
                    int b = (int)MqlString.StringToInteger(tok.Substring(dash + 1));
                    if (a < 0 || b < 0 || a > 23 || b > 23 || b < a) continue;
                    for (int h = a; h <= b; h++) g_brkHourBlock[h] = true;
                }
                else
                {
                    int a = (int)MqlString.StringToInteger(tok);
                    if (a >= 0 && a <= 23) g_brkHourBlock[a] = true;
                }
            }
        }

        // MQL5:9721. Mean true range over the last nBars closed M1 bars.
        private double BrkMeanTR(SymCtx S, int nBars)
        {
            int cap = S.m1.Count;
            if (nBars < 2 || cap < nBars + 2) return 0.0;
            double s = 0.0;
            for (int k = 1; k <= nBars; k++)
            {
                double pc = S.m1[k + 1].Close;
                double tr = MqlMath.MathMax(S.m1[k].High, pc) - MqlMath.MathMin(S.m1[k].Low, pc);
                if (tr > 0.0) s += tr;
            }
            return s / (double)nBars;
        }

        // MQL5:9737. Crabel compression ratio: fast (6) vs slow (50) mean TR.
        private double BrkCompRatio(SymCtx S)
        {
            double slow = BrkMeanTR(S, 50);
            if (slow <= 0.0) return 0.0;
            return BrkMeanTR(S, 6) / slow;
        }

        // MQL5:9750. Mean TR of the nBars bars ENDING at series index from
        // (inclusive) - anchors compression to before a specific break.
        private double BrkMeanTRAt(SymCtx S, int from, int nBars)
        {
            int cap = S.m1.Count;
            if (from < 1 || nBars < 2 || cap < from + nBars + 1) return 0.0;
            double s = 0.0;
            for (int k = from; k < from + nBars; k++)
            {
                double pc = S.m1[k + 1].Close;
                double tr = MqlMath.MathMax(S.m1[k].High, pc) - MqlMath.MathMin(S.m1[k].Low, pc);
                if (tr > 0.0) s += tr;
            }
            return s / (double)nBars;
        }

        // MQL5:9768. PRE-break compression for the break at series index bb:
        // bars strictly BEFORE the break bar (the move itself can no longer
        // pollute the measure).
        private double BrkCompRatioPre(SymCtx S, int bb)
        {
            double slow = BrkMeanTRAt(S, bb + 1, 50);
            if (slow <= 0.0) return 0.0;
            return BrkMeanTRAt(S, bb + 1, 6) / slow;
        }

        // MQL5:9779. Feed the symbol's break-bar RVOL ring (one sample per
        // break EVENT; the detector re-evaluates the same break every pass).
        private void BrkRVOLFeed(int si, double rv, DateTime evtT)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || rv <= 0.0) return;
            if (g_rvolLastT[si] == evtT) return;
            g_rvolLastT[si] = evtT;
            g_rvolHist[si, g_rvolHistIdx[si]] = rv;
            g_rvolHistIdx[si] = (g_rvolHistIdx[si] + 1) % ElsConstants.BRK_RVOL_HIST;
            if (g_rvolHistN[si] < ElsConstants.BRK_RVOL_HIST) g_rvolHistN[si]++;
        }

        // MQL5:9795. Participation evidence 0..1 from the symbol-relative
        // percentile of the break-bar RVOL in its OWN distribution (0.5 at
        // the median; unknown volume is explicitly NEUTRAL and counted).
        private double BrkRVOLEvidence(int si, double rv, DateTime evtT, out bool known)
        {
            known = false;
            if (rv <= 0.0) { g_brkRVOLUnk++; return 0.5; }
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 0.5;
            BrkRVOLFeed(si, rv, evtT);
            int n = g_rvolHistN[si];
            if (n < InpBrkRVOLHistMin) { g_brkRVOLUnk++; return 0.5; }
            int below = 0;
            for (int k = 0; k < n; k++)
                if (g_rvolHist[si, k] < rv) below++;
            known = true;
            double p = (double)below / (double)n;
            return MqlMath.Clamp(0.25 + 0.75 * p, 0.25, 1.0);
        }

        // MQL5:9812-9830. Dedup ring for processed failed-break events.
        private bool BrkFailSeen(int si, ulong key)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || key == 0) return false;
            for (int k = 0; k < ElsConstants.BRK_FAIL_RING; k++)
                if (g_brkFailDoneId[si, k] == key) return true;
            return false;
        }

        private void BrkFailMark(int si, ulong key)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || key == 0) return;
            g_brkFailDoneId[si, g_brkFailDoneIdx[si]] = key;
            g_brkFailDoneIdx[si] = (g_brkFailDoneIdx[si] + 1) % ElsConstants.BRK_FAIL_RING;
        }

        // MQL5:9834. Multi-dimension FVG zone ranking score (0..1): origin
        // displacement quality, freshness, reaction, invalidation economy,
        // target room, net-payoff proxy. An older, better-located zone may
        // beat the newest one.
        private double FVGZoneRankScore(SymCtx S, ZoneObject z, int dir, double reactS,
            double atr, DateTime now, int max_age)
        {
            double qZ = FVGQualityScore(S, z, dir, reactS);
            double dispQ = 0.0;
            if (z.origin_disp_id > 0)
                for (int dk = 0; dk < S.dispCount; dk++)
                    if (S.disps[dk].active && S.disps[dk].disp_id == z.origin_disp_id)
                    { dispQ = MqlMath.Clamp(S.disps[dk].composite_score / 100.0, 0.0, 1.0); break; }
            int age = AgeBars(z.created, now);
            double fresh = 1.0 - MqlMath.Clamp((double)age / (double)MqlMath.MathMax(1, max_age), 0.0, 1.0);
            double react = (reactS >= 0.0) ? MqlMath.Clamp(reactS / 100.0, 0.0, 1.0) : 0.5;
            double spanATR = (atr > 0.0) ? (z.z_high - z.z_low) / atr : 0.0;
            double invEcon = MqlMath.Clamp(1.0 - spanATR / 1.5, 0.0, 1.0);
            double edge = (dir > 0) ? z.z_high : z.z_low;
            double tgt = (dir > 0) ? ((S.lastSHvalid && S.lastSHprice > edge) ? S.lastSHprice : edge + 2.0 * atr)
                                   : ((S.lastSLvalid && S.lastSLprice < edge) ? S.lastSLprice : edge - 2.0 * atr);
            double roomATR = (atr > 0.0) ? MqlMath.MathAbs(tgt - edge) / atr : 0.0;
            double room = MqlMath.Clamp(roomATR / 3.0, 0.0, 1.0);
            double stopDist = MqlMath.MathMax(S.point, (dir > 0) ? (edge - z.z_low) : (z.z_high - edge));
            double grossRR = (atr > 0.0) ? MqlMath.MathAbs(tgt - edge) / (stopDist + 0.15 * atr) : 0.0;
            double payoff = MqlMath.Clamp((grossRR - 1.0) / 2.0, 0.0, 1.0);
            return 0.30 * qZ + 0.15 * dispQ + 0.10 * fresh + 0.15 * react
                 + 0.10 * invEcon + 0.10 * room + 0.10 * payoff;
        }

        // MQL5:9861. Median tick volume of the nBars bars BEFORE the break bar.
        private double BrkTickMedian(SymCtx S, int from, int nBars)
        {
            int cap = S.m1.Count;
            if (from < 1 || nBars < 3) return 0.0;
            List<double> v = new List<double>(nBars);
            for (int k = 1; k <= nBars; k++)
            {
                int idx = from + k;
                if (idx >= cap) break;
                v.Add((double)S.m1[idx].TickVolume);
            }
            if (v.Count < 3) return 0.0;
            v.Sort();
            int n = v.Count;
            return (n % 2 == 1) ? v[n / 2] : 0.5 * (v[n / 2 - 1] + v[n / 2]);
        }

        // MQL5:9882. Break-bar relative volume vs the prior tape median.
        private double BrkBreakRVOL(SymCtx S, int bb)
        {
            if (bb < 1 || bb >= S.m1.Count) return 0.0;
            double med = BrkTickMedian(S, bb, MqlMath.MathMax(5, InpBrkRVOLBars));
            if (med <= 0.0) return 0.0;
            return (double)S.m1[bb].TickVolume / med;
        }

        // MQL5:11498. News-spike bar: range > mult x ATR (bar i, closed bars;
        // optionally also i+1, the preceding bar).
        private bool AC_SpikeBar(SymCtx S, int i, double atr, double mult, bool withPrev)
        {
            if (mult <= 0.0 || atr <= 0.0) return false;
            if (i < 1 || i + 1 >= S.m1.Count) return false;   // MQL5: M1_HISTORY - 2
            if ((S.m1[i].High - S.m1[i].Low) > mult * atr) return true;
            if (withPrev && (S.m1[i + 1].High - S.m1[i + 1].Low) > mult * atr) return true;
            return false;
        }

        // MQL5:11862. Impulsiveness of a disrespect/break move, 0..1. Shared
        // with the BREAKOUT module (drift-break veto). The i >= Count guard
        // returns the same neutral 0.5 the MQL5 thin-data path yields.
        private double AC_ifvgImpulsive(SymCtx S, int i, double atr, int driftBars)
        {
            if (atr <= 0.0 || i < 1 || i >= S.m1.Count) return 0.5;
            int db = MqlMath.MathMax(1, driftBars);
            double range = S.m1[i].High - S.m1[i].Low;
            double body = MqlMath.MathAbs(S.m1[i].Close - S.m1[i].Open);
            double bodyR = (range > 0.0) ? body / range : 0.0;
            double relR = range / atr;
            double sumR = 0.0; int nb = 0;
            for (int k = i + 1; k <= i + db && k < S.m1.Count; k++)
            { sumR += (S.m1[k].High - S.m1[k].Low); nb++; }
            double driftR = (nb > 0) ? (sumR / nb) / atr : 1.0;
            double s = 0.45 * IFVG_Clamp(bodyR, 0.0, 1.0)
                     + 0.30 * IFVG_Clamp(relR / 1.2, 0.0, 1.0)
                     + 0.25 * IFVG_Clamp((1.4 - driftR) / 1.0, 0.0, 1.0);
            return IFVG_Clamp(s, 0.0, 1.0);
        }

        // MQL5:10910. Progressive CHoCH reversal score: sweep + displacement
        // (+ its quality) + classification + zone reaction + momentum lean.
        private double AC_ChochScore(SymCtx S, SetupCandidate c, bool has_zone, bool confirmed)
        {
            double s = 0.0;
            if (c.sweep_id > 0) s += 0.22;
            if (c.disp_id > 0)
            {
                s += 0.12;
                for (int dk = 0; dk < S.dispCount; dk++)
                    if (S.disps[dk].disp_id == c.disp_id)
                    { s += 0.10 * MqlMath.Clamp(S.disps[dk].composite_score / 100.0, 0.0, 1.0); break; }
            }
            s += confirmed ? 0.20 : 0.08;
            if (has_zone) s += 0.08 + 0.10 * MqlMath.Clamp(c.react_score / 100.0, 0.0, 1.0);
            if ((double)c.dir * (S.m1[1].Close - S.m1[1].Open) > 0.0) s += 0.05;
            return MqlMath.Clamp(s, 0.0, 1.0);
        }

        // MQL5:10526. BREAKOUT candidate builder. FAST = market continuation
        // on the live break; STD/RETEST = touch-trigger at the displacement
        // retest. Stop from the opposite swing (or displacement aux) with
        // the breakout noise-band floor; attribution nudge for pool/sweep
        // level matches.
        private bool AC_BrkBuild(SymCtx S, SetupCandidate c, int dir, DateTime now, int route,
            MarketEvent bos, MarketEvent dp, ulong brkId, ulong swId,
            ulong poolId, ulong dispId, double accP, int brkCloses,
            double ev, bool provisional)
        {
            InitCandidate(c, ENUM_ARCHETYPE.ARCH_BREAKOUT, dir);
            double atr = CandATR(S);
            double buf = InpSLBufferATR * atr;
            if (route == ElsConstants.AC_RT_FAST)
            {
                c.entry_ref = S.m1[1].Close;
                c.trig = ENUM_TRIG.TRIG_MARKET;
                c.trig_level = c.entry_ref;
            }
            else
            {
                c.entry_ref = dp.level;
                c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                c.trig_level = dp.level;
            }
            c.chain_id = (int)MqlTime.ToUnix(bos.time);
            c.pool_id = poolId;
            c.sweep_id = swId;
            c.disp_id = dispId;
            c.break_id = brkId;
            c.zone_q = provisional ? (0.35 + 0.30 * MqlMath.Clamp(ev, 0.0, 1.0))
                                   : (0.50 + 0.50 * MqlMath.Clamp(accP / 100.0, 0.0, 1.0));
            if (poolId == 0 && swId == 0) g_brkLvlMiss++;
            else if (InpBrkLevelMatchATR > 0.0) c.zone_q = MqlMath.MathMin(1.0, c.zone_q * 1.10);
            c.route = route;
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
            double baseX;
            if (dir > 0)
                baseX = (S.lastSLvalid && S.lastSLprice < dp.level) ? S.lastSLprice : dp.aux;
            else
                baseX = (S.lastSHvalid && S.lastSHprice > dp.level) ? S.lastSHprice : dp.aux;
            c.sl_struct = baseX - (double)dir * buf;
            if (InpBrkSLFloorATR > 0.0 && atr > 0.0)
            {
                double brkFloor = InpBrkSLFloorATR * atr;
                if (MqlMath.MathAbs(c.entry_ref - c.sl_struct) < brkFloor)
                    c.sl_struct = c.entry_ref - (double)dir * brkFloor;
            }
            if (!SetCommonTargets(S, c, true)) return false;
            int ttl = InpCandLifeBars;
            if (route == ElsConstants.AC_RT_FAST) ttl = MqlMath.MathMax(3, InpCandLifeBars / 3);
            else if (provisional) ttl = MqlMath.MathMax(4, (InpCandLifeBars * 2) / 3);
            c.expires = now.AddSeconds(ttl * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("BOS@{0} disp={1}ATR accept={2} closes={3}{4} {5}{6} ev={7}",
                PriceToStr(S, bos.level), MqlString.DoubleToString(dp.strength, 1),
                MqlString.DoubleToString(accP, 0), brkCloses,
                poolId > 0 ? " +pool" : "", AC_RouteStr(route),
                provisional ? " (near-accepted)" : "", MqlString.DoubleToString(ev, 2));
            return true;
        }

        // MQL5:10614. A failed break (reclaim / raid re-class) kills the
        // continuation premise - but only for the candidates of THAT break
        // event: registry break_id match, or chain-time inside the 3-bar
        // tolerance. Same-event repeats dedup through the per-symbol ring.
        private void AC_FailedBreakInvalidate(SymCtx S, int dir, string why,
            ulong brkId, double evtLevel, DateTime evtTime, bool isReclaim)
        {
            int si = S.selfIdx;
            ulong key = (brkId > 0)
                ? brkId
                : unchecked((ulong)(((long)MqlTime.ToUnix(evtTime) / 60) ^ (long)(evtLevel / (S.point > 0.0 ? S.point : 0.00001))));
            if (!InpBrkInvScope)
            {
                for (int k = 0; k < S.candCount; k++)
                {
                    if (S.cands[k].arch != ENUM_ARCHETYPE.ARCH_BREAKOUT || S.cands[k].dir != dir) continue;
                    if (S.cands[k].state != ENUM_CAND_STATE.CAND_ACTIVE) continue;
                    S.cands[k].state = ENUM_CAND_STATE.CAND_INVALID;
                    g_st.invalidated++;
                    TelemetryFinal(S, S.cands[k], "FAILED_BREAK", ENUM_REJECT.REJ_INVALIDATED);
                    g_brkFailInval++;
                }
                DiagLog(ElsConstants.DIAG_INFO, S.sym, MqlString.StringFormat("BREAKOUT {0} FAILED ({1}) - continuation candidates invalidated, reversal watch",
                    (dir > 0 ? "BUY" : "SELL"), why));
                return;
            }
            if (BrkFailSeen(si, key))
            {
                g_brkFailDup++;
                return;
            }
            BrkFailMark(si, key);
            g_brkFailEvt++;
            if (isReclaim) g_brkReclN++;
            else g_brkRaidN++;
            int nInv = 0, nSkip = 0;
            for (int k = 0; k < S.candCount; k++)
            {
                if (S.cands[k].arch != ENUM_ARCHETYPE.ARCH_BREAKOUT || S.cands[k].dir != dir) continue;
                if (S.cands[k].state != ENUM_CAND_STATE.CAND_ACTIVE) continue;
                bool same = false;
                if (brkId > 0 && S.cands[k].break_id == brkId)
                    same = true;
                else if (brkId > 0 && S.cands[k].break_id > 0)
                { nSkip++; continue; }
                else if (S.cands[k].chain_id > 0)
                {
                    long dsec = (long)S.cands[k].chain_id - (long)MqlTime.ToUnix(evtTime);
                    same = (MqlMath.MathAbs((double)dsec) <= 3.0 * (double)ElsConstants.SECONDS_PER_M1);
                    if (!same) { nSkip++; continue; }
                }
                else
                { nSkip++; continue; }
                if (!same) continue;
                S.cands[k].state = ENUM_CAND_STATE.CAND_INVALID;
                g_st.invalidated++;
                TelemetryFinal(S, S.cands[k], "FAILED_BREAK", ENUM_REJECT.REJ_INVALIDATED);
                nInv++;
            }
            g_brkFailInval += nInv;
            g_brkFailSkip += nSkip;
            DiagLog(ElsConstants.DIAG_INFO, S.sym, MqlString.StringFormat(
                "BREAKOUT {0} FAILED ({1}) - {2} event-scoped candidate(s) invalidated, {3} other-event left alive, reversal watch",
                (dir > 0 ? "BUY" : "SELL"), why, nInv, nSkip));
        }

        // MQL5:10678. REBUILT BREAKOUT detector: BOS + displacement linked
        // within 3 bars, news-spike + drift-break vetoes, soft RVOL and
        // pre-break compression evidence, FSM/registry acceptance (a
        // confirmed reclaim of THIS event is authoritative), graded evidence
        // through the common confidence engine. Near-accepted breaks take
        // the retest route; strong, clean, unextended breaks may take FAST.
        private bool AC_DetectBreakout(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            if (!(InpACEnable && InpACRebuiltDetectors)) return DetectBreakout(S, dir, now, c);
            int si = S.selfIdx;
            int arch = (int)ENUM_ARCHETYPE.ARCH_BREAKOUT;
            if (InpBrkBreakerN > 0 && si >= 0 && si < ElsConstants.MAX_SYMBOLS && now < g_brkSuspendUntil[si])
            { g_brkBreakBlk++; AC_Near(si, arch, ElsConstants.AC_NR_NOACCEPT); return false; }
            MarketEvent bos, dp;
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_BOS_UP : ENUM_EVENT_TYPE.EV_BOS_DN, dir, now, 10, out bos)) { AC_Near(si, arch, ElsConstants.AC_NR_NOEVENT); return false; }
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, dir, now, 10, out dp)) { AC_Near(si, arch, ElsConstants.AC_NR_NOEVENT); return false; }
            int apart = (int)MqlMath.MathAbs((double)(((long)MqlTime.ToUnix(dp.time) - (long)MqlTime.ToUnix(bos.time)) / (long)ElsConstants.SECONDS_PER_M1));
            if (apart > 3) { AC_Near(si, arch, ElsConstants.AC_NR_NOLINK); return false; }
            if (InpBrkSpikeVeto)
            {
                double aB = CandATR(S);
                int ab = MqlMath.MathMax(1, AgeBars(bos.time, now));
                if (aB > 0.0 && AC_SpikeBar(S, ab, aB, SynSpikeMult(S, InpIFVGSpikeATR), true))
                { g_brkSpikeVetoN++; AC_Near(si, arch, ElsConstants.AC_NR_NOLINK); return false; }
            }
            if (InpBrkImpulseVeto)
            {
                double aBI = CandATR(S);
                int abI = MqlMath.MathMax(1, AgeBars(bos.time, now));
                if (aBI > 0.0 && AC_ifvgImpulsive(S, abI, aBI, InpIFVGImpDriftBars) < InpIFVGImpulsMin)
                { g_brkImpVetoN++; AC_Near(si, arch, ElsConstants.AC_NR_NOLINK); return false; }
            }
            int bbEv = MqlMath.MathMax(1, AgeBars(bos.time, now));
            double rv = BrkBreakRVOL(S, bbEv);
            bool rvKnown;
            double rvEv = BrkRVOLEvidence(S.selfIdx, rv, bos.time, out rvKnown);
            if (InpBrkRVOLMode == 0 && InpBrkRVOLMin > 0.0 && rvKnown && rv < InpBrkRVOLMin)
            { g_brkRVOLN++; AC_Near(si, arch, ElsConstants.AC_NR_NOLINK); return false; }
            if (InpBrkRVOLMode == 1) g_brkRVOLSoft++;
            double compPre = 0.0;
            if (InpBrkCompRatioMax > 0.0 || InpBrkCompFuelMin > 0.0)
            {
                compPre = (InpBrkCompPre ? BrkCompRatioPre(S, bbEv) : BrkCompRatio(S));
                if (InpBrkCompRatioMax > 0.0 && compPre > 0.0 && compPre > InpBrkCompRatioMax)
                { g_brkCompN++; AC_Near(si, arch, ElsConstants.AC_NR_NOLINK); return false; }
            }
            bool structAligned = (S.structState == (dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BULL : ENUM_STRUCT_DIR.STRUCT_BEAR));
            bool structOpposed = (S.structState == (dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BEAR : ENUM_STRUCT_DIR.STRUCT_BULL));
            if (structOpposed || (!structAligned && !InpACBrkSoftStruct)) { AC_Near(si, arch, ElsConstants.AC_NR_STRUCT); return false; }

            ulong brkId = 0, swId = 0, poolId = 0, dispId = 0;
            int brkCloses = 0;
            bool brkAccepted = false;
            double accP = 0.0;
            {
                int diBk = DisplacementFindIndex(S, dp.time, dir);
                if (diBk >= 0) dispId = S.disps[diBk].disp_id;
            }
            for (int bk = 0; bk < S.sbreakCount; bk++)
                if (S.sbreak[bk].active && S.sbreak[bk].dir == dir)
                {
                    long dsec = (long)MqlTime.ToUnix(S.sbreak[bk].time) - (long)MqlTime.ToUnix(bos.time);
                    if (dsec >= -3 * (long)ElsConstants.SECONDS_PER_M1 && dsec <= 3 * (long)ElsConstants.SECONDS_PER_M1)
                    {
                        brkId = S.sbreak[bk].break_id;
                        brkCloses = S.sbreak[bk].closes_beyond;
                        brkAccepted = S.sbreak[bk].accepted;
                        break;
                    }
                }
            bool accFSM = false;
            bool reclaimed = false;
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
                    if (SweepClassify(S, -dir, sclBk, bestBk))
                    {
                        accP = sclBk.accP;
                        if (sclBk.cls == (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT) accFSM = true;
                        if (sclBk.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) { AC_FailedBreakInvalidate(S, dir, "raid-reclass", brkId, bos.level, bos.time, false); AC_Near(si, arch, ElsConstants.AC_NR_SWEEPREV); return false; }
                        if (sclBk.accP >= 100.0 * MqlMath.Clamp(InpBrkAcceptMinP, 0.0, 1.0)) accFSM = true;
                    }
                    if (S.swTrack[bestBk].consecBeyond >= InpBrkAcceptMinCloses &&
                        S.swTrack[bestBk].maxBeyondATR >= 0.30 &&
                        S.swTrack[bestBk].tReclaim <= Unix0)
                        accFSM = true;
                    if (S.swTrack[bestBk].tReclaim > Unix0) { accFSM = false; reclaimed = true; }
                }
            }
            bool accepted = (accFSM || (brkAccepted && brkCloses >= InpBrkAcceptMinCloses));
            if (reclaimed && InpBrkReclaimAuth) accepted = false;
            double atr = CandATR(S);

            double ext = (atr > 0.0) ? MqlMath.MathAbs(S.m1[1].Close - bos.level) / atr : 0.0;
            ACEvidence bev = new ACEvidence();
            bev.structural = (accepted ? 0.70 : 0.20)
                + 0.15 * MqlMath.Clamp((double)brkCloses / (double)MqlMath.MathMax(1, InpBrkAcceptMinCloses), 0.0, 1.0)
                + 0.15 * MqlMath.Clamp(accP / 100.0, 0.0, 1.0)
                + (structAligned ? 0.10 : 0.05);
            bev.displacement = 0.70 * MqlMath.Clamp((dp.strength - 1.0) / 2.0, 0.0, 1.0)
                + (poolId > 0 ? 0.30 : 0.0);
            bev.setupQ = (brkAccepted ? 0.60 : 0.30)
                + 0.20 * MqlMath.Clamp(accP / 100.0, 0.0, 1.0)
                + 0.20 * MqlMath.Clamp((double)brkCloses / (double)MqlMath.MathMax(2, 2 * InpBrkAcceptMinCloses), 0.0, 1.0);
            bev.timing = accepted ? 0.80 : 0.35;
            bev.extension = (InpACBrkMaxExtATR > 0.0)
                ? MqlMath.Clamp(1.0 - ext / InpACBrkMaxExtATR, 0.0, 1.0) : 0.5;
            bev.economics = AC_EconScore(S);
            bev.learned = AC_LearnedRoute(S, arch, accepted ? ElsConstants.AC_RT_STD : ElsConstants.AC_RT_RETEST);
            bev.setupQ += 0.12 * (rvEv - 0.5);
            bev.displacement += 0.08 * (rvEv - 0.5);
            if (InpBrkCompFuelMin > 0.0 && compPre > 0.0 && compPre < InpBrkCompFuelMin)
            { bev.setupQ += 0.10 * (1.0 - compPre / InpBrkCompFuelMin); g_brkCompFuel++; }
            FP_BlendTiming(ref bev.timing, FP_FlowComponent(S, dir));

            double ev = AC_Confidence(bev);
            if (ext > InpACBrkMaxExtATR) ev -= 0.15;
            ev = MqlMath.Clamp(ev, 0.0, 1.0);

            bool provisional = false;
            if (!accepted)
            {
                if (reclaimed)
                {
                    AC_FailedBreakInvalidate(S, dir, "reclaim", brkId, bos.level, bos.time, true);
                    AC_Near(si, arch, ElsConstants.AC_NR_RECLAIM);
                    return false;
                }
                if (ev < InpACBrkEarlyMin || (brkCloses < 1 && accP < 40.0)) { AC_Near(si, arch, ElsConstants.AC_NR_NOACCEPT); return false; }
                provisional = true;
            }

            int route = provisional ? ElsConstants.AC_RT_RETEST : ElsConstants.AC_RT_STD;
            bool econOK = (bev.economics >= 0.50);
            bool tryFast = (!provisional && !InpACBrkConfRoute && dp.strength >= InpACBrkFastDisp &&
                ext <= InpACBrkFastExtATR && econOK);
            if (tryFast && AC_PreferRoute(S, arch, ElsConstants.AC_RT_STD, ElsConstants.AC_RT_FAST, now)) route = ElsConstants.AC_RT_FAST;

            bool ok = AC_BrkBuild(S, c, dir, now, route, bos, dp, brkId, swId, poolId, dispId, accP, brkCloses, ev, provisional);
            if (!ok && route == ElsConstants.AC_RT_FAST)
            {
                route = ElsConstants.AC_RT_STD;
                ok = AC_BrkBuild(S, c, dir, now, route, bos, dp, brkId, swId, poolId, dispId, accP, brkCloses, ev, provisional);
            }
            if (!ok) { AC_Near(si, arch, ElsConstants.AC_NR_RR); return false; }
            return true;
        }

        // MQL5:10927. REBUILT CHOCH_REV detector: classified CHoCH event with
        // an optional FVG/OB reaction zone born at/after the break. An
        // unconfirmed CHoCH needs the zone (touch route, never market) plus
        // the progressive reversal score and no accepted opposing break.
        private bool AC_DetectChoch(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            if (!(InpACEnable && InpACRebuiltDetectors)) return DetectChochReversal(S, dir, now, c);
            int si = S.selfIdx;
            int arch = (int)ENUM_ARCHETYPE.ARCH_CHOCH_REV;
            bool confirmed = true;
            if (InpChochRequireConfirm) confirmed = ChochConfirmedRecently(S, dir, 10, true);
            MarketEvent ch;
            if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, now, 10, out ch)) { AC_Near(si, arch, ElsConstants.AC_NR_NOEVENT); return false; }

            ZoneObject z = null;
            bool has_zone = false;
            if (GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, dir, InpFVGExpiryBars, now, out z) && z.created >= ch.time)
                has_zone = true;
            else if (GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, dir, InpOBExpiryBars, now, out z) && z.created >= ch.time)
                has_zone = true;
            if (!confirmed && !has_zone) { AC_Near(si, arch, ElsConstants.AC_NR_NOZONE); return false; }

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

            double rv = AC_ChochScore(S, c, has_zone, confirmed);
            if (!confirmed)
            {
                if (rv < InpACChochEarlyMin) { AC_Near(si, arch, ElsConstants.AC_NR_LOWSCORE); return false; }
                if (AC_OpposingBreakAccepted(S, dir, now, 6)) { AC_Near(si, arch, ElsConstants.AC_NR_OPPOSING); return false; }
                c.route = ElsConstants.AC_RT_EARLY;
                c.zone_q = 0.30 + 0.40 * rv;
            }

            double baseX;
            if (dir > 0)
                baseX = S.lastSLvalid ? S.lastSLprice : ch.level - atr;
            else
                baseX = S.lastSHvalid ? S.lastSHprice : ch.level + atr;
            c.sl_struct = baseX - (double)dir * buf;

            if (!SetCommonTargets(S, c, false)) { AC_Near(si, arch, ElsConstants.AC_NR_RR); return false; }
            c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("CHoCH@{0}{1} {2} rv={3}", PriceToStr(S, ch.level),
                has_zone ? " +zone" : " market", AC_RouteStr(c.route), MqlString.DoubleToString(rv, 2));
            return true;
        }

        // MQL5:11017. REBUILT FVG_RETEST detector. FIRST-TOUCH route: a
        // FRESH, high-quality continuation gap with its origin displacement
        // and clean economics arms a touch-trigger at the near edge before
        // the first retest (FAST = EE-confirmed on the touch). RETEST route:
        // a RETESTED zone with a fresh active retest, ranked across ALL
        // viable zones (not newest-wins); moderate zones take the SLOW
        // confirm-on-touch route instead of dying.
        private bool AC_DetectFVG(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            if (!(InpACEnable && InpACRebuiltDetectors)) return DetectFVGRetest(S, dir, now, c);
            int si = S.selfIdx;
            int arch = (int)ENUM_ARCHETYPE.ARCH_FVG_RETEST;
            ZoneObject z = null;
            int max_age = MqlMath.MathMin(InpFVGExpiryBars, InpFVGMaxAgeBars);

            if (InpACFVGFirstTouch)
            {
                ZoneObject zf = null;
                bool foundFT = false;
                double atrF = CandATR(S);
                double bestFT = -1.0;
                DateTime newestFT = Unix0;
                bool bestIsNewestFT = true;
                int ftEval = 0;
                for (int k = 0; k < S.zoneCount; k++)
                {
                    if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[k].dir != dir) continue;
                    if (InpFVGSplitRev && S.zones[k].fvg_kind == 1) continue;
                    if (S.zones[k].state != ENUM_ZONE_STATE.ZONE_FRESH) continue;
                    if (AgeBars(S.zones[k].created, now) > max_age) continue;
                    if (S.zones[k].origin_disp_id == 0) continue;
                    if (S.structState == (dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BEAR : ENUM_STRUCT_DIR.STRUCT_BULL)) continue;
                    if (S.zones[k].created > newestFT) newestFT = S.zones[k].created;
                    if (!InpFVGZoneRank)
                    { if (!foundFT || S.zones[k].created > zf.created) { zf = S.zones[k]; foundFT = true; } continue; }
                    double scFT = FVGZoneRankScore(S, S.zones[k], dir, -1.0, atrF, now, max_age);
                    ftEval++;
                    if (!foundFT || scFT > bestFT + 1e-9)
                    { zf = S.zones[k]; foundFT = true; bestFT = scFT; bestIsNewestFT = (S.zones[k].created == newestFT); }
                }
                if (ftEval > 1) { g_fvgRankEval += ftEval; if (foundFT && !bestIsNewestFT) g_fvgRankSw++; }
                if (foundFT)
                {
                    double qFT = FVGQualityScore(S, zf, dir, -1.0);
                    double econ = AC_EconScore(S);
                    if (qFT >= InpACFVGFTMinQ && econ >= 0.50)
                    {
                        InitCandidate(c, ENUM_ARCHETYPE.ARCH_FVG_RETEST, dir);
                        c.src_zone_id = zf.id;
                        c.src_zone_high = zf.z_high;
                        c.src_zone_low = zf.z_low;
                        c.chain_id = (int)MqlTime.ToUnix(zf.created);
                        c.zone_q = qFT;
                        c.disp_id = zf.origin_disp_id;
                        c.react_score = 0.0;
                        c.entry_ref = (dir > 0) ? zf.z_high : zf.z_low;
                        c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                        c.trig_level = c.entry_ref;
                        c.route = ElsConstants.AC_RT_FAST;
                        double atrFT = CandATR(S);
                        double bufFT = InpSLBufferATR * atrFT;
                        c.sl_struct = (dir > 0) ? (zf.z_low - bufFT) : (zf.z_high + bufFT);
                        if (SetCommonTargets(S, c, true))
                        {
                            int ttlFT = MqlMath.MathMax(6, (int)(InpFVGExpiryBars * 0.5));
                            c.expires = now.AddSeconds(ttlFT * ElsConstants.SECONDS_PER_M1);
                            c.note = MqlString.StringFormat("FVG-FT[{0},{1}] q={2} first-touch FAST econ={3}",
                                PriceToStr(S, zf.z_low), PriceToStr(S, zf.z_high),
                                MqlString.DoubleToString(qFT, 2), MqlString.DoubleToString(econ, 2));
                            return true;
                        }
                    }
                }
            }

            bool found = false;
            double atrR = CandATR(S);
            double bestR = -1.0;
            DateTime newestR = Unix0;
            bool bestIsNewestR = true;
            int rtEval = 0;
            for (int k = 0; k < S.zoneCount; k++)
            {
                if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[k].dir != dir) continue;
                if (InpFVGSplitRev && S.zones[k].fvg_kind == 1) continue;
                if (S.zones[k].state != ENUM_ZONE_STATE.ZONE_RETESTED) continue;
                if (AgeBars(S.zones[k].created, now) > max_age) continue;
                if (AgeBars(ActiveRetestTime(S.zones[k]), now) > 2) continue;
                if (S.zones[k].created > newestR) newestR = S.zones[k].created;
                if (!InpFVGZoneRank)
                { if (!found || S.zones[k].created > z.created) { z = S.zones[k]; found = true; } continue; }
                double reactZR = -1.0;
                if (InpZoneReactEngine)
                {
                    int rtZ = (ActiveRetestTime(S.zones[k]) > Unix0) ? IBarShift(S, ActiveRetestTime(S.zones[k]), false) : 1;
                    reactZR = MqlMath.MathMax(ZoneReactionScore(S, S.zones[k], dir, rtZ),
                        ZoneReactionScore(S, S.zones[k], dir, 1));
                }
                double scR = FVGZoneRankScore(S, S.zones[k], dir, reactZR, atrR, now, max_age);
                rtEval++;
                if (!found || scR > bestR + 1e-9)
                { z = S.zones[k]; found = true; bestR = scR; bestIsNewestR = (S.zones[k].created == newestR); }
            }
            if (rtEval > 1) { g_fvgRankEval += rtEval; if (found && !bestIsNewestR) g_fvgRankSw++; }
            if (!found) { AC_Near(si, arch, ElsConstants.AC_NR_NOEVENT); return false; }

            double reactS = -1.0;
            int rt = (ActiveRetestTime(z) > Unix0) ? IBarShift(S, ActiveRetestTime(z), false) : 1;
            if (InpZoneReactEngine)
                reactS = MqlMath.MathMax(ZoneReactionScore(S, z, dir, rt),
                    ZoneReactionScore(S, z, dir, 1));
            else if (InpFVGRequireReaction)
            {
                if (!FVGRetestResponseAt(S, z, dir, rt) && !FVGRetestResponseAt(S, z, dir, 1))
                { AC_Near(si, arch, ElsConstants.AC_NR_FVGREACT); return false; }
            }

            double fvgQ = FVGQualityScore(S, z, dir, reactS);
            for (int zi = 0; zi < S.zoneCount; zi++)
                if (S.zones[zi].id == z.id) { S.zones[zi].quality_score = fvgQ; break; }

            bool soft = false;
            if (fvgQ < InpFVGQualityFloor)
            {
                if (InpACFVGSoft && fvgQ >= InpFVGQualityFloor - InpACFVGSoftBand) soft = true;
                else { AC_Near(si, arch, ElsConstants.AC_NR_FVGQ); return false; }
            }
            if (InpFVGRequireHTFAlign && S.htfBias != ENUM_HTF_BIAS.HTF_NEUTRAL && (int)S.htfBias != dir) return false;
            if (InpZoneReactEngine && InpFVGRequireReaction && reactS < InpZoneReactMin)
            {
                if (InpACFVGSoft && reactS >= InpZoneReactMin - InpACFVGSoftReact) soft = true;
                else { AC_Near(si, arch, ElsConstants.AC_NR_FVGREACT); return false; }
            }
            if (!FVGFillDepthValid(S, z, dir, fvgQ, reactS)) { AC_Near(si, arch, ElsConstants.AC_NR_FVGDEPTH); return false; }
            if (S.structState == (dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BEAR : ENUM_STRUCT_DIR.STRUCT_BULL))
            {
                if (InpACFVGSoft && fvgQ >= 0.70 && reactS >= 60.0) soft = true;
                else { AC_Near(si, arch, ElsConstants.AC_NR_FVGSTRUCT); return false; }
            }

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
                    long dsecB = (long)MqlTime.ToUnix(S.sbreak[bk].time) - (long)MqlTime.ToUnix(z.created);
                    if (dsecB >= -3 * (long)ElsConstants.SECONDS_PER_M1 && dsecB <= 8 * (long)ElsConstants.SECONDS_PER_M1)
                    { c.break_id = S.sbreak[bk].break_id; break; }
                }

            if (soft)
            {
                c.entry_ref = (dir > 0) ? z.z_high : z.z_low;
                c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                c.trig_level = c.entry_ref;
                c.route = ElsConstants.AC_RT_SLOW;
            }
            else
            {
                c.entry_ref = S.m1[1].Close;
                c.trig = ENUM_TRIG.TRIG_MARKET;
                c.trig_level = c.entry_ref;
            }

            if (fvgQ >= 0.60)
                c.sl_struct = (dir > 0) ? (0.5 * (z.z_low + z.z_high) - buf)
                                        : (0.5 * (z.z_low + z.z_high) + buf);
            else
                c.sl_struct = (dir > 0) ? (z.z_low - buf) : (z.z_high + buf);

            if (!SetCommonTargets(S, c, false)) { AC_Near(si, arch, ElsConstants.AC_NR_RR); return false; }

            int ttlBars = (int)(InpRetestLifeBars * (0.7 + 0.4 * fvgQ + 0.2 * MqlMath.Clamp(reactS / 100.0, 0.0, 1.0)));
            c.expires = now.AddSeconds(ttlBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("FVG[{0},{1}] q={2} react={3} re#{4} age={5}bars {6}",
                PriceToStr(S, z.z_low), PriceToStr(S, z.z_high),
                MqlString.DoubleToString(fvgQ, 2), MqlString.DoubleToString(reactS, 0),
                z.retest_count, AgeBars(z.created, now), AC_RouteStr(c.route));
            return true;
        }
    }
}
