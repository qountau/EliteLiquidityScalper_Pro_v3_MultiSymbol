// D5a — TRADING CORE: preflight + sizing + stops/plans + triggers (F-081/F-130 bulk).
// Ports MQL5 §34 RunPreflight (23897-24210) + §35 CalcLots/NormalizePrice
// (24218-24261; NormalizeLots lives in MqlCompat.cs, SLFloorDist/
// EffectiveSLDist in SweepIntelEngine.cs) + §36 FinalizeStops/
// CostAllowPerLot/LossPerLotOCP/CalcLotsV2/PlanSizingOK/BuildTradePlan
// (24290-24758) + §39 TryFire/EvaluateCandidateTriggers (26430-26662).
// Also TRUE-ports the consumed-only extern surface (never stubs):
// CorrGroupIndex (5082), DirIdx (5442), TickValuePerPoint (5450),
// RiskBaseAmount (5474), AC_RRTransient (8874), CEG_ParoleAdmit (14793) +
// CEG_Cell/ArchE/CellE (13951-13980), MetaGate (21663), KSBlocked/
// KSReasonStr (33692-33727), RRC_MeanMaeA/MeanMfeA + RRC_SLAdjMult/
// RRC_TP2Mult (34070-34167). Their globals ride here with exact MQL5
// defaults (D8 owns the writers). Globals already owned elsewhere are
// NOT redeclared (g_st/g_consecLosses/g_awHiBandArm in D4State.cs,
// g_sessQuality/g_sessName in SessionEngine.cs, _equity/_balance in
// RobotShell.cs).
// DEFERRED (own phases, never stubs): EE_Trigger (F-100 Dynamic Entry
// Engine — EvaluateCandidateTriggers calls the raw trigger until then,
// = InpEEEnable=false passthrough), ExecuteMarketOrder (§38, D5b),
// CheckDailyDrawdown/ReconcilePositions/RefreshPortfolioSnapshot (D5b
// ledger), UpdateOperatingMode + g_opMode writers (D8).
//
// cTrader mappings: SymbolInfo TickValuePerPoint -> cached Symbol.TickValue
// x point/tickSize (SR-039: cached handle + frozen quote, never throws);
// TRADE_MODE/FULL + terminal/MQL flags -> Account.IsLive/IsConnected...
// snapshots; OrderCalcProfit -> manual tick-value math (identical formula);
// SYMBOL_TRADE_STOPS/FREEZE_LEVEL -> S.stopsLevel/S.freezeLevel (SR-014:
// cTrader exposes none, 0 + spread/ATR floors); (datetime)seconds ->
// AddSeconds; struct arrays -> new T[N] + construct-in-loop (SR-034).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // === PART 1: D5a-owned state (MQL5 defaults; D8/D5b own writers) ===
        private DateTime[] g_symPauseUntil = new DateTime[ElsConstants.MAX_SYMBOLS];   // MQL5:4845 per-symbol pause deadline
        private DateTime g_haltUntil = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);  // MQL5:4847 portfolio pause deadline (Unix0 — set in ModuleInitD5)
        private double g_dayRealized = 0.0;             // MQL5:4849 day realized PnL
        private bool g_dailyHalt = false;               // MQL5:4848 daily-DD halt latch
        private PortfolioSnapshot g_pf = new PortfolioSnapshot();   // MQL5:4964 exposure snapshot (D5b RefreshPortfolioSnapshot owns writes)
        private bool g_basketOnV70 = false;             // MQL5:4967 basket overlay armed (D6 owns)
        private ENUM_REJECT g_lastExecRej = ENUM_REJECT.REJ_EXECUTION;   // MQL5:5360 last execution verdict (D5b owns writes)
        // v4.74/v4.83 parole + v4.56-AWARE counters (D8 owns writers)
        private bool g_v74ParoleOn = false;             // MQL5:5426 score-parole armed
        private DateTime g_v83ParoleArmT;               // MQL5:5427 parole arm time (default = Unix0 semantic via <= comparisons)
        private int g_v83ParoleExpired = 0;             // MQL5:5428 flat-book parole expiries
        private int g_v74ParoleBlk = 0;                 // MQL5:5429 parole blocks
        private int g_awRRRelief = 0;                   // MQL5:5430 RR-relief admissions
        private int g_awSweepBand = 0;                  // MQL5:5431 sweep-band admissions
        private int g_awMinLotFloor = 0;                // MQL5:5432 min-lot floor rescues
        private int g_awFloorTierSkip = 0;              // MQL5:5433 floor tier vetoes
        private int g_awFloorCapBlk = 0;                // MQL5:5434 floor cap blocks
        // v4.44 AC exec-quality + RR-transient (D8 owns writers)
        private int[] g_acFillN = new int[ElsConstants.MAX_SYMBOLS];       // MQL5:5435 measured fills per symbol
        private double[] g_acSlipEwma = new double[ElsConstants.MAX_SYMBOLS];  // MQL5:5436 adverse-slip EWMA (spreads)
        private int g_acRRTransientN = 0;               // MQL5:5437 RR-transient retries granted
        // v4.79/v4.43 cost telemetry (D5b owns writers)
        private int g_v79FloorWidened = 0;              // MQL5:5438 SL-floor widenings
        private int g_planOCPfail = 0;                  // MQL5:5067 OCP fallbacks used
        // EE late-fire + SMC15 re-gate counters (F-100/D4a own writers)
        private int g_eeLatePass = 0;                   // MQL5:5439 late-fire band passes
        private int g_eeLateBlk = 0;                    // MQL5:5440 late-fired terminal blocks
        private int g_eeLateFill = 0;                   // MQL5:5441 late-fired fills
        private int g_sm15Blk = 0;                      // MQL5:5442 SMC15 live re-gate blocks
        // v4.42 kill-switch + RR-cortex tables (D8 owns writers)
        private KSStat[] g_ks;                          // MQL5:33673 per-symbol KS state (new'd in ModuleInitD5)
        private RRCNode[] g_rrc;                        // MQL5:34044 per-symbol RRC evidence (new'd in ModuleInitD5)
        private RRCNode[] g_rrcC;                       // MQL5:34045 per-class RRC evidence (new'd in ModuleInitD5)
        // v4.90 CEG cell-evidence tables (D8 owns writers; states default LIVE)
        private double[] g_cegN;                        // MQL5:14001 decayed closes per cell
        private double[] g_cegSumR;                     // MQL5:14002 decayed sum R per cell
        private int[] g_cegState;                       // MQL5:14003 cell state (CEG_LIVE default)
        // v4.30 meta weights (D8 owns loader; loaded=false = fail-open)
        private MetaWeights g_meta = new MetaWeights(); // MQL5:4560 meta model (default = unloaded)
        // cTrader check-1 gate: live connection + fresh account snapshot.
        // v5.02 [CG]: the v5.01 port declared these "set by RefreshAccountSnapshot"
        // but never wrote them, so preflight check-1 failed conn=0 forever and
        // every valid setup died as REJ_BROKER (permanent). Account truth is the
        // single writer now (a usable snapshot = the trading session is live);
        // a REAL ErrorCode.Disconnected send retcode can close it again (below).
        private bool _connected = false;                // written by RefreshAccountSnapshot (single writer)
        private bool _accountReady = false;             // balance/equity snapshot valid
        // v5.02 [CG] Connection Governor state: adaptive fail-closed hold ladder.
        private int _connFaults = 0;                    // consecutive Disconnected retcodes
        private DateTime _connHoldUntil = MqlTime.FromUnix(0);  // gate closed until (Unix0 = open)
        private DateTime _connLastOk = MqlTime.FromUnix(0);      // last confirmed fill time

        // D5a: re-init-safe state reset (mirrors AC_ModuleInit/VP_ModuleInit).
        partial void ModuleInitD5()
        {
            TradingCore_ModuleInit();
            ModuleInitD5b();   // ledger: registry, rings, recovery (runs after the D5a reset)
        }
        partial void ModuleDeinitD5()
        {
            ModuleDeinitD5b();   // ledger: event detach + state flush
        }
        private void TradingCore_ModuleInit()
        {
            for (int i = 0; i < ElsConstants.MAX_SYMBOLS; i++) g_symPauseUntil[i] = Unix0;
            g_haltUntil = Unix0;
            g_dayRealized = 0.0; g_dailyHalt = false;
            g_pf = new PortfolioSnapshot();
            g_basketOnV70 = false;
            g_lastExecRej = ENUM_REJECT.REJ_EXECUTION;
            g_v74ParoleOn = false; g_v83ParoleArmT = Unix0;
            g_v83ParoleExpired = 0; g_v74ParoleBlk = 0;
            g_awRRRelief = 0; g_awSweepBand = 0; g_awMinLotFloor = 0;
            g_awFloorTierSkip = 0; g_awFloorCapBlk = 0;
            g_acFillN = new int[ElsConstants.MAX_SYMBOLS];
            g_acSlipEwma = new double[ElsConstants.MAX_SYMBOLS];
            g_acRRTransientN = 0;
            g_v79FloorWidened = 0; g_planOCPfail = 0;
            g_eeLatePass = 0; g_eeLateBlk = 0; g_eeLateFill = 0; g_sm15Blk = 0;
            g_ks = new KSStat[ElsConstants.MAX_SYMBOLS];
            for (int i = 0; i < g_ks.Length; i++) g_ks[i] = new KSStat();
            g_rrc = new RRCNode[ElsConstants.MAX_SYMBOLS];
            for (int i = 0; i < g_rrc.Length; i++) g_rrc[i] = new RRCNode();
            g_rrcC = new RRCNode[5];
            for (int i = 0; i < g_rrcC.Length; i++) g_rrcC[i] = new RRCNode();
            g_cegN = new double[ElsConstants.CEG_CELLS];
            g_cegSumR = new double[ElsConstants.CEG_CELLS];
            g_cegState = new int[ElsConstants.CEG_CELLS];
            for (int i = 0; i < g_cegState.Length; i++) g_cegState[i] = ElsConstants.CEG_LIVE;
            g_meta = new MetaWeights();
            _connected = false; _accountReady = false;
            _connFaults = 0; _connHoldUntil = MqlTime.FromUnix(0); _connLastOk = MqlTime.FromUnix(0);
        }

        // === consumed-only extern surface (TRUE ports, MQL5 bodies) ===

        // MQL5:5082. Correlation-group name -> snapshot slot.
        private int CorrGroupIndex(string grp)
        {
            if (grp == "EUR") return 0;
            if (grp == "GBP") return 1;
            if (grp == "JPY") return 2;
            if (grp == "CHF") return 3;
            if (grp == "AUD") return 4;
            if (grp == "CAD") return 5;
            if (grp == "NZD") return 6;
            if (grp == "METAL") return 7;
            if (grp == "ENERGY") return 8;
            if (grp == "INDEX") return 9;
            return 10;                                   // OTHER + anything unknown
        }

        // MQL5:5442. +1 -> 0 (buy), -1 -> 1 (sell).
        private int DirIdx(int dir)
        {
            return (dir >= 0) ? 0 : 1;
        }

        // MQL5:5450. Account currency per point per 1.0 lot for a context's
        // symbol. Tick VALUE is read live (it floats with quote rates on
        // cross pairs); tick SIZE is stable and cached in the context.
        private double TickValuePerPoint(SymCtx S)
        {
            double tv = 0.0;
            try
            {
                Symbol cs = SafeGetSymbol(S.sym);
                if (cs != null) tv = TickValueOf(cs);
            }
            catch { tv = 0.0; }
            double tsz = (S.tickSize > 0.0) ? S.tickSize : 0.0;
            if (tsz <= 0.0) { try { Symbol c2 = SafeGetSymbol(S.sym); if (c2 != null) tsz = c2.TickSize; } catch { tsz = 0.0; } }
            if (tsz <= 0.0 || S.point <= 0.0) return 0.0;
            return tv * (S.point / tsz);
        }

        // SR-039: cTrader Symbol.TickValue = account-currency value of one tick
        // for a 1-lot position — identical semantics to MT5
        // SYMBOL_TRADE_TICK_VALUE. Read off the cached SafeGetSymbol handle;
        // never throws (0.0 = unknown, and every money formula fails safe).
        private double TickValueOf(Symbol cs)
        {
            try { return (cs != null) ? cs.TickValue : 0.0; }
            catch { return 0.0; }
        }

        // MQL5:5474. Position-sizing base amount (user requirement: deposited balance).
        private double RiskBaseAmount()
        {
            return (InpRiskBase == ENUM_RISK_BASE.RISK_BASE_BALANCE) ? _balance : _equity;
        }

        // MQL5:8874. v4.44 [AC-P]: RR shortfall at the trigger retries inside the TTL.
        private bool AC_RRTransient(SymCtx S, SetupCandidate c)
        {
            if (!(InpACEnable && InpACRRTransient)) return false;
            if (TimeCurrent() >= c.expires.AddSeconds(-15)) return false;
            if (c.attempts >= 80) return false;
            g_acRRTransientN++;
            return true;
        }

        // MQL5:13951. CEG cell index (symbol x archetype).
        private int CEG_Cell(int si, int arch)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || arch <= 0 || arch >= (int)ElsConstants.ARCH_COUNT) return -1;
            return si * ElsConstants.CEG_AK + arch;
        }

        // MQL5:13958. Pooled archetype expectancy on the OTHER symbols, shrunk toward 0.
        private double CEG_ArchE(int arch, int exclSi, ref double nA)
        {
            double n = 0.0, s = 0.0;
            for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
            {
                if (i == exclSi) continue;
                int c = CEG_Cell(i, arch);
                if (c < 0) continue;
                n += g_cegN[c];
                s += g_cegSumR[c];
            }
            nA = n;
            return s / (n + 6.0);
        }

        // MQL5:13973. Cell expectancy shrunk toward the pooled archetype mean.
        private double CEG_CellE(int cell, int si, int arch, ref double nC)
        {
            nC = g_cegN[cell];
            double nA = 0.0;
            double pe = CEG_ArchE(arch, si, ref nA);
            return (g_cegSumR[cell] + InpCEGShrinkK * pe) / (g_cegN[cell] + InpCEGShrinkK);
        }

        // MQL5:14793. Parole admission is COHORT-CONDITIONED - evidence first
        // (a cell proven non-bleeding admits at reduced size), score only as
        // the no-evidence fallback.
        private bool CEG_ParoleAdmit(int si, SetupCandidate c)
        {
            if (!InpCEGEnable) return (c.score >= InpV74ParoleScore);           // pre-CEG behaviour
            int cell = CEG_Cell(si, (int)c.arch);
            if (cell < 0) return (c.score >= InpV74ParoleScore);
            if (g_cegState[cell] == ElsConstants.CEG_QUAR) return false;
            double n = 0.0;
            double E = CEG_CellE(cell, si, (int)c.arch, ref n);
            if (n >= 3.0) return (E >= InpCEGParoleMinE);
            double nA = 0.0;
            double eA = CEG_ArchE((int)c.arch, si, ref nA);
            if (nA >= 6.0) return (eA >= InpCEGParoleMinE);
            return (c.score >= InpCEGParoleUnkScore);
        }

        // MQL5:21663. v4.1 PATCH 5: meta gate (default OFF; requires a trained
        // model). Fails open on every not-yet-trained condition.
        private bool MetaGate(SymCtx S, SetupCandidate c)
        {
            if (!InpMetaEnabled) return true;
            if (!g_meta.loaded) return true;
            if (g_meta.samples_trained < InpMetaMinSamples) return true;
            return true;   // below-trainer states fail open; the OOS-skill rung + predict path arrive with the D8 meta trainer (weights never load before then, so this line is unreachable until D8)
        }

        // MQL5:33692. Symbol kill-switch block test (v4.42 [FIX-4]).
        private bool KSBlocked(int si)
        {
            if (!InpKSEnable) return false;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return false;
            if (g_ks[si].state == ElsConstants.KS_KILLED && TimeCurrent() >= g_ks[si].until)
            {
                g_ks[si].state = ElsConstants.KS_PAROLE;
                g_ks[si].probeN = 0.0;
                g_ks[si].probeC = 0.0;
                g_ks[si].probeR = 0.0;
                DiagLog(ElsConstants.DIAG_SYS, (si < g_symCount ? g_ctx[si].sym : "?"),
                        "KILL SWITCH cooldown over - parole probes begin (reduced size, verdict on closes)");
            }
            if (g_ks[si].state == ElsConstants.KS_KILLED) return true;
            if (g_ks[si].state == ElsConstants.KS_PAROLE && g_ks[si].probeN >= (double)InpKSProbeTrades)
                return true;                                // quota taken, verdict pending on closes
            return false;
        }

        // MQL5:33711. Human-readable kill-switch state.
        private string KSReasonStr(int si)
        {
            if (!InpKSEnable) return "off";
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return "n/a";
            if (g_ks[si].state == ElsConstants.KS_CLEAN)
                return MqlString.StringFormat("clean (n=%.0f netR %+.1f)", g_ks[si].n, g_ks[si].sumR);
            if (g_ks[si].state == ElsConstants.KS_PAROLE)
            {
                if (g_ks[si].probeN >= (double)InpKSProbeTrades)
                    return MqlString.StringFormat("parole quota used, verdict pending (%.0f closed, R %+.1f)",
                                                  g_ks[si].probeC, g_ks[si].probeR);
                return MqlString.StringFormat("parole probe %.0f/%d (R %+.1f)",
                                              g_ks[si].probeN, InpKSProbeTrades, g_ks[si].probeR);
            }
            long left = (long)MqlTime.ToUnix(g_ks[si].until) - (long)MqlTime.ToUnix(TimeCurrent());
            if (left < 0) left = 0;
            return MqlString.StringFormat("killed: netR %+.1f in %.0f closes, resume in %d min (kill #%d)",
                                          g_ks[si].sumR, g_ks[si].n, (int)(left / 60), g_ks[si].kills);
        }

        // MQL5:34070. Blended winners' mean MAE in ATR (symbol shrunk toward class; -1 = cold).
        private double RRC_MeanMaeA(int si, int cls)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return -1.0;
            double nS = g_rrc[si].nMae, nC = g_rrcC[cls].nMae;
            if (nS + nC < (double)InpRRCMinSamp) return -1.0;
            if (nS <= 0.0) return (nC >= 1.0) ? g_rrcC[cls].sumMaeA / nC : -1.0;
            double mS = g_rrc[si].sumMaeA / nS;
            double mC = (nC >= 1.0) ? g_rrcC[cls].sumMaeA / nC : mS;
            double w = MqlMath.MathMin(nS / (nS + 12.0), 0.75);
            return (1.0 - w) * mC + w * mS;
        }

        // MQL5:34083. Blended winners' mean MFE in ATR (same discipline; -1 = cold).
        private double RRC_MeanMfeA(int si, int cls)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return -1.0;
            double nS = g_rrc[si].nMfe, nC = g_rrcC[cls].nMfe;
            if (nS + nC < (double)InpRRCMinSamp) return -1.0;
            if (nS <= 0.0) return (nC >= 1.0) ? g_rrcC[cls].sumMfeA / nC : -1.0;
            double mS = g_rrc[si].sumMfeA / nS;
            double mC = (nC >= 1.0) ? g_rrcC[cls].sumMfeA / nC : mS;
            double w = MqlMath.MathMin(nS / (nS + 12.0), 0.75);
            return (1.0 - w) * mC + w * mS;
        }

        // MQL5:34096. [SL channel] - called from FinalizeStops AFTER envelope + noise floor.
        private double RRC_SLAdjMult(SymCtx S, double slDist, double atr)
        {
            if (!InpRRCEnable || atr <= 0.0 || slDist <= 0.0) return 1.0;
            int si = S.selfIdx;
            int cls = (int)S.cls;
            if (cls < 0) cls = 0;
            if (cls > 4) cls = 4;
            double maeA = RRC_MeanMaeA(si, cls);
            if (maeA <= 0.0) return 1.0;                     // cold or degenerate evidence
            double targetA = maeA * InpRRC_SLBuffer;        // what winners needed, buffered
            double curA = slDist / atr;
            if (curA <= 0.0) return 1.0;
            return MqlMath.Clamp(targetA / curA, InpRRC_SLMin, InpRRC_SLMax);
        }

        // MQL5:34112. [TP2 channel] - called from FinalizeStops at the target stage.
        private double RRC_TP2Mult(SymCtx S, double tpD, double rkD, double atr)
        {
            if (!InpRRCEnable || atr <= 0.0 || tpD <= 0.0 || rkD <= 0.0) return 1.0;
            int si = S.selfIdx;
            int cls = (int)S.cls;
            if (cls < 0) cls = 0;
            if (cls > 4) cls = 4;

            // (a) size-of-win channel: what winners actually reach
            double mfeA = RRC_MeanMfeA(si, cls);
            if (mfeA <= 0.0) return 1.0;
            double targetA = mfeA * InpRRC_TPFrac;
            double curA = tpD / atr;
            double sizeMult = (curA > 0.0) ? targetA / curA : 1.0;

            // (b) payoff-gap channel: winners too small vs the break-even
            // requirement at the CURRENT win rate -> stretch; oversized -> relax
            double payMult = 1.0;
            {
                double nS = g_rrc[si].n, nC = g_rrcC[cls].n;
                if (nS + nC >= (double)(2 * InpRRCMinSamp))
                {
                    double w = MqlMath.MathMin(nS / (nS + 12.0), 0.75);
                    double n = (1.0 - w) * nC + w * nS;
                    double sr = (1.0 - w) * g_rrcC[cls].sumR + w * g_rrc[si].sumR;
                    double sw = (1.0 - w) * g_rrcC[cls].sumWinR + w * g_rrc[si].sumWinR;
                    double nw = (1.0 - w) * g_rrcC[cls].nWin + w * g_rrc[si].nWin;
                    double nl = n - nw;
                    if (n > 0.0 && nw >= 4.0 && nl >= 4.0)
                    {
                        double wr = nw / n;
                        double avgW = sw / nw;
                        double avgL = (sr - sw) / nl;            // negative
                        if (avgW > 0.000000001 && avgL < -0.000000001 &&
                            wr > 0.000000001 && wr < 0.999999999)
                        {
                            double need = (1.0 - wr) / wr;        // break-even payoff at this WR
                            double have = avgW / (-avgL);         // realized payoff
                            double gap = need * 1.10 - have;      // >0: winners too small
                            payMult = 1.0 + InpRRC_TPGapGain * MqlMath.Clamp(gap, -0.5, 1.0);
                        }
                    }
                }
            }

            double mult = 0.5 * sizeMult + 0.5 * payMult;

            // regime gate: stretching the pool target only pays on trend/expansion
            // tape - in chop the MFE evidence itself shrinks and winners die early
            // SR-054 (CS0019): S.regime is int-stored ENUM_REGIME - (int) casts.
            if (mult > 1.0 && S.regime != (int)ENUM_REGIME.REGIME_TRENDING && S.regime != (int)ENUM_REGIME.REGIME_EXPANSION)
                mult = 1.0;
            mult = MqlMath.Clamp(mult, InpRRC_TPMin, InpRRC_TPMax);

            // RR-floor guard: the channel may never manufacture a new RR reject
            double rr0 = tpD / rkD;
            if (rr0 > 0.0)
            {
                double rrMin = InpMinRRFloor / rr0;
                if (mult < rrMin) mult = MqlMath.MathMin(rrMin, InpRRC_TPMax);
            }
            return mult;
        }

        // === PART 2: §34 preflight decision engine (MQL5:23897-24210) ===

        // MQL5:23904. PASS/FAIL/NA recorder with a machine-readable reason code.
        private string PfRec(ref string rep, ENUM_REJECT code, int state, string detail)
        {
            string s = (state > 0) ? "PASS" : ((state < 0) ? "FAIL" : "NA");
            rep += RejectToString(code) + "=" + s + "(" + detail + "); ";
            return rep;
        }

        // MQL5:23916. v3.16 [F1]: tier quality is SIZE, not existence.
        private double TierSizeMultiplier(SymCtx S, SetupCandidate c)
        {
            if (c.tier == ENUM_TIER.TIER_APLUS) return ElsConstants.TIER_MULT_APLUS;    // anywhere, full size
            if (c.tier == ENUM_TIER.TIER_A) return ElsConstants.TIER_MULT_A;        // anywhere, near-full
            if (c.tier == ENUM_TIER.TIER_B)
            {
                if (!InpAllowBTier) return 0.0;          // policy off
                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) return ElsConstants.TIER_MULT_B_CORE;
                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_EXTENDED) return ElsConstants.TIER_MULT_B_EXT;
                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_LOW) return ElsConstants.TIER_MULT_B_LOW;  // was 0.0
                if (S.isSyn) return ElsConstants.TIER_MULT_B_LOW;     // v4.92: synthetic 24/7 clock
                return 0.0;                              // CLOSED: preflight kill gate
            }
            if (c.tier == ENUM_TIER.TIER_WATCH)
            {
                if (!InpAllowWatchTier) return 0.0;          // policy off
                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) return 0.50;
                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_EXTENDED) return 0.35;
                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_LOW) return 0.25;
                if (S.isSyn) return 0.25;                 // v4.92: synthetic 24/7 clock
                return 0.0;                              // CLOSED: preflight kill gate
            }
            return 0.0;
        }

        // MQL5:23945. Every check runs on EVERY candidate and records PASS /
        // FAIL / NA with a machine-readable reason code. Nothing is silently
        // blocked.
        private ENUM_REJECT RunPreflight(int si, SymCtx S, SetupCandidate c, ref string report)
        {
            ENUM_REJECT first_fail = ENUM_REJECT.REJ_NONE;
            report = "";
            DateTime now = TimeCurrent();
            double entry_est = (c.dir > 0) ? S.tick.Ask : S.tick.Bid;
            double sl_dist = EffectiveSLDist(S, entry_est, c.sl_struct);   // v3.18: floored (honest spread gate)

            // --- check 1: broker / terminal permissions (per symbol) ------
            // cTrader: no per-symbol trade-mode / terminal flags; the live
            // connection + account snapshot is the equivalent gate.
            // v5.02 [CG]: account truth opens it (RefreshAccountSnapshot is the
            // writer); the adaptive Disconnected hold ladder can close it.
            bool connHold = (_connHoldUntil > TimeCurrent());
            bool broker_ok = _connected && _accountReady && !connHold;
            PfRec(ref report, ENUM_REJECT.REJ_BROKER, broker_ok ? 1 : -1,
                  "mode=FULL conn=" + (_connected ? "1" : "0") +
                  (connHold ? " hold=" + MqlString.IntegerToString((int)(_connHoldUntil - TimeCurrent()).TotalSeconds) + "s fault#" + MqlString.IntegerToString(_connFaults) : "") +
                  " acct=" + (_accountReady ? "1" : "0"));
            if (!broker_ok && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_BROKER;

            // --- check 2: session ------------------------------------------
            int sess_state = 1;
            string sess_detail = g_sessName;
            if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CLOSED && S.isSyn) { sess_state = 1; sess_detail = "24/7 synthetic"; }
            else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CLOSED) { sess_state = -1; sess_detail = "market closed"; }
            else if (InpSessionMode == ENUM_SESS_MODE.SESS_KILLZONE && g_sessQuality != ENUM_SESSION_QUALITY.SESSION_CORE && (int)c.tier < (int)ENUM_TIER.TIER_APLUS)
            { sess_state = -1; sess_detail = "killzone-only mode"; }
            if (InpSessionMode == ENUM_SESS_MODE.SESS_ANYTIME && g_sessQuality != ENUM_SESSION_QUALITY.SESSION_CLOSED)
            { sess_state = 1; sess_detail = g_sessName + " (anytime)"; }
            PfRec(ref report, ENUM_REJECT.REJ_SESSION, sess_state, sess_detail);
            if (sess_state < 0 && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_SESSION;

            // --- check 3: news blackout ------------------------------------
            int news_state = 0;                            // NA when filter off
            string news_detail = "filter off";
            if (InpNewsMode != ENUM_NEWS_MODE.NEWS_OFF && !S.isSyn)      // v4.92 [SYN-3]: no economic calendar moves a 24/7 synthetic
            {
                bool blocked = NewsBlocked();
                news_state = blocked ? -1 : 1;
                news_detail = blocked ? "inside blackout window" : "clear";
            }
            PfRec(ref report, ENUM_REJECT.REJ_NEWS, news_state, news_detail);
            if (news_state < 0 && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_NEWS;

            // --- check 4: spread (hard: cap + % of SL; K4 unit fix) --------
            string spr_why = "";
            bool spr_ok = !SpreadHardBlocked(S, sl_dist, ref spr_why);
            if (spr_ok) spr_why = MqlString.StringFormat("%.0f/%.0f pts", S.spreadPts, S.spreadBase);
            PfRec(ref report, ENUM_REJECT.REJ_SPREAD, spr_ok ? 1 : -1, spr_why);
            if (!spr_ok && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_SPREAD;

            // --- check 5: volume (soft by default; hard THIN only if selected)
            int vol_state = 1;
            string vol_detail = MqlString.StringFormat("ratio=%.2f %s", S.volRatio, VolumeRegimeToString(S.volRegime));
            if (InpVolumeMode == ENUM_VOL_MODE.VOL_HARD && S.volRegime == ENUM_VOLUME_REGIME.VOL_THIN && c.tier == ENUM_TIER.TIER_B)
            { vol_state = -1; vol_detail += " (hard gate)"; }
            PfRec(ref report, ENUM_REJECT.REJ_VOLUME, vol_state, vol_detail);
            if (vol_state < 0 && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_VOLUME;

            // --- check 6: score / tier tradability -------------------------
            double tier_mult = TierSizeMultiplier(S, c);
            bool score_ok = (tier_mult > 0.0);
            PfRec(ref report, ENUM_REJECT.REJ_SCORE, score_ok ? 1 : -1,
                  MqlString.StringFormat("score=%.1f tier=%s mult=%.2f", c.score, TierToString(c.tier), tier_mult));
            if (!score_ok && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_SCORE;
            // --- v4.74 [V74-7] check 6b: portfolio score-parole --------------
            if (g_v74ParoleOn && InpV83ParoleMaxMin > 0 && g_v83ParoleArmT > Unix0 &&
                (long)MqlTime.ToUnix(TimeCurrent()) - (long)MqlTime.ToUnix(g_v83ParoleArmT) > (long)InpV83ParoleMaxMin * 60)
            {
                g_v74ParoleOn = false;
                g_v83ParoleExpired++;
                DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.StringFormat(
                   "v4.83 PAROLE EXPIRED: %d min without a release win - full admission restored (flat-book cap)",
                   (int)InpV83ParoleMaxMin));
            }
            if (InpV74ParoleArmN > 0 && g_v74ParoleOn && !CEG_ParoleAdmit(si, c))
            {
                g_v74ParoleBlk++;
                PfRec(ref report, ENUM_REJECT.REJ_SCORE, -1,
                      MqlString.StringFormat("parole/CEG: cohort not proven (score %.1f) after loss streak", c.score));
                if (first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_SCORE;
            }

            // --- check 7: RR to primary target at current price -------------
            double risk_now = EffectiveSLDist(S, entry_est, c.sl_struct);
            double rr_now = (risk_now > 0.0) ? MqlMath.MathAbs(c.tp2_target - entry_est) / risk_now : 0.0;
            double cost_R_est = 0.0;
            {
                double tvppE = TickValuePerPoint(S);
                if (tvppE > 0.0 && risk_now > 0.0 && S.point > 0.0)
                    cost_R_est = CostAllowPerLot(S) / (risk_now / S.point * tvppE);
            }
            double rr_gate = (InpRRGateMode == 1) ? (rr_now - cost_R_est) : rr_now;
            double flVC7V68 = RRFloorFor(S);
            bool rr_ok = (rr_gate >= flVC7V68);
            bool rrRelief = false;
            bool rrLate = false;
            if (!rr_ok && InpRRReliefEnable &&
                c.score >= InpRRReliefScore && rr_gate >= InpRRReliefBand * flVC7V68)
            {
                rrRelief = true;
                g_awRRRelief++;
            }
            if (!rr_ok && c.lateFired && rr_gate >= InpRRReliefBand * flVC7V68)
            {
                rrLate = true;
                g_eeLatePass++;
            }
            bool rrSweep = false;
            if (!rr_ok && SweepBandAdmit(c, rr_gate, flVC7V68))
            {
                rrSweep = true;
                g_awSweepBand++;
            }
            bool rrHi66 = false;
            if (!rr_ok && HiScoreBandAdmit(c, rr_gate, flVC7V68))
            {
                rrHi66 = true;
                g_awHiBandArm++;
            }
            if (rrRelief || rrLate || rrSweep || rrHi66) rr_ok = true;
            PfRec(ref report, ENUM_REJECT.REJ_RR, rr_ok ? 1 : -1,
                  MqlString.StringFormat("rr=%.2f%s cost=%.2f floor=%.2f%s", rr_now,
                               (InpRRGateMode == 1) ? " net" : "", cost_R_est, flVC7V68,
                               rrRelief ? " RELIEF" : (rrLate ? " LATE-FIRE" :
                               (rrSweep ? " SWEEP-BAND" : (rrHi66 ? " HI-BAND" : "")))));
            if (!rr_ok && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_RR;

            // --- check 8: HTF (soft - only informs, recorded always) --------
            int htf_state = 0; string htf_detail = "soft factor";
            if ((int)S.htfBias == c.dir) { htf_state = 1; htf_detail = "aligned"; }
            else if (S.htfBias != ENUM_HTF_BIAS.HTF_NEUTRAL) { htf_state = 0; htf_detail = "opposed (soft)"; }
            PfRec(ref report, ENUM_REJECT.REJ_HTF, htf_state, htf_detail);   // never sets first_fail

            // --- check 9: daily drawdown halt (portfolio) -------------------
            bool dd_ok = !g_dailyHalt;
            PfRec(ref report, ENUM_REJECT.REJ_DD, dd_ok ? 1 : -1,
                  MqlString.StringFormat("day pnl=%.2f", g_dayRealized));
            if (!dd_ok && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_DD;

            // --- check 10: consecutive-loss pause ----------------------------
            bool symPaused = (InpSymConsecMax > 0 && si >= 0 && si < ElsConstants.MAX_SYMBOLS &&
                              now < g_symPauseUntil[si]);
            bool consec_ok = (now >= g_haltUntil) && !symPaused;
            PfRec(ref report, ENUM_REJECT.REJ_CONSEC, consec_ok ? 1 : -1,
                  MqlString.StringFormat("losses=%d%s", g_consecLosses,
                               symPaused ? " (symbol pause)" : ""));
            if (!consec_ok && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_CONSEC;

            // --- check 11: exposure caps (PORTFOLIO, snapshot reads) ---------
            int d = DirIdx(c.dir);
            int sym_open = g_pf.symOpen[si];
            int grp_open = g_pf.grpOpen[CorrGroupIndex(S.corrGroup)];
            int syms_open = g_pf.symbolsWithPos;
            int unit_dir = g_pf.unitByDir[d];
            int unit_port = g_pf.unitPos;
            int unit_sym = g_pf.symUnits[si];
            int unit_grp = g_pf.grpUnits[CorrGroupIndex(S.corrGroup)];
            bool basketAddV70 = (g_basketOnV70 && g_pf.symOpenDir[si, d] > 0);
            bool cnt_ok = (unit_dir < InpMaxPositionsPerDir) &&
                          (unit_port < InpPortMaxPos) &&
                          (unit_sym < InpSymMaxPos) &&
                          (unit_grp < InpMaxCorrGroupPos) &&
                          (sym_open > 0 || syms_open < InpPortMaxSyms);
            bool exp_ok = (basketAddV70 || cnt_ok) &&
                          (g_pf.openLots < InpMaxTotalLots) &&
                          (g_pf.riskInPlayPct < InpMaxRiskInPlayPct ||
                           (InpAffordEnable && InpAffordScaleDown));
            PfRec(ref report, ENUM_REJECT.REJ_EXPOSURE, exp_ok ? 1 : -1,
                  MqlString.StringFormat("units port=%d dir=%d sym=%d grp=%s:%d (pos %d/%d/%d) lots=%.2f/%.2f risk=%.2f%%%s",
                               unit_port, unit_dir, unit_sym, S.corrGroup, unit_grp,
                               g_pf.posCount, g_pf.openByDir[d], sym_open,
                               g_pf.openLots, InpMaxTotalLots, g_pf.riskInPlayPct,
                               (basketAddV70 ? " [basket-add: count-caps bypassed, money caps live]" : "")));
            if (!exp_ok && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_EXPOSURE;

            // --- check 12: duplicate / campaign layer ------------------------
            int sym_dir_open = g_pf.symOpenDir[si, d];
            int dup_state = 1;
            string dup_detail = "new position";
            if (sym_dir_open > 0)
            {
                if (g_basketOnV70) { dup_state = 1; dup_detail = "basket add-on path (gated in execution)"; }
                else if (!InpCampaignMode) { dup_state = -1; dup_detail = "symbol position open, campaign off"; }
                else { dup_state = 1; dup_detail = "add-on path (gated in execution)"; }
            }
            PfRec(ref report, ENUM_REJECT.REJ_DUPLICATE, dup_state, dup_detail);
            if (dup_state < 0 && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_DUPLICATE;

            // --- check 13: symbol kill-switch (v4.42 [FIX-4]) -----------------
            bool ks_ok = !KSBlocked(si);
            PfRec(ref report, ENUM_REJECT.REJ_KILL, ks_ok ? 1 : -1, KSReasonStr(si));
            if (!ks_ok && first_fail == ENUM_REJECT.REJ_NONE) first_fail = ENUM_REJECT.REJ_KILL;

            return first_fail;
        }

        // === PART 3: §35 sizing + §36 stops/plans (MQL5:24218-24758) ===

        // MQL5:24234. Classic tick-value sizing (the OCP route in CalcLotsV2
        // is the execution authority; this stays the analytic route).
        private double CalcLots(SymCtx S, double entry, double sl, double risk_pct)
        {
            double risk_money = RiskBaseAmount() * risk_pct / 100.0;
            double sl_dist = MqlMath.MathAbs(entry - sl);
            double tvpp = TickValuePerPoint(S);
            if (sl_dist <= 0.0 || tvpp <= 0.0 || risk_money <= 0.0) return 0.0;
            double loss_per_lot = sl_dist / S.point * tvpp;
            if (loss_per_lot <= 0.0) return 0.0;
            return VolumeCompat.NormalizeLots(risk_money / loss_per_lot, S.volMin, S.volMax, S.volStep, InpAllowMinLotOverride);
        }

        // MQL5:24245. Tick-grid + digit normalization for a price.
        private double NormalizePrice(SymCtx S, double p)
        {
            double tsz = (S.tickSize > 0.0) ? S.tickSize : 0.0;
            if (tsz <= 0.0) { try { Symbol c2 = SafeGetSymbol(S.sym); if (c2 != null) tsz = c2.TickSize; } catch { tsz = 0.0; } }
            if (tsz > 0.0) p = MqlMath.MathRound(p / tsz) * tsz;
            return MqlMath.NormalizeDouble(p, S.digits);
        }

        // MQL5:24300. Stop finalization: volatility-envelope clamp, adaptive
        // SL floor, RRC survival shaping, broker floor, TP2 envelope + RRC
        // payoff shaping.
        private bool FinalizeStops(SymCtx S, int dir, double entry, double sl_struct,
                                   double tp2, ref double sl_out, ref double tp_out,
                                   bool legacy_clamp, ref bool struct_fb)
        {
            double pt = S.point;
            if (pt <= 0.0) return false;
            double atr = CandATR(S);

            // (1) volatility envelope clamp
            double sl = sl_struct;
            bool oversize = false;
            if (atr > 0.0)
            {
                double dist = MqlMath.MathAbs(entry - sl_struct);
                double min_dist = InpMinSLATR * atr;
                double max_dist = InpMaxSLATR * atr;
                if (dist > max_dist)
                {
                    if (legacy_clamp || InpStructStopMode == 0)
                    { sl = entry - (double)dir * max_dist; struct_fb = true; }
                    else
                        oversize = true;                    // SMART: honest stop stands
                }
                else if (dist < min_dist)
                    sl = entry - (double)dir * min_dist;      // widen a noise-level stop
            }

            // (1b) v3.18 adaptive SL floor
            if (InpUseSLFloor)
            {
                double floor_dist = SLFloorDist(S);
                if (floor_dist > 0.0 && MqlMath.MathAbs(entry - sl) < floor_dist)
                {
                    if (atr > 0.0 && floor_dist > InpMaxSLATR * atr) return false;
                    g_v79FloorWidened++;
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                       "v4.79 TRUE-COST stop floor: %d pts -> %d pts (robust spread %d pts x %.1f; the old live-snapshot floor admitted sub-spread stops here)",
                       (int)MqlMath.MathRound(MqlMath.MathAbs(entry - sl) / pt), (int)MqlMath.MathRound(floor_dist / pt),
                       (int)MqlMath.MathRound(MqlMath.MathMax(S.tick.Ask - S.tick.Bid, S.spreadBase * S.point) / pt),
                       InpSLFloorSpreadXV79));
                    sl = entry - (double)dir * floor_dist;
                }
            }

            // (1c) v4.42 [RRC SL channel]: survival-shaped stop
            if (InpRRCEnable && atr > 0.0)
            {
                double slDist0 = MqlMath.MathAbs(entry - sl);
                if (slDist0 > 0.0)
                {
                    double mSL = RRC_SLAdjMult(S, slDist0, atr);
                    if (mSL != 1.0)
                    {
                        double tpD0 = MqlMath.MathAbs(tp2 - entry);
                        double rr0 = (slDist0 > 0.0) ? tpD0 / slDist0 : 0.0;
                        double mCap = (rr0 > 0.0 && InpMinRRFloor > 0.0) ? rr0 / InpMinRRFloor : 1.0;
                        if (mCap < 1.0) mCap = 1.0;             // RR already at/below floor: no widening
                        if (mSL > mCap) mSL = mCap;
                        double nd = slDist0 * mSL;
                        double fl = SLFloorDist(S);
                        if (fl > 0.0 && nd < fl) nd = fl;
                        if (nd < InpMinSLATR * atr) nd = InpMinSLATR * atr;
                        double ndCap = (oversize) ? MqlMath.MathMax(InpMaxSLATR * atr, slDist0)
                                                  : InpMaxSLATR * atr;
                        if (nd > ndCap) nd = ndCap;
                        sl = entry - (double)dir * nd;
                    }
                }
            }

            // (2) broker floor AFTER structure (can only widen)
            long stops_lvl = S.stopsLevel;   // SR-014: cTrader exposes no stops/freeze level (0)
            long freeze_lvl = S.freezeLevel;
            double min_broker = MqlMath.MathMax((double)stops_lvl, (double)freeze_lvl) * pt + pt;

            double tp = tp2;

            // (3) target envelope re-clamp at the actual entry
            if (atr > 0.0)
            {
                double tp_max = entry + (double)dir * InpMaxTPATR * atr;
                if (dir > 0 && tp > tp_max) tp = tp_max;
                if (dir < 0 && tp < tp_max) tp = tp_max;
            }

            // (3b) v4.42 [RRC TP2 channel]: payoff-shaped target
            if (InpRRCEnable && atr > 0.0)
            {
                double tpD = MqlMath.MathAbs(tp - entry);
                double rkD = MqlMath.MathAbs(entry - sl);
                if (tpD > 0.0 && rkD > 0.0)
                {
                    double mTP = RRC_TP2Mult(S, tpD, rkD, atr);
                    if (mTP != 1.0)
                    {
                        tp = entry + (double)dir * tpD * mTP;
                        double tp_max2 = entry + (double)dir * InpMaxTPATR * atr;
                        if (dir > 0 && tp > tp_max2) tp = tp_max2;
                        if (dir < 0 && tp < tp_max2) tp = tp_max2;
                    }
                }
            }

            if (dir > 0)
            {
                double sl_cap = S.tick.Bid - min_broker;     // farthest (lowest) allowed SL
                if (sl > sl_cap) sl = sl_cap;
                sl = NormalizePrice(S, sl);
                if (sl >= S.tick.Bid) return false;           // still violates -> reject
                tp = NormalizePrice(S, tp);
                if (tp <= S.tick.Bid + min_broker) return false;
            }
            else
            {
                double sl_floor = S.tick.Ask + min_broker;   // nearest allowed SL
                if (sl < sl_floor) sl = sl_floor;
                sl = NormalizePrice(S, sl);
                if (sl <= S.tick.Ask) return false;
                tp = NormalizePrice(S, tp);
                if (tp >= S.tick.Ask - min_broker) return false;
            }

            // final sanity: sides must be correct
            if (dir > 0 && (sl >= entry || tp <= entry)) return false;
            if (dir < 0 && (sl <= entry || tp >= entry)) return false;

            sl_out = sl;
            tp_out = tp;
            return true;
        }

        // MQL5:24480. v4.43 [FIX-3]: execution-cost allowance (money per 1.0 lot, round-turn).
        private double CostAllowPerLot(SymCtx S)
        {
            if (!InpCostAllowOn) return 0.0;
            double tvpp = TickValuePerPoint(S);
            if (tvpp <= 0.0 || S.point <= 0.0) return 0.0;
            double spread_pts = (S.tick.Ask - S.tick.Bid) / S.point;
            if (spread_pts < 0.0) spread_pts = 0.0;
            double slipPts = InpCostAllowSlipPts;
            if (InpACEnable && InpACExecQuality && S.selfIdx >= 0 && S.selfIdx < ElsConstants.MAX_SYMBOLS &&
                g_acFillN[S.selfIdx] >= 4 && spread_pts > 0.0)
                slipPts = MqlMath.MathMax(slipPts, MqlMath.MathMin(g_acSlipEwma[S.selfIdx], 3.0) * spread_pts);
            double money = InpCostAllowSpread * spread_pts * tvpp
                        + InpCostAllowComm
                        + slipPts * tvpp;
            return MqlMath.MathMax(money, 0.0);
        }

        // MQL5:24509. v4.43 [FIX-3]: loss per 1.0 lot at the planned stop via
        // OrderCalcProfit; tick-value fallback (sizing never blocks on a bad quote).
        private double LossPerLotOCP(SymCtx S, int dir, double entry, double sl)
        {
            double ocp = OrderCalcProfitLoss(S, dir, entry, sl);
            if (ocp > 0.0000001)
                return ocp;                              // loss as positive money per lot
            g_planOCPfail++;                              // telemetry: fallback used
            double tvpp = TickValuePerPoint(S);
            if (tvpp <= 0.0 || S.point <= 0.0) return 0.0;
            return MqlMath.MathAbs(entry - sl) / S.point * tvpp;
        }

        // SR-039b: OrderCalcProfit(BUY/SELL, sym, 1.0, entry, sl) twin. cTrader
        // exposes no hypothetical-profit call, so the terminal's own formula
        // is applied: |entry-sl| / tickSize x tickValue(1 lot). Returns the
        // LOSS as positive money, 0.0 when uncomputable (fails into the
        // MQL5 tick-value fallback exactly as a failed OCP call does).
        private double OrderCalcProfitLoss(SymCtx S, int dir, double entry, double sl)
        {
            double tvpp = TickValuePerPoint(S);
            if (tvpp <= 0.0 || S.point <= 0.0) return 0.0;
            double dist = MqlMath.MathAbs(entry - sl);
            if (dist <= 0.0) return 0.0;
            return dist / S.point * tvpp;
        }

        // MQL5:24525. v4.43 [FIX-3]: cost-aware sizing. The raw
        // (pre-normalization) value is returned for the ladder's min-lot
        // tolerance decision in BuildTradePlan.
        private double CalcLotsV2(SymCtx S, int dir, double entry, double sl,
                                  double risk_money, ref double raw_lots)
        {
            raw_lots = 0.0;
            if (risk_money <= 0.0) return 0.0;
            double loss = LossPerLotOCP(S, dir, entry, sl);
            if (loss <= 0.0) return 0.0;
            double cost = CostAllowPerLot(S);
            double denom = loss + cost;
            if (denom <= 0.0) return 0.0;
            raw_lots = risk_money / denom;
            return VolumeCompat.NormalizeLots(raw_lots, S.volMin, S.volMax, S.volStep, InpAllowMinLotOverride);
        }

        // MQL5:24544. Min-lot tolerance ladder predicate.
        private bool PlanSizingOK(SymCtx S, double lotsN, double raw,
                                  double denom, double risk_money,
                                  double ladder_money, ref bool floor_used)
        {
            floor_used = false;
            if (raw >= S.volMin) return true;                    // normal size
            if (InpMinLotFloorEnable)
            {
                double tolV68 = InpMinLotRiskTolX *
                                ((InpFloorTolMetalXV68 > 0.0 && InpFloorMetalEnable && S.cls == ENUM_SYM_CLASS.SYM_METAL)
                                 ? InpFloorTolMetalXV68 : 1.0);
                if (denom > 0.0 && S.volMin > 0.0 &&
                    denom * S.volMin <= ladder_money * tolV68)
                {
                    if (InpFloorMaxRiskPct > 0.0)
                    {
                        double capX63 = (InpFloorMetalEnable && S.cls == ENUM_SYM_CLASS.SYM_METAL)
                                        ? InpFloorCapMetalX : 1.0;
                        double eqV59 = _balance;
                        if (eqV59 > 0.0 && denom * S.volMin > eqV59 * InpFloorMaxRiskPct / 100.0 * capX63)
                        { g_awFloorCapBlk++; return false; }     // floor over-risk beyond the cap: genuinely unaffordable
                    }
                    floor_used = true; return true;               // min lot affordable at tier-priced risk
                }
                return false;                                    // genuinely unaffordable on this account
            }
            // legacy path (InpMinLotFloorEnable=false = exact v4.57 behaviour)
            if (lotsN < S.volMin) return false;                  // sub-min, override off
            return (denom * S.volMin <= risk_money * InpMinLotRiskTolX);
        }

        // MQL5:24629. v4.43 [FIX-1]: BuildTradePlan - THE authoritative trade
        // plan. PASS A (honest geometry) then PASS B (explicit fallback).
        private bool BuildTradePlan(SymCtx S, SetupCandidate c, double risk_money,
                                    double ladder_money, TradePlan plan, ref ENUM_REJECT why)
        {
            plan.valid = false;
            why = ENUM_REJECT.REJ_NONE;
            int dir = c.dir;
            plan.entry = (dir > 0) ? S.tick.Ask : S.tick.Bid;
            plan.sl_struct = c.sl_struct;
            plan.risk_money = risk_money;

            // ---- PASS A: honest structural geometry ----
            double slA = 0.0, tpA = 0.0;
            bool fbA = false, ovA = false;
            bool okA = FinalizeStops(S, dir, plan.entry, c.sl_struct, c.tp2_target,
                                     ref slA, ref tpA, false, ref fbA);
            if (okA)
            {
                double atrA = CandATR(S);
                double rdA = MqlMath.MathAbs(plan.entry - slA);
                double rrA = (rdA > 0.0) ? MqlMath.MathAbs(tpA - plan.entry) / rdA : 0.0;
                double lossA = LossPerLotOCP(S, dir, plan.entry, slA);
                double costA = CostAllowPerLot(S);
                double denomA = lossA + costA;
                double rawA = 0.0;
                double lotsA = (risk_money > 0.0 && lossA > 0.0)
                             ? CalcLotsV2(S, dir, plan.entry, slA, risk_money, ref rawA) : 0.0;
                bool flA = false;
                bool sizeOkA = PlanSizingOK(S, lotsA, rawA, denomA, risk_money, ladder_money, ref flA);
                double costR_A = (lossA > 0.0) ? costA / lossA : 0.0;
                double rrGateA = (InpRRGateMode == 1) ? (rrA - costR_A) : rrA;
                double flAV68 = RRFloorFor(S);
                bool rrOkA = (rrGateA >= flAV68 - 0.0001) ||
                             (InpRRReliefEnable && c.score >= InpRRReliefScore &&
                              rrGateA >= InpRRReliefBand * flAV68) ||
                             (c.lateFired && rrGateA >= InpRRReliefBand * flAV68) ||
                             SweepBandAdmit(c, rrGateA, flAV68) ||
                             HiScoreBandAdmit(c, rrGateA, flAV68);
                if (atrA > 0.0 && MqlMath.MathAbs(plan.entry - c.sl_struct) > InpMaxSLATR * atrA)
                    ovA = true;
                if (sizeOkA && rrOkA)
                {
                    if (flA && InpFloorTierVeto && c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV && c.tier == ENUM_TIER.TIER_WATCH)
                    { g_awFloorTierSkip++; why = ENUM_REJECT.REJ_SCORE; return false; }
                    plan.valid = true;
                    plan.sl_plan = slA;
                    plan.tp_plan = tpA;
                    plan.sl_fallback = false;
                    plan.oversize = ovA;
                    plan.risk_dist = rdA;
                    plan.gross_rr = rrA;
                    plan.cost_R = costR_A;
                    plan.net_rr = rrA - costR_A;
                    plan.lots = (rawA >= S.volMin) ? lotsA : S.volMin;
                    if (flA)
                    {
                        g_awMinLotFloor++;
                        plan.risk_money = denomA * S.volMin;
                    }
                    why = ENUM_REJECT.REJ_NONE;
                    return true;
                }
            }

            // ---- PASS B: explicit fallback (envelope-capped v4.42 geometry) ----
            double slB = 0.0, tpB = 0.0;
            bool fbB = false;
            bool okB = FinalizeStops(S, dir, plan.entry, c.sl_struct, c.tp2_target,
                                     ref slB, ref tpB, true, ref fbB);
            if (okB)
            {
                double rdB = MqlMath.MathAbs(plan.entry - slB);
                double rrB = (rdB > 0.0) ? MqlMath.MathAbs(tpB - plan.entry) / rdB : 0.0;
                double lossB = LossPerLotOCP(S, dir, plan.entry, slB);
                double costB = CostAllowPerLot(S);
                double denomB = lossB + costB;
                double rawB = 0.0;
                double lotsB = (risk_money > 0.0 && lossB > 0.0)
                             ? CalcLotsV2(S, dir, plan.entry, slB, risk_money, ref rawB) : 0.0;
                bool flB = false;
                bool sizeOkB = PlanSizingOK(S, lotsB, rawB, denomB, risk_money, ladder_money, ref flB);
                double costR_B = (lossB > 0.0) ? costB / lossB : 0.0;
                double rrGateB = (InpRRGateMode == 1) ? (rrB - costR_B) : rrB;
                double flBV68 = RRFloorFor(S);
                bool rrOkB = (rrGateB >= flBV68 - 0.0001) ||
                             (InpRRReliefEnable && c.score >= InpRRReliefScore &&
                              rrGateB >= InpRRReliefBand * flBV68) ||
                             (c.lateFired && rrGateB >= InpRRReliefBand * flBV68) ||
                             SweepBandAdmit(c, rrGateB, flBV68) ||
                             HiScoreBandAdmit(c, rrGateB, flBV68);
                if (sizeOkB && rrOkB)
                {
                    if (flB && InpFloorTierVeto && c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV && c.tier == ENUM_TIER.TIER_WATCH)
                    { g_awFloorTierSkip++; why = ENUM_REJECT.REJ_SCORE; return false; }
                    plan.valid = true;
                    plan.sl_plan = slB;
                    plan.tp_plan = tpB;
                    plan.sl_fallback = fbB;
                    plan.oversize = false;
                    plan.risk_dist = rdB;
                    plan.gross_rr = rrB;
                    plan.cost_R = costR_B;
                    plan.net_rr = rrB - costR_B;
                    plan.lots = (rawB >= S.volMin) ? lotsB : S.volMin;
                    if (flB)
                    {
                        g_awMinLotFloor++;
                        plan.risk_money = denomB * S.volMin;
                    }
                    why = ENUM_REJECT.REJ_NONE;
                    return true;
                }
                if (!rrOkB) { why = ENUM_REJECT.REJ_RR; return false; }
                if (!sizeOkB) { why = ENUM_REJECT.REJ_MARGIN; return false; }
                why = ENUM_REJECT.REJ_MARGIN;
                return false;
            }

            // both passes failed the broker constraints
            why = ENUM_REJECT.REJ_BROKER;
            return false;
        }

        // === PART 4: §39 entry trigger evaluation (MQL5:26430-26662) ===

        // D6: SR-040 seam RETIRED - TryFire calls the TRUE §38
        // ExecuteMarketOrder (ExecEngine.cs) directly.

        // MQL5:26436. Detection is bar-close; triggers evaluate on every pass.
        private void TryFire(SymCtx S, int si, int k)
        {
            double atr = CandATR(S);
            double tol = InpMaxChaseATR * atr;

            // market-trigger candidates that got away convert to touch triggers
            if (S.cands[k].trig == ENUM_TRIG.TRIG_MARKET)
            {
                double est = (S.cands[k].dir > 0) ? S.tick.Ask : S.tick.Bid;
                if (MqlMath.MathAbs(est - S.cands[k].entry_ref) > tol + (S.tick.Ask - S.tick.Bid))
                {
                    S.cands[k].trig = (S.cands[k].dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                    S.cands[k].trig_level = S.cands[k].entry_ref;
                    return;                                   // wait for the pullback
                }
            }
            else
            {
                double dist = (S.cands[k].dir > 0)
                              ? (S.tick.Bid - S.cands[k].trig_level)
                              : (S.cands[k].trig_level - S.tick.Ask);
                if (dist < -tol) return;                      // ran through too far; wait for re-approach
            }

            // ---- preflight decision engine ----
            string report = "";
            if (S.cands[k].attempts == 0) AC_FnTrig(si, (int)S.cands[k].arch);   // v4.44 [AC-R]: trigger released
            ENUM_REJECT rc = RunPreflight(si, S, S.cands[k], ref report);
            if (rc != ENUM_REJECT.REJ_NONE)
            {
                S.cands[k].attempts++;
                bool permanent = (rc == ENUM_REJECT.REJ_DD || rc == ENUM_REJECT.REJ_CONSEC || rc == ENUM_REJECT.REJ_MARGIN ||
                                  rc == ENUM_REJECT.REJ_DAILY_LIMIT || rc == ENUM_REJECT.REJ_EXPOSURE ||
                                  rc == ENUM_REJECT.REJ_DUPLICATE || rc == ENUM_REJECT.REJ_BROKER ||
                                  rc == ENUM_REJECT.REJ_SCORE || (rc == ENUM_REJECT.REJ_RR && !AC_RRTransient(S, S.cands[k])));
                // histogram counts each distinct code ONCE per candidate (not per retry)
                if (S.cands[k].reject_code != rc)
                {
                    g_st.rejections[(int)rc]++;
                    AC_RejectCnt(si, (int)S.cands[k].arch, rc);   // v4.44 [AC-R]
                    DiagLog(ElsConstants.DIAG_INFO, S.sym, "preflight: " + RejectToString(rc) +
                            " (transient) [" + report + "]");
                }
                S.cands[k].reject_code = rc;
                S.lastReject = rc;
                S.lastRejectTime = TimeCurrent();
                if (permanent)
                {
                    S.cands[k].state = ENUM_CAND_STATE.CAND_BLOCKED;
                    if (S.cands[k].lateFired) g_eeLateBlk++;
                    g_st.blocked++;
                    S.coolUntil[(int)S.cands[k].arch, DirIdx(S.cands[k].dir)] =
                       TimeCurrent().AddSeconds(InpAddCooldownBars * ElsConstants.SECONDS_PER_M1);
                    TelemetryFinal(S, S.cands[k], "BLOCKED", rc);
                    _log.Print("ELS3: VALID SETUP DETECTED - TRADE BLOCKED BY " + RejectToString(rc) +
                          " [" + S.sym + " " + report + "]");
                    DiagLog(ElsConstants.DIAG_WARN, S.sym, "VALID SETUP BLOCKED: " + RejectToString(rc) +
                            " [" + report + "]");
                }
                return;                                     // transient: retry next pass
            }

            // ---- v3.15 hook 5b: SMC doctrine live re-gate before order send ----
            {
                double zh15b = MqlMath.MathMax(S.cands[k].entry_ref, S.cands[k].sl_struct);
                double zl15b = MqlMath.MathMin(S.cands[k].entry_ref, S.cands[k].sl_struct);
                if (S.cands[k].src_zone_id > 0)
                {
                    ZoneObject sz15b;
                    if (GetZoneById(S, S.cands[k].src_zone_id, out sz15b))
                    {
                        zh15b = MqlMath.MathMax(sz15b.z_high, sz15b.z_low);
                        zl15b = MqlMath.MathMin(sz15b.z_high, sz15b.z_low);
                    }
                }
                SMC15_Gate g15b = SMC15_GateEntry(S.sym,
                                                  (S.cands[k].dir > 0 ? SMC15_DIR.SMC15_LONG : SMC15_DIR.SMC15_SHORT),
                                                  (S.cands[k].dir > 0 ? S.tick.Ask : S.tick.Bid),
                                                  zh15b,
                                                  zl15b);
                if (!g15b.allowed)
                {
                    g_sm15Blk++;
                    if (S.cands[k].reject_code != ENUM_REJECT.REJ_STATE)
                    {
                        S.cands[k].reject_code = ENUM_REJECT.REJ_STATE;
                        DiagLog(ElsConstants.DIAG_INFO, S.sym, "SMC15 live re-gate: doctrine opposes " +
                                ArchetypeToString(S.cands[k].arch) +
                                (S.cands[k].dir > 0 ? " BUY" : " SELL") +
                                " (transient - retried within TTL)");
                    }
                    return;                          // transient: re-checked next pass
                }
            }

            // ---- v3.16 [D1]: VWAP 2-sigma overextension veto (trigger time) ----
            {
                double fire_px = (S.cands[k].dir > 0) ? S.tick.Ask : S.tick.Bid;
                if (VwapOverextended(S, S.cands[k].dir, fire_px))
                {
                    S.cands[k].attempts++;
                    if (S.cands[k].reject_code != ENUM_REJECT.REJ_STATE)
                    {
                        string ztxt = "n/a";
                        if (S.vwapDayValid && S.vwapDaySigma > 0.0)
                            ztxt = ((fire_px - S.vwapDay) / S.vwapDaySigma).ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
                        DiagLog(ElsConstants.DIAG_INFO, S.sym, "VWAP veto: " +
                                ArchetypeToString(S.cands[k].arch) +
                                (S.cands[k].dir > 0 ? " BUY" : " SELL") +
                                " >2sigma counter-VWAP (z_day=" + ztxt + ") - transient");
                    }
                    S.cands[k].reject_code = ENUM_REJECT.REJ_STATE;
                    return;                          // transient: re-checked next pass
                }
            }

            // v4.1 PATCH 5: meta gate (default OFF; requires a trained model).
            if (!MetaGate(S, S.cands[k]))
            {
                S.cands[k].attempts++;
                S.cands[k].reject_code = ENUM_REJECT.REJ_SCORE;
                return;
            }

            // ---- execute ----
            // D6: TRUE §38 execution engine (ExecEngine.cs) - direct call.
            if (ExecuteMarketOrder(si, S, S.cands[k]))
            {
                S.cands[k].state = ENUM_CAND_STATE.CAND_FIRED;
                g_st.executed++;
                if (S.cands[k].lateFired) g_eeLateFill++;
                S.execToday++;
                S.coolUntil[(int)S.cands[k].arch, DirIdx(S.cands[k].dir)] =
                   TimeCurrent().AddSeconds(InpCooldownBars * ElsConstants.SECONDS_PER_M1);
                // v4.97 [VP-4]: VA_REV runs its own longer cooldown
                if (S.cands[k].arch == ENUM_ARCHETYPE.ARCH_VA_REV)
                {
                    DateTime cdVa = TimeCurrent().AddSeconds(InpVPCoolMinV97 * 60);
                    if (cdVa > S.coolUntil[(int)S.cands[k].arch, DirIdx(S.cands[k].dir)])
                        S.coolUntil[(int)S.cands[k].arch, DirIdx(S.cands[k].dir)] = cdVa;
                    g_vpArchFired++;
                }
                TelemetryFinal(S, S.cands[k], "EXECUTED", ENUM_REJECT.REJ_NONE);
            }
            else
            {
                S.cands[k].attempts++;
                ENUM_REJECT erc = g_lastExecRej;
                g_st.rejections[(int)erc]++;
                AC_RejectCnt(si, (int)S.cands[k].arch, erc);   // v4.44 [AC-R]
                if (S.cands[k].reject_code != erc)
                    DiagLog(ElsConstants.DIAG_INFO, S.sym, "exec rejected: " + RejectToString(erc) +
                            " [" + ArchetypeToString(S.cands[k].arch) + "]");
                S.cands[k].reject_code = erc;
                if (S.cands[k].attempts >= 3)
                {
                    S.cands[k].state = ENUM_CAND_STATE.CAND_BLOCKED;
                    if (S.cands[k].lateFired) g_eeLateBlk++;
                    TelemetryFinal(S, S.cands[k], "EXEC_FAIL", erc);
                }
            }
        }

        // MQL5:26624. Per-symbol trigger sweep: invalidation, expiry, trigger
        // conditions, EE gate, fire.
        private void EvaluateCandidateTriggers(int si)
        {
            EvaluateCandidateTriggersImpl(si);
        }
        private void EvaluateCandidateTriggersImpl(int si)
        {
            if (si < 0 || si >= g_symCount) return;
            DateTime now = TimeCurrent();
            for (int k = 0; k < g_ctx[si].candCount; k++)
            {
                if (g_ctx[si].cands[k].state != ENUM_CAND_STATE.CAND_ACTIVE) continue;

                // tick-level invalidation
                if (g_ctx[si].cands[k].dir > 0 && g_ctx[si].tick.Bid < g_ctx[si].cands[k].invalidation)
                { g_ctx[si].cands[k].state = ENUM_CAND_STATE.CAND_INVALID; if (g_ctx[si].cands[k].lateFired) g_eeLateBlk++; g_st.invalidated++; TelemetryFinal(g_ctx[si], g_ctx[si].cands[k], "INVALIDATED", ENUM_REJECT.REJ_INVALIDATED); continue; }
                if (g_ctx[si].cands[k].dir < 0 && g_ctx[si].tick.Ask > g_ctx[si].cands[k].invalidation)
                { g_ctx[si].cands[k].state = ENUM_CAND_STATE.CAND_INVALID; if (g_ctx[si].cands[k].lateFired) g_eeLateBlk++; g_st.invalidated++; TelemetryFinal(g_ctx[si], g_ctx[si].cands[k], "INVALIDATED", ENUM_REJECT.REJ_INVALIDATED); continue; }

                // expiry
                if (now > g_ctx[si].cands[k].expires)
                { g_ctx[si].cands[k].state = ENUM_CAND_STATE.CAND_EXPIRED; if (g_ctx[si].cands[k].lateFired) g_eeLateBlk++; g_st.expired++; TelemetryFinal(g_ctx[si], g_ctx[si].cands[k], "EXPIRED", ENUM_REJECT.REJ_EXPIRED); continue; }

                // trigger conditions
                bool trig = false;
                switch (g_ctx[si].cands[k].trig)
                {
                    case ENUM_TRIG.TRIG_MARKET: trig = true; break;
                    case ENUM_TRIG.TRIG_TOUCH_DN: trig = (g_ctx[si].tick.Bid <= g_ctx[si].cands[k].trig_level); break;
                    case ENUM_TRIG.TRIG_TOUCH_UP: trig = (g_ctx[si].tick.Ask >= g_ctx[si].cands[k].trig_level); break;
                    default: trig = false; break;
                }
                // v4.40 [EE hook 4]: the trigger gate — F-100 owns EE_Trigger;
                // until then the raw trigger passes (= InpEEEnable=false).
                if (!trig) continue;

                TryFire(g_ctx[si], si, k);
            }

            g_drawDirty |= ElsConstants.DRAW_CANDS;                  // v3.14: viz flag (trigger transitions)
        }
    }
}
