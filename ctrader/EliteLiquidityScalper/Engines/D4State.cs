// D4a — DETECTION STATE + INIT (F-061a; SECTION 29/30/31 + AC funnel + shadow + temporal).
// Ports: ModuleInitD4 slice of MQL5 OnInit (MQL5:15072), AC_Funnel/FnRaw/FnQual/
// FnArmed/FnTrig/AC_RejectCnt/AC_Near (MQL5:8643-8667), FVGROnShadow/FVGRTick
// (MQL5:10436-10504), V68 RR-floor map RRFloorForIdx/RRFloorFor/V68ParseInit
// (MQL5:10116-10185), TelemetryOpen/TelemetryRow/TelemetryDetected/TelemetryFinal
// (MQL5:28116-28193).
//
// Globals owned here (first use; writers in later drops noted): g_st,
// g_arch/g_thresholdNow (tuner D4a/AutoTuneOnClose, close path D7),
// g_ctxStats/g_ctxStatCount, g_rich/g_richCount, g_recentR*/Idx/Cnt,
// g_opMode/Why/Stamp (UpdateOperatingMode D4a; drivers D8), g_sessTrades/SumR
// (close path D7), g_probationLeft/g_symProbation (preflight D6), AC funnel
// g_acFn/g_acRej/g_acNear, FVGR shadow book, TG hour/dow books, sym RR map,
// telemetry handle/rows, g_aw* arm counters, FP score counters (sensor D4c),
// g_swpSoftQ. Portfolio drivers g_equity/g_dayStartEquity/g_consecLosses are
// DECLARED here (UpdateOperatingMode reads them) and DRIVEN by D8.
// TelemetrySummary owns D5+ plan globals -> stays a D8 seam.
//
// cTrader mappings: datetime zero -> Unix0; FileOpen/append/CSV(';') ->
// StreamWriter append (+ header when new/empty); Print -> _log.Print.
// SMC15_Init failure cannot INIT_FAILED a cBot, so the master switch is
// forced OFF (identical downstream: every doctrine entry checks it).

