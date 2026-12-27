// D6 — EXECUTION ENGINE (§38 send path + fleet/basket + entry-path size stack).
// Ports: ExecuteMarketOrder (MQL5:25733), RegisterNewPosition (MQL5:25145),
// V76_AsyncSendSlice (MQL5:25325), V76_ChopAdjLots (MQL5:25372),
// V74_FireVolleySiblings (MQL5:25388), V77_LiveSlices (MQL5:25614),
// V74_StampFleet (MQL5:25637), V74_WeekendFlatSweep (MQL5:25672),
// NewSymProbMult (MQL5:25708), NewSymProbBlocked (MQL5:25716),
// BasketAddonAllowedV70 (MQL5:24805), CampaignAddonAllowed (MQL5:24775),
// FloatingPnlByDir (MQL5:24763), EE_SizeMult (MQL5:33031) + EE helpers
// (MQL5:31384/:31395/:31554/:31683/:31697/:31749), KSSizeMult (MQL5:33733),
// KSOnEntry (MQL5:33741), RRC_SizeMult (MQL5:34176), MetaSoftMult (MQL5:21713),
// MetaBuildFeatures (MQL5:21155), MetaPredictRaw (MQL5:21196),
// MetaPredict (MQL5:21204), OOSBrierSkill (MQL5:21625),
// IdxHalfMultV66 (MQL5:10055), AwareCtxSizeMult (MQL5:10358),
// AwareHourSizeX (MQL5:9956), NewsWinBlockedV66 (MQL5:10063),
// SynSpikeFresh (MQL5:5717), SYN_Init (MQL5:5729), SYN_IsCtx (MQL5:5767),
// SYN_AnyLive (MQL5:5776), SYN_OpenPositionCount (MQL5:5785),
// SYN_AnyOpenPositions (MQL5:5798), SYN_CloseRealOnly (MQL5:5831),
// V88PausedSymCount (MQL5:14936), V88LearnedHourBlocked (MQL5:14946),
// V88HourBookN (MQL5:14957), V88HourBookR (MQL5:14962),
// V501_SlipFill (MQL5:14258), V501_SlipP90 (MQL5:14267),
// V501_SpreadP90Pts (MQL5:14280), V501_SlipP90Read (MQL5:14292),
// V501_CostAllows (MQL5:14303), V501_AllocX (MQL5:14528),
// V501_DriftSizeX (MQL5:14443), V500_PlebMean (MQL5:14553),
// V500_PlebAllowsEntry (MQL5:14614), CEG_Cell (MQL5:13951),
// AC_OnSubmitV (MQL5:9020), AC_ExecQMult (MQL5:8883).
// (AC_ClassifyLoss/AC_LossClassStr are close-path forensics - D8's.)
// Seams (D8 owns; SR-040 boxes, cold-neutral): CEG_Gate, CEG_SizeMult,
// CEG_NoSiblings, V501_OodGate, EE_MarketLabel.
//
// cTrader mappings (full inventory: SR-045): g_trade.Buy/Sell ->
// ExecuteMarketOrder with SL/TP converted absolute-price -> pips via
// Symbol.PipSize (no Absolute market overload exists); fills stamped with
// BOTH label (magic) and comment (SR-041); OrderSendAsync ->
// ExecuteMarketOrderAsync + callback (attribution rides the pending-fill
// ring + Positions.Opened, as in MQL5); OrderCalcMargin -> Symbol
// .GetEstimatedMargin; SetTypeFillingBySymbol/SetDeviationInPoints have no
// target (account-level filling, no slippage arg) and are dropped like the
// V93 slippage Clamp (SR-041.8); TRADE_RETCODE_* verdicts map from
// TradeResult (IsSuccessful/ErrorCode); netting-mode detection twins via
// Account.AccountType (_isNetting snapshot; the basket force-disables on
// netting exactly like MQL5:15180-15189 - SR-046 audit correction).
// MQL5:4967 g_asyncExec is unconditionally true (MQL5:15510).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ================= PART 1: D6-OWNED STATE =================
        // Conventions (per the TradingCore precedent): D6 declares every
        // global its ported code touches; feeds owned by later drops stay
        // cold-neutral by MQL5 design (mults return 1.0, gates allow).

        // ---- §38 send verdict + ban/backoff (MQL5:5332-5334/:11453/:11450) ----
        private int g_atBanStreak = 0;                         // MQL5:5332 consecutive AT-disabled retcodes
        private DateTime g_atBanUntil = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);  // MQL5:5333 new-entry pause until
        private int g_atBanEvents = 0;                         // MQL5:5334 bans detected this session
        private DateTime[] g_sendBlockUntil;                   // MQL5:11453 per-symbol MARKET_CLOSED backoff
        private int g_awMktClosed = 0;                         // MQL5:11450 MARKET_CLOSED retcodes seen
        private bool g_asyncExec = false;                      // MQL5:4967 mirrors trade async mode (init -> true)

        // ---- volley arming + fleet/burst counters (MQL5:4018-4063) ----
        private bool g_v74VolleyOn = false;                    // MQL5:4018 volley armed (input AND basket layer)
        private int g_v74VolleyFleets = 0;                     // MQL5:4019 fleets actually formed
        private int g_v74VolleySlices = 0;                     // MQL5:4020 sibling slices fired
        private int g_v74VolleyBlk = 0;                        // MQL5:4021 bursts that could not form
        private int g_v75FleetCapBlk = 0;                      // MQL5:4023 balance-cap suppressions
        private int g_v76BurstFleets = 0;                      // MQL5:4032 fleets via the async burst
        private int g_v76BurstSlices = 0;                      // MQL5:4033 slices submitted in the burst
        private int g_v76BurstUsMax = 0;                       // MQL5:4034 widest first->last submission span (us)
        private int g_v76BurstReject = 0;                      // MQL5:4035 async submissions locally rejected
        private int g_v76ChopSz = 0;                           // MQL5:4036 CHOP-discounted admissions
        private int g_v78FleetShortN = 0;                      // MQL5:4050 fleets short of InpV77FleetMinN
        private int g_v78FleetFullN = 0;                       // MQL5:4052 fleets that reached InpV77FleetMinN
        private int g_v74WkFlatN = 0;                          // MQL5:4061 weekend-flat sweeps
        private bool g_v74WkFlatDone = false;                  // MQL5:4062 one sweep per Friday
        private int g_v74SizeFloorN = 0;                       // MQL5:4063 size floors applied (ladder budget)

        // ---- plan/basket telemetry (MQL5:5064-5066/:4013/:11375-11377) ----
        private int g_planStructKept = 0;                      // MQL5:5064 oversized structural stops preserved
        private int g_planStructFall = 0;                      // MQL5:5065 envelope-fallback stops executed
        private int g_planLegacyClamp = 0;                     // MQL5:5066 legacy-mode clamped stops executed
        private int g_basketAddBlkV70 = 0;                     // MQL5:4013 adds vetoed by the basket gate
        private int g_awFloorMetal = 0;                        // MQL5:11375 metal floor trades filled (run total)
        private int g_awFloorMetalCapBlk = 0;                  // MQL5:11376 floor trades blocked by daily budget
        private int g_awFloorConsBlk = 0;                      // §38: floor trades blocked on a loss streak

        // ---- afford + margin-parole (MQL5:11312-11314/:11332-11335) ----
        private int g_awAffordBlk = 0;                         // MQL5:11312 afford hard blocks
        private int g_awAffordScaled = 0;                      // MQL5:11313 afford scaled-to-fit trades
        private int g_awAffordSoft = 0;                        // MQL5:11314 hi-score soft-budget unlocks
        private int[] g_awMarginStreak;                        // MQL5:11332 consecutive plan REJ_MARGIN per symbol
        private DateTime[] g_awMarginParoleUntil;              // MQL5:11333 parole expiry per symbol
        private int g_awMgnParoleFired = 0;                    // MQL5:11334 paroles entered
        private int g_awMgnParoleSkip = 0;                     // MQL5:11335 entries skipped during parole

        // ---- hour-gate + AWARE ladder counters (MQL5:11317-11445) ----
        private int g_awRRReliefExec = 0;                      // MQL5:11317 RR-relief plan passes
        private int g_awHbSoft = 0;                            // MQL5:11318 masked-hour soft sizing applications
        private int g_awHbHard = 0;                            // §38/V63: masked-hour hard blocks
        private int g_awHbLearn = 0;                           // MQL5:11320 learned-hour ladder applications
        private int g_awConsecL1 = 0;                          // MQL5:11321 graduated consec L1 sizing
        private int g_awConsecL2 = 0;                          // MQL5:11322 graduated consec L2 sizing
        private int g_awHbScoreBlk = 0;                        // MQL5:11328 masked-hour score-floor blocks
        private int g_awHbLockBlk = 0;                         // MQL5:11329 masked-hour loss-lockout blocks
        private int g_awHiBandExec = 0;                        // MQL5:11356 band admissions reaching size
        private int g_awSweepBandExec = 0;                     // MQL5:11397 sweep-band size pricing at execution
        private int g_awChochPlain = 0;                        // MQL5:11444 CHOCH_REV context-free (reduced size)
        private int g_awChochConf = 0;                         // MQL5:11445 CHOCH_REV with causal context (full size)
        private int g_awIdxHalfAp = 0;                         // MQL5:11368 index-satellite multiplier applications

        // ---- V66/V68/V88/V99 gate state (MQL5:11346-11421) ----
        private bool[] g_idxHalfV66;                           // MQL5:11346 parsed listed-index satellites (audit SR-046: parsed in ModuleInitD6)
        private int[] g_nwStartV66;                            // MQL5:11347 news-window starts (minute of day)
        private int[] g_nwEndV66;                              // MQL5:11348 news-window ends (minute of day)
        private int g_nwNv66 = 0;                              // MQL5:11349 parsed window count (audit SR-046: parsed in ModuleInitD6)
        private int g_awBurstBlk = 0;                          // MQL5:11353 burst-breaker blocks
        private int g_awSymBurstBlk = 0;                       // MQL5:11354 symbol-burst blocks
        private int g_awNewsWinBlk = 0;                        // MQL5:11357 news-window blocks
        private int g_awDayCapBlk = 0;                         // MQL5:11358 day-cap blocks
        private int g_symDayCapBlkV68 = 0;                     // MQL5:11367 tripped-symbol-cap blocks
        private int g_nsProbSkip = 0;                          // MQL5:11384 probation-cooldown skips
        private int g_v88PortFleetBlk = 0;                     // MQL5:11406 fleets degraded to solo (streak gate)
        private int g_v88PortEntryBlk = 0;                     // MQL5:11407 entries blocked outright (mode 2)
        private int g_v88SymHalf = 0;                          // MQL5:11408 fleets halved (symbol-streak rule)
        private bool[,] g_v88HourDead;                         // MQL5:11410 walk-forward structural dead hours
        private int g_v99SessBlk = 0;                          // MQL5:11411 session-doctrine-gate blocks
        private long g_v99SessLogT = 0;                        // MQL5:11412 last session-gate journal (10-min limit)
        private int g_v88WfBlk = 0;                            // MQL5:11415 walk-forward-book blocks
        private int g_v88LearnBlk = 0;                         // MQL5:11416 learned-hour-rule blocks
        private int g_idxSessSkip = 0;                         // MQL5:11421 index off-cash-session skips

        // ---- per-(arch,symbol,hour) book (MQL5:11280-11281; D8 feeds) ----
        private double[,,] g_archHourR;                        // MQL5:11280 learned R per (arch,symbol,hour)
        private int[,,] g_archHourN;                           // MQL5:11281 closes per (arch,symbol,hour)

        // ---- SYN census (MQL5:3789-3791) ----
        private int g_synCount = 0;                            // MQL5:3789 synthetic contexts in the universe
        private int g_synSideBlk = 0;                          // MQL5:3790 side-policy blocks
        private int g_synSpikeBlk = 0;                         // MQL5:3791 fresh-spike-window blocks

        // ---- EE read-path state (MQL5:31358-31371; EE engine feeds later) ----
        private EECache[] g_eeK;                               // MQL5:31358 tape-window cache (fresh=false cold)
        private EECand[] g_eeC;                                // MQL5:31359 per-(symbol,candidate) probe verdicts
        private EEStat[] g_eeS;                                // MQL5:31360 per-(class,arch) strictness nodes
        private EEPStat[] g_eePS;                              // MQL5:31371 per-symbol strictness overlay

        // ---- V501 AMS read-path state (MQL5:14253-14476; D8 owns chargers) ----
        private double[,] g_v501Slip;                          // MQL5:14253 adverse-slip ring (spread units)
        private int[] g_v501SlipH;                             // MQL5:14254 slip ring cursors
        private int[] g_v501SlipN;                             // MQL5:14255 measured fills per symbol
        private int g_v501CostBlk = 0;                         // MQL5:14256 cost-veto blocks
        private int[] g_v501DrSt;                              // MQL5:14341 drift state (0 live/1 throttle/2 down)
        private int[] g_v501DrHalf;                            // MQL5:14342 throttle entries
        private int[] g_v501DrBlk;                             // MQL5:14343 stand-down blocks
        private DateTime[] g_v501DrProbeUntil;                 // MQL5:14344 last admitted drift probe
        private double[] g_v501AlN;                            // MQL5:14470 charged fleets per archetype
        private double[] g_v501AlX;                            // MQL5:14472 current allocator multiplier (bounded)
        private int g_v501AlMinBlk = 0;                        // MQL5:14476 multipliers pinned at 1.0 (min-sample)

        // ---- V500 PLEB read-path state (MQL5:14543-14551; D8 owns the charge) ----
        private double[] g_v500PlebBuf;                        // MQL5:14543 ring of charged fleet R
        private int g_v500PlebN_ = 0;                          // MQL5:14544 charged fleets seen
        private int g_v500PlebHead = 0;                        // MQL5:14545 ring cursor
        private int g_v500PlebSt = 0;                          // MQL5:14546 0 live / 1 de-amp / 2 stand-down
        private int g_v500PlebDegr = 0;                        // MQL5:14547 de-amp transitions
        private int g_v500PlebBlk = 0;                         // MQL5:14548 entries blocked while standing down
        private int g_v500PlebProb = 0;                        // MQL5:14549 probes admitted
        private long g_v500PlebProbT = 0;                      // MQL5:14550 last admitted probe (unix time)
        private long g_v500PlebLogT = 0;                       // MQL5:14551 journal rate limit

        // ---- AC submit-side state (MQL5:8532-8536; forensics readers are D8's) ----
        private ACPosX[] g_acPend;                             // MQL5:8535 pending-submit forensics ring
        private int g_acPendHead = 0;                          // MQL5:8536 ring cursor
        private int[,] g_acPlanMode;                           // MQL5:8532 plan stop-mode census per symbol
        private double[] g_acLatEwma;                          // MQL5:8544 submit->fill latency EWMA (ms)

        // ---- cTrader send twins (no MQL5 global; replaces g_trade result state) ----
        private uint _lastSendRetcode = 0;                     // twin of g_trade.ResultRetcode()
        private string _lastSendError = "";                    // twin of the cT error leg (" cT:" + ErrorCode)
        private ulong _lastOrderTicket = 0;                    // twin of g_trade.ResultOrder() (V81 identity)
        private string _lastMarginError = "";                  // OrderCalcMargin-twin failure leg
        private int _asyncCookie = 0;                          // async-slice callback journal throttle key

        // SR-040 verdict boxes for the D8 seams (cold defaults = MQL5
        // cold/disabled behaviour; a vanishing call leaves them untouched).
        private class CEGGateBox { public bool blocked = false; }
        private class CEGSizeBox { public double mult = 1.0; }
        private class CEGNoSibBox { public bool noSib = false; }
        private class OodBox { public bool allowed = true; public string why = ""; }
        private class EELabelBox { public string label = "n/a"; }

        // D6 lifecycle (MQL5:15170-15215 arming + :15510 async flag; basket
        // banner mirrors MQL5:15188-15206, volley banner MQL5:15211+).
        partial void ModuleInitD6()
        {
            // v4.99 [V99-1] + v4.88 [P4] armed-state journals (MQL5 V88Init).
            // The V88 hour-book DERIVATION stays D8 (V88LazyHourBooks seam);
            // the doctrines below are live now (F-231), the books read cold.
            _log.Print(MqlString.StringFormat(
               "V99 SESSION DOCTRINE GATE armed: FX/metals %02d:00-%02d:59, synthetics 06:00-%02d:59 (InpV99SessionGate=%s; the V88 volatility book below is demoted to SENSOR - it answers 'when is the symbol active', never 'when is the strategy profitable')",
               InpV99FxOpenH, InpV99FxCloseH - 1, InpV99SynCloseH - 1,
               (InpV99SessionGate ? "true" : "false")));
            if (InpV88HourWalkFwd)
                _log.Print(MqlString.StringFormat(
                   "V88 P4 WALK-FORWARD HOUR BOOK armed: the static hour mask '%s' is SUPERSEDED (profile un-LOCKED - October's outcome-fitted book no longer binds unseen tapes; hour-book derivation deferred to D8, books read cold-open)",
                   InpHourMaskV68));
            // SR-055 (OnStart NullReferenceException, user runtime
            // 2026-12-23): V66ParseInit_IdxNews() WRITES g_idxHalfV66 /
            // g_nwStartV66 / g_nwEndV66 - it was called here, BEFORE those
            // arrays were allocated below. With the default specs
            // (InpIdxHalfV66="US30", InpNewsWinV66="15:28-16:05") the parse
            // dereferenced null arrays and aborted OnStart right after the
            // V88 banner (INIT COMPLETE never printed, Timer.Start never
            // armed). The call now runs AFTER the allocation block.
            int mx = ElsConstants.MAX_SYMBOLS;
            g_sendBlockUntil = new DateTime[mx];
            g_awMarginStreak = new int[mx];
            g_awMarginParoleUntil = new DateTime[mx];
            for (int i = 0; i < mx; i++)
            { g_sendBlockUntil[i] = Unix0; g_awMarginStreak[i] = 0; g_awMarginParoleUntil[i] = Unix0; }
            g_idxHalfV66 = new bool[mx];
            g_nwStartV66 = new int[4];
            g_nwEndV66 = new int[4];
            g_nwNv66 = 0;
            g_v88HourDead = new bool[mx, 24];
            g_archHourR = new double[ElsConstants.ARCH_COUNT, mx, 24];
            g_archHourN = new int[ElsConstants.ARCH_COUNT, mx, 24];
            g_eeK = new EECache[mx];
            for (int i = 0; i < mx; i++) g_eeK[i] = new EECache();
            g_eeC = new EECand[ElsConstants.EE_STATE_N];
            for (int i = 0; i < g_eeC.Length; i++) g_eeC[i] = new EECand();
            g_eeS = new EEStat[ElsConstants.EE_STAT_N];
            for (int i = 0; i < g_eeS.Length; i++) g_eeS[i] = new EEStat();
            g_eePS = new EEPStat[mx];
            for (int i = 0; i < mx; i++) g_eePS[i] = new EEPStat();
            g_v501Slip = new double[mx, ElsConstants.V501_SLIP_RING];
            g_v501SlipH = new int[mx];
            g_v501SlipN = new int[mx];
            g_v501DrSt = new int[mx];
            g_v501DrHalf = new int[mx];
            g_v501DrBlk = new int[mx];
            g_v501DrProbeUntil = new DateTime[mx];
            for (int i = 0; i < mx; i++) g_v501DrProbeUntil[i] = Unix0;
            g_v501AlN = new double[ElsConstants.CEG_AK];
            g_v501AlX = new double[ElsConstants.CEG_AK];
            for (int a = 0; a < g_v501AlX.Length; a++) g_v501AlX[a] = 1.0;   // V501_AllocInit read-state
            g_v500PlebBuf = new double[64];
            g_acPend = new ACPosX[ElsConstants.AC_PEND_CAP];
            for (int i = 0; i < g_acPend.Length; i++) g_acPend[i] = new ACPosX();
            g_acPendHead = 0;
            g_acPlanMode = new int[mx, 5];
            g_acLatEwma = new double[mx];
            V66ParseInit_IdxNews();   // SR-055: AFTER the g_idxHalfV66/g_nw* allocations above

            g_atBanStreak = 0; g_atBanUntil = Unix0; g_atBanEvents = 0;
            g_awMktClosed = 0;
            g_v74VolleyFleets = 0; g_v74VolleySlices = 0; g_v74VolleyBlk = 0;
            g_v75FleetCapBlk = 0;
            g_v76BurstFleets = 0; g_v76BurstSlices = 0; g_v76BurstUsMax = 0;
            g_v76BurstReject = 0; g_v76ChopSz = 0;
            g_v78FleetShortN = 0; g_v78FleetFullN = 0;
            g_v74WkFlatN = 0; g_v74WkFlatDone = false; g_v74SizeFloorN = 0;
            g_planStructKept = 0; g_planStructFall = 0; g_planLegacyClamp = 0;
            g_basketAddBlkV70 = 0;
            g_awFloorMetal = 0; g_awFloorMetalCapBlk = 0; g_awFloorConsBlk = 0;
            g_awAffordBlk = 0; g_awAffordScaled = 0; g_awAffordSoft = 0;
            g_awMgnParoleFired = 0; g_awMgnParoleSkip = 0;
            g_awRRReliefExec = 0; g_awHbSoft = 0; g_awHbHard = 0; g_awHbLearn = 0;
            g_awConsecL1 = 0; g_awConsecL2 = 0;
            g_awHbScoreBlk = 0; g_awHbLockBlk = 0;
            g_awHiBandExec = 0; g_awSweepBandExec = 0;
            g_awChochPlain = 0; g_awChochConf = 0; g_awIdxHalfAp = 0;
            g_awBurstBlk = 0; g_awSymBurstBlk = 0; g_awNewsWinBlk = 0; g_awDayCapBlk = 0;
            g_symDayCapBlkV68 = 0; g_nsProbSkip = 0;
            g_v88PortFleetBlk = 0; g_v88PortEntryBlk = 0; g_v88SymHalf = 0;
            g_v99SessBlk = 0; g_v99SessLogT = 0;
            g_v88WfBlk = 0; g_v88LearnBlk = 0; g_idxSessSkip = 0;
            g_synCount = 0; g_synSideBlk = 0; g_synSpikeBlk = 0;
            g_v501CostBlk = 0; g_v501AlMinBlk = 0;
            g_v500PlebN_ = 0; g_v500PlebHead = 0; g_v500PlebSt = 0;
            g_v500PlebDegr = 0; g_v500PlebBlk = 0; g_v500PlebProb = 0;
            g_v500PlebProbT = 0; g_v500PlebLogT = 0;

            // v4.70 basket arm (MQL5:15178). The MQL5 netting veto reads
            // ACCOUNT_MARGIN_MODE; the cBot twin is Account.AccountType,
            // snapshotted as _isNetting in OnStart before ModuleInit runs
            // (SR-023 real-build proven; SR-045.7's "no twin" claim was
            // wrong - corrected by the audit, SR-046).
            g_basketOnV70 = InpBasketEnableV70;
            if (InpBasketEnableV70 && _isNetting)
            {
                g_basketOnV70 = false;
                _log.Print("ELS3 v4.70 WARNING: BASKET SCALE requested but the account is NETTING " +
                    "(same-symbol positions merge - multi-entry baskets are impossible). " +
                    "Basket layer FORCE-DISABLED: exact v4.68 single-position behavior. " +
                    "Use a hedging account to enable baskets.");
                DiagLog(ElsConstants.DIAG_WARN, "-", "v4.70 basket force-off: netting account (positions merge)");
            }
            if (g_basketOnV70)
            {
                int bkMaxV70 = (int)MqlMath.MathMax(1.0, MqlMath.MathMin(6.0, (double)InpBasketMaxEntriesV70));
                _log.Print("ELS3 v4.70 BASKET SCALE armed: max " + bkMaxV70 +
                      " entries per symbol+direction | add risk x" + MqlString.DoubleToString(InpBasketAddScaleV70, 2) +
                      " of normal | spacing >= " + MqlString.DoubleToString(InpBasketAddATRMultV70, 2) +
                      " ATR favorable from last entry | cool " + InpBasketAddCoolMinV70 +
                      "min | green-required=" + (InpBasketReqGreenV70 ? "yes" : "no") +
                      " | VWAP BE @ " + MqlString.DoubleToString(InpBasketBEArmRV70, 2) +
                      "R (buf " + MqlString.DoubleToString(InpBasketBEBufATRV70, 2) + " ATR)" +
                      " | basket TP @ " + MqlString.DoubleToString(InpBasketTPRV70, 2) +
                      "R close-all | basket SL @ " + MqlString.DoubleToString(InpBasketSLRV70, 2) +
                      "R close-all | worst full basket = " +
                      MqlString.DoubleToString(InpRiskPercent * (1.0 + (bkMaxV70 - 1) * InpBasketAddScaleV70), 2) +
                      "% of balance if every hard SL is hit (guards: open-risk cap + afford budget + daily DD halt)");
            }
            // v4.74 volley arm (MQL5:15210).
            g_v74VolleyOn = InpV74VolleyEnable && g_basketOnV70;
            if (InpV74VolleyEnable && !g_basketOnV70)
                _log.Print("ELS3 v4.76 VOLLEY FLEET: OFF - requires the v4.70 basket layer (InpBasketEnableV70=true, hedging account). Lone-runner exits apply.");
            if (g_v74VolleyOn)
                _log.Print("ELS3 v4.76 VOLLEY FLEET armed: " + (int)MqlMath.MathMax(1.0, MqlMath.MathMin(6.0, (double)InpV74VolleyN)) +
                      " slices per signal in ONE burst (async=" + (InpV76BurstAsync ? "Y" : "N") + ")");
            // v3.16 async execution (MQL5:15510: unconditional).
            g_asyncExec = true;
            SYN_Init();
        }

        partial void ModuleDeinitD6()
        {
            // No files/handles/timers owned; the ledger flushes shared state.
            // SR-054 (CS0414): V500 PLEB read-path counters. The charge writer is
            // D8-owned (see the PLEB state block), so values are true-to-field
            // (0 until the D8 governor port lands) - read as teardown telemetry
            // instead of remaining write-only fields.
            _log.Print("ELS3 V500 PLEB counters (D8 writer pending): degr=" + g_v500PlebDegr +
                       " logT=" + g_v500PlebLogT);
        }

        // ================= PART 2: D8 SEAMS (SR-040) =================
        // CEG_Init's quarantine seeds, the OOD envelope sampler and the EE
        // tape grader all land after D6; the boxes carry cold-neutral
        // defaults so every gate below reads honest values until then.
        partial void CEG_GateSeam(int si, SymCtx S, SetupCandidate c, CEGGateBox box);
        partial void CEG_SizeSeam(int si, SetupCandidate c, CEGSizeBox box);
        partial void CEG_NoSibSeam(int si, SetupCandidate c, CEGNoSibBox box);
        partial void V501_OodSeam(int si, OodBox box);
        partial void EE_LabelSeam(int si, EELabelBox box);

        // ================= PART 3: ENTRY-PATH SIZE STACK =================

        // MQL5:31384. (class,arch) -> EE stat node.
        private int EE_StatIdx(int cls, int arch)
        {
            int c = cls;
            if (c < 0) c = 0;
            if (c > 4) c = 4;
            int a = arch;
            if (a < 0) a = 0;
            if (a >= ElsConstants.EE_ARCH_STRIDE) a = ElsConstants.EE_ARCH_STRIDE - 1;
            return c * ElsConstants.EE_ARCH_STRIDE + a;
        }

        // MQL5:31395. (symbol,candidate) -> EE probe-verdict slot.
        private int EE_CandSlot(int si, int k)
        {
            return si * ElsConstants.MAX_CANDIDATES + k;
        }

        // MQL5:33108. Candidate under live EE probe? (read-only query over
        // cold pre-D8 state - false until the EE drop charges probes.)
        // AUDIT (SR-046): ported for UpdateScanPeriod (MQL5:15744 hook 7).
        private bool EE_IsProbing(int si, int k)
        {
            if (!InpEEEnable) return false;
            if (si < 0 || si >= g_symCount || si >= ElsConstants.MAX_SYMBOLS || k < 0 || k >= ElsConstants.MAX_CANDIDATES) return false;
            int slot = EE_CandSlot(si, k);
            if (g_eeC[slot].created != g_ctx[si].cands[k].created) return false;
            return (g_eeC[slot].state == ElsConstants.EE_ST_PROBING || g_eeC[slot].state == ElsConstants.EE_ST_CONFIRMED);
        }

        // MQL5:31683. Symbol-level pass-rate relaxation fraction.
        private double EE_RelaxFracSym(int si)
        {
            if (InpEEMinPassRate <= 0.0) return 0.0;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 0.0;
            if (g_eePS[si].flowEnd < 6.0) return 0.0;   // v4.56 [P4]: engage one trade earlier
            double pr = g_eePS[si].flowFired / g_eePS[si].flowEnd;
            return MqlMath.Clamp((InpEEMinPassRate - pr) / 0.08, 0.0, 1.0);
        }

        // MQL5:31697. Effective strictness = class node blended with the
        // per-symbol overlay (cold: 0.0 - the mult below skips it).
        private double EE_EffStrict(int si, int idx)
        {
            if (idx < 0 || idx >= ElsConstants.EE_STAT_N) return 0.0;
            double s = g_eeS[idx].strict;
            if (!InpEEPerSymbol) return s;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || si >= g_symCount) return s;
            double n = g_eePS[si].dC;
            if (n < (double)InpEESymMinSamples) return s;
            double w = MqlMath.MathMin(n / (n + 12.0), InpEESymMaxWeight);
            double sym = g_eePS[si].strict * (1.0 - 0.50 * EE_RelaxFracSym(si));
            return MqlMath.Clamp((1.0 - w) * s + w * sym, -1.0, 1.0);
        }

        // MQL5:31554. Volatility state scaling (bounded 0.75..1.40).
        private double EE_VolScale(SymCtx S)
        {
            if (!InpEEVolAdapt) return 1.0;
            double sc = 1.0;
            if (S.atrPctValid) sc *= 0.85 + 0.30 * ((double)S.atrPct / 100.0);
            if (S.slowRange > 0.05) sc *= MqlMath.Clamp(S.fastRange / S.slowRange, 0.85, 1.25);
            return MqlMath.Clamp(sc, 0.75, 1.40);
        }

        // MQL5:31749. v4.41 [EE->META BRIDGE]: entry-quality features from
        // the executing candidate's EE slot (neutral when EE is off).
        private void EE_FeatureContext(SymCtx S, SetupCandidate c,
            ref double fScore, ref double fPath, ref double fRg, ref double fStrict)
        {
            fScore = 0.5; fPath = 0.25; fRg = 0.25; fStrict = 0.5;
            if (!InpEEEnable) return;
            int si = S.selfIdx;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || si >= g_symCount) return;
            int slot = -1;
            for (int k = 0; k < S.candCount && k < ElsConstants.MAX_CANDIDATES; k++)
            {
                int sl = si * ElsConstants.MAX_CANDIDATES + k;
                if (g_eeC[sl].created == c.created && g_eeC[sl].arch == (int)c.arch &&
                    g_eeC[sl].dir == c.dir)
                { slot = sl; break; }
            }
            int path = ElsConstants.EE_PATH_NONE;
            int rg = ElsConstants.EE_RG_CHOP;
            if (slot >= 0 && (g_eeC[slot].path == ElsConstants.EE_PATH_BAR || g_eeC[slot].path == ElsConstants.EE_PATH_FAST))
            {
                path = g_eeC[slot].path;
                rg = g_eeC[slot].rgConf;
                fScore = MqlMath.Clamp(g_eeC[slot].score / 100.0, 0.0, 1.0);
            }
            else
            {
                // MARKET / pass-through entry: no probe verdict exists -
                // classify the tape NOW from the cached windows (read-only).
                path = ElsConstants.EE_PATH_PASS;
                if (g_eeK[si].fresh)
                {
                    double vs = EE_VolScale(S);
                    if (g_eeK[si].o5 && MqlMath.MathAbs(g_eeK[si].w5.net) >= InpEEKnifeATR5 * vs)
                        rg = ElsConstants.EE_RG_BURST;
                    else if (g_eeK[si].o20 && g_eeK[si].w20.eff >= 0.60 &&
                        MqlMath.MathAbs(g_eeK[si].w20.net) >= 0.30 * vs)
                        rg = ((g_eeK[si].w20.net * (double)c.dir) > 0.0) ? ElsConstants.EE_RG_DRIFT_W : ElsConstants.EE_RG_DRIFT_A;
                    else if (g_eeK[si].energy < 0.70)
                        rg = ElsConstants.EE_RG_QUIET;
                }
            }
            fPath = (path == ElsConstants.EE_PATH_BAR) ? 1.0 : ((path == ElsConstants.EE_PATH_FAST) ? 0.60 : 0.25);
            // adverse-ness scale: drift-against worst, drift-with best
            fRg = (rg == ElsConstants.EE_RG_DRIFT_A) ? 1.0 : ((rg == ElsConstants.EE_RG_BURST) ? 0.70 :
                ((rg == ElsConstants.EE_RG_DRIFT_W) ? 0.0 : 0.35));
            int idx = EE_StatIdx((int)S.cls, (int)c.arch);
            fStrict = 0.5 + 0.5 * EE_EffStrict(si, idx);
        }

        // MQL5:33031. v4.40 [EE hook 5]: entry-quality trim (bounded <= 1.0x).
        private double EE_SizeMult(int si, SymCtx S, SetupCandidate c)
        {
            if (!InpEEEnable || !InpEESizeScale) return 1.0;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 1.0;
            double m = 1.0;
            int slot = -1;
            for (int k = 0; k < S.candCount && k < ElsConstants.MAX_CANDIDATES; k++)
            {
                int sl = EE_CandSlot(si, k);
                if (g_eeC[sl].created == c.created && g_eeC[sl].arch == (int)c.arch && g_eeC[sl].dir == c.dir)
                { slot = sl; break; }
            }
            if (slot >= 0 && (g_eeC[slot].path == ElsConstants.EE_PATH_BAR || g_eeC[slot].path == ElsConstants.EE_PATH_FAST))
            {
                double q = MqlMath.Clamp((g_eeC[slot].score - 50.0) / 35.0, 0.0, 1.0);   // 50..85 -> 0..1
                m = 0.80 + 0.20 * q;
                if (g_eeC[slot].path == ElsConstants.EE_PATH_FAST) m *= 0.95;
            }
            int idx = EE_StatIdx((int)S.cls, (int)c.arch);
            double eff = EE_EffStrict(si, idx);                     // v4.41 [SYM]
            if (eff > 0.0) m *= (1.0 - 0.20 * eff);
            return MqlMath.Clamp(m, InpEESizeFloor, 1.0);
        }

        // MQL5:33733. v4.42 [FIX-4]: parole probe size (0.5x probing, 1.0 else).
        private double KSSizeMult(int si)
        {
            if (!InpKSEnable) return 1.0;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 1.0;
            return (g_ks[si].state == ElsConstants.KS_PAROLE) ? InpKSProbeSizeMult : 1.0;
        }

        // MQL5:33741. Entry bookkeeping: each parole entry counts the quota.
        private void KSOnEntry(int si)
        {
            if (!InpKSEnable) return;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return;
            if (g_ks[si].state == ElsConstants.KS_PAROLE && g_ks[si].probeN < (double)InpKSProbeTrades)
            {
                g_ks[si].probeN += 1.0;
                if (InpVerboseLogs && si < g_symCount)
                    _log.Print("ELS3 KS: " + g_ctx[si].sym + " parole probe " +
                          MqlString.DoubleToString(g_ks[si].probeN, 0) +
                          "/" + MqlString.IntegerToString(InpKSProbeTrades) +
                          " (size x" + MqlString.DoubleToString(InpKSProbeSizeMult, 2) + ")");
            }
        }

        // MQL5:34176. v4.42 [RRC size channel]: expectancy-shaped dollar
        // risk (bounded, cold = neutral).
        private double RRC_SizeMult(int si, int cls)
        {
            if (!InpRRCEnable) return 1.0;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 1.0;
            int c = cls;
            if (c < 0) c = 0;
            if (c > 4) c = 4;
            double nS = g_rrc[si].n, nC = g_rrcC[c].n;
            if (nS + nC < (double)(2 * InpRRCMinSamp)) return 1.0;
            double w = MqlMath.MathMin(nS / (nS + 12.0), 0.75);
            double n = (1.0 - w) * nC + w * nS;
            if (n <= 0.0) return 1.0;
            double sr = (1.0 - w) * g_rrcC[c].sumR + w * g_rrc[si].sumR;
            return MqlMath.Clamp(1.0 + InpRRC_SizeGain * (sr / n), InpRRC_SizeMin, InpRRC_SizeMax);
        }

        // MQL5:21155. v4.1 PATCH 5: meta feature vector, TRUE-AT-ENTRY.
        private void MetaBuildFeatures(SymCtx S, SetupCandidate c, double[] f)
        {
            for (int i = 0; i < ElsConstants.META_FEATURE_N; i++) f[i] = 0.0;

            f[0] = c.score / 100.0;
            f[1] = (double)((int)c.tier) / 4.0;
            f[2] = (double)((int)c.arch) / (double)ElsConstants.ARCH_COUNT;
            f[3] = (c.dir > 0) ? 1.0 : 0.0;
            f[4] = (double)S.regime / 4.0;
            f[5] = (double)((int)g_sessQuality) / 3.0;
            f[6] = (S.atrPctValid) ? (double)S.atrPct / 100.0 : 0.5;
            f[7] = (S.bbwPctValid) ? (double)S.bbwPct / 100.0 : 0.5;
            f[8] = (S.h4AtrPctValid) ? (double)S.h4AtrPct / 100.0 : 0.5;
            f[9] = MqlMath.Clamp((c.rr - 1.0) / 3.0, 0.0, 1.0);
            f[10] = (S.spreadBase > 0.0) ? MqlMath.Clamp(S.spreadPts / (S.spreadBase * 3.0), 0.0, 1.0) : 0.5;
            f[11] = ((int)S.htfBias == c.dir) ? 1.0 : (S.htfBias == ENUM_HTF_BIAS.HTF_NEUTRAL ? 0.5 : 0.0);
            f[12] = (S.mtfAlignAbs / 100.0);
            f[13] = (c.chain_len > 0) ? MqlMath.Clamp((double)c.chain_len / 5.0, 0.0, 1.0) : 0.0;
            // ---- v4.20 [P2-12]: causal-graph + quality + context features ----
            f[14] = (c.pool_id > 0) ? 1.0 : 0.0;                 // chain rooted in a registered pool
            f[15] = (c.sweep_id > 0) ? 1.0 : 0.0;                // explicit sweep edge in the graph
            f[16] = (c.react_score > 0.0) ? c.react_score / 100.0 : 0.5;   // shared reaction score
            f[17] = (double)c.sw_class / 3.0;                     // sweep classification
            f[18] = RegimeCompatScore(S, c.arch);                 // regime compatibility 0..1
            f[19] = (c.zone_q > 0.0) ? c.zone_q : 0.5;            // source-pattern quality
            // ---- v4.41 [EE->META BRIDGE]: neutral when EE is off ----
            double eeSc = 0.5, eePa = 0.25, eeRg = 0.25, eeSt = 0.5;
            EE_FeatureContext(S, c, ref eeSc, ref eePa, ref eeRg, ref eeSt);
            f[20] = eeSc;                                          // probe score 0..1
            f[21] = eePa;                                          // path: BAR 1.0 / FAST 0.6 / PASS 0.25
            f[22] = eeRg;                                          // tape regime adverse-ness 0..1
            f[23] = eeSt;                                          // effective strictness 0..1
        }

        // MQL5:21196. v4.30 [P2-I]: weights-space sigmoid (no calibration).
        private double MetaPredictRaw(double[] f)
        {
            if (!g_meta.loaded) return 0.5;
            double z = g_meta.bias;
            for (int i = 0; i < ElsConstants.META_FEATURE_N; i++) z += g_meta.w[i] * f[i];
            return MqlMath.Clamp(1.0 / (1.0 + MqlMath.MathExp(-z)), 0.0001, 0.9999);
        }

        // MQL5:21204. v4.31 [audit-3e]: Platt scaling on the LOGIT.
        private double MetaPredict(double[] f)
        {
            double p = MetaPredictRaw(f);
            if (InpMetaV2 && InpMetaCalibrate)
            {
                double lg = MqlMath.MathLog(p / (1.0 - p));
                if (lg > ElsConstants.META_LOGIT_CLAMP) lg = ElsConstants.META_LOGIT_CLAMP;
                if (lg < -ElsConstants.META_LOGIT_CLAMP) lg = -ElsConstants.META_LOGIT_CLAMP;
                double zc = g_meta.cal_a * lg + g_meta.cal_b;
                p = 1.0 / (1.0 + MqlMath.MathExp(-zc));
            }
            return MqlMath.Clamp(p, 0.0001, 0.9999);
        }

        // MQL5:21625. Brier SKILL vs the holdout base-rate predictor.
        private double OOSBrierSkill()
        {
            if (g_meta.oos_cnt < 8) return 0.0;
            double mu = 0.0;
            for (int k = 0; k < g_meta.oos_cnt; k++) mu += (double)g_meta.oos_lbl[k];
            mu /= (double)g_meta.oos_cnt;
            double bs = 0.0, bb = 0.0;
            for (int k = 0; k < g_meta.oos_cnt; k++)
            {
                double dl = (double)g_meta.oos_lbl[k];
                double dp = g_meta.oos_p[k] - dl;
                double db = mu - dl;
                bs += dp * dp;
                bb += db * db;
            }
            if (bb <= 1e-9) return 0.0;              // degenerate ring: fail open
            return 1.0 - bs / bb;
        }

        // MQL5:21713. v4.43 [FIX-5]: meta soft size - validated probability
        // steers SIZE (bounded, cold = 1.0 exactly).
        private double MetaSoftMult(SymCtx S, SetupCandidate c)
        {
            if (!InpMetaSoftEnable || !InpMetaEnabled) return 1.0;
            if (!g_meta.loaded) return 1.0;
            if (g_meta.samples_trained < InpMetaMinSamples) return 1.0;
            if (InpMetaV2 && OOSBrierSkill() <= 0.0) return 1.0;
            double[] f = new double[ElsConstants.META_FEATURE_N];
            MetaBuildFeatures(S, c, f);
            double p = MetaPredict(f);
            double mult = 1.0 + InpMetaSoftGain * (p - 0.5) * 2.0;
            return MqlMath.Clamp(mult, InpMetaSoftMin, InpMetaSoftMax);
        }

        // MQL5:10225. v4.66 [V66ParseInit] admission-drop slice: parse the
        // listed-index half-size spec + the news-window spec (MQL5 runs this
        // AFTER BuildUniverse; ModuleInitD6 likewise runs after D2, so g_ctx
        // is populated). AUDIT (SR-046): both parses were missing ("D8
        // parses") while IdxHalfMultV66/NewsWinBlockedV66 already consumed
        // the arrays in the entry path - indexes traded full size and news
        // windows never blocked.
        private void V66ParseInit_IdxNews()
        {
            // [V66-6] index satellites
            string halfSpec = InpIdxHalfV66;
            halfSpec = MqlString.StringTrimLeft(MqlString.StringTrimRight(halfSpec));
            if (MqlString.StringLen(halfSpec) > 0)
            {
                List<string> hparts = new List<string>();
                int nh = MqlString.StringSplit(halfSpec, (ushort)',', hparts);
                for (int k = 0; k < nh; k++)
                {
                    string symV = MqlString.StringTrimLeft(MqlString.StringTrimRight(hparts[k]));
                    for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
                        if (g_ctx[i].sym == symV)
                        {
                            g_idxHalfV66[i] = true;
                            DiagLog(ElsConstants.DIAG_SYS, g_ctx[i].sym, MqlString.StringFormat("v4.66 index satellite: entries sized x%.2f until the book re-earns trust (InpIdxHalfV66)", InpIdxHalfXV66));
                        }
                }
            }
            // [V66-7] news windows
            string winSpec = InpNewsWinV66;
            winSpec = MqlString.StringTrimLeft(MqlString.StringTrimRight(winSpec));
            if (MqlString.StringLen(winSpec) > 0 && InpNewsWinEnableV66)
            {
                List<string> wparts = new List<string>();
                int nw = MqlString.StringSplit(winSpec, (ushort)',', wparts);
                for (int k = 0; k < nw && g_nwNv66 < 4; k++)
                {
                    string w = MqlString.StringTrimLeft(MqlString.StringTrimRight(wparts[k]));
                    int dPos = MqlString.StringFind(w, "-");
                    if (dPos <= 0) continue;
                    string t1 = MqlString.StringSubstr(w, 0, dPos);
                    string t2 = MqlString.StringSubstr(w, dPos + 1);
                    int c1 = MqlString.StringFind(t1, ":");
                    int c2 = MqlString.StringFind(t2, ":");
                    if (c1 <= 0 || c2 <= 0) continue;
                    int h1 = (int)MqlString.StringToInteger(MqlString.StringSubstr(t1, 0, c1));
                    int m1 = (int)MqlString.StringToInteger(MqlString.StringSubstr(t1, c1 + 1));
                    int h2 = (int)MqlString.StringToInteger(MqlString.StringSubstr(t2, 0, c2));
                    int m2 = (int)MqlString.StringToInteger(MqlString.StringSubstr(t2, c2 + 1));
                    if (h1 < 0 || h1 > 23 || h2 < 0 || h2 > 23 || m1 < 0 || m1 > 59 || m2 < 0 || m2 > 59) continue;
                    g_nwStartV66[g_nwNv66] = h1 * 60 + m1;
                    g_nwEndV66[g_nwNv66] = h2 * 60 + m2;
                    DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.StringFormat("v4.66 news window %d: %02d:%02d-%02d:%02d server time - new entries blocked inside (InpNewsWinV66)", g_nwNv66 + 1, h1, m1, h2, m2));
                    g_nwNv66++;
                }
            }
        }

        // MQL5:10055. v4.66 [V66-6]: listed index satellites at InpIdxHalfXV66.
        private double IdxHalfMultV66(int si)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 1.0;
            if (!g_idxHalfV66[si] || InpIdxHalfXV66 <= 0.0 || InpIdxHalfXV66 >= 1.0) return 1.0;
            g_awIdxHalfAp++;
            return InpIdxHalfXV66;
        }

        // MQL5:9956. v4.55 hbSoft + v4.57 learned ladder: masked-hour soft
        // sizing and the per-archetype hour book (cold books = 1.0x).
        private double AwareHourSizeX(int si, DateTime now, int arch,
            bool applyMask, bool applyLadder)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 1.0;
            int h = (int)((MqlTime.ToUnix(now) % 86400) / 3600);
            if (h < 0 || h > 23) return 1.0;
            double m = 1.0;
            // v4.92 [SYN-3]: the FX hour mask is a real-market liquidity
            // model - a 24/7 synthetic has no London/NY hours; size 1.0.
            if (SYN_IsCtx(si))
                return m;
            if (applyMask && g_brkHourBlock[h])
            {
                if (!InpHourSoftEnable)
                { g_awHbHard++; return 0.0; }             // legacy hard mask (opt-in A/B only)
                m *= InpHourSoftSizeX;                      // v4.55 hbSoft: masked hour = 0.6x
                g_awHbSoft++;
            }
            // v4.57 [USER-E]: the learned ladder reads the candidate's OWN
            // archetype hour book; the pooled book ADVISES the soft rungs
            // while the own-sample is thin, but the toxic zero-rung needs
            // the archetype's OWN deep proof.
            int ak = (arch >= 1 && arch < (int)ENUM_ARCHETYPE.ARCH_COUNT) ? arch : (int)ENUM_ARCHETYPE.ARCH_BREAKOUT;
            int nOwn = (InpHourArchBook ? g_archHourN[ak, si, h] : 0);
            double rOwn = (nOwn > 0) ? g_archHourR[ak, si, h] / (double)nOwn : 0.0;
            int nPool = g_brkHourN[si, h];
            double rPool = (nPool > 0) ? g_brkHourR[si, h] / (double)MqlMath.MathMax(1, nPool) : 0.0;
            if (applyLadder && InpBrkHourLearn)
            {
                if (InpHourArchBook && nOwn >= InpHourLadderMinN &&
                    nOwn >= InpHourLadderN3 && rOwn <= InpHourLadderR3)
                { g_awHbLearn++; return 0.0; }            // toxic hour: ONLY on own-archetype deep proof
                int effN = MqlMath.MathMax(nOwn, nPool);
                double effR = (nOwn >= InpHourLadderMinN) ? rOwn : rPool;
                if (effN >= InpHourLadderMinN)
                {
                    if (effR <= InpHourLadderR2) { m *= InpHourLadderX2; g_awHbLearn++; }
                    else if (effR <= InpHourLadderR1) { m *= InpHourLadderX1; g_awHbLearn++; }
                }
            }
            return m;
        }

        // MQL5:10358. v4.56 [AWARE]: evidence-priced size channel (floors
        // at 0.20x - the stack never erases a signal).
        private double AwareCtxSizeMult(int si, SymCtx S, SetupCandidate c)
        {
            double m = 1.0;
            // IFVG soft-gate pricing from detection time [P1.1]
            if (c.aware_sizeX > 0.0 && c.aware_sizeX < 1.0) m *= c.aware_sizeX;
            // CHOCH_REV context sizing [P2.2]
            if (c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV)
            {
                bool ctx = (c.sweep_id > 0 || c.pool_id > 0 || c.disp_id > 0 || c.src_zone_id > 0);
                if (ctx) g_awChochConf++;
                else { m *= InpChochPlainSizeX; g_awChochPlain++; }
            }
            // FVG_RETEST graduated sizing [P2.1]
            if (c.arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST && g_fvgrLive)
            {
                double wr = (g_fvgrLiveN > 0) ? 100.0 * g_fvgrLiveW / (double)g_fvgrLiveN : 0.0;
                m *= (wr >= 55.0) ? 1.0 : InpFVGRGradSizeX;
            }
            // RR relief pricing [P1]: ONE rule shared with the gates.
            if (InpRRReliefEnable && c.tp2_target > 0.0 && c.sl_struct != 0.0)
            {
                double entry_est = (c.dir > 0) ? S.tick.Ask : S.tick.Bid;
                double risk_now = EffectiveSLDist(S, entry_est, c.sl_struct);
                double rr_now = (risk_now > 0.0) ? MqlMath.MathAbs(c.tp2_target - entry_est) / risk_now : 0.0;
                double scoreNow = (c.pre_adj_score > 0.0 ? c.pre_adj_score : c.score);
                double flAwV68 = RRFloorFor(S);   // v4.68 [V68-1b]: the floor the admission gates used
                if (rr_now < flAwV68 && rr_now >= InpRRReliefBand * flAwV68 &&
                    scoreNow >= InpRRReliefScore)
                { m *= InpRRReliefSizeX; g_awRRReliefExec++; }
            }
            // v4.64 [V64-3]: sweep-band size pricing (same ONE rule).
            if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV && c.tp2_target > 0.0 && c.sl_struct != 0.0)
            {
                double entrySb = (c.dir > 0) ? S.tick.Ask : S.tick.Bid;
                double riskSb = EffectiveSLDist(S, entrySb, c.sl_struct);
                double rrSb = (riskSb > 0.0) ? MqlMath.MathAbs(c.tp2_target - entrySb) / riskSb : 0.0;
                if (SweepBandAdmit(c, rrSb, RRFloorFor(S)))
                { m *= InpSweepBandSizeXV64; g_awSweepBandExec++; }
            }
            // v4.66 [V66-3]: high-score band size pricing (same ONE rule).
            if (InpHiBandEnableV66 && c.arch != ENUM_ARCHETYPE.ARCH_SWEEP_REV && c.tp2_target > 0.0 && c.sl_struct != 0.0)
            {
                double entryHb = (c.dir > 0) ? S.tick.Ask : S.tick.Bid;
                double riskHb = EffectiveSLDist(S, entryHb, c.sl_struct);
                double rrHb = (riskHb > 0.0) ? MqlMath.MathAbs(c.tp2_target - entryHb) / riskHb : 0.0;
                if (HiScoreBandAdmit(c, rrHb, RRFloorFor(S)))
                { m *= InpHiBandSizeXV66; g_awHiBandExec++; }
            }
            // hour mask + learned ladder [P1 hbSoft / P2.3]
            DateTime nowAw = TimeCurrent();
            double hourM = AwareHourSizeX(si, nowAw, (int)c.arch,
                (c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT) || InpHourBlockScope,
                (c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT) || InpHourLearnAll);
            if (hourM <= 0.0) return 0.0;                  // legacy hard mask / toxic hour only
            m *= hourM;
            // graduated consecutive-loss sizing [AWARE]: size, never a pause
            if (InpConsecGradEnable)
            {
                if (g_consecLosses >= InpConsecL2V60) { m *= InpConsecL2SizeX; g_awConsecL2++; }
                else if (g_consecLosses >= InpConsecL1V60) { m *= InpConsecL1SizeX; g_awConsecL1++; }
            }
            return MqlMath.MathMax(m, 0.20);                      // channel floor
        }

        // MQL5:25708. v4.63 [W4]: satellite probation size (0.5x until earned).
        private double NewSymProbMult(int si)
        {
            if (!InpNewSymProbEnable || si < 0 || si >= ElsConstants.MAX_SYMBOLS) return 1.0;
            if (si == g_chartCtxIdx) return 1.0;              // the chart symbol is the trader's choice
            if (g_nsProbState[si] != 0) return 1.0;
            return MqlMath.MathMax(InpNewSymProbX, 0.20);
        }

        // MQL5:25716. v4.63 [W4]: probation cooldown gate (half-size re-probe).
        private bool NewSymProbBlocked(int si)
        {
            if (!InpNewSymProbEnable || si < 0 || si >= ElsConstants.MAX_SYMBOLS) return false;
            if (si == g_chartCtxIdx) return false;
            if (g_nsProbState[si] == 2)
            {
                if (MqlTime.ToUnix(TimeCurrent()) < MqlTime.ToUnix(g_nsProbCoolUntil[si])) return true;
                g_nsProbState[si] = 0;                       // cooldown served: fresh half-size probe
                g_nsProbClosed[si] = 0;
                g_nsProbNetR[si] = 0.0;
                g_nsProbExt[si] = 0;                       // v4.65 [W2]: fresh book, fresh extensions
                if (si < g_symCount)
                    DiagLog(ElsConstants.DIAG_SYS, g_ctx[si].sym, "new-symbol probation re-probe at half size");
            }
            return false;
        }

        // ================= PART 4: ENTRY GATES =================

        // MQL5:10063. v4.66 [V66-7]: inside a parsed NY whipsaw window?
        private bool NewsWinBlockedV66()
        {
            if (g_nwNv66 <= 0) return false;
            int modMin = (int)((MqlTime.ToUnix(TimeCurrent()) % 86400) / 60);
            for (int w = 0; w < g_nwNv66; w++)
            {
                if (g_nwStartV66[w] <= g_nwEndV66[w])
                { if (modMin >= g_nwStartV66[w] && modMin < g_nwEndV66[w]) return true; }
                else // wrap-around window (e.g. 23:50-00:10)
                { if (modMin >= g_nwStartV66[w] || modMin < g_nwEndV66[w]) return true; }
            }
            return false;
        }

        // MQL5:5717. v4.92 [SYN-4]: a >InpSynSpikeATRX x ATR bar inside the cool window?
        private bool SynSpikeFresh(SymCtx S)
        {
            if (S.atr <= 0.0 || InpSynSpikeATRX <= 0.0) return false;
            int n = S.m1.Count;
            int look = MqlMath.MathMax(1, InpSynSpikeCoolBars);
            for (int i = 0; i <= look && i < n; i++)
                if ((S.m1[i].High - S.m1[i].Low) > InpSynSpikeATRX * S.atr)
                    return true;
            return false;
        }

        // MQL5:5729. v4.92 [SYN hook 1]: count resolved synthetics + arm banner.
        private void SYN_Init()
        {
            g_synCount = 0;
            for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
                if (g_ctx[i].enabled && g_ctx[i].isSyn) g_synCount++;
            if (!InpSynEnable)
            {
                _log.Print("ELS3 v4.92 SYNTHETIC: support OFF (InpSynEnable=false) - " +
                      "exact v4.91 classification restored");
                return;
            }
            if (g_synCount == 0)
            {
                _log.Print("ELS3 v4.92 SYNTHETIC: 0 synthetic symbols resolved at this broker " +
                      "(list='" + InpSynList + "') - real-market trading continues unchanged");
                return;
            }
            int nBoom = 0, nCrash = 0, nVol = 0, nOther = 0;
            for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
            {
                if (!g_ctx[i].enabled || !g_ctx[i].isSyn) continue;
                if (g_ctx[i].synFam == ENUM_SYN_FAMILY.SYNFAM_BOOM) nBoom++;
                else if (g_ctx[i].synFam == ENUM_SYN_FAMILY.SYNFAM_CRASH) nCrash++;
                else if (g_ctx[i].synFam == ENUM_SYN_FAMILY.SYNFAM_VOL) nVol++;
                else nOther++;
            }
            _log.Print("ELS3 v4.92 SYNTHETIC armed: " + g_synCount + " symbol(s) [vol=" + nVol +
                  " boom=" + nBoom + " crash=" + nCrash + " other=" + nOther + "]" +
                  " | 24/7 clock: weekend guard + market-closed + news + FX hour mask BYPASSED for synthetics" +
                  " | side policy: " + (InpSynSideBias ? "Boom=SELL-only Crash=BUY-only" : "off") +
                  ", buy=" + (InpSynAllowBuy ? "Y" : "N") + ", sell=" + (InpSynAllowSell ? "Y" : "N") +
                  " | spike: entry cool " + (InpSynVetoInSpike ? "ON" : "off") +
                  " (>" + MqlString.DoubleToString(InpSynSpikeATRX, 1) + "xATR within " + (int)InpSynSpikeCoolBars +
                  " bars), veto relief x" + MqlString.DoubleToString(InpSynSpikeReliefX, 1) +
                  " | risk x" + MqlString.DoubleToString(InpSynRiskScale, 2));
        }

        // MQL5:5767. Is context index si an enabled synthetic?
        private bool SYN_IsCtx(int si)
        {
            return (si >= 0 && si < ElsConstants.MAX_SYMBOLS && InpSynEnable &&
                    g_ctx[si].enabled && g_ctx[si].isSyn);
        }

        // MQL5:5785. Open positions on synthetic symbols (ours, by magic).
        private int SYN_OpenPositionCount()
        {
            int n = 0;
            for (int i = PositionsTotal() - 1; i >= 0; i--)
            {
                ulong tk = PositionGetTicket(i);
                if (tk == 0) continue;
                if (PositionGetInteger(POSITION_MAGIC) != _magicNumber) continue;
                if (SynIsSynthetic(PositionGetString(POSITION_SYMBOL))) n++;
            }
            return n;
        }

        // MQL5:5798.
        private bool SYN_AnyOpenPositions() { return (SYN_OpenPositionCount() > 0); }

        // MQL5:5831. Close every OUR position EXCEPT synthetics (24/7 ride).
        private void SYN_CloseRealOnly(string reason)
        {
            for (int i = PositionsTotal() - 1; i >= 0; i--)
            {
                ulong tk = PositionGetTicket(i);
                if (tk == 0) continue;
                if (PositionGetInteger(POSITION_MAGIC) != _magicNumber) continue;
                string psym = PositionGetString(POSITION_SYMBOL);
                if (SynIsSynthetic(psym)) continue;         // 24/7 clock - rides through
                // MQL5 g_trade.SetTypeFillingBySymbol: no cTrader target (SR-045).
                if (!V93_SweepClose(tk))                    // v4.93 [X1]: guarded, honest retcodes
                    DiagLog(ElsConstants.DIAG_ERR, psym, "close-real FAILED ticket=" + tk +
                          " retcode=" + MqlString.IntegerToString((int)_lastCloseRetcode) +
                          " (" + reason + ")");
            }
        }

        // MQL5:14936. Symbols sitting in a per-symbol loss pause.
        private int V88PausedSymCount()
        {
            int c = 0;
            DateTime now = TimeCurrent();
            for (int s = 0; s < g_symCount && s < ElsConstants.MAX_SYMBOLS; s++)
                if (InpSymConsecMax > 0 && now < g_symPauseUntil[s]) c++;
            return c;
        }

        // MQL5:14946. [P4] in-run learned-hour hard block (cold book = open).
        private bool V88LearnedHourBlocked(int si, int h)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || h < 0 || h > 23) return false;
            if (!InpBrkHourLearn) return false;
            int n = V88HourBookN(si, h);
            if (n < InpV88HourLearnN) return false;
            double meanR = V88HourBookR(si, h) / (double)MqlMath.MathMax(1, n);
            return (meanR <= InpV88HourLearnR);
        }

        // MQL5:14957. [P4] learner-book accessors (v4.52 edge book).
        private int V88HourBookN(int si, int h)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || h < 0 || h > 23) return 0;
            return g_brkHourN[si, h];
        }

        // MQL5:14962.
        private double V88HourBookR(int si, int h)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || h < 0 || h > 23) return 0.0;
            return g_brkHourR[si, h];
        }

        // MQL5:14258. [AMS-3] record one measured adverse-slip fill (spread units).
        private void V501_SlipFill(int si, double slipSpr)
        {
            if (!InpV501AmsEnable || !InpV501CostEnable) return;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || slipSpr < 0.0) return;
            g_v501Slip[si, g_v501SlipH[si]] = slipSpr;
            g_v501SlipH[si] = (g_v501SlipH[si] + 1) % ElsConstants.V501_SLIP_RING;
            if (g_v501SlipN[si] < ElsConstants.V501_SLIP_RING) g_v501SlipN[si]++;
        }

        // MQL5:14267. p90 of the measured slip ring (-1 = cold).
        private double V501_SlipP90(int si)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || g_v501SlipN[si] < InpV501CostSlipMinN) return -1.0;
            int n = g_v501SlipN[si];
            double[] tmp = new double[n];
            for (int i = 0; i < n; i++) tmp[i] = g_v501Slip[si, i];
            Array.Sort(tmp);
            return tmp[(int)MqlMath.MathMin(n - 1, (int)MqlMath.MathFloor(0.90 * (n - 1)))];
        }

        // MQL5:14280. Spread p90 in POINTS from the spread ring.
        private double V501_SpreadP90Pts(int si)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || g_ctx[si].spreadRingCount < ElsConstants.SPREAD_RANK_MIN) return -1.0;
            int n = g_ctx[si].spreadRingCount;
            double[] tmp = new double[n];
            for (int i = 0; i < n; i++) tmp[i] = g_ctx[si].spreadRing[i];
            Array.Sort(tmp);
            return tmp[(int)MqlMath.MathMin(n - 1, (int)MqlMath.MathFloor(0.90 * (n - 1)))];
        }

        // MQL5:14292. Mean slip-p90 readout for the AWARE line (cold = 0).
        private double V501_SlipP90Read(int si)
        {
            double v = V501_SlipP90(si);
            return (v < 0.0 ? 0.0 : v);
        }

        // MQL5:14303. [AMS-3] COST TRUTH: gross_rr must clear spread +
        // 2 x measured slip-p90 + margin (cold veto = allow).
        private bool V501_CostAllows(int si, SymCtx S, TradePlan plan, ref string why)
        {
            why = "";
            if (!InpV501AmsEnable || !InpV501CostEnable) return true;
            double slipP90 = V501_SlipP90(si);
            if (slipP90 < 0.0) return true;                       // not enough measured fills: cold
            // measured worst-case round-turn cost in POINTS
            double sprPts = MqlMath.MathMax(0.0, S.spreadPts);
            double slipPts = slipP90 * MqlMath.MathMax(1.0, sprPts);     // slip measured in spread units
            double costPts = sprPts + 2.0 * slipPts;
            double riskPts = plan.risk_dist / S.point;
            if (riskPts <= 0.0) return true;
            double costR = costPts / riskPts;                  // measured cost in R
            double need = costR + InpV501CostMarginR;         // the edge the market must still owe
            if (plan.gross_rr < need)
            {
                g_v501CostBlk++;
                why = MqlString.StringFormat("gross %.2fR < measured cost %.2fR (spread %.0fp + 2x slip-p90 %.2fsu=%.0fp) + %.2fR margin | net_rr=%.2f",
                          plan.gross_rr, costR, sprPts, slipP90, slipPts, InpV501CostMarginR, plan.net_rr);
                return false;
            }
            return true;
        }

        // MQL5:14528. [AMS-5] bounded adaptive allocator read (cold = 1.0x).
        private double V501_AllocX(int arch)
        {
            if (!InpV501AmsEnable || !InpV501AllocEnable) return 1.0;
            if (arch <= 0 || arch >= ElsConstants.ARCH_COUNT) return 1.0;
            if (g_v501AlN[arch] < (double)InpV501AllocMinN) { g_v501AlMinBlk++; return 1.0; }
            return g_v501AlX[arch];
        }

        // MQL5:14443. [AMS-4] drift throttle read (cold St=0 -> 1.0x).
        private double V501_DriftSizeX(int si, ref string why)
        {
            why = "";
            if (!InpV501AmsEnable || !InpV501DriftEnable) return 1.0;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || g_v501DrSt[si] == 0) return 1.0;
            if (g_v501DrSt[si] == 1) { g_v501DrHalf[si]++; why = "drift-throttle"; return InpV501DriftThrottleX; }
            // stand-down: time-gated probe (g_v501DrProbeUntil = last admitted probe)
            long nowD = MqlTime.ToUnix(TimeCurrent());
            if (MqlTime.ToUnix(g_v501DrProbeUntil[si]) <= 0 || nowD - MqlTime.ToUnix(g_v501DrProbeUntil[si]) >= 240 * 60)
            {
                g_v501DrProbeUntil[si] = MqlTime.FromUnix(nowD);
                g_v501DrHalf[si]++; why = "drift-probe"; return InpV501DriftThrottleX;
            }
            g_v501DrBlk[si]++;
            why = MqlString.StringFormat("drift stand-down (next probe in <= %d min)",
                      MqlMath.MathMax(0, 240 - (int)((nowD - MqlMath.MathMax(0L, MqlTime.ToUnix(g_v501DrProbeUntil[si]))) / 60)));
            return 0.0;
        }

        // MQL5:14553. Rolling decayed mean over charged fleet R (cold = 0.0).
        private double V500_PlebMean()
        {
            int N = MqlMath.MathMin(InpV500PlebN, 64);
            if (N <= 0 || g_v500PlebN_ < 3) return 0.0;      // cold: govern nothing
            double hl = MqlMath.MathMax(2.0, InpV500PlebHLFleet);
            double lam = MqlMath.MathLog(2.0) / hl;               // per-fleet decay
            double wsum = 0.0, sum = 0.0;
            for (int k = 0; k < N; k++)
            {
                int idx = (g_v500PlebHead - 1 - k + 128 * 64) % 64;   // newest first
                double age = (double)k;                       // 0 = newest charge
                if (g_v500PlebN_ <= k) break;                  // fewer charges than slots
                double w = MqlMath.MathExp(-lam * age);
                wsum += w; sum += w * g_v500PlebBuf[idx];
            }
            return (wsum > 0.0) ? (sum / wsum) : 0.0;
        }

        // MQL5:14614. v5.00 entry-side verdict (cold St<2 -> allow).
        private bool V500_PlebAllowsEntry(int si, int arch, ref string why)
        {
            why = "";
            if (!InpV500PlebEnable || g_v500PlebSt < 2) return true;
            // stand-down: probe fleets only, on a non-quarantined cell, TIME-GATED.
            int cell = CEG_Cell(si, arch);
            bool cellOk = (cell >= 0 && g_cegState[cell] != ElsConstants.CEG_QUAR);
            long nowP = MqlTime.ToUnix(TimeCurrent());
            if (cellOk && (g_v500PlebProbT <= 0 || nowP - g_v500PlebProbT >= (long)InpV500PlebProbeMin * 60))
            {
                g_v500PlebProbT = nowP;
                g_v500PlebProb++;
                DiagLog(ElsConstants.DIAG_SYS, g_ctx[si].sym, MqlString.StringFormat(
                     "V500 PLEB PROBE: stand-down admits one probe fleet at x%.2f size (rolling mean %+.3fR) - a non-negative close relaxes the state",
                     InpV500PlebProbeX, V500_PlebMean()));
                return true;
            }
            g_v500PlebBlk++;
            why = MqlString.StringFormat("PLEB stand-down (rolling mean %+.3fR, next probe in <= %d min)",
                      V500_PlebMean(),
                      MqlMath.MathMax(0, InpV500PlebProbeMin - (int)((nowP - MqlMath.MathMax(0L, g_v500PlebProbT)) / 60)));
            return false;
        }

        // MQL5:24763. Live floating (profit + swap) on this symbol+direction.
        private double FloatingPnlByDir(int si, int dir)
        {
            double s = 0.0;
            for (int i = 0; i < g_posCount; i++)
            {
                if (g_pos[i].symIdx != si || g_pos[i].dir != dir) continue;
                if (!PositionSelectByTicket(g_pos[i].ticket)) continue;
                s += PositionGetDouble(POSITION_PROFIT) + PositionGetDouble(POSITION_SWAP);
            }
            return s;
        }

        // MQL5:24775. Legacy campaign add gate (quota / green / cooldown).
        private bool CampaignAddonAllowed(SymCtx S, int si, int dir)
        {
            int d = DirIdx(dir);
            if (S.campAdds[d] >= InpMaxAddOns) return false;
            double floating = FloatingPnlByDir(si, dir);
            if (S.campPnl[d] + floating <= 0.0) return false;         // campaign must be green
            if (S.campLastEntry[d] > Unix0 &&
                (TimeCurrent() - S.campLastEntry[d]).TotalSeconds < (double)(InpAddCooldownBars * ElsConstants.SECONDS_PER_M1))
                return false;
            return true;
        }

        // MQL5:24805. v4.70 [V70-1..4] BASKET SCALE add gate: count /
        // ATR spacing / burst cool / green.
        private bool BasketAddonAllowedV70(SymCtx S, int si, int dir)
        {
            if (si < 0 || si >= g_symCount) return false;

            // collect the live basket (same symbol + direction)
            int n = 0;
            double floating = 0.0;
            double lastPx = 0.0;
            DateTime lastT = Unix0;
            for (int i = 0; i < g_posCount; i++)
            {
                if (g_pos[i].symIdx != si || g_pos[i].dir != dir) continue;
                if (!PositionSelectByTicket(g_pos[i].ticket)) continue;   // closed -> Reconcile cleans
                n++;
                floating += PositionGetDouble(POSITION_PROFIT) + PositionGetDouble(POSITION_SWAP);
                if (g_pos[i].entry_time >= lastT)
                { lastT = g_pos[i].entry_time; lastPx = g_pos[i].entry; }
            }
            if (n <= 0) return false;                       // snapshot lag: nothing to add to
            if (n >= InpBasketMaxEntriesV70) return false;  // basket full

            double atr = CandATR(S);
            if (atr <= 0.0) return false;

            // volatility-adaptive pyramid spacing from the LAST entry
            double px = (dir > 0) ? S.tick.Ask : S.tick.Bid;
            double prog = (dir > 0) ? (px - lastPx) : (lastPx - px);
            if (prog < InpBasketAddATRMultV70 * atr) return false;

            // burst guard
            if (lastT > Unix0 && MqlTime.ToUnix(TimeCurrent()) - MqlTime.ToUnix(lastT) < (long)(InpBasketAddCoolMinV70 * 60))
                return false;

            // never average into a red campaign
            if (InpBasketReqGreenV70 && floating <= 0.0) return false;

            return true;
        }

        // ================= PART 5: §38 SEND CORE =================

        // ---- D8 seam wrappers (MQL5-name, box-backed, cold-neutral) ----
        // MQL5:14755. v4.90 [CEG]: a QUARANTINED cohort is shadow-measured instead of traded.
        private bool CEG_Gate(int si, SymCtx S, SetupCandidate c)
        {
            CEGGateBox box = new CEGGateBox();
            CEG_GateSeam(si, S, c, box);
            return box.blocked;
        }

        // MQL5:14767. v4.90 [CEG]: PROBATION/PAROLE x0.6 (cold: 1.0x).
        private double CEG_SizeMult(int si, SetupCandidate c)
        {
            CEGSizeBox box = new CEGSizeBox();
            CEG_SizeSeam(si, c, box);
            return box.mult;
        }

        // MQL5:14782. v4.90 [CEG]: probation/parole = lone slice-0 (cold: siblings allowed).
        private bool CEG_NoSiblings(int si, SetupCandidate c)
        {
            CEGNoSibBox box = new CEGNoSibBox();
            CEG_NoSibSeam(si, c, box);
            return box.noSib;
        }

        // MQL5:14219. v5.01 [AMS-2] OOD ABSTENTION (cold: allow).
        private bool V501_OodGate(int si, ref string why)
        {
            OodBox box = new OodBox();
            V501_OodSeam(si, box);
            why = box.why;
            return box.allowed;
        }

        // MQL5:31616. Live tape label: BURST/DRIFT/QUIET/CHOP (cold: "n/a" - never CHOP).
        private string EE_MarketLabel(int si)
        {
            EELabelBox box = new EELabelBox();
            EE_LabelSeam(si, box);
            return box.label;
        }

        // MQL5:8883. v4.44 [AC-E/AC-F]: execution-quality trim - the measured
        // slippage/latency EWMAs (bounded <= 1.0; cold / disabled = 1.0 EXACTLY).
        private double AC_ExecQMult(int si)
        {
            if (!(InpACEnable && InpACExecQuality)) return 1.0;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || g_acFillN[si] < 4) return 1.0;
            double m = 1.0 - MqlMath.Clamp((g_acSlipEwma[si] - 0.8) / 2.0, 0.0, 0.40);
            if (g_acLatEwma[si] > 2000.0) m *= 0.90;
            return MqlMath.Clamp(m, 0.55, 1.0);
        }

        // MQL5:9020. v4.44 [AC-F]: submit telemetry for fill forensics.
        private void AC_OnSubmitV(int si, SymCtx S, SetupCandidate c, TradePlan pl, double decMicros)
        {
            if (!InpACEnable) return;
            int p = g_acPendHead % ElsConstants.AC_PEND_CAP;
            g_acPendHead++;
            AC_ClearX(g_acPend[p]);
            g_acPend[p].used = true;
            g_acPend[p].sym = S.sym;
            g_acPend[p].dir = c.dir;
            g_acPend[p].entryTime = TimeCurrent();
            g_acPend[p].arch = (int)c.arch;
            g_acPend[p].route = c.route;
            g_acPend[p].regime = S.regime;
            g_acPend[p].sess = AC_SessBucket();
            g_acPend[p].tier = (int)c.tier;
            g_acPend[p].slMode = pl.sl_fallback ? ElsConstants.AC_SLM_FALLBACK : (pl.oversize ? ElsConstants.AC_SLM_WIDE : ElsConstants.AC_SLM_STRUCT);
            g_acPend[p].reqPrice = pl.entry;
            g_acPend[p].spreadSub = S.spreadPts;
            g_acPend[p].rrGross = pl.gross_rr;
            g_acPend[p].rrNet = pl.net_rr;
            double atrS = CandATR(S);
            double sprS = MqlMath.MathMax(0.0, S.tick.Ask - S.tick.Bid);
            g_acPend[p].slDistATR = (atrS > 0.0) ? pl.risk_dist / atrS : 0.0;
            g_acPend[p].slDistSpr = (sprS > 0.0) ? pl.risk_dist / sprS : 0.0;
            g_acPend[p].chaseATR = (atrS > 0.0) ? MqlMath.MathAbs(pl.entry - c.entry_ref) / atrS : 0.0;
            g_acPend[p].atrEntry = atrS;
            g_acPend[p].subMs = S.tick.TimeMsc;
            g_acPend[p].decMicros = decMicros;
            g_acPend[p].slOrig = pl.sl_plan;
            g_acPend[p].tpOrig = pl.tp_plan;
            g_acPend[p].riskMoney = pl.risk_money;
            g_acPend[p].lotsOrig = pl.lots;
            if (si >= 0 && si < ElsConstants.MAX_SYMBOLS)
            {
                g_acPlanMode[si, MqlMath.MathMax(0, MqlMath.MathMin(4, g_acPend[p].slMode))]++;
            }
        }

        // ---- cTrader send boundary (SR-045) ----
        // OrderCalcMargin twin: Symbol.GetEstimatedMargin off normalized
        // units. The price leg has no target (cTrader margins off the live
        // quote); failures land in _lastMarginError (the GetLastError leg).
        private bool OrderCalcMarginTwin(TradeType tt, string symName, double lots, double price, ref double need)
        {
            need = 0.0;
            _lastMarginError = "";
            Symbol sym = SafeGetSymbol(symName);
            if (sym == null) { _lastMarginError = "unknown symbol " + symName; return false; }
            double units = sym.NormalizeVolumeInUnits(sym.QuantityToVolumeInUnits(lots));
            if (units <= 0.0) { _lastMarginError = "zero volume for " + MqlString.DoubleToString(lots, 2) + " lots"; return false; }
            try { need = sym.GetEstimatedMargin(tt, units); }
            catch { _lastMarginError = "GetEstimatedMargin threw"; return false; }
            return true;
        }

        // Synchronous market send (g_trade.Buy/Sell twin): absolute SL/TP ->
        // pips via PipSize (no Absolute market overload exists), label =
        // MagicLabel, comment = the report-legible tag. The verdict lands in
        // _lastSendRetcode/_lastSendError/_lastOrderTicket (the ResultRetcode/
        // ResultOrder twins). Returns true on a filled send.
        private bool SendMarketSync(SymCtx S, int dir, double lots, double sl, double tp, string cmt)
        {
            _lastSendRetcode = TRADE_RETCODE_ERROR;
            _lastSendError = "";
            _lastOrderTicket = 0;
            Symbol sym = SafeGetSymbol(S.sym);
            if (sym == null)
            {
                _lastSendRetcode = TRADE_RETCODE_INVALID;
                _lastSendError = " cT:unknown-symbol";
                return false;
            }
            double units = sym.NormalizeVolumeInUnits(sym.QuantityToVolumeInUnits(lots));
            if (units <= 0.0)
            {
                _lastSendRetcode = TRADE_RETCODE_INVALID_VOLUME;
                _lastSendError = " cT:zero-volume";
                return false;
            }
            double pip = sym.PipSize;
            double refPx = (dir > 0) ? S.tick.Ask : S.tick.Bid;
            double slPips = (pip > 0.0) ? MqlMath.MathAbs(refPx - sl) / pip : 0.0;
            if (slPips <= 0.0)
            {
                _lastSendRetcode = TRADE_RETCODE_INVALID_STOPS;
                _lastSendError = " cT:bad-sl-pips";
                return false;
            }
            bool hasTp = (tp > 0.0 && pip > 0.0);
            double tpPipsV = hasTp ? MqlMath.MathAbs(tp - refPx) / pip : 0.0;
            TradeType tt = (dir > 0) ? TradeType.Buy : TradeType.Sell;
            TradeResult res = null;
            try { res = this.ExecuteMarketOrder(tt, S.sym, units, MagicLabel(), slPips, (hasTp ? (double?)tpPipsV : null), cmt); }
            catch { res = null; }
            if (res != null && res.IsSuccessful)
            {
                _lastSendRetcode = TRADE_RETCODE_DONE;
                _lastSendError = "";
                _lastOrderTicket = (res.Position != null) ? (ulong)res.Position.Id : (ulong)0;
                ConnHealed();                                  // v5.02 [CG]: confirmed fill = gate re-open
                return true;
            }
            // Error map (ErrorCode ref: TechnicalError/BadVolume/NoMoney/
            // MarketClosed/Disconnected/EntityNotFound).
            if (res == null) { _lastSendError = " cT:threw"; return false; }
            ErrorCode ec = res.Error ?? ErrorCode.TechnicalError;   // CS0266: res.Error is ErrorCode? (null = unknown failure -> TechnicalError, same as the journal leg)
            switch (ec)
            {
                case ErrorCode.NoMoney: _lastSendRetcode = TRADE_RETCODE_NO_MONEY; _lastSendError = " cT:NoMoney"; break;
                case ErrorCode.MarketClosed: _lastSendRetcode = TRADE_RETCODE_MARKET_CLOSED; _lastSendError = " cT:MarketClosed"; break;
                case ErrorCode.BadVolume: _lastSendRetcode = TRADE_RETCODE_INVALID_VOLUME; _lastSendError = " cT:BadVolume"; break;
                case ErrorCode.Disconnected:
                    _lastSendRetcode = TRADE_RETCODE_CONNECTION; _lastSendError = " cT:Disconnected";
                    ConnFault();                              // v5.02 [CG]: escalate the adaptive hold ladder
                    break;
                case ErrorCode.EntityNotFound: _lastSendRetcode = TRADE_RETCODE_INVALID; _lastSendError = " cT:EntityNotFound"; break;
                default: _lastSendRetcode = TRADE_RETCODE_ERROR; _lastSendError = " cT:TechnicalError"; break;
            }
            return false;
        }

        // Async slice settlement: registration rides Positions.Opened (the
        // D5b OnOpened path); this journals the verdict so a failed slice
        // can never shrink a fleet silently.
        private void OnAsyncSliceFilled(TradeResult res)
        {
            _asyncCookie++;
            if (res == null)
            {
                DiagLog(ElsConstants.DIAG_ERR, "-", "V76 burst slice callback null (sequence " + MqlString.IntegerToString(_asyncCookie) + ")");
                return;
            }
            if (!res.IsSuccessful)
            {
                string ecLeg = "TechnicalError";
                if (res.Error == ErrorCode.NoMoney) ecLeg = "NoMoney";
                else if (res.Error == ErrorCode.MarketClosed) ecLeg = "MarketClosed";
                else if (res.Error == ErrorCode.BadVolume) ecLeg = "BadVolume";
                else if (res.Error == ErrorCode.Disconnected) { ecLeg = "Disconnected"; ConnFault(); }
                else if (res.Error == ErrorCode.EntityNotFound) ecLeg = "EntityNotFound";
                DiagLog(ElsConstants.DIAG_ERR, "-", "V76 burst slice FAILED cT:" + ecLeg +
                      " (sequence " + MqlString.IntegerToString(_asyncCookie) + ")");
                return;
            }
            ConnHealed();                                  // v5.02 [CG]: confirmed async fill = gate re-open
            if (InpVerboseLogs)
                _log.Print("ELS3 EXEC: V76 burst slice filled (sequence " + MqlString.IntegerToString(_asyncCookie) + ")");
        }

        // MQL5:25325. v4.76 [V76-1]: async sibling submission - the request
        // leaves the moment it is built. OrderSendAsync twin =
        // ExecuteMarketOrderAsync + callback; fills/attribution ride the
        // pending-fill ring + Positions.Opened exactly as in MQL5.
        // (MqlTradeRequest legs with no target - deviation, filling mode -
        // are dropped like the V93 slippage Clamp, SR-041.8/SR-045.)
        private bool V76_AsyncSendSlice(SymCtx S, int dir, double lotsK, double sl, double tp, string cmtV)
        {
            Symbol sym = SafeGetSymbol(S.sym);
            double units = (sym != null) ? sym.NormalizeVolumeInUnits(sym.QuantityToVolumeInUnits(lotsK)) : 0.0;
            double pip = (sym != null) ? sym.PipSize : 0.0;
            double refPx = (dir > 0) ? S.tick.Ask : S.tick.Bid;
            double slPips = (pip > 0.0) ? MqlMath.MathAbs(refPx - sl) / pip : 0.0;
            bool hasTp = (tp > 0.0 && pip > 0.0);
            double tpPipsV = hasTp ? MqlMath.MathAbs(tp - refPx) / pip : 0.0;
            bool ok = (sym != null && units > 0.0 && slPips > 0.0);
            if (ok)
            {
                TradeType tt = (dir > 0) ? TradeType.Buy : TradeType.Sell;
                try { this.ExecuteMarketOrderAsync(tt, S.sym, units, MagicLabel(), slPips, (hasTp ? (double?)tpPipsV : null), cmtV, OnAsyncSliceFilled); }
                catch { ok = false; }
            }
            if (!ok)
            {
                _log.Print("ELS3 EXEC: " + S.sym + " V76 burst slice rejected" +
                      " lots=" + MqlString.DoubleToString(lotsK, 2) +
                      " sl=" + PriceToStr(S, sl) + " tp=" + PriceToStr(S, tp));
                return false;
            }
            return true;
        }

        // MQL5:25372. v4.76 [V76-2]: CHOP continuation discount - sizes the
        // admission down on a live-CHOP tape (sizing only, never blocking).
        private double V76_ChopAdjLots(SymCtx S, int si, SetupCandidate c, double lots)
        {
            if (InpV76ChopContX <= 0.0 || InpV76ChopContX >= 1.0) return lots;
            if (!InpEEEnable || si < 0 || si >= g_symCount) return lots;
            bool cont = (c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT || c.arch == ENUM_ARCHETYPE.ARCH_SESS_DISP);
            if (!cont) return lots;
            if (EE_MarketLabel(si) != "CHOP") return lots;
            g_v76ChopSz++;
            double adj = VolumeCompat.NormalizeLots(lots * InpV76ChopContX, S.volMin, S.volMax, S.volStep, InpAllowMinLotOverride);
            if (adj < S.volMin) adj = S.volMin;
            DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
               "v4.76 CHOP continuation discount: x%.2f (tape label=CHOP, %s) - lots %.2f -> %.2f (the book trades, sized to the tape)",
               InpV76ChopContX, ArchetypeToString(c.arch), lots, adj));
            return adj;
        }

        // MQL5:25388. v4.74 [V74-1..2]: VOLLEY FLEET - the burst engine.
        // Called the instant the FIRST slice is confirmed sent: fires up to
        // N-1 sibling market orders in the SAME execution burst, same
        // direction, same structural SL/TP line, sized InpV74VolleySliceX of
        // the first slice. Money guards price EVERY slice; count-caps
        // deliberately do not - the fleet is ONE logical position.
        // Returns the number of sibling slices actually sent.
        private int V74_FireVolleySiblings(int si, SymCtx S, SetupCandidate c, int dir,
                                           double sl, double tp, double lots0,
                                           TradePlan plan, bool is_addon)
        {
            if (!g_v74VolleyOn || is_addon) return 0;
            if (CEG_NoSiblings(si, c)) return 0;
            int fleetMaxN = (int)MqlMath.MathMax(1.0, MqlMath.MathMin(6.0, (double)InpV74VolleyN));
            if (InpV77FleetEnable && InpV77FleetMaxN > fleetMaxN && c.score >= InpV77ExtraSliceScore)
                fleetMaxN = (int)MqlMath.MathMin(6.0, (double)InpV77FleetMaxN);
            // v4.88 [P1] PORTFOLIO STREAK GATE: mode 1 degrades the burst to
            // a solo entry; a symbol with >= InpV88SymConsecHalfN consecutive
            // losses trades half-size fleets.
            if (InpV88StreakGate && fleetMaxN >= 2)
            {
                int pausedNowV88 = V88PausedSymCount();
                if (g_v88DayR <= InpV88PortDayRMax || pausedNowV88 >= InpV88PortPauseSymMin)
                {
                    if (InpV88StreakGateMode == 2)
                    {
                        g_v88PortEntryBlk++;
                        DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                           "V88 P1 PORTFOLIO STREAK GATE: entry blocked (day netR %.2fR <= %.2fR, paused symbols %d >= %d, mode 2)",
                           g_v88DayR, InpV88PortDayRMax, pausedNowV88, InpV88PortPauseSymMin));
                        return 0;
                    }
                    g_v88PortFleetBlk++;
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                       "V88 P1 PORTFOLIO STREAK GATE: fleet degraded %d -> 1 slice (day netR %.2fR <= %.2fR, paused symbols %d >= %d) - the signal still trades solo, the amplification does not",
                       fleetMaxN, g_v88DayR, InpV88PortDayRMax, pausedNowV88, InpV88PortPauseSymMin));
                    fleetMaxN = 1;
                }
                else if (si >= 0 && si < ElsConstants.MAX_SYMBOLS && g_symConsecLoss[si] >= InpV88SymConsecHalfN)
                {
                    int halfV88 = MqlMath.MathMax(1, (fleetMaxN + 1) / 2);
                    g_v88SymHalf++;
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                       "V88 P1 SYMBOL-STREAK FLEET HALVE: %d -> %d slices (%d consecutive symbol losses)",
                       fleetMaxN, halfV88, g_symConsecLoss[si]));
                    fleetMaxN = halfV88;
                }
            }
            // v5.00 [U-6] PLEB DE-AMP: rolling portfolio live expectancy
            // at/below the degrade bar -> new fleets ride SOLO until the
            // window recovers. Sits OUTSIDE the V88 streak gate.
            if (InpV500PlebEnable && g_v500PlebSt >= 1 && fleetMaxN >= 2)
            {
                DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                   "V500 PLEB DE-AMP: fleet %d -> 1 slice (rolling mean %+.3fR over <= %d charged fleets)",
                   fleetMaxN, V500_PlebMean(), MqlMath.MathMin(g_v500PlebN_, MqlMath.MathMin(InpV500PlebN, 64))));
                fleetMaxN = 1;
            }
            int maxSlices = fleetMaxN - 1;
            if (maxSlices <= 0 || lots0 < S.volMin) return 0;

            // fleet risk basis: dollars per lot on the shared structural stop line
            double perLot = MqlMath.MathAbs(plan.entry - sl) / S.point * TickValuePerPoint(S);
            double risk0 = perLot * lots0;
            if (perLot <= 0.0 || risk0 <= 0.0) return 0;

            // v4.75 [V75-3]: the fleet cap anchors to the BALANCE, never to a
            // slice the metal floor may already have oversize. The relative
            // x3.5 stays as a SECONDARY guard.
            double fleetCapPct = (S.cls == ENUM_SYM_CLASS.SYM_METAL ? InpV75FleetCapMetalPct : InpV75FleetCapPct);
            double capBase = RiskBaseAmount();
            if (capBase <= 0.0) capBase = g_balance;
            double capMoney = capBase * fleetCapPct / 100.0;
            if (risk0 >= capMoney)
            {
                g_v75FleetCapBlk++;
                DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                   "VOLLEY suppressed: slice-0 alone risks $%.2f = %.2f%% of base (>= the %.2f%% fleet cap) - the signal rides as a LONE runner, no siblings",
                   risk0, 100.0 * risk0 / MqlMath.MathMax(capBase, 0.01), fleetCapPct));
                return 0;
            }

            // v4.80 [V80-3] FLEET PLANNER: slice-0 = the FULL single-trade
            // budget, every sibling = InpV74VolleySliceX of it, the WHOLE
            // fleet <= InpV77FleetRiskX.
            double sibXV80 = InpV74VolleySliceX;
            if (InpV77FleetEnable && InpV77TiltGain > 0.0)
                sibXV80 *= (1.0 + 0.10 * InpV77TiltGain);
            if (InpV77FleetEnable && InpV77FleetRiskX > 0.0 &&
                1.0 + sibXV80 * maxSlices > InpV77FleetRiskX)
                sibXV80 = (InpV77FleetRiskX - 1.0) / MqlMath.MathMax(1.0, (double)maxSlices);
            // v4.78 [V78-3]: HARD cumulative fleet cap, % of the risk base
            double capMoneyV77 = capBase * ((S.cls == ENUM_SYM_CLASS.SYM_METAL) ? InpV77HardCapMetalPct
                                                                               : InpV77HardCapPct) / 100.0;
            int sent = 0;
            double fleetLots = lots0;
            ulong v76T0 = MqlPerf.GetMicrosecondCount();
            double[] sliceLots = new double[6];
            TradeType otV = (dir > 0) ? TradeType.Buy : TradeType.Sell;
            for (int k = 1; k <= maxSlices; k++)
            {
                double lotsK = VolumeCompat.NormalizeLots(lots0 * sibXV80, S.volMin, S.volMax, S.volStep, InpAllowMinLotOverride);
                if (lotsK < S.volMin) lotsK = S.volMin;
                // v4.75 [V75-3]: balance-anchored fleet risk cap
                if (perLot * (fleetLots + lotsK) > capMoney)
                {
                    g_v75FleetCapBlk++;
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                       "VOLLEY sibling suppressed: fleet $%.2f would breach the %.2f%% balance cap (this slice clamps to $%.2f at min-lot) - %d sibling(s) ride on",
                       perLot * (fleetLots + lotsK), fleetCapPct, perLot * lotsK, sent));
                    break;
                }
                // v4.78 [V78-3]: HARD absolute fleet cap (cumulative $ vs the risk base)
                if (InpV77FleetEnable && capMoneyV77 > 0.0 && perLot * (fleetLots + lotsK) > capMoneyV77)
                {
                    g_v78FleetShortN++;
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                       "V77 FLEET SHORT: sibling %d suppressed - fleet $%.2f would breach the %.2f%% hard cap ($%.2f); %d slice(s) ride",
                       k, perLot * (fleetLots + lotsK),
                       (S.cls == ENUM_SYM_CLASS.SYM_METAL) ? InpV77HardCapMetalPct : InpV77HardCapPct,
                       capMoneyV77, sent + 1));
                    break;
                }
                // fleet risk cap (the v4.74 relative guard, kept as secondary)
                if (perLot * (fleetLots + lotsK) > InpV74VolleyMaxRiskX * risk0) break;
                // portfolio total-lots cap
                if (InpMaxTotalLots > 0.0 && g_openLots + fleetLots + lotsK >= InpMaxTotalLots) break;
                // margin guard (the same 80% rule the primary passed) - v4.78
                // [V78-3]: CUMULATIVE on the whole fleet.
                double needV = 0.0;
                if (!OrderCalcMarginTwin(otV, S.sym, fleetLots + lotsK, plan.entry, ref needV)) break;
                if (needV > g_freeMargin * 0.80) break;
                // open-risk % cap (the afford scaler may own this budget - check 11 escape)
                double baseV = RiskBaseAmount();
                if (!(InpAffordEnable && InpAffordScaleDown) && InpMaxRiskInPlayPct > 0.0 && baseV > 0.0 &&
                    (g_openRisk + perLot * (fleetLots + lotsK)) / baseV * 100.0 >= InpMaxRiskInPlayPct)
                    break;

                string cmtV = InpTradeComment + "|" + ArchetypeToString(c.arch) + "|" +
                              MqlString.IntegerToString((int)c.tier) + "|V" + MqlString.IntegerToString(k);
                // v4.80 [V78-3]: InpV77DynTargets=false -> siblings carry NO
                // server TP (the escrow/trail/parity ladder alone owns their
                // exits); the shared structural SL line always rides.
                double tpV80 = (InpV77FleetEnable && !InpV77DynTargets) ? 0.0 : tp;
                bool okV = false;
                if (InpV76BurstAsync)
                {
                    okV = V76_AsyncSendSlice(S, dir, lotsK, sl, tpV80, cmtV);
                    if (!okV) g_v76BurstReject++;
                }
                else
                {
                    // g_trade.SetTypeFillingBySymbol/SetDeviationInPoints: no
                    // cTrader target (SR-045).
                    okV = SendMarketSync(S, dir, lotsK, sl, tpV80, cmtV);
                    uint rcV = _lastSendRetcode;
                    okV = okV && (rcV == TRADE_RETCODE_DONE || rcV == TRADE_RETCODE_DONE_PARTIAL || rcV == TRADE_RETCODE_PLACED);
                }
                if (okV)
                {
                    sliceLots[sent] = lotsK;
                    sent++;
                    fleetLots += lotsK;
                    BumpSnapshotForSend(si, S, dir, lotsK, false);   // v4.80 [V78-2]: follower slice - dollars only, never a new signal unit
                    DiagLog(ElsConstants.DIAG_TRADE, S.sym, MqlString.StringFormat(
                       "VOLLEY slice V%d sent: %.2f lots, shared SL/TP line (fleet risk $%.2f = %.2fx slice-0)",
                       k, lotsK, perLot * fleetLots,
                       (risk0 > 0.0 ? perLot * fleetLots / risk0 : 0.0)));
                }
                else
                    break;      // a failed sibling stops the burst - never chase a broken fill
            }

            int fleetN = 1 + sent;
            if (sent > 0)
            {
                g_v74VolleyFleets++;
                g_v74VolleySlices += sent;
                // pending-fill attribution for every slice (sync fills are
                // swept by the primary's RegisterNewPosition + V74_StampFleet).
                for (int k = 0; k < sent; k++)
                    PushPendingFill(S, c, dir, sl, tp, sliceLots[k], false, plan, k + 1, fleetN,
                                    (lots0 > 0.0 ? sliceLots[k] / lots0 : 1.0));   // v4.75 [V75-4]: true risk weight
                long v76SpanUs = (long)(MqlPerf.GetMicrosecondCount() - v76T0);
                if (v76SpanUs > (long)g_v76BurstUsMax) g_v76BurstUsMax = (int)MqlMath.MathMin((double)v76SpanUs, 2000000000.0);
                g_v76BurstFleets++;
                g_v76BurstSlices += sent;
                if (fleetN >= InpV77FleetMinN) g_v78FleetFullN++;
                else
                {
                    g_v78FleetShortN++;
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                       "V77 FLEET SHORT: only %d of %d slices fit the money guards (hard cap $%.2f, margin, lots) - the signal rides, never starves",
                       fleetN, InpV77FleetMinN, capMoneyV77));
                }
                DiagLog(ElsConstants.DIAG_TRADE, S.sym, MqlString.StringFormat(
                   "V77 FLEET: %d slices in one burst, siblings submitted in %d us (fleet risk $%.2f = %.2fx slice-0; managed as ONE unit by the v4.70 basket overlay)",
                   fleetN, (int)v76SpanUs, perLot * fleetLots,
                   (risk0 > 0.0 ? perLot * fleetLots / risk0 : 0.0)));
            }
            else
                g_v74VolleyBlk++;
            return sent;
        }

        // MQL5:25614. v4.78 [V78-4]: live fleet census for the tiered-exit
        // guarantee. Counts CURRENTLY OPEN slices of this position's fleet
        // (same symbol + direction + raw entry-time proximity <= 45 s). The
        // last live slice NEVER scalps: its escrow/trail ladder owns the exit.
        private int V77_LiveSlices(int ti)
        {
            if (ti < 0 || ti >= g_posCount) return 1;
            int n = 0;
            long t0 = MqlTime.ToUnix(g_pos[ti].entry_time);
            for (int i = 0; i < g_posCount; i++)
            {
                if (g_pos[i].symIdx != g_pos[ti].symIdx || g_pos[i].dir != g_pos[ti].dir) continue;
                if (MqlMath.MathAbs((double)(MqlTime.ToUnix(g_pos[i].entry_time) - t0)) > 45.0) continue;
                if (!PositionSelectByTicket(g_pos[i].ticket)) continue;
                n++;
            }
            return (n > 0 ? n : 1);
        }

        // MQL5:25637. v4.74 [V74-5]: stamp the burst's registered tracks.
        // RegisterNewPosition sweeps every untracked same-symbol+direction
        // position, so after the primary call the whole sync-filled fleet is
        // registered with default tags. This stamps the burst window (<= 12 s)
        // in chronological order: V0, V1, V2 ... with the actual fleet size.
        // Async stragglers get their facts from the ring.
        private void V74_StampFleet(int si, int dir)
        {
            if (si < 0 || si >= g_symCount || g_posCount <= 0) return;
            DateTime now = TimeCurrent();
            int[] burst = new int[16];
            int found = 0;
            for (int i = 0; i < g_posCount && found < 16; i++)
            {
                if (g_pos[i].symIdx != si || g_pos[i].dir != dir) continue;
                if (g_pos[i].v74_fleet_n > 1) continue;
                if (MqlTime.ToUnix(now) - MqlTime.ToUnix(g_pos[i].entry_time) > 12) continue;
                burst[found++] = i;
            }
            if (found < 2) return;
            double lots0V75 = g_pos[burst[0]].lots;
            for (int j = 0; j < found; j++)
            {
                g_pos[burst[j]].v74_vtag = (j < 9 ? j : 9);
                g_pos[burst[j]].v74_fleet_n = found;
                g_pos[burst[j]].v74_risk_w = (lots0V75 > 0.0 ? g_pos[burst[j]].lots / lots0V75 : 1.0);
            }
            g_posStateDirty = true;
            g_v78StampN++;
            DiagLog(ElsConstants.DIAG_SYS, g_ctx[si].sym, MqlString.StringFormat(
               "volley slice-0 stamped: V0 scalp bullet is the %.2f-lot primary (fleet of %d)",
               g_pos[burst[0]].lots, found));
        }

        // MQL5:25672. v4.74 [V74-6]: WEEKEND FLAT sweep. A scalper is flat on
        // the weekend, full stop. One sweep per Friday, journal + CloseAll.
        private void V74_WeekendFlatSweep()
        {
            if (!InpV74WeekendFlat || g_posCount <= 0) return;
            DateTime g = TimeGMT();
            if (g.DayOfWeek == DayOfWeek.Friday && g.Hour >= InpFridayCutoffGMT)
            {
                if (!g_v74WkFlatDone)
                {
                    g_v74WkFlatDone = true;
                    g_v74WkFlatN++;
                    int synHold = SYN_OpenPositionCount();   // v4.92 [SYN-3]
                    if (synHold > 0)
                        DiagLog(ElsConstants.DIAG_INFO, "-", MqlString.StringFormat(
                           "v4.92 SYN: %d synthetic position(s) ride through the weekend (24/7 clock)",
                           synHold));
                    DiagLog(ElsConstants.DIAG_WARN, "-", MqlString.StringFormat(
                       "v4.74 WEEKEND FLAT: closing all %d open positions at Friday %02d:00 GMT (cutoff %d) - no scalp rides a weekend gap",
                       g_posCount, g.Hour, InpFridayCutoffGMT));
                    SYN_CloseRealOnly("V74 weekend-flat");   // v4.92: synthetics exempt
                }
            }
            else if (g.DayOfWeek != DayOfWeek.Friday)
                g_v74WkFlatDone = false;
        }

        // MQL5:15775. OnTimer housekeeping owned by D6 (the GMT refresh, news,
        // portfolio pass and symbol loop ride the shell's other ticks).
        partial void HousekeepingTick()
        {
            V74_WeekendFlatSweep();
        }

        // MQL5:25145. Register the fresh fill for management (actual fill
        // price/volume from server). In async mode the position legitimately
        // does not exist yet - the pending-fill ring carries the attribution
        // and Positions.Opened completes the registration.
        private void RegisterNewPosition(int si, SymCtx S, SetupCandidate c, double sl,
                                        double tp, double lots_req, bool is_addon,
                                        TradePlan plan)
        {
            for (int i = 0; i < PositionsTotal(); i++)
            {
                ulong tk = PositionGetTicket(i);
                if (tk == 0) continue;
                if (PositionGetInteger(POSITION_MAGIC) != _magicNumber) continue;
                if (PositionGetString(POSITION_SYMBOL) != S.sym) continue;
                if (FindPosTrack(tk) >= 0) continue;
                int d = (PositionGetInteger(POSITION_TYPE) == POSITION_TYPE_BUY) ? 1 : -1;
                if (d != c.dir) continue;

                double entr = PositionGetDouble(POSITION_PRICE_OPEN);
                double vol = PositionGetDouble(POSITION_VOLUME);
                double tvpp = TickValuePerPoint(S);
                double rdist = MqlMath.MathAbs(entr - sl);
                double rmoney = (rdist > 0.0 && tvpp > 0.0) ? rdist / S.point * tvpp * vol : 0.0;

                g_pos[g_posCount].ticket = tk;
                g_pos[g_posCount].dir = d;
                g_pos[g_posCount].symIdx = si;
                g_pos[g_posCount].entry = entr;
                g_pos[g_posCount].sl_init = sl;
                g_pos[g_posCount].tp1 = (rdist > 0.0) ? entr + (double)d * rdist : 0.0;
                g_pos[g_posCount].tp2 = tp;
                g_pos[g_posCount].risk_money = rmoney;
                g_pos[g_posCount].lots = vol;
                g_pos[g_posCount].arch = c.arch;
                g_pos[g_posCount].tier = c.tier;
                g_pos[g_posCount].ifvg_parent_zone = ((c.arch == ENUM_ARCHETYPE.ARCH_IFVG) ? c.src_zone_id : 0);
                g_pos[g_posCount].tp1_done = false;
                g_pos[g_posCount].is_addon = is_addon;
                g_pos[g_posCount].entry_time = MqlTime.FromUnix(PositionGetInteger(POSITION_TIME));
                g_pos[g_posCount].sessQ = (int)g_sessQuality;
                g_pos[g_posCount].tp1_price = 0.0;
                g_pos[g_posCount].mfe_R = 0.0;
                g_pos[g_posCount].mfe_price = entr;
                g_pos[g_posCount].be_activated = false;
                g_pos[g_posCount].be2_activated = false;
                g_pos[g_posCount].trail_active = false;
                g_pos[g_posCount].trail_anchor = entr;
                g_pos[g_posCount].small_pos = false;
                g_pos[g_posCount].runner_logged = false;
                g_pos[g_posCount].v71_fp_done = false;
                g_pos[g_posCount].v71_fp_price = 0.0;
                // v4.74 [V74-5]: volley defaults - solo runner; a burst stamps
                // the fleet facts right after registration (V74_StampFleet) or
                // the pending-fill ring carries them for async fills.
                g_pos[g_posCount].v74_vtag = 0;
                g_pos[g_posCount].v74_fleet_n = 1;
                g_pos[g_posCount].v74_esc_stage = 0;
                // v4.1 PATCH 5: capture the meta feature vector AT ENTRY.
                MetaBuildFeatures(S, c, g_pos[g_posCount].meta_f);
                g_pos[g_posCount].meta_valid = true;
                // v4.20: entry-time context snapshot (rich statistics + meta v2)
                g_pos[g_posCount].ctx_regime = S.regime;
                g_pos[g_posCount].ctx_liq_class = SetupLiqClass(S, c);
                // SR-055: NaN score guard (see CtxStatsEngine.qBand) - band 0.
                double qsBandNow = (c.pre_adj_score > 0.0 ? c.pre_adj_score : c.score);
                g_pos[g_posCount].ctx_q_band = double.IsNaN(qsBandNow) ? 0
                        : (int)MqlMath.Clamp(MqlMath.MathFloor(qsBandNow / 25.0), 0.0, 3.0);
                g_pos[g_posCount].ctx_rr_band = (c.rr > 0.0) ? (int)MqlMath.Clamp(MqlMath.MathFloor(c.rr / 1.5), 0.0, 3.0) : -1;
                g_pos[g_posCount].banked_money = 0.0;
                g_pos[g_posCount].meta_label_time = Unix0;
                // v4.42 [RRC/TG]: entry-time geometry + temporal keys (GMT
                // basis - the same clock the session engine uses).
                g_pos[g_posCount].entry_atr = CandATR(S);
                g_pos[g_posCount].mae_dist = 0.0;
                {
                    DateTime v42g = g_pos[g_posCount].entry_time.AddSeconds(g_gmtOffset);
                    g_pos[g_posCount].ctx_hour = v42g.Hour;
                    int v42dw = (int)v42g.DayOfWeek;
                    g_pos[g_posCount].ctx_dow = (v42dw >= 1 && v42dw <= 5) ? v42dw - 1 : -1;
                }
                // v4.43 [FIX-1]: the executed plan snapshot (R stays honest -
                // computed from the ACTUAL fill, never the plan).
                g_pos[g_posCount].plan_gross_rr = plan.gross_rr;
                g_pos[g_posCount].plan_net_rr = plan.net_rr;
                g_pos[g_posCount].plan_cost_R = plan.cost_R;
                g_pos[g_posCount].sl_struct_orig = plan.sl_struct;
                g_pos[g_posCount].sl_fallback = plan.sl_fallback;
                g_pos[g_posCount].r_unknown = false;
                // v4.47 [P3]: forensic linkage - entry quality travels with
                // the position (score, zone quality, hour, stop, route,
                // spread, latency).
                g_pos[g_posCount].entry_score = (c.pre_adj_score > 0.0 ? c.pre_adj_score : c.score);
                g_pos[g_posCount].entry_zone_q = c.zone_q;
                // v4.47 [IFVG]: a confirmed fill CONSUMES the inversion.
                if (c.arch == ENUM_ARCHETYPE.ARCH_IFVG && c.src_zone_id > 0)
                {
                    g_pos[g_posCount].ifvg_parent_zone = c.src_zone_id;
                    for (int q = 0; q < S.ifvgCount; q++)
                        if (S.ifvgs[q].parent_zone_id == c.src_zone_id && S.ifvgs[q].dir == c.dir)
                        {
                            S.ifvgs[q].traded = true;
                            S.ifvgs[q].state = IFVG_ST_CONSUMED;
                            S.ifvgs[q].route_done = (c.route > 0 ? c.route : S.ifvgs[q].route_done);
                            g_ifvgFillN++;
                            if (c.route == ElsConstants.AC_RT_FAST) g_ifvgFastN++;
                            else if (c.route == ElsConstants.AC_RT_STD || c.route == ElsConstants.AC_RT_SLOW) g_ifvgRetN++;
                            g_drawDirty |= ElsConstants.DRAW_IFVG;
                            break;
                        }
                }
                g_pos[g_posCount].last_mgmt = Unix0;
                g_posCount++;
                g_posStateDirty = true;
                g_drawDirty |= ElsConstants.DRAW_POS;

                S.campLastEntry[DirIdx(d)] = TimeCurrent();
                if (is_addon) S.campAdds[DirIdx(d)]++;
                if (is_addon && g_basketOnV70) g_basketAddsV70++;
                g_lastTradeTime = TimeCurrent();
                // v4.42 [FIX-5]: probation consumption - the tighten applies
                // to the first entries after a pause, then decays away.
                if (g_probationLeft > 0) g_probationLeft--;
                if (InpSymConsecMax > 0 && g_symProbation[si] > 0) g_symProbation[si]--;
                KSOnEntry(si);
                DiagLog(ElsConstants.DIAG_TRADE, S.sym,
                        (is_addon ? "ADD-ON " : (d > 0 ? "BUY " : "SELL ")) +
                        MqlString.DoubleToString(vol, 2) + " lots @ " + PriceToStr(S, entr) +
                        "  sl=" + PriceToStr(S, sl) + "  tp2=" + PriceToStr(S, tp) +
                        "  risk=" + MqlString.DoubleToString(rmoney, 2) +
                        "  ticket=" + tk.ToString() +
                        "  [" + ArchetypeToString(c.arch) + " " + TierToString(c.tier) + "]");
                return;
            }
            // v3.16 [F7]: in async mode the position legitimately does not
            // exist yet at this point - the pending-fill ring carries the
            // attribution and Positions.Opened completes the registration.
            // Only the sync flow treats "not found" as an anomaly.
            if (g_asyncExec)
            {
                if (InpVerboseLogs)
                    _log.Print("ELS3 EXEC: " + S.sym + " async send accepted - registration deferred to Positions.Opened");
                return;
            }
            _log.Print("ELS3 WARNING: order filled but position not found for registration (" + S.sym + ")");
            DiagLog(ElsConstants.DIAG_ERR, S.sym, "order filled but position not found for registration");
        }

        // ================= PART 6: §38 MARKET EXECUTION =================

        // MQL5:25733. §38: the single choke point every entry path crosses.
        // Evidence gates -> add-on policy -> size stack -> trade plan ->
        // margin loop -> send with bounded retries -> register -> volley.
        private bool ExecuteMarketOrder(int si, SymCtx S, SetupCandidate c)
        {
            ulong t0 = MqlPerf.GetMicrosecondCount();
            int dir = c.dir;
            double atr = CandATR(S);
            double entry_est = (dir > 0) ? S.tick.Ask : S.tick.Bid;
            g_lastExecRej = ENUM_REJECT.REJ_EXECUTION;

            // v4.59 [F1/F3/F7]: evidence gates at the single choke point.
            {
                DateTime nowV59 = TimeCurrent();
                int hourNow = (int)((MqlTime.ToUnix(nowV59) % 86400) / 3600);
                // v4.60 [X4]: index cash-session gate (FX/metals untouched).
                bool idxOffSess = false;
                if (S.isSyn) { /* v4.92 [SYN-3]: synthetic 24/7 - no index cash session */ }
                else if (InpIdxSessGate && S.cls == ENUM_SYM_CLASS.SYM_INDEX)
                {
                    double hFrac = (double)(MqlTime.ToUnix(nowV59) % 86400) / 3600.0;
                    bool inSess = (InpIdxSessEndH > InpIdxSessStartH)
                                  ? (hFrac >= InpIdxSessStartH && hFrac < InpIdxSessEndH)
                                  : (hFrac >= InpIdxSessStartH || hFrac < InpIdxSessEndH);
                    idxOffSess = !inSess;
                }
                if (idxOffSess && InpIdxSessMode == 2)
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_idxSessSkip++; return false; }
                // v4.99 [V99-1] SESSION DOCTRINE GATE.
                if (InpV99SessionGate && hourNow >= 0 && hourNow <= 23)
                {
                    bool v99InSess = S.isSyn
                                     ? (hourNow >= 6 && hourNow < InpV99SynCloseH)
                                     : (hourNow >= InpV99FxOpenH && hourNow < InpV99FxCloseH);
                    if (!v99InSess)
                    {
                        g_v99SessBlk++;
                        g_lastExecRej = ENUM_REJECT.REJ_SCORE;
                        if (g_v99SessLogT <= 0 || MqlTime.ToUnix(nowV59) - g_v99SessLogT >= 600)
                        {
                            g_v99SessLogT = MqlTime.ToUnix(nowV59);
                            DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                               "V99 SESSION GATE: entry blocked (hour %d outside %s session %02d:00-%02d:59) - the 20261116 autopsy: night PF 0.37 vs day PF 1.09",
                               hourNow, (S.isSyn ? "synthetic" : "FX/metal"),
                               (S.isSyn ? 6 : InpV99FxOpenH), (S.isSyn ? InpV99SynCloseH - 1 : InpV99FxCloseH - 1)));
                        }
                        return false;
                    }
                }
                // v5.00 [U-6] PLEB ENTRY GATE.
                string v500PlebWhy = "";
                if (!V500_PlebAllowsEntry(si, (int)c.arch, ref v500PlebWhy))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; DiagLog(ElsConstants.DIAG_SYS, S.sym, "V500 PLEB: entry blocked - " + v500PlebWhy); return false; }
                // v5.01 [AMS-2] OOD ABSTENTION.
                string v501OodWhy = "";
                if (!V501_OodGate(si, ref v501OodWhy))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; DiagLog(ElsConstants.DIAG_SYS, S.sym, "V501 OOD: entry abstained - " + v501OodWhy); return false; }
                // v4.88 [P4] WALK-FORWARD HOUR BOOK.
                if (InpV88HourWalkFwd && !S.isSyn && si >= 0 && si < ElsConstants.MAX_SYMBOLS && hourNow >= 0 && hourNow <= 23 &&
                    g_v88HourDead[si, hourNow])
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_v88WfBlk++; return false; }
                // v4.88 [P4] in-run learned-hour hard block.
                if (InpV88HourWalkFwd && !S.isSyn && hourNow >= 0 && hourNow <= 23 && V88LearnedHourBlocked(si, hourNow))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_v88LearnBlk++; return false; }
                bool hourMasked = (!S.isSyn && hourNow >= 0 && hourNow <= 23 && g_brkHourBlock[hourNow] &&
                                   ((c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT) || InpHourBlockScope)) ||
                                  (idxOffSess && InpIdxSessMode == 1);
                if (hourMasked)
                {
                    // v4.63 [W1]: the masked-hour cohort is a HARD block by default.
                    if (InpHourHardV63)
                    { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_awHbHard++; return false; }
                    double scoreV59 = (c.pre_adj_score > 0.0 ? c.pre_adj_score : c.score);
                    if (InpHourSoftScoreFloor > 0.0 && scoreV59 < InpHourSoftScoreFloor)
                    { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_awHbScoreBlk++; return false; }
                    if (InpHourLossLockMin > 0 && si >= 0 && si < ElsConstants.MAX_SYMBOLS &&
                        MqlTime.ToUnix(nowV59) < MqlTime.ToUnix(g_awHbLossUntil[si]))
                    { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_awHbLockBlk++; return false; }
                }
                // [F7]: one same-archetype loss buys the symbol a short cooldown.
                if (InpIFVGReentryCoolV66 > 0 && c.arch == ENUM_ARCHETYPE.ARCH_IFVG && si >= 0 && si < ElsConstants.MAX_SYMBOLS &&
                    MqlTime.ToUnix(nowV59) < MqlTime.ToUnix(g_ifvgLossUntil[si]))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_awIfvgCoolBlk++; return false; }
                // [F3]: per-symbol REJ_MARGIN parole.
                if (InpMarginParoleN > 0 && si >= 0 && si < ElsConstants.MAX_SYMBOLS &&
                    MqlTime.ToUnix(nowV59) < MqlTime.ToUnix(g_awMarginParoleUntil[si]))
                { g_lastExecRej = ENUM_REJECT.REJ_MARGIN; g_awMgnParoleSkip++; return false; }
                // v4.63 [W4]: new-symbol probation cooldown.
                if (NewSymProbBlocked(si))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_nsProbSkip++; return false; }
                // v4.66 [V66-1]: portfolio loss-burst breaker.
                if (InpBurstEnableV66 && MqlTime.ToUnix(nowV59) < MqlTime.ToUnix(g_burstUntilV66))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_awBurstBlk++; return false; }
                // v4.66 [V66-2]: same-symbol rapid-loss cooldown.
                if (InpSymBurstEnableV66 && si >= 0 && si < ElsConstants.MAX_SYMBOLS &&
                    MqlTime.ToUnix(nowV59) < MqlTime.ToUnix(g_symBurstUntilV66[si]))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_awSymBurstBlk++; return false; }
                // v4.68 [V68-4]: per-symbol daily R cap.
                V68SymDayRefresh(nowV59);
                if (InpSymDayLossCapRV68 < 0.0 && si >= 0 && si < ElsConstants.MAX_SYMBOLS && g_symDayCappedV68[si])
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_symDayCapBlkV68++; return false; }
                // v4.90 [CEG]: a QUARANTINED cohort is shadow-measured instead of traded.
                if (CEG_Gate(si, S, c))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; return false; }
                // v4.88 [P1 mode-2]: block the ENTRY entirely when the portfolio day bleeds.
                if (InpV88StreakGate && InpV88StreakGateMode == 2 &&
                    (g_v88DayR <= InpV88PortDayRMax || V88PausedSymCount() >= InpV88PortPauseSymMin))
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_v88PortEntryBlk++; return false; }
                // v4.66 [V66-7]: NY-open whipsaw window.
                if (InpNewsWinEnableV66 && g_nwNv66 > 0 && !S.isSyn && NewsWinBlockedV66())
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_awNewsWinBlk++; return false; }
                // v4.92 [SYN-4]: synthetic-index side policy + fresh-spike entry cool.
                if (S.isSyn)
                {
                    if (InpSynSideBias && S.synFam == ENUM_SYN_FAMILY.SYNFAM_BOOM && dir > 0)
                    { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_synSideBlk++; return false; }
                    if (InpSynSideBias && S.synFam == ENUM_SYN_FAMILY.SYNFAM_CRASH && dir < 0)
                    { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_synSideBlk++; return false; }
                    if (!InpSynAllowBuy && dir > 0)
                    { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_synSideBlk++; return false; }
                    if (!InpSynAllowSell && dir < 0)
                    { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_synSideBlk++; return false; }
                    if (InpSynVetoInSpike &&
                        (S.synFam == ENUM_SYN_FAMILY.SYNFAM_BOOM || S.synFam == ENUM_SYN_FAMILY.SYNFAM_CRASH) &&
                        SynSpikeFresh(S))
                    { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_synSpikeBlk++; return false; }
                }
                // v4.67 [V67-1]: refresh the cap window AT the admission gate.
                V67DayCapRefresh(nowV59);
                // v4.66 [V66-8]: day cumulative-R cap.
                if (InpDayLossCapRV66 < 0.0 && g_dayCappedV66)
                { g_lastExecRej = ENUM_REJECT.REJ_SCORE; g_awDayCapBlk++; return false; }
            }

            // 0) A4 fix (v3.10): entry pause while an algo-trading ban is believed active.
            if (InpATBanDetect && TimeCurrent() < g_atBanUntil)
            {
                g_lastExecRej = ENUM_REJECT.REJ_AT_BAN;
                if (InpVerboseLogs)
                    _log.Print("ELS3 EXEC: " + S.sym + " entry skipped - AT-ban pause until " + Dtm(g_atBanUntil));
                return false;
            }
            // 0b) v4.56 [P4]: market-closed send backoff + stale-quote guard.
            if (si >= 0 && si < ElsConstants.MAX_SYMBOLS && MqlTime.ToUnix(TimeCurrent()) < MqlTime.ToUnix(g_sendBlockUntil[si]))
            {
                g_lastExecRej = ENUM_REJECT.REJ_BROKER;
                return false;
            }
            if (InpQuoteAgeMaxSec > 0 && S.tick.Time > Unix0 &&
                (TimeCurrent() - S.tick.Time).TotalSeconds > (double)InpQuoteAgeMaxSec)
            {
                g_lastExecRej = ENUM_REJECT.REJ_BROKER;
                return false;
            }

            // 1) chase tolerance.
            double chase = MqlMath.MathAbs(entry_est - c.entry_ref);
            if (chase > InpMaxChaseATR * atr + (S.tick.Ask - S.tick.Bid))
            {
                g_lastExecRej = ENUM_REJECT.REJ_STATE;
                _log.Print("ELS3 EXEC: " + S.sym + " chase tolerance exceeded (" +
                      MqlString.DoubleToString(chase / S.point, 0) + " pts)");
                return false;
            }

            // 4) add-on vs initial entry.
            bool is_addon = (g_pf.symOpenDir[si, DirIdx(dir)] > 0);
            double risk_pct = EffectiveRiskPct(S);
            if (is_addon)
            {
                if (g_basketOnV70)
                {
                    // v4.70 [V70-1..4]: BASKET add gate (TRANSIENT: retries inside the TTL).
                    if (!BasketAddonAllowedV70(S, si, dir))
                    {
                        g_basketAddBlkV70++;
                        g_lastExecRej = ENUM_REJECT.REJ_CAMPAIGN;
                        if (InpVerboseLogs)
                            _log.Print("ELS3 EXEC: " + S.sym + " basket add gated (count/spacing/cool/green)");
                        return false;
                    }
                    risk_pct = risk_pct * InpBasketAddScaleV70;
                }
                else
                {
                    if (!InpCampaignMode)
                    {
                        g_lastExecRej = ENUM_REJECT.REJ_CAMPAIGN;
                        _log.Print("ELS3 EXEC: " + S.sym + " add-on suppressed (campaign mode off)");
                        return false;
                    }
                    if (!CampaignAddonAllowed(S, si, dir))
                    {
                        g_lastExecRej = ENUM_REJECT.REJ_CAMPAIGN;
                        _log.Print("ELS3 EXEC: " + S.sym + " add-on gate rejected (profit/adds/cooldown)");
                        return false;
                    }
                    risk_pct = risk_pct * InpAddOnScale;
                }
            }

            // 5) balance-adaptive sizing from the FINAL stop distance.
            double tier_mult = TierSizeMultiplier(S, c);
            // v4.0 [P]: defensive posture scales size down (bounded 0.60x).
            if (InpOpModeEnable && g_opMode == (int)ENUM_OP_MODE.OPMODE_DEFENSIVE)
                tier_mult *= ElsConstants.OPMODE_SIZE_DEF;
            // v4.20 [P0-1]: hostile volatility regime trades smaller.
            tier_mult *= RegimeSizeMult(S, c);
            tier_mult *= EE_SizeMult(si, S, c);
            tier_mult *= KSSizeMult(si);
            tier_mult *= NewSymProbMult(si);
            tier_mult *= IdxHalfMultV66(si);
            // v5.00 [U-6] PLEB PROBE SIZE (applied AFTER the viability floor
            // so a probe stays a probe).
            if (InpV500PlebEnable && g_v500PlebSt == 2)
                tier_mult *= InpV500PlebProbeX;
            // v4.74 [V74-8]: SIZE-STARVATION FLOOR (viability budget).
            if (InpV75SizeFloorX > 0.0 && tier_mult > 0.0 && tier_mult < InpV75SizeFloorX)
            {
                g_v74SizeFloorN++;
                tier_mult = InpV75SizeFloorX;
            }
            // v4.58 [R1]: the AWARE soft channel is SPLIT OUT of the viability budget.
            double ladder_mult = tier_mult;
            double aware_mult = AwareCtxSizeMult(si, S, c);
            tier_mult *= aware_mult;
            // v4.74 [V74-8]: the same floor on the executed QUANTITY channel.
            if (InpV75SizeFloorX > 0.0 && tier_mult > 0.0 && tier_mult < InpV75SizeFloorX)
                tier_mult = InpV75SizeFloorX;
            tier_mult *= CEG_SizeMult(si, c);
            if (tier_mult <= 0.0)
            {
                g_lastExecRej = ENUM_REJECT.REJ_SCORE;
                _log.Print("ELS3 EXEC: " + S.sym + " tier not tradable under current policy (tier=" +
                      TierToString(c.tier) + ")");
                return false;
            }
            // v4.42 [RRC size channel] / v4.43 [FIX-5] / v4.44 [AC-E/AC-F] /
            // v4.46 [FIX-A]: the adaptive dollar-risk stack (bounded compounding).
            double rrcM = RRC_SizeMult(si, (int)S.cls);
            double metaM = MetaSoftMult(S, c);
            double acM = MqlMath.MathMax(AC_EdgeSizeMult(si, S, c) * AC_ExecQMult(si), 0.45);
            risk_pct *= MqlMath.MathMax(rrcM * metaM * acM, MqlMath.Clamp(InpAdaptStackFloor, 0.0, 1.0));
            // v5.01 [AMS-4/5]: drift throttle + bounded archetype allocator on DOLLAR risk.
            string v501DrWhy = "";
            double v501DrX = V501_DriftSizeX(si, ref v501DrWhy);
            if (v501DrX <= 0.0)
            { g_lastExecRej = ENUM_REJECT.REJ_SCORE; DiagLog(ElsConstants.DIAG_SYS, S.sym, "V501 DRIFT: entry blocked - " + v501DrWhy); return false; }
            risk_pct *= v501DrX * V501_AllocX((int)c.arch);

            // v4.43 [FIX-1]: THE TRADE PLAN.
            double risk_money = RiskBaseAmount() * risk_pct / 100.0;
            // v4.56 [P1.4/AWARE]: afford budget - SIZE to fit, reject only
            // when the budget is genuinely exhausted.
            if (InpAffordEnable)
            {
                double budget = RiskBaseAmount() * InpAffordEqPct / 100.0;
                double room = budget - g_pf.openRisk;
                double scoreAf = (c.pre_adj_score > 0.0 ? c.pre_adj_score : c.score);
                if (room > 0.0 && scoreAf >= InpAffordHiScore)
                { room *= InpAffordSoftX; g_awAffordSoft++; }
                if (room <= 0.0)
                {
                    g_awAffordBlk++;
                    g_lastExecRej = ENUM_REJECT.REJ_EXPOSURE;
                    _log.Print("ELS3 EXEC: " + S.sym + " afford budget exhausted (open risk " +
                          MqlString.DoubleToString(g_pf.openRisk, 2) + " >= budget " + MqlString.DoubleToString(budget, 2) + ")");
                    return false;
                }
                if (InpAffordScaleDown)
                {
                    double want = risk_money * tier_mult;
                    if (want > room)
                    {
                        double fit = room / MqlMath.MathMax(0.20, tier_mult);
                        if (fit > 0.0) { risk_money = fit; g_awAffordScaled++; }
                    }
                }
            }
            TradePlan plan = new TradePlan();
            ENUM_REJECT pwhy = ENUM_REJECT.REJ_NONE;
            double ladder_money = risk_money * ladder_mult;
            if (!BuildTradePlan(S, c, risk_money * tier_mult, ladder_money, plan, ref pwhy))
            {
                g_lastExecRej = (pwhy != ENUM_REJECT.REJ_NONE) ? pwhy : ENUM_REJECT.REJ_EXECUTION;
                // v4.59 [F3]: feed the per-symbol margin parole.
                if (si >= 0 && si < ElsConstants.MAX_SYMBOLS)
                {
                    if (pwhy == ENUM_REJECT.REJ_MARGIN)
                    {
                        g_awMarginStreak[si]++;
                        if (InpMarginParoleN > 0 && g_awMarginStreak[si] >= InpMarginParoleN)
                        {
                            g_awMarginParoleUntil[si] = TimeCurrent().AddSeconds(InpMarginParoleMin * 60);
                            g_awMgnParoleFired++;
                            DiagLog(ElsConstants.DIAG_WARN, S.sym, MqlString.StringFormat(
                               "margin parole: %d consecutive plan rejects - plan-building paused %d min (one full re-probe after)",
                               g_awMarginStreak[si], InpMarginParoleMin));
                            g_awMarginStreak[si] = 0;
                        }
                    }
                    else if (pwhy != ENUM_REJECT.REJ_NONE)
                        g_awMarginStreak[si] = 0;
                }
                _log.Print("ELS3 EXEC: " + S.sym + " trade plan rejected (" +
                      RejectToString(pwhy) + ")");
                return false;
            }
            if (si >= 0 && si < ElsConstants.MAX_SYMBOLS) g_awMarginStreak[si] = 0;
            // v4.63 [W3]: metal floor trades carry a per-symbol daily budget.
            bool v63Floor = (plan.risk_money > risk_money * tier_mult + 0.005);
            if (v63Floor && InpFloorMetalEnable && S.cls == ENUM_SYM_CLASS.SYM_METAL && si >= 0 && si < ElsConstants.MAX_SYMBOLS)
            {
                if (InpFloorTradesPerDayV68 > 0 && g_awFloorMetalDay[si] >= InpFloorTradesPerDayV68)
                { g_lastExecRej = ENUM_REJECT.REJ_MARGIN; g_awFloorMetalCapBlk++; return false; }
                // v4.64 [V64-2]: floor trades wait for a clean book.
                if (InpFloorConsecMaxV64 >= 0 && g_consecLosses >= InpFloorConsecMaxV64)
                {
                    g_awFloorConsBlk++;
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                       "metal floor trade skipped: portfolio on a %d-loss streak (floor risk waits for a clean book)",
                       g_consecLosses));
                    g_lastExecRej = ENUM_REJECT.REJ_SCORE;
                    return false;
                }
            }
            // v5.01 [AMS-3] COST TRUTH.
            string v501CostWhy = "";
            if (!V501_CostAllows(si, S, plan, ref v501CostWhy))
            {
                g_lastExecRej = ENUM_REJECT.REJ_SCORE;
                DiagLog(ElsConstants.DIAG_SYS, S.sym, "V501 COST: entry refused - " + v501CostWhy);
                return false;
            }
            AC_Funnel(si, (int)c.arch, ElsConstants.AC_FN_PLAN);
            double sl = plan.sl_plan;
            double tp = plan.tp_plan;
            double lots = plan.lots;

            if (plan.oversize) g_planStructKept++;
            if (plan.sl_fallback) g_planStructFall++;
            if (InpStructStopMode == 0 && plan.sl_fallback) g_planLegacyClamp++;
            if (InpPlanVerbose)
                _log.Print("ELS3 PLAN: " + S.sym + (dir > 0 ? " BUY" : " SELL") +
                      " entry=" + PriceToStr(S, plan.entry) +
                      " sl=" + PriceToStr(S, sl) +
                      " (" + (plan.sl_fallback ? "fallback" : "structural") +
                      (plan.oversize ? " oversize" : "") + ")" +
                      " tp=" + PriceToStr(S, tp) +
                      " grossRR=" + MqlString.DoubleToString(plan.gross_rr, 2) +
                      " costR=" + MqlString.DoubleToString(plan.cost_R, 2) +
                      " netRR=" + MqlString.DoubleToString(plan.net_rr, 2) +
                      " lots=" + MqlString.DoubleToString(lots, 2) +
                      " risk$=" + MqlString.DoubleToString(risk_money * tier_mult, 2) +
                      ((plan.risk_money > risk_money * tier_mult + 0.005) ? " [min-lot floor]" : ""));

            // 6) margin guard with bounded reduction loop.
            TradeType ot = (dir > 0) ? TradeType.Buy : TradeType.Sell;
            double need = 0.0;
            bool margin_ok = false;
            for (int tries = 0; tries < 8 && lots >= S.volMin; tries++)
            {
                if (!OrderCalcMarginTwin(ot, S.sym, lots, entry_est, ref need))
                {
                    g_lastExecRej = ENUM_REJECT.REJ_MARGIN;
                    _log.Print("ELS3 EXEC: " + S.sym + " OrderCalcMargin failed (" + _lastMarginError + ")");
                    return false;
                }
                if (need <= g_freeMargin * 0.80) { margin_ok = true; break; }
                lots = VolumeCompat.NormalizeLots(lots * 0.5, S.volMin, S.volMax, S.volStep, InpAllowMinLotOverride);
            }
            if (!margin_ok)
            {
                g_lastExecRej = ENUM_REJECT.REJ_MARGIN;
                _log.Print("ELS3 EXEC: " + S.sym + " insufficient free margin even at reduced size (need=" +
                      MqlString.DoubleToString(need, 2) + " free=" + MqlString.DoubleToString(g_freeMargin, 2) + ")");
                return false;
            }
            // v4.76 [V76-2]: CHOP continuation discount - sizes the WHOLE fleet.
            lots = V76_ChopAdjLots(S, si, c, lots);

            // 7) send with bounded retries + explicit retcode logging.
            // (g_trade.SetTypeFillingBySymbol/SetDeviationInPoints: no cTrader target, SR-045.)
            string cmt = InpTradeComment + "|" + ArchetypeToString(c.arch) + "|" + MqlString.IntegerToString((int)c.tier) +
                         (g_v74VolleyOn && !is_addon ? "|V0" : (is_addon ? "|VA" : ""));
            bool sent = false;
            for (int r = 0; r < InpOrderRetries && !sent; r++)
            {
                bool ok = SendMarketSync(S, dir, lots, sl, tp, cmt);
                uint rc = _lastSendRetcode;
                if (ok && (rc == TRADE_RETCODE_DONE || rc == TRADE_RETCODE_DONE_PARTIAL || rc == TRADE_RETCODE_PLACED))
                    sent = true;
                else
                {
                    // A4 fix (v3.10): NARROW algo-trading-ban detector. (cTrader
                    // produces no AT retcodes; the legs stay TRUE-ported and inert.)
                    if (InpATBanDetect && (rc == TRADE_RETCODE_SERVER_DISABLES_AT ||
                                          rc == TRADE_RETCODE_CLIENT_DISABLES_AT))
                    {
                        g_atBanStreak++;
                        if (g_atBanStreak >= InpATBanThreshold && TimeCurrent() >= g_atBanUntil)
                        {
                            g_atBanUntil = TimeCurrent().AddSeconds(InpATBanCooldownMin * 60);
                            g_atBanEvents++;
                            _log.Print("ELS3 RISK: ALGO-TRADING DISABLED (" + RetcodeToString(rc) +
                                  " x" + g_atBanStreak + " consecutive) - new entries paused " +
                                  InpATBanCooldownMin + " min, auto-recovers; open positions untouched");
                            DiagLog(ElsConstants.DIAG_ERR, S.sym, "ALGO-TRADING DISABLED (" + RetcodeToString(rc) +
                                    " x" + MqlString.IntegerToString(g_atBanStreak) + " consecutive) - new entries paused " +
                                    MqlString.IntegerToString(InpATBanCooldownMin) +
                                    " min, auto-recovers; open positions untouched");
                        }
                    }
                    // v4.56 [P4]: market-closed backoff.
                    if (rc == TRADE_RETCODE_MARKET_CLOSED)
                    {
                        g_awMktClosed++;
                        if (InpMktClosedBackoffMin > 0 && si >= 0 && si < ElsConstants.MAX_SYMBOLS)
                            g_sendBlockUntil[si] = TimeCurrent().AddSeconds(InpMktClosedBackoffMin * 60);
                        break;
                    }
                    _log.Print("ELS3 EXEC: " + S.sym + " send attempt " + (r + 1) + "/" + InpOrderRetries +
                         " failed retcode=" + rc + " (" + RetcodeToString(rc) + ")" + _lastSendError +
                         " lots=" + MqlString.DoubleToString(lots, 2) + " sl=" + PriceToStr(S, sl) +
                         " tp=" + PriceToStr(S, tp));
                    DiagLog(ElsConstants.DIAG_ERR, S.sym, "send attempt " + MqlString.IntegerToString(r + 1) + "/" +
                            MqlString.IntegerToString(InpOrderRetries) + " failed retcode=" + MqlString.IntegerToString((int)rc) +
                            " (" + RetcodeToString(rc) + ")" + _lastSendError);
                }
            }
            if (!sent) return false;
            g_atBanStreak = 0;

            // 8) register for management (actual fill price/volume from server).
            AC_Funnel(si, (int)c.arch, ElsConstants.AC_FN_SUBMIT);
            plan.lots = lots;
            AC_OnSubmitV(si, S, c, plan, (double)(MqlPerf.GetMicrosecondCount() - t0));
            // v4.74 [V74-1]: VOLLEY FLEET - fire the sibling slices NOW.
            // v4.80 [V80-2]: the PRIMARY's ring entry is pushed BEFORE the
            // sibling burst so it carries the LOWEST sequence.
            // v4.81 [V81-1]: capture the PRIMARY's own order ticket BEFORE
            // the sibling burst (the ResultOrder twin).
            ulong v81PrimTicket = _lastOrderTicket;
            int pfPrimarySlot = PushPendingFill(S, c, dir, sl, tp, lots, is_addon, plan, 0, 1);
            int v74Siblings = V74_FireVolleySiblings(si, S, c, dir, sl, tp, lots, plan, is_addon);
            int v74FleetN = 1 + v74Siblings;
            PatchPendingFillFleetN(pfPrimarySlot, v74FleetN);
            BumpSnapshotForSend(si, S, dir, lots, true);
            int v81PosBefore = g_posCount;
            RegisterNewPosition(si, S, c, sl, tp, lots, is_addon, plan);
            // v4.74 [V74-5]: stamp the sync-filled burst (V0..Vn, fleet size).
            if (v74Siblings > 0) V74_StampFleet(si, dir);
            // v4.81 [V81-1] / v4.82 [V82-1]: IDENTITY-STAMP - the primary's
            // DETERMINISTIC stamp (the order ticket IS the identity; the
            // netting fallback KEEPS the 5 s guard).
            if (v74Siblings > 0)
            {
                int tiV81 = FindPosTrack(v81PrimTicket);
                bool v82ByIdentity = (tiV81 >= 0);
                if (tiV81 < 0 && g_posCount == v81PosBefore + 1)
                    tiV81 = v81PosBefore;
                if (tiV81 >= 0 && tiV81 < g_posCount &&
                    g_pos[tiV81].symIdx == si && g_pos[tiV81].dir == c.dir &&
                    !g_pos[tiV81].is_addon &&
                    g_pos[tiV81].v74_vtag == 0 && g_pos[tiV81].v74_fleet_n == 1 &&
                    (v82ByIdentity ||
                     MqlMath.MathAbs((double)(MqlTime.ToUnix(TimeCurrent()) - MqlTime.ToUnix(g_pos[tiV81].entry_time))) <= 5.0))
                {
                    g_pos[tiV81].v74_vtag = 0;
                    g_pos[tiV81].v74_fleet_n = v74FleetN;
                    g_pos[tiV81].v74_risk_w = 1.0;
                    g_posStateDirty = true;
                    g_v78StampN++;
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                       "volley slice-0 stamped: V0 scalp bullet is the %.2f-lot primary (fleet of %d)",
                       g_pos[tiV81].lots, v74FleetN));
                }
            }
            // v4.63 [W3/W4]: floor + probation fill journals.
            if (v63Floor && InpFloorMetalEnable && S.cls == ENUM_SYM_CLASS.SYM_METAL && si >= 0 && si < ElsConstants.MAX_SYMBOLS)
            {
                g_awFloorMetalDay[si]++;
                g_awFloorMetal++;
                DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                   "metal floor trade %d/%d today (risk $%.2f = %.2f%% of balance) - v4.63 [W3] metals unlock",
                   g_awFloorMetalDay[si], InpFloorTradesPerDayV68, plan.risk_money,
                   100.0 * plan.risk_money / MqlMath.MathMax(1.0, g_balance)));
            }
            if (InpNewSymProbEnable && si >= 0 && si < ElsConstants.MAX_SYMBOLS && si != g_chartCtxIdx && g_nsProbState[si] == 0)
                DiagLog(ElsConstants.DIAG_SYS, S.sym, MqlString.StringFormat(
                   "probation trade %d/%d at %.2fx (netR so far %.2f) - v4.63 [W4]",
                   g_nsProbClosed[si] + 1, InpNewSymProbN, NewSymProbMult(si), g_nsProbNetR[si]));
            return true;
        }
    }
}