using System;
using System.Collections.Generic;
using System.IO;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D4a globals (MQL5 g_*) ----
        private StatsCounters g_st = new StatsCounters();   // MQL5:5329 funnel counters
        private ArchStat[] g_arch;                          // MQL5:5307 per-archetype learning
        private double g_thresholdNow = 70.0;               // MQL5:5308 adaptive global threshold
        private CtxStatNode[] g_ctxStats;                   // MQL5:5341 legacy pooled nodes
        private int g_ctxStatCount = 0;
        private RichCtxStatNode[] g_rich;                   // MQL5:5354 rich leaves
        private int g_richCount = 0;
        private double[] g_recentR;                         // MQL5:5343 closed-trade R ring
        private int g_recentRIdx = 0;
        private int g_recentRCnt = 0;
        private int g_opMode;                               // MQL5:5346 ENUM_OP_MODE
        private string g_opModeWhy = "init";                // MQL5:5347
        private DateTime g_opModeStamp;                     // MQL5:5348
        private int[] g_sessTrades;                         // MQL5:5337 per-session-quality closes
        private double[] g_sessSumR;                        // MQL5:5338 per-session-quality sumR
        private int g_probationLeft = 0;                    // MQL5:4926 post-pause probation entries
        private int[] g_symProbation;                       // MQL5:4929 per-symbol probation
        private int[,,] g_acFn;                             // MQL5:8529 opportunity funnel
        private int[,] g_acRej;                             // MQL5:8530 reject counters
        private int[,,] g_acNear;                           // MQL5:8531 near-miss counters
        private FVGRShadowRec[] g_fvgrSh;                   // MQL5:11468 FVG-R shadow ring
        private int g_fvgrShN = 0;
        private int g_fvgrShIdx = 0;
        private int g_fvgrShDone = 0;
        private int g_fvgrShWin = 0;
        private double g_fvgrShR = 0.0;
        private bool g_fvgrLive = false;
        private int g_fvgrLiveN = 0;
        private int g_fvgrLiveW = 0;
        private double g_fvgrLiveR = 0.0;
        private int g_fvgrShDoneF = 0;                      // MQL5:11305 first-touch route
        private int g_fvgrShWinF = 0;
        private int g_fvgrShDoneR = 0;                      // MQL5:11307 retest route
        private int g_fvgrShWinR = 0;
        private TGNode[] g_tgH;                             // MQL5:33443 class x GMT hour
        private TGNode[] g_tgD;                             // MQL5:33444 class x weekday
        private double[] g_symRRFloorV68;                   // MQL5:11361 per-symbol RR floor (0 = none)
        private int g_symRRFloorN = 0;
        private int g_telemH = MqlDefs.INVALID_HANDLE;      // MQL5:5317 telemetry handle
        private int g_telemRows = 0;
        private StreamWriter g_telemW = null;               // cTrader: the open CSV stream
        private int g_awRRReliefArm = 0;                    // MQL5:11316 RR-relief arm passes
        private int g_awSweepBandArm = 0;                   // MQL5:11395 sweep-band arm passes
        private int g_awHiBandArm = 0;                      // MQL5:11355 high-score-band arm passes
        private int g_fpScoreAligned = 0;                   // MQL5:7011 footprint score participation
        private int g_fpScoreOpposed = 0;
        private int g_fpScoreNeutral = 0;
        private int g_fpZoneReactN = 0;                     // MQL5:7012 footprint reaction bonuses
        private int g_swpSoftQ = 0;                         // MQL5:11310 soft-quality sweep arms
        // Portfolio drivers (D8 owns the writers; default 0 = neutral posture).
        private double g_equity = 0.0;                      // MQL5:4850 live equity snapshot
        private double g_dayStartEquity = 0.0;              // MQL5:4844 day-start equity
        private int g_consecLosses = 0;                     // MQL5:4846 consecutive losses

        // MQL5:15072 + D4-owned OnInit slice. Runs after ModuleInitD2, so the
        // universe exists for V68ParseInit (MQL5: "must run AFTER BuildUniverse").
        partial void ModuleInitD4()
        {
            g_arch = new ArchStat[ElsConstants.ARCH_COUNT];
            for (int i = 0; i < g_arch.Length; i++) g_arch[i] = new ArchStat();
            g_ctxStats = new CtxStatNode[ElsConstants.CTXSTAT_NODES];
            for (int i = 0; i < g_ctxStats.Length; i++) g_ctxStats[i] = new CtxStatNode();
            g_rich = new RichCtxStatNode[ElsConstants.CTX_RICH_NODES];
            for (int i = 0; i < g_rich.Length; i++) g_rich[i] = new RichCtxStatNode();
            g_recentR = new double[ElsConstants.RECENT_R_RING];
            g_opMode = (int)ENUM_OP_MODE.OPMODE_BALANCED;
            g_opModeWhy = "init";
            g_opModeStamp = Unix0;
            g_sessTrades = new int[4];
            g_sessSumR = new double[4];
            g_symProbation = new int[ElsConstants.MAX_SYMBOLS];
            g_acFn = new int[ElsConstants.MAX_SYMBOLS, 9, ElsConstants.AC_FN_N];
            g_acRej = new int[ElsConstants.MAX_SYMBOLS, (int)ENUM_REJECT.REJ_COUNT];
            g_acNear = new int[ElsConstants.MAX_SYMBOLS, 9, ElsConstants.AC_NR_N];
            g_fvgrSh = new FVGRShadowRec[48];
            for (int i = 0; i < g_fvgrSh.Length; i++) g_fvgrSh[i] = new FVGRShadowRec();
            g_tgH = new TGNode[ElsConstants.TG_H_N];
            for (int i = 0; i < g_tgH.Length; i++) g_tgH[i] = new TGNode();
            g_tgD = new TGNode[ElsConstants.TG_D_N];
            for (int i = 0; i < g_tgD.Length; i++) g_tgD[i] = new TGNode();
            g_symRRFloorV68 = new double[ElsConstants.MAX_SYMBOLS];

            g_thresholdNow = MqlMath.Clamp(InpBaseScore, InpThresholdMin, InpThresholdMax);
            AC_ModuleInit();   // D4b: edge-book + breakout-subsystem state (+BrkInitReset)
            IFVG_ModuleInit(); // D4c: v5 inversion-engine state (regime/learn/submap/book registry)
            VP_ModuleInit();   // D4d: VP registry + sensor telemetry reset (VP_Init builds engines)
            VP_Init();         // D4d [VP hook 1]: session volume profile lifecycle (MQL5:15632; PART7 replays session tail if m1 empty)
            V68ParseInit();
            if (!SMC15_Init())
            {
                _log.Print("ELS3 FATAL: SMC15 preflight FAILED - doctrine force-disabled.");
                InpSMC15_Enable = false;
            }
            TelemetryOpen();
        }

        partial void ModuleDeinitD4()
        {
            try { if (g_telemW != null) { g_telemW.Flush(); g_telemW.Close(); g_telemW = null; } }
            catch { /* teardown is best-effort */ }
            g_telemH = MqlDefs.INVALID_HANDLE;
            VP_Deinit();       // D4d: VP teardown + end-of-run report
            // SR-054 (CS0414): breakout/AWARE + SMC15-gate counters. Writers for
            // the brk*/awRiskBlow counters live in the unported D7 Manage ladder
            // (stall scratch, risk-blow close accounting) and D8 diagnostics, so
            // values are true-to-field (0 until those ports land) - read here as
            // teardown telemetry instead of remaining write-only fields.
            _log.Print(MqlString.StringFormat("ELS3 BREAKOUT counters (D7/D8 writers pending): hourBlock=%d hourLearn=%d stall=%d breakSusp=%d awRiskBlow=%d awRiskBlowMax=%s",
                g_brkHourBlockN, g_brkHourLearnN, g_brkStallN, g_brkBreakSusp, g_awRiskBlow,
                MqlString.DoubleToString(g_awRiskBlowMax, 2)));
            _log.Print(MqlString.StringFormat("ELS3 SMC15 lastGate (D8 panel pending): sym=%s allowed=%d gateUnix=%s",
                SMC15_lastGateSym,
                (SMC15_lastGate != null && SMC15_lastGate.allowed) ? 1 : 0,
                MqlString.IntegerToString(MqlTime.ToUnix(SMC15_lastGateTime))));
        }

        // MQL5:8643. Opportunity-funnel stage counter (typed, bounded).
        private void AC_Funnel(int si, int arch, int stage)
        {
            if (!InpACEnable) return;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || arch < 0 || arch > 8 || stage < 0 || stage >= ElsConstants.AC_FN_N) return;
            g_acFn[si, arch, stage]++;
        }

        // MQL5:8649-8652.
        private void AC_FnRaw(int si, int arch) { AC_Funnel(si, arch, ElsConstants.AC_FN_RAW); }
        private void AC_FnQual(int si, int arch) { AC_Funnel(si, arch, ElsConstants.AC_FN_QUAL); }
        private void AC_FnArmed(int si, int arch) { AC_Funnel(si, arch, ElsConstants.AC_FN_ARMED); }
        private void AC_FnTrig(int si, int arch) { AC_Funnel(si, arch, ElsConstants.AC_FN_TRIG); }

        // MQL5:8654.
        private void AC_RejectCnt(int si, int arch, ENUM_REJECT rc)
        {
            if (!InpACEnable) return;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || (int)rc < 0 || (int)rc >= (int)ENUM_REJECT.REJ_COUNT) return;
            g_acRej[si, (int)rc]++;
        }

        // MQL5:8661. Typed near-miss telemetry for every detector gate.
        private void AC_Near(int si, int arch, int code)
        {
            if (!InpACEnable) return;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || arch < 0 || arch > 8 || code < 0 || code >= ElsConstants.AC_NR_N) return;
            g_acNear[si, arch, code]++;
        }

        // MQL5:10436. FVG-R SHADOW routing: the archetype bled -7.16R on 24
        // fills while its near-miss profile showed adverse selection; it now
        // trades in SHADOW (would-be entries resolved against their own
        // stops/targets) and must EARN live routing back via measured shadow
        // WR - fully reversible, never a permanent ban.
        private void FVGROnShadow(SymCtx S, SetupCandidate c, int dir)
        {
            int slot = g_fvgrShIdx;
            g_fvgrShIdx = (g_fvgrShIdx + 1) % 48;
            if (g_fvgrShN < 48) g_fvgrShN++;
            g_fvgrSh[slot].symIdx = S.selfIdx;
            g_fvgrSh[slot].dir = dir;
            g_fvgrSh[slot].route = c.route;
            g_fvgrSh[slot].entry = (dir > 0) ? S.tick.Ask : S.tick.Bid;
            g_fvgrSh[slot].sl = c.sl_struct;
            g_fvgrSh[slot].tp = c.tp2_target;
            g_fvgrSh[slot].t = TimeCurrent();
            g_fvgrSh[slot].state = 0;
            g_fvgrSh[slot].R = 0.0;
            if (InpVerboseLogs)
                DiagLog(ElsConstants.DIAG_INFO, S.sym, MqlString.StringFormat(
                    "FVG-R SHADOW open %s @ %s (live routing suspended pending proof)",
                    (dir > 0 ? "BUY" : "SELL"), PriceToStr(S, g_fvgrSh[slot].entry)));
        }

        // MQL5:10458. Implements the PassEngine FVGRTick seam; called from
        // PortfolioPass (MQL5:15848).
        partial void FVGRTick()
        {
            if (!InpFVGRShadowRoute || g_fvgrShN == 0) return;
            DateTime now = TimeCurrent();
            for (int k = 0; k < g_fvgrShN; k++)
            {
                if (g_fvgrSh[k].state != 0) continue;
                int si = g_fvgrSh[k].symIdx;
                if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || si >= g_symCount) { g_fvgrSh[k].state = 1; continue; }
                double bid = g_ctx[si].tick.Bid, ask = g_ctx[si].tick.Ask;
                if (bid <= 0.0 || ask <= 0.0) continue;
                double risk = MqlMath.MathAbs(g_fvgrSh[k].entry - g_fvgrSh[k].sl);
                if (risk <= 0.0) { g_fvgrSh[k].state = 1; continue; }
                bool tpHit = (g_fvgrSh[k].dir > 0) ? (bid >= g_fvgrSh[k].tp) : (ask <= g_fvgrSh[k].tp);
                bool slHit = (g_fvgrSh[k].dir > 0) ? (bid <= g_fvgrSh[k].sl) : (ask >= g_fvgrSh[k].sl);
                double R = 0.0; int outcome = 0;
                if (tpHit) { R = MqlMath.MathAbs(g_fvgrSh[k].tp - g_fvgrSh[k].entry) / risk; outcome = 1; }
                else if (slHit) { R = -1.0; outcome = -1; }
                else if ((now - g_fvgrSh[k].t).TotalSeconds >= (long)InpFVGRShadowTTLMin * 60)
                {
                    double px = (g_fvgrSh[k].dir > 0) ? bid : ask;
                    R = ((g_fvgrSh[k].dir > 0) ? (px - g_fvgrSh[k].entry) : (g_fvgrSh[k].entry - px)) / risk;
                    outcome = (R > 0.0) ? 1 : ((R < 0.0) ? -1 : 0);
                }
                else continue;
                g_fvgrSh[k].state = 1;
                g_fvgrSh[k].R = R;
                g_fvgrShDone++;
                if (g_fvgrSh[k].route == ElsConstants.AC_RT_FAST) { g_fvgrShDoneF++; if (outcome == 1) g_fvgrShWinF++; }
                else { g_fvgrShDoneR++; if (outcome == 1) g_fvgrShWinR++; }
                if (outcome == 1) g_fvgrShWin++;
                g_fvgrShR += R;
                if (!g_fvgrLive && g_fvgrShDone >= InpFVGRShadowMinN)
                {
                    double wr = 100.0 * g_fvgrShWin / (double)MqlMath.MathMax(1, g_fvgrShDone);
                    double avgR = g_fvgrShR / (double)MqlMath.MathMax(1, g_fvgrShDone);
                    if (wr >= InpFVGRShadowWR && avgR >= InpFVGRShadowAvgR)
                    {
                        g_fvgrLive = true; g_fvgrLiveN = 0; g_fvgrLiveW = 0; g_fvgrLiveR = 0.0;
                        DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.StringFormat(
                            "FVG_RETEST shadow GRADUATED to live (n=%d wr=%s%% avgR=%s) - trades at %sx until WR>=55%",
                            g_fvgrShDone, MqlString.DoubleToString(wr, 0), MqlString.DoubleToString(avgR, 2),
                            MqlString.DoubleToString(InpFVGRGradSizeX, 2)));
                    }
                }
            }
        }

        // MQL5:10116. The effective RR floor for a symbol - the per-symbol
        // override map or the global InpMinRRFloor when the symbol is not
        // listed. With the shipped default this ALWAYS returns InpMinRRFloor.
        private double RRFloorForIdx(int si)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS)
                return InpMinRRFloor;
            return (g_symRRFloorV68[si] > 0.0 ? g_symRRFloorV68[si] : InpMinRRFloor);
        }

        // MQL5:10128.
        private double RRFloorFor(SymCtx S)
        {
            return RRFloorForIdx(S.selfIdx);
        }

        // MQL5:10133. Parse "SYM=RR,SYM=RR" into per-symbol floor overrides.
        // Exact g_ctx symbol match (broker suffix included), inert rules
        // journalled, values sanity-bounded. Runs AFTER BuildUniverse.
        private void V68ParseInit()
        {
            g_symRRFloorN = 0;
            for (int i = 0; i < ElsConstants.MAX_SYMBOLS; i++)
                g_symRRFloorV68[i] = 0.0;
            string spec = InpSymRRFloorV68;
            spec = MqlString.StringTrimLeft(spec); spec = MqlString.StringTrimRight(spec);
            if (MqlString.StringLen(spec) == 0)
                return;
            List<string> parts = new List<string>();
            int n = MqlString.StringSplit(spec, (ushort)',', parts);
            for (int k = 0; k < n; k++)
            {
                string tok = parts[k];
                tok = MqlString.StringTrimLeft(tok); tok = MqlString.StringTrimRight(tok);
                if (MqlString.StringLen(tok) == 0) continue;
                int ePos = MqlString.StringFind(tok, "=");
                if (ePos <= 0)
                {
                    DiagLog(ElsConstants.DIAG_SYS, "-", "v4.68 symRRFloor: token '" + tok +
                        "' malformed (use SYM=RR, e.g. AUDUSDm=1.55) - ignored");
                    continue;
                }
                string symV = MqlString.StringSubstr(tok, 0, ePos);
                string rrS = MqlString.StringSubstr(tok, ePos + 1);
                double rrV = MqlString.StringToDouble(rrS);
                if (rrV <= 0.5 || rrV >= 10.0)
                {
                    DiagLog(ElsConstants.DIAG_SYS, "-", "v4.68 symRRFloor: value '" + rrS +
                        "' outside (0.5, 10.0) - ignored");
                    continue;
                }
                int si = -1;
                for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
                    if (g_ctx[i].sym == symV) { si = i; break; }
                if (si < 0)
                {
                    DiagLog(ElsConstants.DIAG_SYS, "-", "v4.68 symRRFloor: symbol '" + symV +
                        "' not scanned - rule inert (add it to the core lists or drop the rule)");
                    continue;
                }
                g_symRRFloorV68[si] = rrV;
                g_symRRFloorN++;
                DiagLog(ElsConstants.DIAG_SYS, g_ctx[si].sym, MqlString.StringFormat(
                    "v4.68 symRRFloor override armed: admission floor %s for this symbol (global %s)",
                    MqlString.DoubleToString(rrV, 2), MqlString.DoubleToString(InpMinRRFloor, 2)));
            }
        }

        // MQL5:28116. SECTION 43: TELEMETRY. One row per detected candidate +
        // one row per terminal state, portfolio-wide file with a SYMBOL column.
        private void TelemetryOpen()
        {
            if (!InpTelemetryEnabled) return;
            try
            {
                string fn = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "ELS3_telemetry.csv");
                bool exists = System.IO.File.Exists(fn);
                g_telemW = new StreamWriter(fn, true, System.Text.Encoding.ASCII);
                g_telemH = 1;
                if (!exists || new FileInfo(fn).Length == 0)
                    g_telemW.WriteLine(string.Join(";", new string[] {
                        "time", "symbol", "arch", "dir", "tier", "score", "thr", "rr",
                        "session", "regime", "htf", "volratio", "spread", "atr",
                        "mkt_regime", "mtf_align", "op_mode", "env_mod", "chain_len",
                        "f_sweep", "f_disp", "f_struct", "f_fvg", "f_ob", "f_htf",
                        "f_sess", "f_vol", "f_spr",
                        "liq_pools", "liq_above_q", "liq_below_q", "target_pool_id", "target_quality",
                        "decision", "reason", "note" }));
                g_telemW.Flush();
            }
            catch (Exception ex)
            {
                g_telemH = MqlDefs.INVALID_HANDLE;
                _log.Print("ELS3 TELEMETRY: FileOpen failed, error=" + ex.Message);
            }
        }

        // MQL5:28137.
        private void TelemetryRow(SymCtx S, SetupCandidate c, double thr,
            string decision, string reason)
        {
            if (!InpTelemetryEnabled || g_telemH == MqlDefs.INVALID_HANDLE || g_telemW == null) return;
            g_telemW.WriteLine(string.Join(";", new string[] {
                MqlTime.TimeToString(TimeCurrent(), MqlTimeFmt.TIME_DATE | MqlTimeFmt.TIME_SECONDS),
                S.sym,
                ArchetypeToString(c.arch),
                (c.dir > 0) ? "BUY" : "SELL",
                TierToString(c.tier),
                MqlString.DoubleToString(c.score, 1),
                MqlString.DoubleToString(thr, 1),
                MqlString.DoubleToString(c.rr, 2),
                SessionToString(g_sessQuality),
                VolumeRegimeToString(S.volRegime),
                BiasToString(S.htfBias),
                MqlString.DoubleToString(S.volRatio, 2),
                MqlString.DoubleToString(S.spreadPts, 0),
                MqlString.DoubleToString(S.atr, S.digits),
                RegimeToString(S.regime) + (S.regimePending ? "(T)" : ""),
                MqlString.DoubleToString(S.mtfAlign, 0),
                OpModeToString(g_opMode),
                MqlString.DoubleToString((c.env_mod > 0.0) ? c.env_mod : 1.0, 2),
                MqlString.IntegerToString(c.chain_len),
                MqlString.DoubleToString(c.factors.sweep, 1),
                MqlString.DoubleToString(c.factors.displacement, 1),
                MqlString.DoubleToString(c.factors.structure, 1),
                MqlString.DoubleToString(c.factors.fvg, 1),
                MqlString.DoubleToString(c.factors.ob, 1),
                MqlString.DoubleToString(c.factors.htf, 1),
                MqlString.DoubleToString(c.factors.session, 1),
                MqlString.DoubleToString(c.factors.volume, 1),
                MqlString.DoubleToString(c.factors.spread, 1),
                MqlString.IntegerToString(S.liqCount),
                MqlString.DoubleToString(S.liqAboveQ, 2),
                MqlString.DoubleToString(S.liqBelowQ, 2),
                MqlString.IntegerToString(S.liqLastTgtId),
                MqlString.DoubleToString(S.liqLastTgtQual, 1),
                decision, reason, c.note }));
            g_telemRows++;
        }

        // MQL5:28179.
        private void TelemetryDetected(SymCtx S, SetupCandidate c, double thr)
        {
            TelemetryRow(S, c, thr, "DETECTED", "-");
        }

        // MQL5:28184.
        private void TelemetryFinal(SymCtx S, SetupCandidate c, string decision, ENUM_REJECT code)
        {
            // An expired candidate that had been transiently blocked reports the
            // LAST blocking reason - that is the diagnostic answer to "why no trade".
            ENUM_REJECT rc = code;
            if (code == ENUM_REJECT.REJ_EXPIRED && c.attempts > 0 && c.reject_code != ENUM_REJECT.REJ_NONE)
                rc = c.reject_code;
            TelemetryRow(S, c, RequiredThreshold(c.arch, S), decision, RejectToString(rc));
        }
    }
}
