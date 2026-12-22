// ========================================================================
// EliteLiquidityScalper Pro v3 — cTrader Automate (ported from MT5 v501)
// SINGLE-FILE BUILD. Paste into a new cBot. Do not hand-edit.
// Source of truth: ctrader/EliteLiquidityScalper/ (multi-file).
// ========================================================================
using cAlgo.API;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace EliteLiquidityScalper
{
    // ---- Parameters.Generated.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            #region "=== SMC Doctrine v3.15 ===" (31 params)
            [Parameter("InpSMC15_Enable", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2096 Master switch (false = exact v3.14)
            public bool InpSMC15_Enable { get; set; }

            [Parameter("InpSMC15_UseIDM", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = false)] // MQL5:2097 P0 4.1: require IDM sweep before OB entry (v3.16: soft penalty, default off)
            public bool InpSMC15_UseIDM { get; set; }

            [Parameter("InpSMC15_UseTiers", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2098 P0 4.2: OB validation hierarchy T1/T2/T3
            public bool InpSMC15_UseTiers { get; set; }

            [Parameter("InpSMC15_UsePD", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2099 P0 4.3: premium/discount equilibrium gate
            public bool InpSMC15_UsePD { get; set; }

            [Parameter("InpSMC15_UseSessions", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2100 P1 4.4+4.7: Asian range + Kill Zones
            public bool InpSMC15_UseSessions { get; set; }

            [Parameter("InpSMC15_UsePools", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2101 P1 4.5: PDH/PDL/PWH/PWL + equal H/L pools
            public bool InpSMC15_UsePools { get; set; }

            [Parameter("InpSMC15_UseSMT", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = false)] // MQL5:2102 P1 4.6: SMT-lite divergence (needs partner)
            public bool InpSMC15_UseSMT { get; set; }

            [Parameter("InpSMC15_UsePo3", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2103 P1 4.8: Power-of-3 distribution bonus
            public bool InpSMC15_UsePo3 { get; set; }

            [Parameter("InpSMC15_UseIFCTargets", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2104 P1 4.9: IFC on-path intermediate targets
            public bool InpSMC15_UseIFCTargets { get; set; }

            [Parameter("InpSMC15_StrictImbalance", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = false)] // MQL5:2105 4.10: OB needs imbalance footprint (v3.16: soft penalty, default off)
            public bool InpSMC15_StrictImbalance { get; set; }

            [Parameter("InpSMC15_StructBias", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2106 4.11: HTF structure bias (EMA secondary)
            public bool InpSMC15_StructBias { get; set; }

            [Parameter("InpSMC15_RRMode", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 0)] // MQL5:2107 4.12: 0=liquidity targets, 1=fixed RR, 2=both
            public int InpSMC15_RRMode { get; set; }

            [Parameter("InpSMC15_DoctrineTF", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = "Minute10")] // MQL5:2108 v4.51 [D7]: RENAMED; M10 doctrine map
            public TimeFrame InpSMC15_DoctrineTF { get; set; }

            [Parameter("InpSMC15_HTF", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = "Hour4")] // MQL5:2109 HTF structure TF
            public TimeFrame InpSMC15_HTF { get; set; }

            [Parameter("InpSMC15_UTCOffset", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = -99)] // MQL5:2110 Broker server offset from UTC (h, -99=auto)
            public int InpSMC15_UTCOffset { get; set; }

            [Parameter("InpSMC15_AsiaStartH", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 0)] // MQL5:2111 Asian range start (SERVER hour)
            public int InpSMC15_AsiaStartH { get; set; }

            [Parameter("InpSMC15_AsiaEndH", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 6)] // MQL5:2112 Asian range end (SERVER hour)
            public int InpSMC15_AsiaEndH { get; set; }

            [Parameter("InpSMC15_LondonKZStart", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 7)] // MQL5:2113 London KZ start (UTC hour)
            public int InpSMC15_LondonKZStart { get; set; }

            [Parameter("InpSMC15_LondonKZEnd", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 10)] // MQL5:2114 London KZ end (UTC hour)
            public int InpSMC15_LondonKZEnd { get; set; }

            [Parameter("InpSMC15_NYKZStart", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 12)] // MQL5:2115 New York KZ start (UTC hour)
            public int InpSMC15_NYKZStart { get; set; }

            [Parameter("InpSMC15_NYKZEnd", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 15)] // MQL5:2116 New York KZ end (UTC hour)
            public int InpSMC15_NYKZEnd { get; set; }

            [Parameter("InpSMC15_SwingBars", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 3)] // MQL5:2117 Swing confirmation bars (each side)
            public int InpSMC15_SwingBars { get; set; }

            [Parameter("InpSMC15_EqTolATR", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 0.10)] // MQL5:2118 Equal H/L tolerance (ATR fraction)
            public double InpSMC15_EqTolATR { get; set; }

            [Parameter("InpSMC15_ClusterLookback", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 60)] // MQL5:2119 Bars scanned for equal H/L clusters
            public int InpSMC15_ClusterLookback { get; set; }

            [Parameter("InpSMC15_IDMSlackATR", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 0.05)] // MQL5:2120 Pierce depth beyond IDM (ATR fraction)
            public double InpSMC15_IDMSlackATR { get; set; }

            [Parameter("InpSMC15_Tier3Confluences", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 2)] // MQL5:2121 Confluences required for T3 zones
            public int InpSMC15_Tier3Confluences { get; set; }

            [Parameter("InpSMC15_MaxScoreAdj", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 15)] // MQL5:2122 Doctrine score adjustment cap
            public int InpSMC15_MaxScoreAdj { get; set; }

            [Parameter("InpSMC15_SMTPartner", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = "")] // MQL5:2123 SMT partner symbol ("" = off)
            public string InpSMC15_SMTPartner { get; set; }

            [Parameter("InpSMC15_SMTBars", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 20)] // MQL5:2124 SMT lookback (bars)
            public int InpSMC15_SMTBars { get; set; }

            [Parameter("InpSMC15_SMTWindow", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = 3)] // MQL5:2125 SMT synchronization window (bars)
            public int InpSMC15_SMTWindow { get; set; }

            [Parameter("InpSMC15_Verbose", Group = "=== SMC Doctrine v3.15 ===", DefaultValue = true)] // MQL5:2126 Journal verbosity
            public bool InpSMC15_Verbose { get; set; }

            #endregion

            #region "=== General ===" (14 params)
            [Parameter("InpMagicNumber", Group = "=== General ===", DefaultValue = "860103"  /* MQL5 long -> string: parsed to long in OnStart (cTrader has no long Parameter) */)] // MQL5:3515 Magic number
            public string InpMagicNumber { get; set; }

            [Parameter("InpTradeComment", Group = "=== General ===", DefaultValue = "ELS3")] // MQL5:3516 Trade comment prefix
            public string InpTradeComment { get; set; }

            [Parameter("InpVerboseLogs", Group = "=== General ===", DefaultValue = true)] // MQL5:3517 Verbose expert logging
            public bool InpVerboseLogs { get; set; }

            [Parameter("InpDiagEnabled", Group = "=== General ===", DefaultValue = true)] // MQL5:3518 Diagnostics logger master switch
            public bool InpDiagEnabled { get; set; }

            [Parameter("InpDiagFile", Group = "=== General ===", DefaultValue = true)] // MQL5:3519 Write chronological log file (MQL5\Files)
            public bool InpDiagFile { get; set; }

            [Parameter("InpDiagChart", Group = "=== General ===", DefaultValue = true)] // MQL5:3520 Live log feed on chart panel
            public bool InpDiagChart { get; set; }

            [Parameter("InpDiagChartLines", Group = "=== General ===", DefaultValue = 12)] // MQL5:3521 On-chart log lines (4..30)
            public int InpDiagChartLines { get; set; }

            [Parameter("InpDiagHeartbeatMin", Group = "=== General ===", DefaultValue = 30)] // MQL5:3522 "Why no trades" summary, minutes (0=off)
            public int InpDiagHeartbeatMin { get; set; }

            [Parameter("InpShowPanel", Group = "=== General ===", DefaultValue = true)] // MQL5:3523 On-chart dashboard
            public bool InpShowPanel { get; set; }

            [Parameter("InpPanelCorner", Group = "=== General ===", DefaultValue = CORNER_LEFT_UPPER)] // MQL5:3524 Dashboard corner
            public ENUM_BASE_CORNER InpPanelCorner { get; set; }

            [Parameter("InpPanelX", Group = "=== General ===", DefaultValue = 8)] // MQL5:3525 Dashboard X offset, pixels
            public int InpPanelX { get; set; }

            [Parameter("InpPanelY", Group = "=== General ===", DefaultValue = 24)] // MQL5:3526 Dashboard Y offset, pixels
            public int InpPanelY { get; set; }

            [Parameter("InpPanelFontSize", Group = "=== General ===", DefaultValue = 9)] // MQL5:3527 Dashboard font size
            public int InpPanelFontSize { get; set; }

            [Parameter("InpPanelCompact", Group = "=== General ===", DefaultValue = false)] // MQL5:3528 Compact dashboard (no stats/footer)
            public bool InpPanelCompact { get; set; }

            #endregion

            #region "=== Chart visualization (v3.14) ===" (17 params)
            [Parameter("InpDrawEnabled", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3531 Master switch (off = zero overhead)
            public bool InpDrawEnabled { get; set; }

            [Parameter("InpDrawRefreshMs", Group = "=== Chart visualization (v3.14) ===", DefaultValue = 1000)] // MQL5:3532 Min render interval, ms (250..10000)
            public int InpDrawRefreshMs { get; set; }

            [Parameter("InpDrawMaxObjects", Group = "=== Chart visualization (v3.14) ===", DefaultValue = 160)] // MQL5:3533 Hard object cap, watchdog-enforced (40..300)
            public int InpDrawMaxObjects { get; set; }

            [Parameter("InpDrawZones", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3534 Draw FVG / OB zone rectangles
            public bool InpDrawZones { get; set; }

            [Parameter("InpDrawLiquidity", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3535 Draw EQH / EQL liquidity pools
            public bool InpDrawLiquidity { get; set; }

            [Parameter("InpDrawEvents", Group = "=== Chart visualization (v3.14) ===", DefaultValue = 20)] // MQL5:3536 Sweep/DISP/CHoCH/BOS markers kept (0..50, 0=off)
            public int InpDrawEvents { get; set; }

            [Parameter("InpDrawCandidates", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3537 Draw armed candidates (entry/SL/TP2 + plate)
            public bool InpDrawCandidates { get; set; }

            [Parameter("InpDrawCandMinTier", Group = "=== Chart visualization (v3.14) ===", DefaultValue = DRAW_MIN_WATCH)] // MQL5:3538 Draw candidates at/above tier
            public ENUM_DRAW_TIER_MIN InpDrawCandMinTier { get; set; }

            [Parameter("InpDrawPositions", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3539 Draw open-position entry tags
            public bool InpDrawPositions { get; set; }

            [Parameter("InpDrawTheme", Group = "=== Chart visualization (v3.14) ===", DefaultValue = DRAW_THEME_DARK)] // MQL5:3540 Color preset (DARK / LIGHT)
            public ENUM_DRAW_THEME InpDrawTheme { get; set; }

            [Parameter("InpDrawLabels", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3541 Text labels on zones and lines
            public bool InpDrawLabels { get; set; }

            [Parameter("InpDrawSMC15", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3542 v3.15: doctrine layer (pools/KZ/EQ/Asia/targets)
            public bool InpDrawSMC15 { get; set; }

            [Parameter("InpDrawSMC15Tags", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3543 v3.15: zone tier tags + IDM lines
            public bool InpDrawSMC15Tags { get; set; }

            [Parameter("InpDrawIFVG", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3544 v4.48: IFVG inversion zones (state-colored + TTL)
            public bool InpDrawIFVG { get; set; }

            [Parameter("InpDrawIFVGPlates", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3545 v4.48: live state plates on IFVG zones
            public bool InpDrawIFVGPlates { get; set; }

            [Parameter("InpDrawRoutes", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3546 v4.48: route tag + evidence on candidate plates
            public bool InpDrawRoutes { get; set; }

            [Parameter("InpDrawAdaptive", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3547 v4.48: adaptive render cadence (fast when hot)
            public bool InpDrawAdaptive { get; set; }

            #endregion

            #region "=== Multi-symbol scanner (v3) ===" (7 params)
            [Parameter("InpMultiSymbol", Group = "=== Multi-symbol scanner (v3) ===", DefaultValue = true)] // MQL5:3550 Scan the symbol universe
            public bool InpMultiSymbol { get; set; }

            [Parameter("InpIncludeChartSymbol", Group = "=== Multi-symbol scanner (v3) ===", DefaultValue = true)] // MQL5:3551 Always include the chart symbol
            public bool InpIncludeChartSymbol { get; set; }

            [Parameter("InpMaxSymbolsScan", Group = "=== Multi-symbol scanner (v3) ===", DefaultValue = 11)] // MQL5:3552 v4.51 [D1]: scan cap; RENAMED so a stale tester-input cache cannot shadow it
            public int InpMaxSymbolsScan { get; set; }

            [Parameter("InpFXPairsCoreV68", Group = "=== Multi-symbol scanner (v3) ===", DefaultValue = "XAUUSD,EURUSD,GBPUSD,USDJPY")] // MQL5:3553 v4.99 [V99-2]: AUDUSD dropped - 20261116 v498 autopsy: in-session day book 0W/5 fleets -$7.37 (whole tape 9t 22% WR -$2.84; the only wins were night trades the session gate blocks anyway). Re-add by editing this list (probation will price it). v4.68 note: EURJPY/USDCHF dropped earlier (dead pairs: 4t 0W -2.61, ~3081 RR rejects).
            public string InpFXPairsCoreV68 { get; set; }

            [Parameter("InpIdxCoreV65", Group = "=== Multi-symbol scanner (v3) ===", DefaultValue = "US30,NAS100")] // MQL5:3554 v4.65 [W3]: RENAMED cache-proof + US500 dropped - 12 trades across 3 runs, best trade +0.41R, net -6.42 (v4.62 debut PF 0.09 -3.96, v4.63 -1.85, v4.64 -0.61): zero edge ever shown. US30 (+4.07) and USTEC (+0.98) stay; re-add US500 by editing this list.
            public string InpIdxCoreV65 { get; set; }

            [Parameter("InpCustomSymbolList", Group = "=== Multi-symbol scanner (v3) ===", DefaultValue = "")] // MQL5:3555 Extra symbols (comma separated)
            public string InpCustomSymbolList { get; set; }

            [Parameter("InpSymbolRiskOverrides", Group = "=== Multi-symbol scanner (v3) ===", DefaultValue = "")] // MQL5:3556 Per-symbol risk %, e.g. "US30=0.35;XAUUSD=0.40"
            public string InpSymbolRiskOverrides { get; set; }

            #endregion

            #region "=== Portfolio risk (v3) ===" (8 params)
            [Parameter("InpRiskBase", Group = "=== Portfolio risk (v3) ===", DefaultValue = RISK_BASE_BALANCE)] // MQL5:3559 Sizing base: deposited balance / equity
            public ENUM_RISK_BASE InpRiskBase { get; set; }

            [Parameter("InpPortMaxPos", Group = "=== Portfolio risk (v3) ===", DefaultValue = 8)] // MQL5:3560 v4.55 [AWARE]: RENAMED+8 - wider portfolio (v4.52 ran 6)
            public int InpPortMaxPos { get; set; }

            [Parameter("InpSymMaxPos", Group = "=== Portfolio risk (v3) ===", DefaultValue = 2)] // MQL5:3561 v4.55 [AWARE]: RENAMED+2 - per-symbol pairs (v4.52 ran 1)
            public int InpSymMaxPos { get; set; }

            [Parameter("InpPortMaxSyms", Group = "=== Portfolio risk (v3) ===", DefaultValue = 4)] // MQL5:3562 v4.55 [AWARE]: RENAMED+4 - symbols in pos (v4.52 ran 3)
            public int InpPortMaxSyms { get; set; }

            [Parameter("InpMaxCorrGroupPos", Group = "=== Portfolio risk (v3) ===", DefaultValue = 2)] // MQL5:3563 Max positions per correlation group
            public int InpMaxCorrGroupPos { get; set; }

            [Parameter("InpIndexRiskScale", Group = "=== Portfolio risk (v3) ===", DefaultValue = 0.80)] // MQL5:3564 Indices: risk % multiplied by this
            public double InpIndexRiskScale { get; set; }

            [Parameter("InpMetalRiskScale", Group = "=== Portfolio risk (v3) ===", DefaultValue = 0.90)] // MQL5:3565 Metals: risk % multiplied by this
            public double InpMetalRiskScale { get; set; }

            [Parameter("InpEnergyRiskScale", Group = "=== Portfolio risk (v3) ===", DefaultValue = 0.80)] // MQL5:3566 Energy: risk % multiplied by this
            public double InpEnergyRiskScale { get; set; }

            #endregion

            #region "=== Dynamic stops (v3 - per-symbol adaptation) ===" (3 params)
            [Parameter("InpMinSLATR", Group = "=== Dynamic stops (v3 - per-symbol adaptation) ===", DefaultValue = 0.60)] // MQL5:3569 Min SL distance, x ATR (noise floor)
            public double InpMinSLATR { get; set; }

            [Parameter("InpMaxSLATR", Group = "=== Dynamic stops (v3 - per-symbol adaptation) ===", DefaultValue = 3.00)] // MQL5:3570 Max SL distance, x ATR (risk ceiling)
            public double InpMaxSLATR { get; set; }

            [Parameter("InpMaxTPATR", Group = "=== Dynamic stops (v3 - per-symbol adaptation) ===", DefaultValue = 8.00)] // MQL5:3571 Max TP2 distance, x ATR (target clamp)
            public double InpMaxTPATR { get; set; }

            #endregion

            #region "=== Risk (preserved controls - section 27) ===" (11 params)
            [Parameter("InpRiskPercent", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 0.50)] // MQL5:3574 Risk per trade, % of base
            public double InpRiskPercent { get; set; }

            [Parameter("InpMaxDailyLossPct", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 4.0)] // MQL5:3575 Max daily loss, % (halt + optional close)
            public double InpMaxDailyLossPct { get; set; }

            [Parameter("InpDDHardClose", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = true)] // MQL5:3576 v4.51 [D8]: RENAMED; force-close all when daily DD breached
            public bool InpDDHardClose { get; set; }

            [Parameter("InpMaxConsecLosses", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 4)] // MQL5:3577 Consecutive losses before pause
            public int InpMaxConsecLosses { get; set; }

            [Parameter("InpConsecCooldownMin", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 180)] // MQL5:3578 Consecutive-loss pause, minutes
            public int InpConsecCooldownMin { get; set; }

            [Parameter("InpMaxPositionsPerDir", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 2)] // MQL5:3579 Max open positions per direction (portfolio)
            public int InpMaxPositionsPerDir { get; set; }

            [Parameter("InpMaxTotalLots", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 5.0)] // MQL5:3580 Max total open lots (portfolio)
            public double InpMaxTotalLots { get; set; }

            [Parameter("InpMaxRiskInPlayPct", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 2.0)] // MQL5:3581 Max open risk, % of base
            public double InpMaxRiskInPlayPct { get; set; }

            [Parameter("InpMinRR", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 2.0)] // MQL5:3582 Min reward:risk to PRIMARY target (TP2)
            public double InpMinRR { get; set; }

            [Parameter("InpMinRRFloor", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = 1.8)] // MQL5:3583 Absolute RR floor at execution (slippage tol.)
            public double InpMinRRFloor { get; set; }

            [Parameter("InpAllowMinLotOverride", Group = "=== Risk (preserved controls - section 27) ===", DefaultValue = false)] // MQL5:3584 Allow min-lot if risk slightly exceeded
            public bool InpAllowMinLotOverride { get; set; }

            #endregion

            #region "=== Trade-plan authority (v4.43) ===" (16 params)
            [Parameter("InpStructStopMode", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 1)] // MQL5:3587 SL policy: 1=structural preserved+size ladder, 0=legacy ATR clamp
            public int InpStructStopMode { get; set; }

            [Parameter("InpMinLotRiskTolX", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 2.0)] // MQL5:3588 Min-lot risk tolerance, x budget (size ladder)
            public double InpMinLotRiskTolX { get; set; }

            [Parameter("InpMinLotFloorEnable", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = true)] // MQL5:3589 v4.58 [R1]: sub-min soft discounts floor at the broker minimum (viability priced at the tier budget)
            public bool InpMinLotFloorEnable { get; set; }

            [Parameter("InpCostAllowOn", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = true)] // MQL5:3590 Charge execution costs into sizing (spread+comm+slip)
            public bool InpCostAllowOn { get; set; }

            [Parameter("InpCostAllowSpread", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 1.0)] // MQL5:3591 Cost allowance: round-turn spread multiples
            public double InpCostAllowSpread { get; set; }

            [Parameter("InpCostAllowComm", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 0.0)] // MQL5:3592 Cost allowance: commission per 1.0 lot, account ccy
            public double InpCostAllowComm { get; set; }

            [Parameter("InpCostAllowSlipPts", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 0.0)] // MQL5:3593 Cost allowance: slippage, points
            public double InpCostAllowSlipPts { get; set; }

            [Parameter("InpRRGateMode", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 0)] // MQL5:3594 RR gate basis: 0=gross (v4.42), 1=net after costs (stricter)
            public int InpRRGateMode { get; set; }

            [Parameter("InpPosStateSave", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = true)] // MQL5:3595 Persist position state for restart recovery
            public bool InpPosStateSave { get; set; }

            [Parameter("InpPosStateTester", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = false)] // MQL5:3596 Allow position-state files inside the tester
            public bool InpPosStateTester { get; set; }

            [Parameter("InpUnkRiskATRMult", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 1.0)] // MQL5:3597 Management basis for unknown-risk positions, x ATR
            public double InpUnkRiskATRMult { get; set; }

            [Parameter("InpMetaSoftEnable", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = true)] // MQL5:3598 Meta p steers SIZE, never blocks (needs OOS skill)
            public bool InpMetaSoftEnable { get; set; }

            [Parameter("InpMetaSoftGain", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 0.25)] // MQL5:3599 Meta soft size gain
            public double InpMetaSoftGain { get; set; }

            [Parameter("InpMetaSoftMin", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 0.70)] // MQL5:3600 Meta soft size floor
            public double InpMetaSoftMin { get; set; }

            [Parameter("InpMetaSoftMax", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = 1.15)] // MQL5:3601 Meta soft size cap
            public double InpMetaSoftMax { get; set; }

            [Parameter("InpPlanVerbose", Group = "=== Trade-plan authority (v4.43) ===", DefaultValue = false)] // MQL5:3602 Journal every executed trade plan geometry
            public bool InpPlanVerbose { get; set; }

            #endregion

            #region "=== Trade management ===" (7 params)
            [Parameter("InpUsePartialTP", Group = "=== Trade management ===", DefaultValue = true)] // MQL5:3605 Take partial at TP1 (1R)
            public bool InpUsePartialTP { get; set; }

            [Parameter("InpPartialPct", Group = "=== Trade management ===", DefaultValue = 50.0)] // MQL5:3606 Partial close, % of volume
            public double InpPartialPct { get; set; }

            [Parameter("InpSmallPartialCloseAll", Group = "=== Trade management ===", DefaultValue = false)] // MQL5:3607 Too small to split: true=close all at TP1, false=run to TP2 (C4)
            public bool InpSmallPartialCloseAll { get; set; }

            [Parameter("InpUseBreakEven", Group = "=== Trade management ===", DefaultValue = true)] // MQL5:3608 Move SL to BE after TP1
            public bool InpUseBreakEven { get; set; }

            [Parameter("InpUseStructTrail", Group = "=== Trade management ===", DefaultValue = true)] // MQL5:3609 Structure trailing after TP1
            public bool InpUseStructTrail { get; set; }

            [Parameter("InpSLBufferATR", Group = "=== Trade management ===", DefaultValue = 0.15)] // MQL5:3610 SL buffer beyond structure, x ATR
            public double InpSLBufferATR { get; set; }

            [Parameter("InpMaxTradeMinutes", Group = "=== Trade management ===", DefaultValue = 0)] // MQL5:3611 Time stop, minutes (0 = off)
            public int InpMaxTradeMinutes { get; set; }

            #endregion

            #region "=== Dynamic Exit Engine (v3.17) ===" (17 params)
            [Parameter("InpTP1RMult", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 1.5)] // MQL5:3614 TP1 target, x R (minimum)
            public double InpTP1RMult { get; set; }

            [Parameter("InpTP1ATRMult", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 1.2)] // MQL5:3615 TP1 target, x ATR (minimum)
            public double InpTP1ATRMult { get; set; }

            [Parameter("InpTP1MaxPctTP2", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 55.0)] // MQL5:3616 TP1 cap, % of TP2 distance
            public double InpTP1MaxPctTP2 { get; set; }

            [Parameter("InpExitBEMinR", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 1.00)] // MQL5:3617 v4.56 [P3]: RENAMED+1.00 - BE only after a REAL winner (was 0.85; 69 BE-outs leaked 12pp win rate)
            public double InpExitBEMinR { get; set; }

            [Parameter("InpBELockR", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 0.25)] // MQL5:3618 Lock this many R at BE (never exact entry)
            public double InpBELockR { get; set; }

            [Parameter("InpBEStage1Enable", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = true)] // MQL5:3619 v4.65 [W1]: two-stage BE - stage-1 caps the lock at InpBEStage1MaxR (noise-safe), stage-2 banks the full legacy lock at InpBEStage2ArmR. false = exact v4.64 single-stage behavior
            public bool InpBEStage1Enable { get; set; }

            [Parameter("InpBEStage1MaxR", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 0.15)] // MQL5:3620 v4.65 [W1]: stage-1 lock cap in R - the v4.64 run's 0.43R lock (2x-spread on a 46pt stop) sat inside the M1 noise band and a 0.56R retrace tagged it, killing a +3.20R runner; 0.15R survives any retrace < 0.85R from the 1.0R peak
            public double InpBEStage1MaxR { get; set; }

            [Parameter("InpBEStage2ArmR", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 1.60)] // MQL5:3621 v4.65 [W1]: MFE at which stage-2 applies the full legacy lock (banking only after deeper proof; 4-day data: locks armed at 1.0-1.1R MFE were the ones tagged)
            public double InpBEStage2ArmR { get; set; }

            [Parameter("InpExitBEBufATR", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 0.50)] // MQL5:3622 v4.56 [P3]: RENAMED+0.50 - wider noise guard (adaptive governor widens further)
            public double InpExitBEBufATR { get; set; }

            [Parameter("InpExitTrailStartR", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 2.0)] // MQL5:3623 v4.56 [P3]: RENAMED+2.0 - let winners breathe to TP (was 1.6)
            public double InpExitTrailStartR { get; set; }

            [Parameter("InpTrailATRBase", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 1.6)] // MQL5:3624 Initial trail distance, x ATR
            public double InpTrailATRBase { get; set; }

            [Parameter("InpTrailATRTight", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 0.7)] // MQL5:3625 Tightened trail distance, x ATR
            public double InpTrailATRTight { get; set; }

            [Parameter("InpTrailTightR", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 2.5)] // MQL5:3626 MFE (R) at which trail is fully tight
            public double InpTrailTightR { get; set; }

            [Parameter("InpExitMomGuardPct", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 55.0)] // MQL5:3627 v4.56 [P3]: RENAMED+55 - tolerate deeper pullbacks (was 45; 31 locks over-secured)
            public double InpExitMomGuardPct { get; set; }

            [Parameter("InpScratchBars", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 60)] // MQL5:3628 Scratch exit: minutes in trade (M1 bars)
            public int InpScratchBars { get; set; }

            [Parameter("InpScratchMaxR", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = 0.25)] // MQL5:3629 Scratch exit: only if MFE < this R
            public double InpScratchMaxR { get; set; }

            [Parameter("InpExitVerbose", Group = "=== Dynamic Exit Engine (v3.17) ===", DefaultValue = true)] // MQL5:3630 Journal exit-engine decisions
            public bool InpExitVerbose { get; set; }

            #endregion

            #region "=== FVG Retest Enhancement (v3.18) ===" (8 params)
            [Parameter("InpFVGMinImpulseATR", Group = "=== FVG Retest Enhancement (v3.18) ===", DefaultValue = 1.5)] // MQL5:3633 Min FVG-creating impulse body, x ATR
            public double InpFVGMinImpulseATR { get; set; }

            [Parameter("InpFVGMinDepthPct", Group = "=== FVG Retest Enhancement (v3.18) ===", DefaultValue = 25.0)] // MQL5:3634 Min retest depth into FVG, %
            public double InpFVGMinDepthPct { get; set; }

            [Parameter("InpFVGMaxDepthPct", Group = "=== FVG Retest Enhancement (v3.18) ===", DefaultValue = 85.0)] // MQL5:3635 Max retest depth (avoid full fill), %
            public double InpFVGMaxDepthPct { get; set; }

            [Parameter("InpFVGRequireReaction", Group = "=== FVG Retest Enhancement (v3.18) ===", DefaultValue = true)] // MQL5:3636 Require rejection bar at retest
            public bool InpFVGRequireReaction { get; set; }

            [Parameter("InpFVGRequireHTFAlign", Group = "=== FVG Retest Enhancement (v3.18) ===", DefaultValue = false)] // MQL5:3637 Require HTF bias alignment
            public bool InpFVGRequireHTFAlign { get; set; }

            [Parameter("InpFVGMaxAgeBars", Group = "=== FVG Retest Enhancement (v3.18) ===", DefaultValue = 30)] // MQL5:3638 Max FVG age for entry, M1 bars
            public int InpFVGMaxAgeBars { get; set; }

            [Parameter("InpFVGQualityFloor", Group = "=== FVG Retest Enhancement (v3.18) ===", DefaultValue = 0.25)] // MQL5:3639 Min FVG quality score (0..1)
            public double InpFVGQualityFloor { get; set; }

            [Parameter("InpFVGQualityBoost", Group = "=== FVG Retest Enhancement (v3.18) ===", DefaultValue = 15.0)] // MQL5:3640 Score bonus at max quality, points
            public double InpFVGQualityBoost { get; set; }

            #endregion

            #region "=== Sweep Reversal Enhancement (v3.18) ===" (8 params)
            [Parameter("InpSweepMinWickATR", Group = "=== Sweep Reversal Enhancement (v3.18) ===", DefaultValue = 0.30)] // MQL5:3643 Min pierce depth, x ATR (noise floor)
            public double InpSweepMinWickATR { get; set; }

            [Parameter("InpSweepMaxDepthATR", Group = "=== Sweep Reversal Enhancement (v3.18) ===", DefaultValue = 2.00)] // MQL5:3644 Max pierce depth, x ATR (real-break ceiling)
            public double InpSweepMaxDepthATR { get; set; }

            [Parameter("InpSweepCloseBackPct", Group = "=== Sweep Reversal Enhancement (v3.18) ===", DefaultValue = 40.0)] // MQL5:3645 Min close-back, % of pierce reclaimed
            public double InpSweepCloseBackPct { get; set; }

            [Parameter("InpSweepRequireSignif", Group = "=== Sweep Reversal Enhancement (v3.18) ===", DefaultValue = true)] // MQL5:3646 Require pool / equal-H/L level sweep
            public bool InpSweepRequireSignif { get; set; }

            [Parameter("InpSweepRequireKZ", Group = "=== Sweep Reversal Enhancement (v3.18) ===", DefaultValue = false)] // MQL5:3647 Hard-gate sweeps to kill zones only
            public bool InpSweepRequireKZ { get; set; }

            [Parameter("InpSweepConfirmBars", Group = "=== Sweep Reversal Enhancement (v3.18) ===", DefaultValue = 2)] // MQL5:3648 Bars to wait for displacement confirm
            public int InpSweepConfirmBars { get; set; }

            [Parameter("InpSweepQualityFloor", Group = "=== Sweep Reversal Enhancement (v3.18) ===", DefaultValue = 0.25)] // MQL5:3649 Min sweep quality score (0..1)
            public double InpSweepQualityFloor { get; set; }

            [Parameter("InpSweepQualityBoost", Group = "=== Sweep Reversal Enhancement (v3.18) ===", DefaultValue = 15.0)] // MQL5:3650 Score bonus at max quality, points
            public double InpSweepQualityBoost { get; set; }

            #endregion

            #region "=== Adaptive SL Floor (v3.18) ===" (3 params)
            [Parameter("InpUseSLFloor", Group = "=== Adaptive SL Floor (v3.18) ===", DefaultValue = true)] // MQL5:3653 Widen stops below the noise band
            public bool InpUseSLFloor { get; set; }

            [Parameter("InpSLFloorATRMult", Group = "=== Adaptive SL Floor (v3.18) ===", DefaultValue = 1.2)] // MQL5:3654 SL floor, x ATR (minimum risk distance)
            public double InpSLFloorATRMult { get; set; }

            [Parameter("InpSLFloorSpreadXV79", Group = "=== Adaptive SL Floor (v3.18) ===", DefaultValue = 2.5)] // MQL5:3655 v4.79 [V79-1]: default re-pointed - the spread multiple now prices the ROBUST spread max(live, EMA base); sub-floor stops widen, lots re-derive, RR prices the honest geometry
            public double InpSLFloorSpreadXV79 { get; set; }

            #endregion

            #region "=== Signal Intelligence Core (v4.0) ===" (26 params)
            [Parameter("InpRegimeEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3658 Regime engine (trend/range/expansion/contraction)
            public bool InpRegimeEnable { get; set; }

            [Parameter("InpRegimePersistBars", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 12)] // MQL5:3659 v4.56 [P4]: RENAMED+12 - regime flipped 45x/day/symbol at 6 (noise)
            public int InpRegimePersistBars { get; set; }

            [Parameter("InpRegimeConfStart", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 3)] // MQL5:3660 Bars before a pending switch raises the bar
            public int InpRegimeConfStart { get; set; }

            [Parameter("InpMTFEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3661 H4/H1/M15/M5/M1 bias hierarchy
            public bool InpMTFEnable { get; set; }

            [Parameter("InpBiasH4Weight", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 40.0)] // MQL5:3662 H4 macro bias weight
            public double InpBiasH4Weight { get; set; }

            [Parameter("InpBiasH1Weight", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 25.0)] // MQL5:3663 H1 structural bias weight
            public double InpBiasH1Weight { get; set; }

            [Parameter("InpBiasM15Weight", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 20.0)] // MQL5:3664 M15 setup bias weight (EMA model)
            public double InpBiasM15Weight { get; set; }

            [Parameter("InpBiasM5Weight", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 10.0)] // MQL5:3665 M5 confirmation bias weight
            public double InpBiasM5Weight { get; set; }

            [Parameter("InpBiasM1Weight", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 5.0)] // MQL5:3666 M1 execution bias weight (structure)
            public double InpBiasM1Weight { get; set; }

            [Parameter("InpLiqHierarchyEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3667 Liquidity pool classification + quality
            public bool InpLiqHierarchyEnable { get; set; }

            [Parameter("InpLiqExtSwingATR", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 3.0)] // MQL5:3668 EXTERNAL level separation, x ATR
            public double InpLiqExtSwingATR { get; set; }

            [Parameter("InpLiqEqualTouches", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 2)] // MQL5:3669 EQUAL cluster: touches per level
            public int InpLiqEqualTouches { get; set; }

            [Parameter("InpSweepFSMEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3670 Sweep->reclaim state machine
            public bool InpSweepFSMEnable { get; set; }

            [Parameter("InpSweepTrackBars", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 12)] // MQL5:3671 Sweep aftermath tracking window, bars
            public int InpSweepTrackBars { get; set; }

            [Parameter("InpBOAcceptCloses", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 2)] // MQL5:3672 Closes beyond level = breakout acceptance
            public int InpBOAcceptCloses { get; set; }

            [Parameter("InpBOAcceptanceVeto", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 60.0)] // MQL5:3673 Reversal skip when acceptance >= this (0..100)
            public double InpBOAcceptanceVeto { get; set; }

            [Parameter("InpDispQualityEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3674 Multi-factor displacement scoring
            public bool InpDispQualityEnable { get; set; }

            [Parameter("InpDispRangeExpMin", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 1.8)] // MQL5:3675 Range expansion ratio for momentum grade
            public double InpDispRangeExpMin { get; set; }

            [Parameter("InpTargetRoomEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3676 Opposing-liquidity room check (realistic RR)
            public bool InpTargetRoomEnable { get; set; }

            [Parameter("InpTargetMinRoomR", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 0.90)] // MQL5:3677 Room floor as fraction of required RR
            public double InpTargetMinRoomR { get; set; }

            [Parameter("InpEnvModifierEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3678 Bounded environment modifier on the score
            public bool InpEnvModifierEnable { get; set; }

            [Parameter("InpChainDedupEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3679 Causal-chain composition + dedup
            public bool InpChainDedupEnable { get; set; }

            [Parameter("InpOpModeEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3680 Adaptive operating posture (agg/bal/def)
            public bool InpOpModeEnable { get; set; }

            [Parameter("InpOpModeFixed", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = OPMODE_BALANCED)] // MQL5:3681 Fixed posture when adaptation off
            public ENUM_OP_MODE InpOpModeFixed { get; set; }

            [Parameter("InpStatsCtxEnable", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = true)] // MQL5:3682 Contextual statistics with shrinkage
            public bool InpStatsCtxEnable { get; set; }

            [Parameter("InpStatsShrinkK", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = 12.0)] // MQL5:3683 Shrinkage strength (samples at 50/50 blend)
            public double InpStatsShrinkK { get; set; }

            #endregion

            #region "=== Liquidity registry + target ranker (v4.1 P1) ===" (7 params)
            [Parameter("InpLiqRegistryOn", Group = "=== Liquidity registry + target ranker (v4.1 P1) ===", DefaultValue = true)] // MQL5:3685 persistent pool registry (feeds target ranker)
            public bool InpLiqRegistryOn { get; set; }

            [Parameter("InpLiqEqTolATR", Group = "=== Liquidity registry + target ranker (v4.1 P1) ===", DefaultValue = 0.12)] // MQL5:3686 equality band tolerance, x ATR
            public double InpLiqEqTolATR { get; set; }

            [Parameter("InpLiqDecayHalfLife", Group = "=== Liquidity registry + target ranker (v4.1 P1) ===", DefaultValue = 24.0)] // MQL5:3687 score half-life, hours
            public double InpLiqDecayHalfLife { get; set; }

            [Parameter("InpLiqMinScoreTrade", Group = "=== Liquidity registry + target ranker (v4.1 P1) ===", DefaultValue = 25.0)] // MQL5:3688 min pool score to be a valid trading target
            public double InpLiqMinScoreTrade { get; set; }

            [Parameter("InpTargetRankerOn", Group = "=== Liquidity registry + target ranker (v4.1 P1) ===", DefaultValue = true)] // MQL5:3689 quality-weighted target ranker (vs nearest-swing)
            public bool InpTargetRankerOn { get; set; }

            [Parameter("InpTargetRankMin", Group = "=== Liquidity registry + target ranker (v4.1 P1) ===", DefaultValue = 40.0)] // MQL5:3690 min target quality to accept as a TP2 anchor
            public double InpTargetRankMin { get; set; }

            [Parameter("InpTargetRankMaxATR", Group = "=== Liquidity registry + target ranker (v4.1 P1) ===", DefaultValue = 12.0)] // MQL5:3691 max distance for a pool to be a target, x ATR
            public double InpTargetRankMaxATR { get; set; }

            #endregion

            #region "=== Structure break quality (v4.1 P3) ===" (5 params)
            [Parameter("InpStructBreakEngineOn", Group = "=== Structure break quality (v4.1 P3) ===", DefaultValue = true)] // MQL5:3693 classify every BOS/CHoCH break
            public bool InpStructBreakEngineOn { get; set; }

            [Parameter("InpBreakMinDistATR", Group = "=== Structure break quality (v4.1 P3) ===", DefaultValue = 0.15)] // MQL5:3694 min close beyond level to count
            public double InpBreakMinDistATR { get; set; }

            [Parameter("InpBreakStrongATR", Group = "=== Structure break quality (v4.1 P3) ===", DefaultValue = 0.60)] // MQL5:3695 strong BOS threshold, x ATR
            public double InpBreakStrongATR { get; set; }

            [Parameter("InpChochConfirmBars", Group = "=== Structure break quality (v4.1 P3) ===", DefaultValue = 2)] // MQL5:3696 closes beyond for CHoCH confirmation
            public int InpChochConfirmBars { get; set; }

            [Parameter("InpChochRequireConfirm", Group = "=== Structure break quality (v4.1 P3) ===", DefaultValue = true)] // MQL5:3697 reject CHOCH_REV unless classified confirmed
            public bool InpChochRequireConfirm { get; set; }

            #endregion

            #region "=== Meta-label pipeline (v4.1 P5) ===" (6 params)
            [Parameter("InpMetaEnabled", Group = "=== Meta-label pipeline (v4.1 P5) ===", DefaultValue = false)] // MQL5:3699 gate trades by meta probability (off by default)
            public bool InpMetaEnabled { get; set; }

            [Parameter("InpMetaTrainingWrite", Group = "=== Meta-label pipeline (v4.1 P5) ===", DefaultValue = true)] // MQL5:3700 append every closed trade to the training CSV
            public bool InpMetaTrainingWrite { get; set; }

            [Parameter("InpMetaMinSamples", Group = "=== Meta-label pipeline (v4.1 P5) ===", DefaultValue = 120)] // MQL5:3701 samples required before meta acts
            public int InpMetaMinSamples { get; set; }

            [Parameter("InpMetaRejectProb", Group = "=== Meta-label pipeline (v4.1 P5) ===", DefaultValue = 0.45)] // MQL5:3702 reject trades below this predicted probability
            public double InpMetaRejectProb { get; set; }

            [Parameter("InpMetaLearningRate", Group = "=== Meta-label pipeline (v4.1 P5) ===", DefaultValue = 0.02)] // MQL5:3703 online update rate
            public double InpMetaLearningRate { get; set; }

            [Parameter("InpMetaVerbose", Group = "=== Meta-label pipeline (v4.1 P5) ===", DefaultValue = true)] // MQL5:3704 journal meta decisions
            public bool InpMetaVerbose { get; set; }

            #endregion

            #region "=== Signal Intelligence Completion (v4.20) ===" (21 params)
            [Parameter("InpRegimeSoftGate", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3706 P0-1: regime degrades score/threshold/size (never blocks)
            public bool InpRegimeSoftGate { get; set; }

            [Parameter("InpZoneReactEngine", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3707 P1-6: shared 0-100 zone reaction engine (FVG + OB)
            public bool InpZoneReactEngine { get; set; }

            [Parameter("InpZoneReactMin", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 55.0)] // MQL5:3708 P1-6: min reaction score to confirm a retest (0..100)
            public double InpZoneReactMin { get; set; }

            [Parameter("InpFVGAdaptPen", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3709 P1-5: adaptive FVG/OB penetration window
            public bool InpFVGAdaptPen { get; set; }

            [Parameter("InpOBRequireReaction", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3710 P1-7: OB enters only on confirmed reaction (raw-touch removed)
            public bool InpOBRequireReaction { get; set; }

            [Parameter("InpOBQualityFloor", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 0.25)] // MQL5:3711 P1-7: min OB quality score (0..1)
            public double InpOBQualityFloor { get; set; }

            [Parameter("InpOBQualityBoost", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 15.0)] // MQL5:3712 P1-7: OB score bonus at max quality
            public double InpOBQualityBoost { get; set; }

            [Parameter("InpSessPreBars", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 30)] // MQL5:3713 P1-8: pre-session range bars (SESS_DISP context)
            public int InpSessPreBars { get; set; }

            [Parameter("InpSessDispQualMin", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 50.0)] // MQL5:3714 P1-8: min displacement composite for SESS_DISP
            public double InpSessDispQualMin { get; set; }

            [Parameter("InpEventGraphOn", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3715 P1-9: explicit ID-linked causal event graph
            public bool InpEventGraphOn { get; set; }

            [Parameter("InpStatsRichOn", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3716 P2-10: rich contextual statistics + hierarchical shrinkage
            public bool InpStatsRichOn { get; set; }

            [Parameter("InpStatsRichK", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 10.0)] // MQL5:3717 P2-11: leaf shrinkage strength (samples at 50/50 blend)
            public double InpStatsRichK { get; set; }

            [Parameter("InpSweepLearnBlend", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3718 P2-12: blend sweep classifier with learned context stats
            public bool InpSweepLearnBlend { get; set; }

            [Parameter("InpMTFStructBias", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3719 MTF: H4/H1/M5 structural bias (fractal BOS), EMA auxiliary
            public bool InpMTFStructBias { get; set; }

            [Parameter("InpMetaV2", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3720 P2-12: meta v2 barrier labels + calibration + accuracy gate
            public bool InpMetaV2 { get; set; }

            [Parameter("InpMetaLabelR", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 2.0)] // MQL5:3721 P2-12: label barrier, +R reached before -1R
            public double InpMetaLabelR { get; set; }

            [Parameter("InpMetaHorizonMin", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 240)] // MQL5:3722 P2-12: barrier time window, minutes
            public int InpMetaHorizonMin { get; set; }

            [Parameter("InpMetaCalibrate", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3723 P2-12: Platt calibration of meta probabilities
            public bool InpMetaCalibrate { get; set; }

            [Parameter("InpMetaForgetRate", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 0.002)] // MQL5:3724 P2-12: weight decay per update (walk-forward freshness)
            public double InpMetaForgetRate { get; set; }

            [Parameter("InpMetaMinAcc", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = 0.52)] // MQL5:3725 v4.31: LEGACY - gate authority is now OOS Brier skill + precision (see MetaGate); kept for .set compatibility
            public double InpMetaMinAcc { get; set; }

            [Parameter("InpAdaptiveScanOn", Group = "=== Signal Intelligence Completion (v4.20) ===", DefaultValue = true)] // MQL5:3726 adaptive scan frequency (fast near triggers)
            public bool InpAdaptiveScanOn { get; set; }

            #endregion

            #region "=== Signal Intelligence Completion II (v4.30) ===" (6 params)
            [Parameter("InpZoneVelWinBars", Group = "=== Signal Intelligence Completion II (v4.30) ===", DefaultValue = 8)] // MQL5:3729 P1-E: approach-velocity window, M1 bars
            public int InpZoneVelWinBars { get; set; }

            [Parameter("InpZoneVelRefATR", Group = "=== Signal Intelligence Completion II (v4.30) ===", DefaultValue = 0.35)] // MQL5:3730 P1-E: reference approach speed, ATR/bar
            public double InpZoneVelRefATR { get; set; }

            [Parameter("InpBrkAcceptMinCloses", Group = "=== Signal Intelligence Completion II (v4.30) ===", DefaultValue = 2)] // MQL5:3731 P1-F: min consecutive closes beyond (acceptance)
            public int InpBrkAcceptMinCloses { get; set; }

            [Parameter("InpBrkAcceptMinP", Group = "=== Signal Intelligence Completion II (v4.30) ===", DefaultValue = 0.55)] // MQL5:3732 P1-F: min FSM acceptance probability (0..1)
            public double InpBrkAcceptMinP { get; set; }

            [Parameter("InpMetaHoldoutN", Group = "=== Signal Intelligence Completion II (v4.30) ===", DefaultValue = 24)] // MQL5:3733 P2-I: walk-forward holdout window, outcomes
            public int InpMetaHoldoutN { get; set; }

            [Parameter("InpMetaHoldoutMinN", Group = "=== Signal Intelligence Completion II (v4.30) ===", DefaultValue = 40)] // MQL5:3734 P2-I: min OOS samples before the gate can act
            public int InpMetaHoldoutMinN { get; set; }

            #endregion

            #region "=== Session engine (fixes #9, NEW-G) ===" (12 params)
            [Parameter("InpSessionMode", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = SESS_QUALITY)] // MQL5:3740 v4.55 [AWARE]: RENAMED; QUALITY grades every session through size (KILLZONE = opt-in block)
            public ENUM_SESS_MODE InpSessionMode { get; set; }

            [Parameter("InpGMTOffsetHours", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = -99)] // MQL5:3741 Server-to-GMT offset hours (-99 = auto)
            public int InpGMTOffsetHours { get; set; }

            [Parameter("InpCoreLondonStart", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 7)] // MQL5:3742 London kill zone start, GMT hour
            public int InpCoreLondonStart { get; set; }

            [Parameter("InpCoreLondonEnd", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 10)] // MQL5:3743 London kill zone end, GMT hour
            public int InpCoreLondonEnd { get; set; }

            [Parameter("InpCoreNYStart", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 12)] // MQL5:3744 NY kill zone start, GMT hour
            public int InpCoreNYStart { get; set; }

            [Parameter("InpCoreNYEnd", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 15)] // MQL5:3745 NY kill zone end, GMT hour
            public int InpCoreNYEnd { get; set; }

            [Parameter("InpOverlapStart", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 12)] // MQL5:3746 London/NY overlap start, GMT hour (A3)
            public int InpOverlapStart { get; set; }

            [Parameter("InpOverlapEnd", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 16)] // MQL5:3747 London/NY overlap end, GMT hour (A3)
            public int InpOverlapEnd { get; set; }

            [Parameter("InpOverlapThrBonus", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 2.0)] // MQL5:3748 Overlap threshold bonus, points (0 = off)
            public double InpOverlapThrBonus { get; set; }

            [Parameter("InpExtEndHour", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 20)] // MQL5:3749 Extended session end, GMT hour
            public int InpExtEndHour { get; set; }

            [Parameter("InpFridayCutoffGMT", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = 20)] // MQL5:3750 Friday entries stop, GMT hour
            public int InpFridayCutoffGMT { get; set; }

            [Parameter("InpWeekendGuard", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = true)] // MQL5:3751 Block Sat + late Fri / early Sun
            public bool InpWeekendGuard { get; set; }

            #endregion

            #region "=== Volume engine (fixes K2/NEW-K - soft factor) ===" (4 params)
            [Parameter("InpVolumeMode", Group = "=== Volume engine (fixes K2/NEW-K - soft factor) ===", DefaultValue = VOL_SOFT)] // MQL5:3754 Volume gating model
            public ENUM_VOL_MODE InpVolumeMode { get; set; }

            [Parameter("InpVolThinRatio", Group = "=== Volume engine (fixes K2/NEW-K - soft factor) ===", DefaultValue = 0.65)] // MQL5:3755 THIN regime below this ratio
            public double InpVolThinRatio { get; set; }

            [Parameter("InpVolElevatedRatio", Group = "=== Volume engine (fixes K2/NEW-K - soft factor) ===", DefaultValue = 1.60)] // MQL5:3756 ELEVATED regime above this ratio
            public double InpVolElevatedRatio { get; set; }

            [Parameter("InpVolExtremeRatio", Group = "=== Volume engine (fixes K2/NEW-K - soft factor) ===", DefaultValue = 3.00)] // MQL5:3757 EXTREME regime above this ratio
            public double InpVolExtremeRatio { get; set; }

            #endregion

            #region "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===" (10 params)
            [Parameter("InpSynEnable", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = true)] // MQL5:3761 v4.92 [SYN]: classify + adapt synthetic symbols (false = exact v4.91)
            public bool InpSynEnable { get; set; }

            [Parameter("InpSynList", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = "Volatility 75 Index,Boom 1000 Index,Crash 500 Index,Step Index")] // MQL5:3762 Synthetic symbols (comma separated, SPACES PRESERVED)
            public string InpSynList { get; set; }

            [Parameter("InpSynRiskScale", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = 0.80)] // MQL5:3763 Synthetics: risk % multiplied by this
            public double InpSynRiskScale { get; set; }

            [Parameter("InpSynSideBias", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = true)] // MQL5:3764 Boom = SELL-side only / Crash = BUY-side only (the drift edge)
            public bool InpSynSideBias { get; set; }

            [Parameter("InpSynAllowBuy", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = true)] // MQL5:3765 Synthetic BUY entries allowed (global)
            public bool InpSynAllowBuy { get; set; }

            [Parameter("InpSynAllowSell", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = true)] // MQL5:3766 Synthetic SELL entries allowed (global)
            public bool InpSynAllowSell { get; set; }

            [Parameter("InpSynVetoInSpike", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = true)] // MQL5:3767 No NEW entry while a Boom/Crash spike bar is fresh (spread re-baselines)
            public bool InpSynVetoInSpike { get; set; }

            [Parameter("InpSynSpikeATRX", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = 5.0)] // MQL5:3768 Spike bar = M1 range > x ATR (Boom/Crash detection)
            public double InpSynSpikeATRX { get; set; }

            [Parameter("InpSynSpikeCoolBars", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = 2)] // MQL5:3769 Entry cool: spike bar within the last N M1 bars
            public int InpSynSpikeCoolBars { get; set; }

            [Parameter("InpSynSpikeReliefX", Group = "=== v4.92 SYNTHETIC INDICES (VIX / Boom / Crash / Step) ===", DefaultValue = 2.0)] // MQL5:3770 Existing news-spike veto threshold x this on synthetics (spikes are the market, not news)
            public double InpSynSpikeReliefX { get; set; }

            #endregion

            #region "=== Spread engine (fixes K4 - all in points) ===" (4 params)
            [Parameter("InpMaxSpreadPctOfSL", Group = "=== Spread engine (fixes K4 - all in points) ===", DefaultValue = 25.0)] // MQL5:3887 Max spread as % of SL distance
            public double InpMaxSpreadPctOfSL { get; set; }

            [Parameter("InpSpreadSpikeMult", Group = "=== Spread engine (fixes K4 - all in points) ===", DefaultValue = 3.0)] // MQL5:3888 Spike = baseline x this
            public double InpSpreadSpikeMult { get; set; }

            [Parameter("InpMaxSpreadAbsPts", Group = "=== Spread engine (fixes K4 - all in points) ===", DefaultValue = 0)] // MQL5:3889 Absolute cap, points (0 = auto per symbol)
            public int InpMaxSpreadAbsPts { get; set; }

            [Parameter("InpSpreadWarmupTicks", Group = "=== Spread engine (fixes K4 - all in points) ===", DefaultValue = 50)] // MQL5:3890 Baseline warm-up samples
            public int InpSpreadWarmupTicks { get; set; }

            #endregion

            #region "=== Structure and liquidity engines ===" (10 params)
            [Parameter("InpATRPeriod", Group = "=== Structure and liquidity engines ===", DefaultValue = 14)] // MQL5:3893 ATR period (M1)
            public int InpATRPeriod { get; set; }

            [Parameter("InpSweepValidBars", Group = "=== Structure and liquidity engines ===", DefaultValue = 12)] // MQL5:3894 Sweep event validity, M1 bars
            public int InpSweepValidBars { get; set; }

            [Parameter("InpLiquidityMaxAge", Group = "=== Structure and liquidity engines ===", DefaultValue = 240)] // MQL5:3895 Liquidity level max age, M1 bars
            public int InpLiquidityMaxAge { get; set; }

            [Parameter("InpDispBodyATR", Group = "=== Structure and liquidity engines ===", DefaultValue = 1.20)] // MQL5:3896 Displacement: body >= x ATR
            public double InpDispBodyATR { get; set; }

            [Parameter("InpFVGMinGapATR", Group = "=== Structure and liquidity engines ===", DefaultValue = 0.12)] // MQL5:3897 Min FVG gap, x ATR
            public double InpFVGMinGapATR { get; set; }

            [Parameter("InpFVGExpiryBars", Group = "=== Structure and liquidity engines ===", DefaultValue = 60)] // MQL5:3898 FVG zone expiry, M1 bars
            public int InpFVGExpiryBars { get; set; }

            [Parameter("InpOBExpiryBars", Group = "=== Structure and liquidity engines ===", DefaultValue = 90)] // MQL5:3899 OB zone expiry, M1 bars
            public int InpOBExpiryBars { get; set; }

            [Parameter("InpEqToleranceATR", Group = "=== Structure and liquidity engines ===", DefaultValue = 0.15)] // MQL5:3900 Equal high/low tolerance, x ATR
            public double InpEqToleranceATR { get; set; }

            [Parameter("InpHTFEMAFast", Group = "=== Structure and liquidity engines ===", DefaultValue = 9)] // MQL5:3901 M15 EMA fast
            public int InpHTFEMAFast { get; set; }

            [Parameter("InpHTFEMASlow", Group = "=== Structure and liquidity engines ===", DefaultValue = 21)] // MQL5:3902 M15 EMA slow
            public int InpHTFEMASlow { get; set; }

            #endregion

            #region "=== Scoring and tiers (fixes NEW-J) ===" (9 params)
            [Parameter("InpThresholdMode", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = THR_ADAPTIVE)] // MQL5:3905 Threshold model
            public ENUM_THR_MODE InpThresholdMode { get; set; }

            [Parameter("InpBaseScore", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = 50.0)] // MQL5:3906 Base confluence threshold
            public double InpBaseScore { get; set; }

            [Parameter("InpThresholdMin", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = 45.0)] // MQL5:3907 Adaptive hard lower bound
            public double InpThresholdMin { get; set; }

            [Parameter("InpThresholdMax", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = 75.0)] // MQL5:3908 Adaptive hard upper bound
            public double InpThresholdMax { get; set; }

            [Parameter("InpTierAPlusScore", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = 85.0)] // MQL5:3909 A+ tier absolute score
            public double InpTierAPlusScore { get; set; }

            [Parameter("InpTierBOffset", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = 8.0)] // MQL5:3910 B tier = threshold - x
            public double InpTierBOffset { get; set; }

            [Parameter("InpTierWatchOffset", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = 16.0)] // MQL5:3911 WATCH tier = threshold - x
            public double InpTierWatchOffset { get; set; }

            [Parameter("InpAllowBTier", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = true)] // MQL5:3912 Allow B-tier entries (quality gates apply)
            public bool InpAllowBTier { get; set; }

            [Parameter("InpAllowWatchTier", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = true)] // MQL5:3913 Allow WATCH-tier entries (off = log only)
            public bool InpAllowWatchTier { get; set; }

            #endregion

            #region "=== Setup archetypes (section 36) ===" (6 params)
            [Parameter("InpEnableSweepRev", Group = "=== Setup archetypes (section 36) ===", DefaultValue = true)] // MQL5:3916 Liquidity sweep reversal
            public bool InpEnableSweepRev { get; set; }

            [Parameter("InpEnableFVGRetest", Group = "=== Setup archetypes (section 36) ===", DefaultValue = true)] // MQL5:3917 FVG retest continuation
            public bool InpEnableFVGRetest { get; set; }

            [Parameter("InpEnableOBReject", Group = "=== Setup archetypes (section 36) ===", DefaultValue = true)] // MQL5:3918 Order-block rejection
            public bool InpEnableOBReject { get; set; }

            [Parameter("InpEnableBreakout", Group = "=== Setup archetypes (section 36) ===", DefaultValue = true)] // MQL5:3919 BOS breakout continuation
            public bool InpEnableBreakout { get; set; }

            [Parameter("InpEnableChochRev", Group = "=== Setup archetypes (section 36) ===", DefaultValue = true)] // MQL5:3920 CHoCH reversal
            public bool InpEnableChochRev { get; set; }

            [Parameter("InpEnableSessDisp", Group = "=== Setup archetypes (section 36) ===", DefaultValue = true)] // MQL5:3921 Session-open displacement
            public bool InpEnableSessDisp { get; set; }

            #endregion

            #region "=== Entry and cooldowns ===" (4 params)
            [Parameter("InpMaxChaseATR", Group = "=== Entry and cooldowns ===", DefaultValue = 0.35)] // MQL5:3924 Max distance beyond zone before skip
            public double InpMaxChaseATR { get; set; }

            [Parameter("InpCooldownBars", Group = "=== Entry and cooldowns ===", DefaultValue = 8)] // MQL5:3925 Cooldown after entry, M1 bars
            public int InpCooldownBars { get; set; }

            [Parameter("InpCandLifeBars", Group = "=== Entry and cooldowns ===", DefaultValue = 20)] // MQL5:3926 v4.56 [P1.3]: RENAMED+20 - 62% of validated candidates died waiting (was 12)
            public int InpCandLifeBars { get; set; }

            [Parameter("InpRetestLifeBars", Group = "=== Entry and cooldowns ===", DefaultValue = 45)] // MQL5:3927 v4.56 [P1.3]: RENAMED+45 - retest patience (was 30)
            public int InpRetestLifeBars { get; set; }

            #endregion

            #region "=== Campaign layer (fixes #8/NEW-B/NEW-C - modular) ===" (4 params)
            [Parameter("InpCampaignMode", Group = "=== Campaign layer (fixes #8/NEW-B/NEW-C - modular) ===", DefaultValue = false)] // MQL5:3930 Enable add-on layer (v3.18: default OFF - report add-ons bled)
            public bool InpCampaignMode { get; set; }

            [Parameter("InpMaxAddOns", Group = "=== Campaign layer (fixes #8/NEW-B/NEW-C - modular) ===", DefaultValue = 2)] // MQL5:3931 Max add-ons per direction per day (per symbol)
            public int InpMaxAddOns { get; set; }

            [Parameter("InpAddOnScale", Group = "=== Campaign layer (fixes #8/NEW-B/NEW-C - modular) ===", DefaultValue = 0.60)] // MQL5:3932 Add-on risk = x normal risk
            public double InpAddOnScale { get; set; }

            [Parameter("InpAddCooldownBars", Group = "=== Campaign layer (fixes #8/NEW-B/NEW-C - modular) ===", DefaultValue = 3)] // MQL5:3933 Cooldown for add-ons, M1 bars
            public int InpAddCooldownBars { get; set; }

            #endregion

            #region "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===" (10 params)
            [Parameter("InpBasketEnableV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = true)] // MQL5:3936 v4.70 [V70-1]: master switch. ON = pyramid up to InpBasketMaxEntriesV70 signal-confirmed entries per symbol+direction and manage the group as one basket (VWAP BE lock / basket TP / basket disaster stop, all closing-at-once). OFF = exact v4.68 single-position behavior (InpCampaignMode path untouched)
            public bool InpBasketEnableV70 { get; set; }

            [Parameter("InpBasketMaxEntriesV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = 3)] // MQL5:3937 v4.70 [V70-1]: max concurrent entries per symbol+direction (1..6). Count-caps (portfolio/dir/symbol/corr-group) are bypassed FOR BASKET ADDS ONLY - an add rides an EXISTING campaign; every money guard (free-margin 80%, afford budget, open-risk %, total lots) still prices every add
            public int InpBasketMaxEntriesV70 { get; set; }

            [Parameter("InpBasketAddScaleV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = 0.60)] // MQL5:3938 v4.70 [V70-2]: add-on risk = x normal risk (pyramid: later entries smaller). Replaces InpAddOnScale for basket adds when the basket is ON
            public double InpBasketAddScaleV70 { get; set; }

            [Parameter("InpBasketAddATRMultV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = 0.60)] // MQL5:3939 v4.70 [V70-3]: min FAVORABLE progress from the LAST entry before the next add may fire, x ATR (volatility-adaptive spacing: wide in storm, tight in calm). A same-direction signal without this much favorable progress is a chop re-entry, not a pyramid step - it waits inside its TTL
            public double InpBasketAddATRMultV70 { get; set; }

            [Parameter("InpBasketAddCoolMinV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = 2)] // MQL5:3940 v4.70 [V70-3]: min minutes between two basket entries (burst guard on top of the ATR spacing)
            public int InpBasketAddCoolMinV70 { get; set; }

            [Parameter("InpBasketReqGreenV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = true)] // MQL5:3941 v4.70 [V70-4]: adds require the basket to be green (combined floating > 0) - the robot NEVER averages into a losing campaign. false = ATR spacing alone proves direction
            public bool InpBasketReqGreenV70 { get; set; }

            [Parameter("InpBasketBEArmRV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = 0.90)] // MQL5:3942 v4.80 [V78-5]: arm raised 0.80 -> 0.90 - the 20261101 v4.79 run loaded 0.8 and the basket-BE lock amputated every XAU winner at +0.44R/slice (avgW +0.708R vs v4.76 +0.913R); with the v4.78 lock formula (max(0.10 ATR, 0.45R x avgRD)) the later arm is a REAL profit rung. 0 = off (individual BE stages own the exits)
            public double InpBasketBEArmRV70 { get; set; }

            [Parameter("InpBasketBEBufATRV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = 0.10)] // MQL5:3943 v4.70 [V70-5]: BE lock buffer beyond basket VWAP, x ATR (covers round-turn cost so the lock banks net-positive, never exact entry)
            public double InpBasketBEBufATRV70 { get; set; }

            [Parameter("InpBasketTPRV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = 2.50)] // MQL5:3944 v4.70 [V70-6]: combined basket profit R at which ALL entries close AT ONCE (basket harvest). 0 = off (individual TP1/TP2/trail own the exits)
            public double InpBasketTPRV70 { get; set; }

            [Parameter("InpBasketSLRV70", Group = "=== v4.70 BASKET SCALE (multi-position per pair, managed as ONE unit) ===", DefaultValue = -0.90)] // MQL5:3945 v4.70 [V70-7]: combined basket R at/below which ALL entries close AT ONCE (basket disaster stop - cuts the group before the slowest entry's own SL can straggle). 0 = off. Individual hard SLs ALWAYS stay server-side as the absolute floor
            public double InpBasketSLRV70 { get; set; }

            #endregion

            #region "=== v4.71 FAST SCALPER PARTIALS (quick adaptive partial profits on every position) ===" (7 params)
            [Parameter("InpV71FastPartialEnable", Group = "=== v4.71 FAST SCALPER PARTIALS (quick adaptive partial profits on every position) ===", DefaultValue = true)] // MQL5:3948 v4.71 [V71-1]: master switch - EVERY position the robot opens (first entries AND basket adds) banks partial profit very quickly at a fraction of R, BEFORE the legacy >= 1R TP1 stage engages. false = the exact v4.70 exit ladder
            public bool InpV71FastPartialEnable { get; set; }

            [Parameter("InpV75FastPartialR", Group = "=== v4.71 FAST SCALPER PARTIALS (quick adaptive partial profits on every position) ===", DefaultValue = 0.75)] // MQL5:3949 v4.75 [V75-2]: fast-partial distance, x R (0.40 banked 40% of volume inside the noise band - the 20261031 run's wins died at +0.32..0.58R; 0.75 keeps the scalp feel OUT of the amputation zone)
            public double InpV75FastPartialR { get; set; }

            [Parameter("InpV71FastPartialPct", Group = "=== v4.71 FAST SCALPER PARTIALS (quick adaptive partial profits on every position) ===", DefaultValue = 40.0)] // MQL5:3950 v4.71 [V71-1]: volume closed at the fast partial, % (40% out fast, the legacy TP1 can still split 50% of what remains at TP1, the runner rides the trail)
            public double InpV71FastPartialPct { get; set; }

            [Parameter("InpV71FastPartialSprX", Group = "=== v4.71 FAST SCALPER PARTIALS (quick adaptive partial profits on every position) ===", DefaultValue = 3.0)] // MQL5:3951 v4.71 [V71-2]: hard floor on the fast-partial distance = x the LIVE spread (the grab never sits inside the round-turn cost - on wider cent-account books the target self-widens with the live spread; this is the live/cent adaptivity)
            public double InpV71FastPartialSprX { get; set; }

            [Parameter("InpV71FastPartialVolX", Group = "=== v4.71 FAST SCALPER PARTIALS (quick adaptive partial profits on every position) ===", DefaultValue = 0.25)] // MQL5:3952 v4.71 [V71-2]: ATR-percentile modulation strength: hot tape (rank 100) tightens the distance toward (1-x) x R (bank while the market moves), dead tape (rank 0) widens it toward (1+x) x R (refuses to scalp dead air)
            public double InpV71FastPartialVolX { get; set; }

            [Parameter("InpV71FastPartialBEArm", Group = "=== v4.71 FAST SCALPER PARTIALS (quick adaptive partial profits on every position) ===", DefaultValue = true)] // MQL5:3953 v4.71 [V71-3]: after the fast partial banks, arm the v4.65 noise-safe BE stage-1 EARLY (at InpV75FastPartialBER MFE instead of InpExitBEMinR) - the position is already net-green, the 0.15R-capped lock just protects the remainder; stage-2/trail/momentum geometry untouched
            public bool InpV71FastPartialBEArm { get; set; }

            [Parameter("InpV75FastPartialBER", Group = "=== v4.71 FAST SCALPER PARTIALS (quick adaptive partial profits on every position) ===", DefaultValue = 1.00)] // MQL5:3954 v4.75 [V75-2]: MFE at which the early stage-1 BE arms on a fast-partial-BANKED position (only a real bank earns the early arm now - the v4.71 unsplittable latch armed it at 0.55R with nothing banked)
            public double InpV75FastPartialBER { get; set; }

            #endregion

            #region "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===" (44 params)
            [Parameter("InpV74VolleyEnable", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = true)] // MQL5:3957 v4.74 [V74-1]: VOLLEY FLEET master - one confirmed signal fires InpV74VolleyN slices in the SAME burst (requires the v4.70 basket layer ON and a hedging account; false = exact v4.71 single entries)
            public bool InpV74VolleyEnable { get; set; }

            [Parameter("InpV74VolleyN", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 3)] // MQL5:3958 v4.74 [V74-1]: fleet size (1..6 slices; 3 = scalp bullet + 2 runners). Count-caps (symbol/dir/portfolio/symbols) price the FLEET as ONE unit; every money guard (margin 80%, total lots, open-risk %) still prices every slice
            public int InpV74VolleyN { get; set; }

            [Parameter("InpV74VolleySliceX", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.34)] // MQL5:3959 v4.74 [V74-1]: sibling slice size, x the first entry's executed lots (0.34 x 3 = 1.02x total on exactly-sized books; slices clamp to the broker minimum on min-lot books)
            public double InpV74VolleySliceX { get; set; }

            [Parameter("InpV75ScalpOutR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 1.10)] // MQL5:3960 v4.75 [V75-1]: the V0 scalp bullet exits FULLY here - ONLY when the fleet actually formed (>=2 live slices); 0.80 ceilinged 2/3 of fleet volume under the new ladder's first real rung
            public double InpV75ScalpOutR { get; set; }

            [Parameter("InpV74VolleyMaxRiskX", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 2.0)] // MQL5:3961 v4.99 [V99-4]: fleet total risk cap, x the first slice's risk (was 3.5). 20261116 evidence: min-lot clamped fleets at 2.05-3.0x carried the worst kept losses (XAU 12:49 IFVG -5.46 at 3.0x; Step 09:48 OB_REJECT -6.08 at 2.67x) while median loser fx 1.67 ~ median winner 1.50 - the third slice added tail risk, not edge; same-tape replay cap-2.0 lifts PF 1.385 -> 1.474 (losers save +7.11, winners give up 4.72). SECONDARY to the v4.75 balance cap
            public double InpV74VolleyMaxRiskX { get; set; }

            [Parameter("InpV75FleetCapPct", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.75)] // MQL5:3962 v4.75 [V75-3]: fleet total risk HARD cap, % of balance, FX/indices (the v4.74 x3.5-slice-0 anchor let min-lot-clamped fleets risk 1.88% - gold bled -21.97 of -32.34)
            public double InpV75FleetCapPct { get; set; }

            [Parameter("InpV75FleetCapMetalPct", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 1.10)] // MQL5:3963 v4.75 [V75-3]: fleet total risk HARD cap, % of balance, metals (matches the promised worst-full-basket 1.10%; a slice-0 at/over the cap rides as a LONE runner - no siblings)
            public double InpV75FleetCapMetalPct { get; set; }

            [Parameter("InpV74EscrowEnable", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = true)] // MQL5:3964 v4.74 [V74-3]: ESCROW STOP-LADDER master - profit protection that executes at ANY volume (the report proved volume partials dead on min-lot books: one partial in 25 trades)
            public bool InpV74EscrowEnable { get; set; }

            [Parameter("InpV75Esc1ArmR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.90)] // MQL5:3965 v4.75 [V75-1]: escrow rung 1 arm, x R MFE (0.50 in v4.74 amputated: 54% of wins exited <+0.25R)
            public double InpV75Esc1ArmR { get; set; }

            [Parameter("InpV75Esc1LockR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.45)] // MQL5:3966 v4.75 [V75-1]: escrow rung 1 lock, x R (+0.10R sat inside the M1 noise band and was tagged instantly)
            public double InpV75Esc1LockR { get; set; }

            [Parameter("InpV75Esc2ArmR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 1.40)] // MQL5:3967 v4.75 [V75-1]: escrow rung 2 arm, x R MFE
            public double InpV75Esc2ArmR { get; set; }

            [Parameter("InpV75Esc2LockR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.85)] // MQL5:3968 v4.75 [V75-1]: escrow rung 2 lock, x R
            public double InpV75Esc2LockR { get; set; }

            [Parameter("InpV75Esc3ArmR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 2.00)] // MQL5:3969 v4.75 [V75-1]: escrow rung 3 arm, x R MFE
            public double InpV75Esc3ArmR { get; set; }

            [Parameter("InpV75Esc3LockR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 1.40)] // MQL5:3970 v4.75 [V75-1]: escrow rung 3 lock, x R
            public double InpV75Esc3LockR { get; set; }

            [Parameter("InpV75Esc4ArmR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 2.80)] // MQL5:3971 v4.75 [V75-1]: escrow rung 4 arm, x R MFE
            public double InpV75Esc4ArmR { get; set; }

            [Parameter("InpV75Esc4LockR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 2.00)] // MQL5:3972 v4.75 [V75-1]: escrow rung 4 lock, x R
            public double InpV75Esc4LockR { get; set; }

            [Parameter("InpV74LossCutEnable", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = true)] // MQL5:3973 v4.74 [V74-4]: LOSS-CUT PARITY master - closes the dead zone between AVS (<=2 min) and DTC (learned horizon) where the report's 4 fast full-SL deaths lived
            public bool InpV74LossCutEnable { get; set; }

            [Parameter("InpV74LossCutR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.55)] // MQL5:3974 v4.74 [V74-4]: tier A cut, x R - age >= InpV74LossCutMin AND MFE never reached 0.25R AND R <= -0.55R -> exit at market
            public double InpV74LossCutR { get; set; }

            [Parameter("InpV74LossCutMin", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 3)] // MQL5:3975 v4.74 [V74-4]: tier A minimum age, minutes
            public int InpV74LossCutMin { get; set; }

            [Parameter("InpV74LossDeepR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.80)] // MQL5:3976 v4.74 [V74-4]: tier B deep-adverse euthanasia, x R - at/below -0.80R with an UNPROTECTED stop: exit now, never donate the last 20%
            public double InpV74LossDeepR { get; set; }

            [Parameter("InpV77DecayEnable", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = true)] // MQL5:3977 v4.77 [V77-1]: LOSS-CUT PARITY C (MFE-DECAY scratch) - a position that proved itself (MFE >= InpV77DecayMinMFE) then gave essentially all of it back (R <= -InpV77DecayGiveR) after InpV77DecayMinAge minutes closes at market; closes the dead zone between parity A's MFE<0.25 gate and the 0.75R profit ladder where the 20261031 v4.76 run bled 3 fleets (MFE 0.50-0.58R) for 16-71 min to the parity-B floor; profit-locked runners are exempt (escrow/trail own them)
            public bool InpV77DecayEnable { get; set; }

            [Parameter("InpV77DecayMinMFE", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.35)] // MQL5:3978 v4.77 [V77-1]: parity C - minimum MFE, x R (the trade must have WORKED once; below this the fast tiers AVS/DTC/parity-A own it)
            public double InpV77DecayMinMFE { get; set; }

            [Parameter("InpV77DecayGiveR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.15)] // MQL5:3979 v4.77 [V77-1]: parity C - give-back trigger, x R (current R at/below -0.15R = essentially the whole excursion donated)
            public double InpV77DecayGiveR { get; set; }

            [Parameter("InpV77DecayMinAge", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 12)] // MQL5:3980 v4.77 [V77-1]: parity C - minimum age, minutes (past every fast-cut window; slower than AVS/DTC/parity-A on purpose so it only catches the slow bleed)
            public int InpV77DecayMinAge { get; set; }

            [Parameter("InpV77FleetEnable", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = true)] // MQL5:3982 v4.78 [V78-3]: FLEET GUARANTEE - every confirmed signal fires >= InpV77FleetMinN slices in ONE burst (slice-0 = the FULL single-trade budget scalp bullet, siblings = InpV74VolleySliceX each, whole fleet <= InpV77FleetRiskX); false = the exact v4.77 volley
            public bool InpV77FleetEnable { get; set; }

            [Parameter("InpV77FleetMinN", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 3)] // MQL5:3983 v4.78 [V78-3]: minimum slices per fleet (a cap that genuinely cannot fit journals a FLEET SHORT line and rides what fit - never starves the signal)
            public int InpV77FleetMinN { get; set; }

            [Parameter("InpV77FleetMaxN", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 4)] // MQL5:3984 v4.78 [V78-3]: maximum slices (the 4th exists only for score >= InpV77ExtraSliceScore elite signals)
            public int InpV77FleetMaxN { get; set; }

            [Parameter("InpV77ExtraSliceScore", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 90.0)] // MQL5:3985 v4.78 [V78-3]: score that unlocks the extra slice
            public double InpV77ExtraSliceScore { get; set; }

            [Parameter("InpV77FleetRiskX", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 1.68)] // MQL5:3986 v4.78 [V78-3]: whole-fleet risk multiple of the single-trade budget (1.0 + 0.34 x 2 = 1.68; sibling sizing scales down if this is lower)
            public double InpV77FleetRiskX { get; set; }

            [Parameter("InpV77TiltGain", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 1.0)] // MQL5:3987 v4.78 [V78-3]: score tilt on sibling sizing (0 = flat siblings; kept for profile compatibility - the v4.80 bullet geometry already tilts by construction)
            public double InpV77TiltGain { get; set; }

            [Parameter("InpV77HardCapPct", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.9)] // MQL5:3988 v4.78 [V78-3]: HARD cumulative fleet risk cap, % of risk base (FX)
            public double InpV77HardCapPct { get; set; }

            [Parameter("InpV77HardCapMetalPct", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 1.2)] // MQL5:3989 v4.78 [V78-3]: HARD cumulative fleet risk cap, % of risk base (metals)
            public double InpV77HardCapMetalPct { get; set; }

            [Parameter("InpV77DynTargets", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = true)] // MQL5:3990 v4.78 [V78-3]: fleet shares the primary's structural SL/TP line (one geometry); false = siblings ride with NO server TP - the exit ladder alone owns them
            public bool InpV77DynTargets { get; set; }

            [Parameter("InpV77Slice1OutR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 1.8)] // MQL5:3991 v4.78 [V78-4]: tiered exit - slice V1 banks FULLY here (V0 scalps at InpV75ScalpOutR, V2+ rides the escrow/trail ladder); 0 = V1 rides too
            public double InpV77Slice1OutR { get; set; }

            [Parameter("InpV77SprFloorX", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 4.0)] // MQL5:3992 v4.78 [V78-4]: V0-out trigger spread floor (x live spread + 0.30R) - the bullet never banks inside the round-turn noise
            public double InpV77SprFloorX { get; set; }

            [Parameter("InpV77BasketLockR", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.45)] // MQL5:3993 v4.78 [V78-5]: basket BE lock = max(InpBasketBEBufATRV70 x ATR, this x risk-weighted avg stop distance) - a REAL profit rung for the whole group
            public double InpV77BasketLockR { get; set; }

            [Parameter("InpV74WeekendFlat", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = true)] // MQL5:3994 v4.74 [V74-6]: WEEKEND FLAT - close every open position at the Friday GMT cutoff (the report held a USDJPY scalp 57.3 HOURS through a weekend into a Monday full stop)
            public bool InpV74WeekendFlat { get; set; }

            [Parameter("InpV74MaxHoldMin", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 240)] // MQL5:3995 v4.74 [V74-6]: HOLD BUDGET - minutes after which a position still under +0.30R closes (laddered runners in profit are owned by the escrow/trail ladder, not this)
            public int InpV74MaxHoldMin { get; set; }

            [Parameter("InpV75SizeFloorX", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.70)] // MQL5:3996 v4.75 [V75-5]: SIZE-STARVATION FLOOR - the compound of soft shrinks (probation x EE-trim x aware) floors here (20261031 autopsy: avg risk $2.24 = 0.22% vs the 0.50% mandate; wins of $0.04-0.16 cannot offset losses of $2-6; 0 = off)
            public double InpV75SizeFloorX { get; set; }

            [Parameter("InpV76BurstAsync", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = true)] // MQL5:3997 v4.76 [V76-1]: TRUE-BURST VOLLEY - sibling slices submit back-to-back via OrderSendAsync (no execution round-trip between submissions; the 20261031 v4.75 journal measured the sequential blocking sends 1-18 s apart, mean 4.8 s per gap); false = the exact v4.75 sequential sends
            public bool InpV76BurstAsync { get; set; }

            [Parameter("InpV76ChopContX", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 0.65)] // MQL5:3998 v4.76 [V76-2]: size multiplier for CONTINUATION admissions (BREAKOUT/SESS_DISP) while THIS symbol live EE tape label = CHOP (run-2 of the A/B: 3 BREAKOUT fleets bled -6.95R of -11.81R in the CHOP window); instant, lag-free, never blocks; 1.0 = off
            public double InpV76ChopContX { get; set; }

            [Parameter("InpV74ParoleArmN", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 3)] // MQL5:3999 v4.74 [V74-7]: portfolio SCORE-PAROLE - after this many consecutive losses only score >= InpV74ParoleScore entries fill (0 = off; executable at min-lot unlike size-probe escalation)
            public int InpV74ParoleArmN { get; set; }

            [Parameter("InpV74ParoleScore", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 72.0)] // MQL5:4000 v4.74 [V74-7]: parole admission score floor
            public double InpV74ParoleScore { get; set; }

            [Parameter("InpV74ParoleWinN", Group = "=== v4.74 PAYOFF RESTORATION (volley fleet + escrow ladder + parity cuts) ===", DefaultValue = 2)] // MQL5:4001 v4.74 [V74-7]: consecutive wins that release the parole
            public int InpV74ParoleWinN { get; set; }

            #endregion

            #region "=== News filter (fixes K5/NEW-Q) ===" (4 params)
            [Parameter("InpNewsMode", Group = "=== News filter (fixes K5/NEW-Q) ===", DefaultValue = NEWS_OFF)] // MQL5:4075 News filter model
            public ENUM_NEWS_MODE InpNewsMode { get; set; }

            [Parameter("InpNewsFile", Group = "=== News filter (fixes K5/NEW-Q) ===", DefaultValue = "els3_news.csv")] // MQL5:4076 CSV 3 cols ';': date;time;minutes (2026.01.15;13:30;45)
            public string InpNewsFile { get; set; }

            [Parameter("InpNewsBlockBefore", Group = "=== News filter (fixes K5/NEW-Q) ===", DefaultValue = 15)] // MQL5:4077 Block minutes before event
            public int InpNewsBlockBefore { get; set; }

            [Parameter("InpNewsBlockAfter", Group = "=== News filter (fixes K5/NEW-Q) ===", DefaultValue = 15)] // MQL5:4078 Block minutes after event
            public int InpNewsBlockAfter { get; set; }

            #endregion

            #region "=== Auto-tuner (fixes NEW-J/NEW-L - bounded both ways) ===" (4 params)
            [Parameter("InpAutoTuneEnabled", Group = "=== Auto-tuner (fixes NEW-J/NEW-L - bounded both ways) ===", DefaultValue = false)] // MQL5:4081 Enable bounded threshold tuner (v3.16: OFF until 500+ closed trades)
            public bool InpAutoTuneEnabled { get; set; }

            [Parameter("InpTuneMinSample", Group = "=== Auto-tuner (fixes NEW-J/NEW-L - bounded both ways) ===", DefaultValue = 100)] // MQL5:4082 Min trades before first adjust
            public int InpTuneMinSample { get; set; }

            [Parameter("InpTuneCooldown", Group = "=== Auto-tuner (fixes NEW-J/NEW-L - bounded both ways) ===", DefaultValue = 10)] // MQL5:4083 Min trades between adjustments
            public int InpTuneCooldown { get; set; }

            [Parameter("InpTuneMaxAdj", Group = "=== Auto-tuner (fixes NEW-J/NEW-L - bounded both ways) ===", DefaultValue = 4.0)] // MQL5:4084 Max threshold adjustment, +/- points
            public double InpTuneMaxAdj { get; set; }

            #endregion

            #region "=== Telemetry (sections 18/19) ===" (1 params)
            [Parameter("InpTelemetryEnabled", Group = "=== Telemetry (sections 18/19) ===", DefaultValue = true)] // MQL5:4087 Write candidate telemetry CSV
            public bool InpTelemetryEnabled { get; set; }

            #endregion

            #region "=== Execution ===" (6 params)
            [Parameter("InpSlippageBasePts", Group = "=== Execution ===", DefaultValue = 25)] // MQL5:4090 Base slippage, points (ATR-scaled)
            public int InpSlippageBasePts { get; set; }

            [Parameter("InpOrderRetries", Group = "=== Execution ===", DefaultValue = 3)] // MQL5:4091 Order send retries
            public int InpOrderRetries { get; set; }

            [Parameter("InpATBanDetect", Group = "=== Execution ===", DefaultValue = true)] // MQL5:4092 Detect algo-trading ban (retcode-specific, A4)
            public bool InpATBanDetect { get; set; }

            [Parameter("InpCloseGuardTOUTV93", Group = "=== Execution ===", DefaultValue = 60)] // MQL5:4093 v4.93 [X1]: in-flight close guard timeout, seconds - a close request older than this re-arms (0 = guard OFF, exact v4.92 re-send behaviour)
            public int InpCloseGuardTOUTV93 { get; set; }

            [Parameter("InpATBanThreshold", Group = "=== Execution ===", DefaultValue = 3)] // MQL5:4094 Consecutive AT-disabled retcodes to trip
            public int InpATBanThreshold { get; set; }

            [Parameter("InpATBanCooldownMin", Group = "=== Execution ===", DefaultValue = 30)] // MQL5:4095 Entry pause after detection, minutes
            public int InpATBanCooldownMin { get; set; }

            #endregion

            #region "=== TP1 governor runner coupling (v4.42) ===" (1 params)
            [Parameter("InpTP1GovRunnerCouple", Group = "=== TP1 governor runner coupling (v4.42) ===", DefaultValue = 1.0)] // MQL5:4861 Runner-floor elasticity: 0 = fixed 1.8R (v4.41), 1 = governor-scaled
            public double InpTP1GovRunnerCouple { get; set; }

            #endregion

            #region "=== Dying-trade cutter (loss-side twin, v4.42) ===" (7 params)
            [Parameter("InpDTCEnable", Group = "=== Dying-trade cutter (loss-side twin, v4.42) ===", DefaultValue = true)] // MQL5:4863 Cut never-worked deep-adverse trades early (loss-side scratch twin)
            public bool InpDTCEnable { get; set; }

            [Parameter("InpDTCCutR", Group = "=== Dying-trade cutter (loss-side twin, v4.42) ===", DefaultValue = 0.40)] // MQL5:4864 Cut level: current R at or below -this
            public double InpDTCCutR { get; set; }

            [Parameter("InpDTCLifelessR", Group = "=== Dying-trade cutter (loss-side twin, v4.42) ===", DefaultValue = 0.25)] // MQL5:4865 Trade never worked: MFE stayed below this R
            public double InpDTCLifelessR { get; set; }

            [Parameter("InpDTCTDefault", Group = "=== Dying-trade cutter (loss-side twin, v4.42) ===", DefaultValue = 15)] // MQL5:4866 Death horizon before learning kicks in, minutes
            public int InpDTCTDefault { get; set; }

            [Parameter("InpDTCTMin", Group = "=== Dying-trade cutter (loss-side twin, v4.42) ===", DefaultValue = 6)] // MQL5:4867 Learned horizon floor, minutes (spread-noise immunity)
            public int InpDTCTMin { get; set; }

            [Parameter("InpDTCTMax", Group = "=== Dying-trade cutter (loss-side twin, v4.42) ===", DefaultValue = 40)] // MQL5:4868 Learned horizon cap, minutes
            public int InpDTCTMax { get; set; }

            [Parameter("InpDTCHorizonFrac", Group = "=== Dying-trade cutter (loss-side twin, v4.42) ===", DefaultValue = 0.80)] // MQL5:4869 Horizon = learned death median x this fraction
            public double InpDTCHorizonFrac { get; set; }

            #endregion

            #region "=== Temporal governor (hour + day-of-week, v4.42) ===" (9 params)
            [Parameter("InpTGovEnable", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = true)] // MQL5:4871 Learn per-class hour/dow expectancy -> bounded threshold offset
            public bool InpTGovEnable { get; set; }

            [Parameter("InpHGovMinSamples", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = 6)] // MQL5:4872 Hour-bucket closes before the hour channel moves
            public int InpHGovMinSamples { get; set; }

            [Parameter("InpHGovTighten", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = 5.0)] // MQL5:4873 Max tighten (bleeding hours raise the bar)
            public double InpHGovTighten { get; set; }

            [Parameter("InpHGovLoosen", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = 3.0)] // MQL5:4874 Max loosen (paying hours ease the bar; smaller = flow-safe)
            public double InpHGovLoosen { get; set; }

            [Parameter("InpHGovGain", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = 8.0)] // MQL5:4875 Hour channel gain on shrunk expectancy
            public double InpHGovGain { get; set; }

            [Parameter("InpDowGovMinSamples", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = 8)] // MQL5:4876 Day-bucket closes before the dow channel moves
            public int InpDowGovMinSamples { get; set; }

            [Parameter("InpDowGovTighten", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = 4.0)] // MQL5:4877 Max tighten (e.g. learned Friday caution)
            public double InpDowGovTighten { get; set; }

            [Parameter("InpDowGovLoosen", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = 2.0)] // MQL5:4878 Max loosen
            public double InpDowGovLoosen { get; set; }

            [Parameter("InpDowGovGain", Group = "=== Temporal governor (hour + day-of-week, v4.42) ===", DefaultValue = 6.0)] // MQL5:4879 Dow channel gain
            public double InpDowGovGain { get; set; }

            #endregion

            #region "=== Symbol kill-switch + parole (v4.42) ===" (11 params)
            [Parameter("InpKSEnable", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = true)] // MQL5:4881 Proven negative-expectancy symbols pause (cooldown + probe parole)
            public bool InpKSEnable { get; set; }

            [Parameter("InpKSTrigCount", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 25)] // MQL5:4882 Closed trades before a kill verdict is possible
            public int InpKSTrigCount { get; set; }

            [Parameter("InpKSTrigNetR", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 8.0)] // MQL5:4883 Kill when decayed net R is at or below -this
            public double InpKSTrigNetR { get; set; }

            [Parameter("InpKSCooldownMin", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 1440)] // MQL5:4884 First kill cooldown, minutes (24 h)
            public int InpKSCooldownMin { get; set; }

            [Parameter("InpKSCooldownEsc", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 1.5)] // MQL5:4885 Re-kill cooldown escalation factor
            public double InpKSCooldownEsc { get; set; }

            [Parameter("InpKSCooldownMaxMin", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 10080)] // MQL5:4886 Cooldown cap, minutes (7 days)
            public int InpKSCooldownMaxMin { get; set; }

            [Parameter("InpKSProbeTrades", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 3)] // MQL5:4887 Parole probe entries after a cooldown
            public int InpKSProbeTrades { get; set; }

            [Parameter("InpKSProbeNetR", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 0.5)] // MQL5:4888 Parole earned when probe net R is at or above this
            public double InpKSProbeNetR { get; set; }

            [Parameter("InpKSProbeSizeMult", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 0.50)] // MQL5:4889 Probe entry size multiplier
            public double InpKSProbeSizeMult { get; set; }

            [Parameter("InpKSTrigFastN", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = 12)] // MQL5:4890 v4.46: fast-path closes before a kill verdict (0 = classic count route)
            public int InpKSTrigFastN { get; set; }

            [Parameter("InpKSTrigFastRate", Group = "=== Symbol kill-switch + parole (v4.42) ===", DefaultValue = -0.8)] // MQL5:4891 v4.46: fast-path decayed R/close rate that may trigger early
            public double InpKSTrigFastRate { get; set; }

            #endregion

            #region "=== Consecutive-loss v2 (escalation + probation, v4.42) ===" (6 params)
            [Parameter("InpConsecEscalate", Group = "=== Consecutive-loss v2 (escalation + probation, v4.42) ===", DefaultValue = 1.5)] // MQL5:4893 Pause multiplier per streak level beyond the trigger
            public double InpConsecEscalate { get; set; }

            [Parameter("InpConsecMaxMin", Group = "=== Consecutive-loss v2 (escalation + probation, v4.42) ===", DefaultValue = 480)] // MQL5:4894 Pause cap, minutes
            public int InpConsecMaxMin { get; set; }

            [Parameter("InpConsecProbation", Group = "=== Consecutive-loss v2 (escalation + probation, v4.42) ===", DefaultValue = 2)] // MQL5:4895 Probation entries after any pause (threshold tighten)
            public int InpConsecProbation { get; set; }

            [Parameter("InpConsecProbThrAdj", Group = "=== Consecutive-loss v2 (escalation + probation, v4.42) ===", DefaultValue = 3.0)] // MQL5:4896 Probation threshold tighten, score points
            public double InpConsecProbThrAdj { get; set; }

            [Parameter("InpSymConsecMax", Group = "=== Consecutive-loss v2 (escalation + probation, v4.42) ===", DefaultValue = 3)] // MQL5:4897 Per-symbol loss streak that pauses THAT symbol
            public int InpSymConsecMax { get; set; }

            [Parameter("InpSymConsecCooldownMin", Group = "=== Consecutive-loss v2 (escalation + probation, v4.42) ===", DefaultValue = 120)] // MQL5:4898 Per-symbol pause, minutes
            public int InpSymConsecCooldownMin { get; set; }

            #endregion

            #region "=== EE flow-relax decoupling (v4.42) ===" (2 params)
            [Parameter("InpEEFlowDecouple", Group = "=== EE flow-relax decoupling (v4.42) ===", DefaultValue = true)] // MQL5:4900 Flow relax cannot fully cancel a strictness tighten
            public bool InpEEFlowDecouple { get; set; }

            [Parameter("InpEEFlowCancelCap", Group = "=== EE flow-relax decoupling (v4.42) ===", DefaultValue = 0.50)] // MQL5:4901 Max share of the tighten the relax may cancel
            public double InpEEFlowCancelCap { get; set; }

            #endregion

            #region "=== RR cortex: geometry + sizing brain (v4.42) ===" (13 params)
            [Parameter("InpRRCEnable", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = true)] // MQL5:4903 Master switch (false = exact v4.41 RR geometry)
            public bool InpRRCEnable { get; set; }

            [Parameter("InpRRCMinSamp", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 8)] // MQL5:4904 v4.55 [AWARE]: RENAMED+8 - cortex engages earlier (was 12)
            public int InpRRCMinSamp { get; set; }

            [Parameter("InpRRC_SLBuffer", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 1.35)] // MQL5:4905 SL target = winners' mean MAE (ATR) x this buffer
            public double InpRRC_SLBuffer { get; set; }

            [Parameter("InpRRC_SLMin", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 0.85)] // MQL5:4906 SL distance multiplier floor
            public double InpRRC_SLMin { get; set; }

            [Parameter("InpRRC_SLMax", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 1.30)] // MQL5:4907 SL distance multiplier cap
            public double InpRRC_SLMax { get; set; }

            [Parameter("InpRRC_TPFrac", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 0.85)] // MQL5:4908 TP2 target = winners' mean MFE (ATR) x this fraction
            public double InpRRC_TPFrac { get; set; }

            [Parameter("InpRRC_TPGapGain", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 0.25)] // MQL5:4909 Payoff-gap stretch gain (winners too small -> stretch)
            public double InpRRC_TPGapGain { get; set; }

            [Parameter("InpRRC_TPMin", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 0.90)] // MQL5:4910 TP2 distance multiplier floor
            public double InpRRC_TPMin { get; set; }

            [Parameter("InpRRC_TPMax", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 1.50)] // MQL5:4911 TP2 distance multiplier cap
            public double InpRRC_TPMax { get; set; }

            [Parameter("InpRRC_SizeGain", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 0.25)] // MQL5:4912 Expectancy sizing gain on decayed mean R
            public double InpRRC_SizeGain { get; set; }

            [Parameter("InpRRC_SizeMin", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 0.60)] // MQL5:4913 Size multiplier floor (never off)
            public double InpRRC_SizeMin { get; set; }

            [Parameter("InpRRC_SizeMax", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 1.15)] // MQL5:4914 Size multiplier cap (never pyramids)
            public double InpRRC_SizeMax { get; set; }

            [Parameter("InpRRCDeathAlpha", Group = "=== RR cortex: geometry + sizing brain (v4.42) ===", DefaultValue = 0.20)] // MQL5:4915 Death-minute EMA alpha (DTC horizon learning)
            public double InpRRCDeathAlpha { get; set; }

            #endregion

            #region "=== Adaptive size-stack floor (v4.46) ===" (1 params)
            [Parameter("InpAdaptStackFloor", Group = "=== Adaptive size-stack floor (v4.46) ===", DefaultValue = 0.50)] // MQL5:4917 Combined floor for RRC x meta x AC dollar-risk trims (0.0 = v4.45)
            public double InpAdaptStackFloor { get; set; }

            #endregion

            #region "=== Adaptive Core (AC v1.00, v4.44) ===" (5 params)
            [Parameter("InpACEnable", Group = "=== Adaptive Core (AC v1.00, v4.44) ===", DefaultValue = true)] // MQL5:6180 Master switch (false = exact v4.43 behaviour for control runs)
            public bool InpACEnable { get; set; }

            [Parameter("InpACRRTransient", Group = "=== Adaptive Core (AC v1.00, v4.44) ===", DefaultValue = true)] // MQL5:6181 REJ_RR at the trigger retries inside the TTL instead of blocking the setup
            public bool InpACRRTransient { get; set; }

            [Parameter("InpACPriorityList", Group = "=== Adaptive Core (AC v1.00, v4.44) ===", DefaultValue = "XAUUSD,GOLD")] // MQL5:6182 Priority symbols for the active-symbol cap (comma list)
            public string InpACPriorityList { get; set; }

            [Parameter("InpACPriorityMetals", Group = "=== Adaptive Core (AC v1.00, v4.44) ===", DefaultValue = true)] // MQL5:6183 Metals always rank ahead of the cap
            public bool InpACPriorityMetals { get; set; }

            [Parameter("InpACReadinessMin", Group = "=== Adaptive Core (AC v1.00, v4.44) ===", DefaultValue = 60)] // MQL5:6184 Symbol readiness / funnel table period, minutes
            public int InpACReadinessMin { get; set; }

            #endregion

            #region "=== AC rebuilt strategy routes ===" (7 params)
            [Parameter("InpACRebuiltDetectors", Group = "=== AC rebuilt strategy routes ===", DefaultValue = true)] // MQL5:6186 BREAKOUT / CHOCH_REV / FVG_RETEST graded routes (false = legacy detectors)
            public bool InpACRebuiltDetectors { get; set; }

            [Parameter("InpACBrkSoftStruct", Group = "=== AC rebuilt strategy routes ===", DefaultValue = true)] // MQL5:6187 BREAKOUT: neutral structure is soft evidence (opposed structure stays a veto)
            public bool InpACBrkSoftStruct { get; set; }

            [Parameter("InpACBrkConfRoute", Group = "=== AC rebuilt strategy routes ===", DefaultValue = true)] // MQL5:6188 v4.55 [AWARE]: RENAMED+INVERTED - confirmation-first breakout route (false = fast route) 0% WR, >=15min 58.3% WR (true = v4.50 fast route)
            public bool InpACBrkConfRoute { get; set; }

            [Parameter("InpACBrkEarlyMin", Group = "=== AC rebuilt strategy routes ===", DefaultValue = 0.50)] // MQL5:6189 BREAKOUT: provisional (near-accepted) candidate evidence floor, 0..1
            public double InpACBrkEarlyMin { get; set; }

            [Parameter("InpACBrkFastDisp", Group = "=== AC rebuilt strategy routes ===", DefaultValue = 1.6)] // MQL5:6190 BREAKOUT fast route: min displacement strength (ATR)
            public double InpACBrkFastDisp { get; set; }

            [Parameter("InpACBrkFastExtATR", Group = "=== AC rebuilt strategy routes ===", DefaultValue = 0.9)] // MQL5:6191 BREAKOUT fast route: max extension beyond the break (ATR)
            public double InpACBrkFastExtATR { get; set; }

            [Parameter("InpACBrkMaxExtATR", Group = "=== AC rebuilt strategy routes ===", DefaultValue = 1.6)] // MQL5:6192 BREAKOUT: extension above which evidence is penalised (ATR)
            public double InpACBrkMaxExtATR { get; set; }

            #endregion

            #region "=== BREAKOUT rebuild (v4.52) ===" (17 params)
            [Parameter("InpHourMaskV68", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = "")] // MQL5:6194 v4.68 [V68-2]: RENAMED (default changed - cache-proof). v4.67-run autopsy: hours 11/16/18 = 23 trades 30.4% WR -$12.29 at entry-hour (11:00 1W/7L, 16:00 3W/7L -$8.04 - the 15:28-16:05 newsWin covers only the first 5 min of that hour, 18:00 2W/4L) while 15/17/19 stayed positive (+5.17/-0.74/+8.59) and stay OPEN; hour 08 stays unmasked (v4.63: 69% WR). Hard block unchanged via InpHourHardV63 (off = exact v4.62 soft channel)
            public string InpHourMaskV68 { get; set; }

            [Parameter("InpBrkHourLearn", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = false)] // MQL5:6195 v5.00 [U-2]: RETIRED - 6 closes of one morning is not evidence; the structural P4 book (volume+range) governs hours
            public bool InpBrkHourLearn { get; set; }

            [Parameter("InpHourLearnMinS", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 4)] // MQL5:6196 v4.55 [AWARE]: RENAMED+4 - learner engages 2x earlier (was 8; 4-8 samples starved it)
            public int InpHourLearnMinS { get; set; }

            [Parameter("InpBrkHourLearnR", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = -0.15)] // MQL5:6197 v4.52 [B4]: learned mean realized R below which an hour is de-sized
            public double InpBrkHourLearnR { get; set; }

            [Parameter("InpBrkRVOLMin", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 1.3)] // MQL5:6198 v4.52 [B1]: min break-bar tick-volume RVOL vs prior-tape median (0 = off)
            public double InpBrkRVOLMin { get; set; }

            [Parameter("InpBrkRVOLBars", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 20)] // MQL5:6199 v4.52 [B1]: RVOL baseline window, M1 bars (>= 5)
            public int InpBrkRVOLBars { get; set; }

            [Parameter("InpBrkCompRatioMax", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 1.15)] // MQL5:6200 v4.52 [B2]: veto when ATR(6)/ATR(50) exceeds this - already-expanded tape (0 = off)
            public double InpBrkCompRatioMax { get; set; }

            [Parameter("InpBrkSLFloorATR", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 2.0)] // MQL5:6201 v4.52 [B5]: BREAKOUT SL floor x ATR - noise-band stop, risk unchanged (0 = global floor only)
            public double InpBrkSLFloorATR { get; set; }

            [Parameter("InpStallScrMinV60", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 10)] // MQL5:6202 v4.60 [X1]: RENAMED cache-proof (the v4.59 run re-loaded 6 from a stale .set). v4.52's evidence window: 6 min cut into the 5-15min cohort that still wins 34%
            public int InpStallScrMinV60 { get; set; }

            [Parameter("InpBrkStallMaxR", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 0.20)] // MQL5:6203 v4.52 [B3]: MFE below this R counts as never-worked
            public double InpBrkStallMaxR { get; set; }

            [Parameter("InpBrkStallFavV60", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 0.15)] // MQL5:6204 v4.60 [X1]: RENAMED cache-proof (stale .set re-loaded 0.10). Still-flat band widened (0.10 scratched at up to -0.75R)
            public double InpBrkStallFavV60 { get; set; }

            [Parameter("InpBrkBreakerN", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 3)] // MQL5:6205 v4.52 [B6]: consecutive BREAKOUT losses per symbol before suspension (0 = off)
            public int InpBrkBreakerN { get; set; }

            [Parameter("InpBrkBreakerMin", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 120)] // MQL5:6206 v4.52 [B6]: breaker suspension cooldown, minutes
            public int InpBrkBreakerMin { get; set; }

            [Parameter("InpACChochEarlyMin", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 0.55)] // MQL5:6207 CHOCH_REV: early-route progressive reversal score floor, 0..1
            public double InpACChochEarlyMin { get; set; }

            [Parameter("InpACFVGSoft", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = true)] // MQL5:6208 FVG_RETEST: moderate zones become a slow (confirm-on-touch) route
            public bool InpACFVGSoft { get; set; }

            [Parameter("InpACFVGSoftBand", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 0.10)] // MQL5:6209 FVG: quality band below the floor treated as moderate
            public double InpACFVGSoftBand { get; set; }

            [Parameter("InpACFVGSoftReact", Group = "=== BREAKOUT rebuild (v4.52) ===", DefaultValue = 12.0)] // MQL5:6210 FVG: reaction-score band below the minimum treated as moderate
            public double InpACFVGSoftReact { get; set; }

            #endregion

            #region "=== AC edge book (TP1-reach learning) ===" (8 params)
            [Parameter("InpACEdge", Group = "=== AC edge book (TP1-reach learning) ===", DefaultValue = true)] // MQL5:6212 Hierarchical TP1-reach / expectancy book (size trim + route advice)
            public bool InpACEdge { get; set; }

            [Parameter("InpACTP1Ref", Group = "=== AC edge book (TP1-reach learning) ===", DefaultValue = 0.30)] // MQL5:6213 Reference TP1 reach rate (prior and trim reference)
            public double InpACTP1Ref { get; set; }

            [Parameter("InpACEdgeSizeFloor", Group = "=== AC edge book (TP1-reach learning) ===", DefaultValue = 0.55)] // MQL5:6214 Smallest edge-book size multiplier (never above 1.0)
            public double InpACEdgeSizeFloor { get; set; }

            [Parameter("InpACShrinkK", Group = "=== AC edge book (TP1-reach learning) ===", DefaultValue = 10.0)] // MQL5:6215 Shrinkage strength toward the parent level
            public double InpACShrinkK { get; set; }

            [Parameter("InpACConfN", Group = "=== AC edge book (TP1-reach learning) ===", DefaultValue = 12.0)] // MQL5:6216 Evidence needed for full confidence
            public double InpACConfN { get; set; }

            [Parameter("InpACEdgeHalfLifeH", Group = "=== AC edge book (TP1-reach learning) ===", DefaultValue = 96.0)] // MQL5:6217 Evidence half-life, hours
            public double InpACEdgeHalfLifeH { get; set; }

            [Parameter("InpACExploreP", Group = "=== AC edge book (TP1-reach learning) ===", DefaultValue = 0.25)] // MQL5:6218 Share of eligible setups that explore an under-sampled route
            public double InpACExploreP { get; set; }

            [Parameter("InpACExecQuality", Group = "=== AC edge book (TP1-reach learning) ===", DefaultValue = true)] // MQL5:6219 Trim size when measured slippage / latency deteriorate
            public bool InpACExecQuality { get; set; }

            #endregion

            #region "=== AC forensics / persistence ===" (5 params)
            [Parameter("InpACForensics", Group = "=== AC forensics / persistence ===", DefaultValue = true)] // MQL5:6221 Per-position forensic record + rapid-loss classification
            public bool InpACForensics { get; set; }

            [Parameter("InpACRapidSec", Group = "=== AC forensics / persistence ===", DefaultValue = 120)] // MQL5:6222 Rapid loss = loser closed within this many seconds
            public int InpACRapidSec { get; set; }

            [Parameter("InpACPersist", Group = "=== AC forensics / persistence ===", DefaultValue = true)] // MQL5:6223 Persist the edge book (live)
            public bool InpACPersist { get; set; }

            [Parameter("InpACPersistTester", Group = "=== AC forensics / persistence ===", DefaultValue = false)] // MQL5:6224 Also persist inside the Strategy Tester (off keeps A/B runs clean)
            public bool InpACPersistTester { get; set; }

            [Parameter("InpACLog", Group = "=== AC forensics / persistence ===", DefaultValue = true)] // MQL5:6225 Write ELS3_forensics_v1.csv
            public bool InpACLog { get; set; }

            #endregion

            #region "=== v4.47 rebuild: route + exit A/B switches ===" (4 params)
            [Parameter("InpTrailAdaptEnable", Group = "=== v4.47 rebuild: route + exit A/B switches ===", DefaultValue = true)] // MQL5:6228 Adaptive MFE trail tightening (false = fixed InpTrailATRBase baseline)
            public bool InpTrailAdaptEnable { get; set; }

            [Parameter("InpFVGSplitRev", Group = "=== v4.47 rebuild: route + exit A/B switches ===", DefaultValue = true)] // MQL5:6229 Reversal-kind FVGs route to CHOCH_REV only (false = v4.46 mix)
            public bool InpFVGSplitRev { get; set; }

            [Parameter("InpACFVGFirstTouch", Group = "=== v4.47 rebuild: route + exit A/B switches ===", DefaultValue = true)] // MQL5:6230 FVG first-touch route on fresh high-quality zones
            public bool InpACFVGFirstTouch { get; set; }

            [Parameter("InpACFVGFTMinQ", Group = "=== v4.47 rebuild: route + exit A/B switches ===", DefaultValue = 0.70)] // MQL5:6231 First-touch route minimum zone quality
            public double InpACFVGFTMinQ { get; set; }

            #endregion

            #region "=== AWARE open-funnel (v4.55/v4.56) ===" (22 params)
            [Parameter("InpAffordEnable", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6235 Equity affordability guard (open-risk budget)
            public bool InpAffordEnable { get; set; }

            [Parameter("InpAffordEqPct", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 2.0)] // MQL5:6236 Open-risk budget, % of base
            public double InpAffordEqPct { get; set; }

            [Parameter("InpAffordScaleDown", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6237 v4.56 [P1.4]: scale lots to fit the budget instead of rejecting
            public bool InpAffordScaleDown { get; set; }

            [Parameter("InpAffordSoftX", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 1.5)] // MQL5:6238 v4.56 [P1.4]: high-score trades may spend up to x budget
            public double InpAffordSoftX { get; set; }

            [Parameter("InpAffordHiScore", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 68.0)] // MQL5:6239 v4.56 [P1.4]: score that unlocks the soft budget path
            public double InpAffordHiScore { get; set; }

            [Parameter("InpRRReliefEnable", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6240 RR relief: high-score near-floor trades pass at reduced size
            public bool InpRRReliefEnable { get; set; }

            [Parameter("InpRRReliefScore", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 64.0)] // MQL5:6241 Score needed for relief
            public double InpRRReliefScore { get; set; }

            [Parameter("InpRRReliefBand", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 0.85)] // MQL5:6242 rr >= band x floor qualifies for relief
            public double InpRRReliefBand { get; set; }

            [Parameter("InpRRReliefSizeX", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 0.75)] // MQL5:6243 Size multiplier on relief trades
            public double InpRRReliefSizeX { get; set; }

            [Parameter("InpHourSoftEnable", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6244 Masked hours size-down instead of hard block
            public bool InpHourSoftEnable { get; set; }

            [Parameter("InpHourSoftSizeX", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 0.6)] // MQL5:6245 Size multiplier in masked hours
            public double InpHourSoftSizeX { get; set; }

            [Parameter("InpHourLearnAll", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6246 Learned hour governor covers ALL archetypes (not just BREAKOUT)
            public bool InpHourLearnAll { get; set; }

            [Parameter("InpHourBlockScope", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6247 Hour mask covers ALL archetypes (false = BREAKOUT-only, v4.52)
            public bool InpHourBlockScope { get; set; }

            [Parameter("InpConsecGradEnable", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6248 Graduated consecutive-loss sizing (size, not pause)
            public bool InpConsecGradEnable { get; set; }

            [Parameter("InpConsecL1V60", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 3)] // MQL5:6249 L1 after N consecutive losses (v4.60 [X1]: RENAMED cache-proof; stale .set re-loaded 2. v4.59: 2 punished normal 44%-WR variance)
            public int InpConsecL1V60 { get; set; }

            [Parameter("InpConsecL1SizeX", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 0.5)] // MQL5:6250 L1 size multiplier
            public double InpConsecL1SizeX { get; set; }

            [Parameter("InpConsecL2V60", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 5)] // MQL5:6251 L2 after N consecutive losses (v4.60 [X1]: RENAMED cache-proof; stale .set re-loaded 3. v4.59: 3 fired 145x in one week)
            public int InpConsecL2V60 { get; set; }

            [Parameter("InpConsecL2SizeX", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 0.25)] // MQL5:6252 L2 size multiplier
            public double InpConsecL2SizeX { get; set; }

            [Parameter("InpConsecWinRelease", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6253 A win resets the graduated sizing immediately
            public bool InpConsecWinRelease { get; set; }

            [Parameter("InpConsecDecayEnable", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = true)] // MQL5:6254 v4.58 [R2]: streak levels decay with time (anti death-spiral)
            public bool InpConsecDecayEnable { get; set; }

            [Parameter("InpConsecDecayMin", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 240)] // MQL5:6255 Minutes without a new loss to decay one streak level
            public int InpConsecDecayMin { get; set; }

            [Parameter("InpBrkLevelMatchATR", Group = "=== AWARE open-funnel (v4.55/v4.56) ===", DefaultValue = 0.35)] // MQL5:6256 Breakout level-match tolerance (pool/zone attribution)
            public double InpBrkLevelMatchATR { get; set; }

            #endregion

            #region "=== v4.59 evidence gates (20261026.log autopsy) ===" (6 params)
            [Parameter("InpHourSoftScoreFloor", Group = "=== v4.59 evidence gates (20261026.log autopsy) ===", DefaultValue = 75.0)] // MQL5:6258 [F1] masked-hour entries need this pre-adj score (0 = off, v4.58)
            public double InpHourSoftScoreFloor { get; set; }

            [Parameter("InpHourLossLockMin", Group = "=== v4.59 evidence gates (20261026.log autopsy) ===", DefaultValue = 240)] // MQL5:6259 [F1] after a masked-hour LOSS the symbol's masked-hour entries lock, min (0 = off)
            public int InpHourLossLockMin { get; set; }

            [Parameter("InpFloorMaxRiskPct", Group = "=== v4.59 evidence gates (20261026.log autopsy) ===", DefaultValue = 0.40)] // MQL5:6260 [F2] min-lot floor cap: max min-lot risk, % of balance (0 = off, v4.58)
            public double InpFloorMaxRiskPct { get; set; }

            [Parameter("InpMarginParoleN", Group = "=== v4.59 evidence gates (20261026.log autopsy) ===", DefaultValue = 5)] // MQL5:6261 [F3] consecutive plan REJ_MARGIN before per-symbol parole (0 = off)
            public int InpMarginParoleN { get; set; }

            [Parameter("InpMarginParoleMin", Group = "=== v4.59 evidence gates (20261026.log autopsy) ===", DefaultValue = 60)] // MQL5:6262 [F3] parole length, minutes
            public int InpMarginParoleMin { get; set; }

            [Parameter("InpScratchLossMaxR", Group = "=== v4.59 evidence gates (20261026.log autopsy) ===", DefaultValue = 0.35)] // MQL5:6263 [F5] stall scratch only above this R; at/below it the stop owns the trade (<=0 = off)
            public double InpScratchLossMaxR { get; set; }

            #endregion

            #region "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===" (8 params)
            [Parameter("InpEELateMode", Group = "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===", DefaultValue = 1)] // MQL5:6266 [X2] 0 = legacy LATE kill; 1 = LIGHT: hold-expired confirmations FIRE at chase-priced size
            public int InpEELateMode { get; set; }

            [Parameter("InpEELateSizeFloorX", Group = "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===", DefaultValue = 0.55)] // MQL5:6267 [X2] LIGHT-fire size floor (the chase price already ate part of the edge)
            public double InpEELateSizeFloorX { get; set; }

            [Parameter("InpIdxSessGate", Group = "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===", DefaultValue = true)] // MQL5:6268 [X4] index cash-session gate (US30/NAS100 dead-tape bleed: -7.44 of the -6.20 book)
            public bool InpIdxSessGate { get; set; }

            [Parameter("InpIdxSessMode", Group = "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===", DefaultValue = 2)] // MQL5:6269 [X4] 0 = off, 1 = score-conditioned like masked hours (score>=75), 2 = skip outside the session
            public int InpIdxSessMode { get; set; }

            [Parameter("InpIdxSessStartH", Group = "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===", DefaultValue = 15.5)] // MQL5:6270 [X4] session start, hour-of-day server time (US pre-market 15:30)
            public double InpIdxSessStartH { get; set; }

            [Parameter("InpIdxSessEndH", Group = "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===", DefaultValue = 24.0)] // MQL5:6271 [X4] session end, hour-of-day server time (through the US close + after-hours)
            public double InpIdxSessEndH { get; set; }

            [Parameter("InpFloorTierVeto", Group = "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===", DefaultValue = true)] // MQL5:6272 [X5] the min-lot floor never rescues WATCH-tier CHOCH_REV (17% WR / -3.03 cohort)
            public bool InpFloorTierVeto { get; set; }

            [Parameter("InpProfileAudit", Group = "=== v4.62 light-speed unblocked + dead-hour mask (v4.61 feature set) ===", DefaultValue = true)] // MQL5:6273 [X6] OnInit: print every runtime-vs-compiled-default mismatch BY NAME
            public bool InpProfileAudit { get; set; }

            #endregion

            #region "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===" (12 params)
            [Parameter("InpHourHardV63", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = true)] // MQL5:6276 v4.63 [W1]: masked hours HARD-block (keepers 29%/41.7% WR lost both runs); false = v4.62 soft channel
            public bool InpHourHardV63 { get; set; }

            [Parameter("InpAVSEnable", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = true)] // MQL5:6277 v4.63 [W2]: adverse-velocity scratch - cut never-worked deep-adverse trades inside the first minutes
            public bool InpAVSEnable { get; set; }

            [Parameter("InpAVSMaxAgeMin", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = 2)] // MQL5:6278 v4.63 [W2]: AVS age bound, minutes
            public int InpAVSMaxAgeMin { get; set; }

            [Parameter("InpAVSTriggerR", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = 0.60)] // MQL5:6279 v4.63 [W2]: AVS adverse trigger (current R at or below -this)
            public double InpAVSTriggerR { get; set; }

            [Parameter("InpAVSMaxMFER", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = 0.05)] // MQL5:6280 v4.63 [W2]: AVS only if the trade NEVER worked (MFE stayed below this R)
            public double InpAVSMaxMFER { get; set; }

            [Parameter("InpFloorMetalEnable", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = true)] // MQL5:6281 v4.63 [W3]: metals min-lot floor at the raised cap (XAU unlock)
            public bool InpFloorMetalEnable { get; set; }

            [Parameter("InpFloorCapMetalX", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = 2.5)] // MQL5:6282 v4.63 [W3]: metals cap multiplier (0.40% x 2.5 = 1.00% of balance)
            public double InpFloorCapMetalX { get; set; }

            [Parameter("InpFloorTradesPerDayV68", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = 5)] // MQL5:6283 v4.68 [V68-3a]: RENAMED (default 3 -> 5, cache-proof). The v4.67 tape: XAU floor trades were the book's BEST cohort (12 fills, 58% WR, +$28.67 = 76% of the week's net) and the 3/day budget saturated EVERY day with 144 further plans blocked. Bounded by the 1.0%-of-balance cap + InpFloorConsecMaxV64 clean-book rule. 0 = uncapped (not recommended)
            public int InpFloorTradesPerDayV68 { get; set; }

            [Parameter("InpNewSymProbEnable", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = true)] // MQL5:6284 v4.63 [W4]: satellite symbols trade half size until their own book earns trust
            public bool InpNewSymProbEnable { get; set; }

            [Parameter("InpNewSymProbN", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = 6)] // MQL5:6285 v4.63 [W4]: probation sample size (closed trades)
            public int InpNewSymProbN { get; set; }

            [Parameter("InpNewSymProbX", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = 0.50)] // MQL5:6286 v4.63 [W4]: probation size multiplier
            public double InpNewSymProbX { get; set; }

            [Parameter("InpNewSymProbCoolMin", Group = "=== v4.63 win-rate + trust gates (20261027.log v4.62-run autopsy) ===", DefaultValue = 1440)] // MQL5:6287 v4.63 [W4]: failed-probation cooldown, minutes (then a fresh half-size probe)
            public int InpNewSymProbCoolMin { get; set; }

            #endregion

            #region "=== v4.64 win-rate + volume completion (20261027.log v4.63-run autopsy) ===" (4 params)
            [Parameter("InpNewSymFailRV64", Group = "=== v4.64 win-rate + volume completion (20261027.log v4.63-run autopsy) ===", DefaultValue = 3.0)] // MQL5:6290 v4.64 [V64-1]: probation EARLY-FAIL floor in R - GBPJPY sat at -3.65R by close 4/6 (0/5, -4.27R finish, verdict never arrived) while EURUSD's worst dip was -2.49R before recovering to graduate: 3.0R catches the deep bleeder with 1.16R of daylight and spares every recoverer in the data. 0 = off
            public double InpNewSymFailRV64 { get; set; }

            [Parameter("InpFloorConsecMaxV64", Group = "=== v4.64 win-rate + volume completion (20261027.log v4.63-run autopsy) ===", DefaultValue = 2)] // MQL5:6291 v4.64 [V64-2]: no metal floor trades while the portfolio sits on >= this consecutive-loss streak (the run's worst trade, -2.93, fired at streak 2). -1 = off
            public int InpFloorConsecMaxV64 { get; set; }

            [Parameter("InpSweepBandV64", Group = "=== v4.64 win-rate + volume completion (20261027.log v4.63-run autopsy) ===", DefaultValue = 0.0)] // MQL5:6292 v4.64 [V64-3]: SWEEP_REV band floor multiplier (0.75 x 1.80 = 1.35 RR) for score>=InpRRReliefScore sweeps - the archetype ran 75% WR / PF 2.45 while 296 evaluations died below the nominal floor. 0 = off
            public double InpSweepBandV64 { get; set; }

            [Parameter("InpSweepBandSizeXV64", Group = "=== v4.64 win-rate + volume completion (20261027.log v4.63-run autopsy) ===", DefaultValue = 0.70)] // MQL5:6293 v4.64 [V64-3]: size multiplier on sweep-band admissions (price of the wider band)
            public double InpSweepBandSizeXV64 { get; set; }

            #endregion

            #region "=== v4.65 proportionate trust + noise-aware exits (20261027.log v4.64-run autopsy) ===" (3 params)
            [Parameter("InpNewSymVerdictFailRV65", Group = "=== v4.65 proportionate trust + noise-aware exits (20261027.log v4.64-run autopsy) ===", DefaultValue = 1.5)] // MQL5:6296 v4.65 [W2]: the n=6 verdict FAILS only at netR <= -1.5R (real failure). v4.64 failed ANY negative book: USDJPY's -0.88R noise book (2W/4L) bought a 1440-min lockout. Books in (-1.5, 0) EXTEND instead
            public double InpNewSymVerdictFailRV65 { get; set; }

            [Parameter("InpNewSymMaxExtV65", Group = "=== v4.65 proportionate trust + noise-aware exits (20261027.log v4.64-run autopsy) ===", DefaultValue = 2)] // MQL5:6297 v4.65 [W2]: max probation EXTENSIONS of +InpNewSymProbN closes at 0.50x for noise-band books (verdict re-checked at 12 and 18 closes; exhausted -> verdict fail). 0 = no extensions. Legacy v4.64 verdict = 0 + CoolVerdict 1440
            public int InpNewSymMaxExtV65 { get; set; }

            [Parameter("InpNewSymCoolVerdictV65", Group = "=== v4.65 proportionate trust + noise-aware exits (20261027.log v4.64-run autopsy) ===", DefaultValue = 360)] // MQL5:6298 v4.65 [W2]: verdict-fail cooldown (weak evidence, re-probe same day possible). Deep early-fail (-InpNewSymFailRV64) keeps the 1440-min InpNewSymProbCoolMin lockout
            public int InpNewSymCoolVerdictV65 { get; set; }

            #endregion

            #region "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===" (18 params)
            [Parameter("InpBurstEnableV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = true)] // MQL5:6301 v4.66 [V66-1]: portfolio loss-burst circuit breaker - N losses inside the window pause ALL new entries for the cool (the Day-3 chains were 3 losses in 71 min and 5 in 46 min)
            public bool InpBurstEnableV66 { get; set; }

            [Parameter("InpBurstLossN", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 3)] // MQL5:6302 v4.66 [V66-1]: CONSECUTIVE losses (no intervening win) inside the window that trip the breaker
            public int InpBurstLossN { get; set; }

            [Parameter("InpBurstWindowMin", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 60)] // MQL5:6303 v4.66 [V66-1]: burst window, minutes
            public int InpBurstWindowMin { get; set; }

            [Parameter("InpBurstCoolMin", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 120)] // MQL5:6304 v4.66 [V66-1]: entry pause after a burst, minutes
            public int InpBurstCoolMin { get; set; }

            [Parameter("InpSymBurstEnableV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = true)] // MQL5:6305 v4.66 [V66-2]: same-symbol rapid-loss cooldown, cross-archetype (GBPUSD IFVG loss 11:19 then CHOCH loss 11:30 on Day-3; EURUSD 08:05 then 08:09 on Day-1)
            public bool InpSymBurstEnableV66 { get; set; }

            [Parameter("InpSymBurstN", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 2)] // MQL5:6306 v4.66 [V66-2]: same-symbol losses inside the window that trip the cooldown
            public int InpSymBurstN { get; set; }

            [Parameter("InpSymBurstWinMin", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 45)] // MQL5:6307 v4.66 [V66-2]: window, minutes
            public int InpSymBurstWinMin { get; set; }

            [Parameter("InpSymBurstCoolMin", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 60)] // MQL5:6308 v4.66 [V66-2]: symbol cooldown, minutes
            public int InpSymBurstCoolMin { get; set; }

            [Parameter("InpHiBandEnableV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = false)] // MQL5:6309 v4.67 [V67-3]: DEFAULT OFF - the 20261027.log live verdict: every sub-floor RR close (band+relief cohorts) lost, 0/4 at -2.20, while the full-RR book carried the day (Rsum +0.70); 30 armed admissions produced ~1-4 fills, so the band added no meaningful volume and diluted WR. Switch stays for opt-in study; v4.65 full-RR admission is the shipped behavior
            public bool InpHiBandEnableV66 { get; set; }

            [Parameter("InpHiBandScoreV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 68.0)] // MQL5:6310 v4.66 [V66-3]: band score floor (default aligned under the 64-relief + tier-A evidence)
            public double InpHiBandScoreV66 { get; set; }

            [Parameter("InpHiBandRRV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 0.0)] // MQL5:6311 v4.66 [V66-3]: band RR floor multiplier (x InpMinRRFloor; 0.75 x 1.80 = 1.35)
            public double InpHiBandRRV66 { get; set; }

            [Parameter("InpHiBandSizeXV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 0.70)] // MQL5:6312 v4.66 [V66-3]: band size multiplier (the price of the wider band)
            public double InpHiBandSizeXV66 { get; set; }

            [Parameter("InpIFVGReentryCoolV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 15)] // MQL5:6313 v4.66 [V66-4]: RENAMED InpIFVGReentryCoolMin (cache-proof, 30 -> 15): still blocks the 27-min same-tape clusters while the v4.65 GBPUSD miss (loss closed 12:05:37, next candidate died 12:35:01 - 36s before expiry) fills
            public int InpIFVGReentryCoolV66 { get; set; }

            [Parameter("InpIdxHalfV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = "US30")] // MQL5:6314 v4.66 [V66-6]: index symbols listed here trade at InpIdxHalfXV66 until they re-earn trust (US30 0/2 -2.20 at full size); empty = off
            public string InpIdxHalfV66 { get; set; }

            [Parameter("InpIdxHalfXV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = 0.50)] // MQL5:6315 v4.66 [V66-6]: listed-index size multiplier
            public double InpIdxHalfXV66 { get; set; }

            [Parameter("InpNewsWinEnableV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = true)] // MQL5:6316 v4.66 [V66-7]: block NEW entries inside the NY-open whipsaw windows (5 losses -3.2R landed at 15:44-15:58 across 3 days; the 15:24/15:45 SWEEP wins sat outside/before)
            public bool InpNewsWinEnableV66 { get; set; }

            [Parameter("InpNewsWinV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = "15:28-16:05")] // MQL5:6317 v4.66 [V66-7]: server-time windows, comma-separated "HH:MM-HH:MM" (wrap-around supported)
            public string InpNewsWinV66 { get; set; }

            [Parameter("InpDayLossCapRV66", Group = "=== v4.66 chain-breaker + throughput DNA (20261027.log v4.65-run autopsy) ===", DefaultValue = -4.0)] // MQL5:6318 v4.66 [V66-8]: day cumulative R at/below which new entries halt until the next day (Day-3 trough -5.48R; days 1/2/4 never came near). 0 = off
            public double InpDayLossCapRV66 { get; set; }

            #endregion

            #region "=== v4.68 dead-pair reallocation + XAU unthrottle + per-symbol day cap (20261027.log v4.67-run autopsy) ===" (3 params)
            [Parameter("InpSymRRFloorV68", Group = "=== v4.68 dead-pair reallocation + XAU unthrottle + per-symbol day cap (20261027.log v4.67-run autopsy) ===", DefaultValue = "")] // MQL5:6321 v4.68 [V68-1b]: per-symbol RR floor overrides "SYM=RR,SYM=RR" (e.g. "AUDUSDm=1.55"). EMPTY = the global InpMinRRFloor everywhere = exactly v4.67 admission. Parsed at init and journalled per symbol; the override prices preflight check 7, ValidateCandidate check 7, BuildTradePlan PASS A/B and the relief/sweep/hiBand band + size channels. Honest default: sub-floor cohorts measured so far are MIXED (hiBand 0/4 -2.20; relief band 3W/4L +3.35) - tune a starved-but-winning pair here WITHOUT touching the global floor
            public string InpSymRRFloorV68 { get; set; }

            [Parameter("InpFloorTolMetalXV68", Group = "=== v4.68 dead-pair reallocation + XAU unthrottle + per-symbol day cap (20261027.log v4.67-run autopsy) ===", DefaultValue = 1.5)] // MQL5:6322 v4.68 [V68-3b]: metals-only min-lot affordability multiplier (x InpMinLotRiskTolX: 1.5 x 2.0 = 3.0x effective for METALS; FX/indices keep 2.0x exactly). Unthrottles XAU min-lot plans the discounted ladder priced out (70 REJ_MARGIN + 9 paroles = 480 blackout min, 118 plans skipped on the v4.67 tape, incl. a score=99 signal). Still bounded by the absolute 1.0%-of-balance floor cap + the daily budget + the clean-book rule. 1.0 = v4.67 behavior
            public double InpFloorTolMetalXV68 { get; set; }

            [Parameter("InpSymDayLossCapRV68", Group = "=== v4.68 dead-pair reallocation + XAU unthrottle + per-symbol day cap (20261027.log v4.67-run autopsy) ===", DefaultValue = -1.5)] // MQL5:6323 v4.68 [V68-4]: per-symbol daily cumulative R at/below which THAT symbol halts new entries until the next
            public double InpSymDayLossCapRV68 { get; set; }

            #endregion

            #region "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===" (21 params)
            [Parameter("InpV83ParoleMaxMin", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 90)] // MQL5:6325 v4.83: score-parole hard cap, minutes - a flat book cannot stay paroled forever (RC-2 flat-72 inversion; 0 = off = exact v4.74/v4.82 parole)
            public int InpV83ParoleMaxMin { get; set; }

            [Parameter("InpCEGEnable", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = true)] // MQL5:6326 v4.90 [CEG]: adaptive per-(symbol x archetype) governor (false = NO cell governance; the AEG is gone)
            public bool InpCEGEnable { get; set; }

            [Parameter("InpCEGMinN", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 5)] // MQL5:6327 v4.90: fleets before an evidence quarantine can trigger
            public int InpCEGMinN { get; set; }

            [Parameter("InpCEGQuarR", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = -0.40)] // MQL5:6328 v4.90: quarantine when shrunk cell expectancy <= this (fleet-R)
            public double InpCEGQuarR { get; set; }

            [Parameter("InpCEGProbR", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = -0.15)] // MQL5:6329 v4.90: probation when n>=3 and expectancy <= this
            public double InpCEGProbR { get; set; }

            [Parameter("InpCEGRunN", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 4)] // MQL5:6330 v4.90: consecutive cell fleet-losses (with E<=0) = quarantine
            public int InpCEGRunN { get; set; }

            [Parameter("InpCEGProbSizeX", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 0.60)] // MQL5:6331 v4.90: probation size multiplier (lone slice-0)
            public double InpCEGProbSizeX { get; set; }

            [Parameter("InpCEGShrinkK", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 4.0)] // MQL5:6332 v4.90: shrinkage toward the archetype's pooled expectancy
            public double InpCEGShrinkK { get; set; }

            [Parameter("InpCEGHalfLifeH", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 120.0)] // MQL5:6333 v4.90: evidence half-life, hours (120 = week-month edge rotation; the patch draft used 48)
            public double InpCEGHalfLifeH { get; set; }

            [Parameter("InpCEGQuarMaxH", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 36)] // MQL5:6334 v4.90: quarantine cap before forced parole, hours (never permanent)
            public int InpCEGQuarMaxH { get; set; }

            [Parameter("InpCEGShadowN", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 5)] // MQL5:6335 v4.90: shadow resolutions needed to earn parole
            public int InpCEGShadowN { get; set; }

            [Parameter("InpCEGShadowMeanR", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 0.15)] // MQL5:6336 v4.90: shadow mean R needed to earn parole
            public double InpCEGShadowMeanR { get; set; }

            [Parameter("InpCEGShadowWinCapR", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 1.30)] // MQL5:6337 v4.90: shadow wins are capped here (realistic fleet exit ladder)
            public double InpCEGShadowWinCapR { get; set; }

            [Parameter("InpCEGShadowTTLMin", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 90)] // MQL5:6338 v4.90: shadow timeout, minutes
            public int InpCEGShadowTTLMin { get; set; }

            [Parameter("InpCEGParoleFleets", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 2)] // MQL5:6339 v4.90: real probe fleets before the cell returns to LIVE
            public int InpCEGParoleFleets { get; set; }

            [Parameter("InpCEGParoleSizeX", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 0.60)] // MQL5:6340 v4.90: size for parole probes and portfolio-parole admissions
            public double InpCEGParoleSizeX { get; set; }

            [Parameter("InpCEGParoleMinE", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = -0.05)] // MQL5:6341 v4.90: portfolio-parole admits cells with shrunk E >= this
            public double InpCEGParoleMinE { get; set; }

            [Parameter("InpCEGParoleUnkScore", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = 60.0)] // MQL5:6342 v4.90: fallback score floor for cohorts with NO evidence at all
            public double InpCEGParoleUnkScore { get; set; }

            [Parameter("InpCEGSeedQuar", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = "")] // MQL5:6343 v4.90: cells that START in QUARANTINE (multi-run bleeder evidence - they still re-earn via shadow proof; matched on canon OR resolved-name prefix). v4.97: VA_REV is NOT seeded (new archetype starts LIVE per user instruction); add e.g. "XAUUSD:VA_REV" here to quarantine it on a symbol
            public string InpCEGSeedQuar { get; set; }

            [Parameter("InpCEGVerbose", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = true)] // MQL5:6344 v4.90: state-transition journal
            public bool InpCEGVerbose { get; set; }

            [Parameter("InpV87ParityB2X", Group = "=== v4.90 COHORT EDGE GOVERNOR (CEG) - see the CEG input block for parameters ===", DefaultValue = true)] // MQL5:6345 v4.87: the parity-B deep cut requires a 2nd qualifying pass (single adverse ticks no longer amputate)
            public bool InpV87ParityB2X { get; set; }

            #endregion

            #region "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===" (12 params)
            [Parameter("InpV88StreakGate", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = true)] // MQL5:6347 v4.88 [P1]: PORTFOLIO STREAK GATE - day netR <= -2R or >= 2 paused symbols stops NEW FLEETS portfolio-wide
            public bool InpV88StreakGate { get; set; }

            [Parameter("InpV88PortDayRMax", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = -2.0)] // MQL5:6348 v4.88 [P1]: portfolio day netR trigger, R (TRUE-day charge semantics)
            public double InpV88PortDayRMax { get; set; }

            [Parameter("InpV88PortPauseSymMin", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 2)] // MQL5:6349 v4.88 [P1]: paused-symbol count trigger (per-symbol consec pauses)
            public int InpV88PortPauseSymMin { get; set; }

            [Parameter("InpV88StreakGateMode", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 1)] // MQL5:6350 v4.88 [P1]: 1 = degrade new fleets to solo (default - supply preserved), 2 = block the entry entirely
            public int InpV88StreakGateMode { get; set; }

            [Parameter("InpV88SymConsecHalfN", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 2)] // MQL5:6351 v4.88 [P1]: halve the fleet when the symbol has this many consecutive losses
            public int InpV88SymConsecHalfN { get; set; }

            [Parameter("InpV88LatMaxSec", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 30)] // MQL5:6352 v4.88 [P3]: GLOBAL entry-latency guard - EE fires older than this are refused (0 = off; both top January losses were 61s/72s late chases)
            public int InpV88LatMaxSec { get; set; }

            [Parameter("InpV88HourWalkFwd", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = true)] // MQL5:6353 v4.88 [P4]: walk-forward hour book - supersedes the static October mask; derives per-symbol structural dead hours at init
            public bool InpV88HourWalkFwd { get; set; }

            [Parameter("InpV88HourWinDays", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 60)] // MQL5:6354 v4.88 [P4]: trailing derivation window, days
            public int InpV88HourWinDays { get; set; }

            [Parameter("InpV88HourDeadVolX", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 0.60)] // MQL5:6355 v4.88 [P4]: hour is DEAD when per-hour mean tick-volume < this x the symbol 24h median
            public double InpV88HourDeadVolX { get; set; }

            [Parameter("InpV88HourDeadRngX", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 0.60)] // MQL5:6356 v4.88 [P4]: ... AND per-hour mean M1 range < this x the median
            public double InpV88HourDeadRngX { get; set; }

            [Parameter("InpV88HourMinBars", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 500)] // MQL5:6357 v4.88 [P4]: minimum bars per hour for the verdict (data-quality floor)
            public int InpV88HourMinBars { get; set; }

            [Parameter("InpV88HourLearnN", Group = "=== v4.88 P1-P4 (Jan 09-19 autopsy: ELS3_v487_Backtest_Autopsy_Jan09-19) ===", DefaultValue = 6)] // MQL5:6358 v4.88 [P4]: in-run hard block - (symbol,hour) closes needed (hour 19 went 0/10 while 'protected')
            public int InpV88HourLearnN { get; set; }

            #endregion

            #region "=== v5.00 PLEB - PORTFOLIO LIVE-EXPECTANCY BREAKER (understanding build) ===" (7 params)
            [Parameter("InpV500PlebEnable", Group = "=== v5.00 PLEB - PORTFOLIO LIVE-EXPECTANCY BREAKER (understanding build) ===", DefaultValue = true)] // MQL5:6360 v5.00 [U-6]: rolling live-expectancy governance over the fleet-deduped CEG charge stream (false = exact v4.99 risk posture)
            public bool InpV500PlebEnable { get; set; }

            [Parameter("InpV500PlebN", Group = "=== v5.00 PLEB - PORTFOLIO LIVE-EXPECTANCY BREAKER (understanding build) ===", DefaultValue = 20)] // MQL5:6361 v5.00: charged fleets in the rolling window
            public int InpV500PlebN { get; set; }

            [Parameter("InpV500PlebHLFleet", Group = "=== v5.00 PLEB - PORTFOLIO LIVE-EXPECTANCY BREAKER (understanding build) ===", DefaultValue = 10.0)] // MQL5:6362 v5.00: decay half-life in charged fleets (~1 trading week)
            public double InpV500PlebHLFleet { get; set; }

            [Parameter("InpV500PlebDegradeR", Group = "=== v5.00 PLEB - PORTFOLIO LIVE-EXPECTANCY BREAKER (understanding build) ===", DefaultValue = -0.10)] // MQL5:6363 v5.00: window mean at/below this -> new fleets degrade to solo slice-0
            public double InpV500PlebDegradeR { get; set; }

            [Parameter("InpV500PlebBlockR", Group = "=== v5.00 PLEB - PORTFOLIO LIVE-EXPECTANCY BREAKER (understanding build) ===", DefaultValue = -0.25)] // MQL5:6364 v5.00: window mean at/below this -> new entries stand down (probe to re-arm)
            public double InpV500PlebBlockR { get; set; }

            [Parameter("InpV500PlebProbeX", Group = "=== v5.00 PLEB - PORTFOLIO LIVE-EXPECTANCY BREAKER (understanding build) ===", DefaultValue = 0.60)] // MQL5:6365 v5.00: probe fleet size while standing down (the CEG parole ratio)
            public double InpV500PlebProbeX { get; set; }

            [Parameter("InpV500PlebProbeMin", Group = "=== v5.00 PLEB - PORTFOLIO LIVE-EXPECTANCY BREAKER (understanding build) ===", DefaultValue = 240)] // MQL5:6366 v5.00: minutes between admitted probes while standing down (deadlock guard: a losing probe waits out the interval, the window never freezes)
            public int InpV500PlebProbeMin { get; set; }

            #endregion

            #region "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===" (20 params)
            [Parameter("InpV501AmsEnable", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = true)] // MQL5:6368 v5.01: master switch (false = exact v5.00 behaviour)
            public bool InpV501AmsEnable { get; set; }

            [Parameter("InpV501OodEnable", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = true)] // MQL5:6369 v5.01 [AMS-2]: out-of-distribution abstention per symbol (Mahalanobis on a 9-dim stationary feature vector)
            public bool InpV501OodEnable { get; set; }

            [Parameter("InpV501OodWarmBars", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 240)] // MQL5:6370 v5.01: M1 bars of self-measurement before the envelope can veto (4h; abstention before that = zero)
            public int InpV501OodWarmBars { get; set; }

            [Parameter("InpV501OodPct", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 97.5)] // MQL5:6371 v5.01: abstain when today's distance exceeds this percentile of the SYMBOL'S OWN distance history
            public double InpV501OodPct { get; set; }

            [Parameter("InpV501OodHoldMin", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 15)] // MQL5:6372 v5.01: minutes an OOD state suppresses new entries on that symbol (re-measured every bar)
            public int InpV501OodHoldMin { get; set; }

            [Parameter("InpV501CostEnable", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = true)] // MQL5:6373 v5.01 [AMS-3]: cost-truth minimum-edge veto (measured p90 slippage/spread, never a constant)
            public bool InpV501CostEnable { get; set; }

            [Parameter("InpV501CostSlipMinN", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 8)] // MQL5:6374 v5.01: measured fills before the slip-p90 veto arms (below: the AC EWMA floor only)
            public int InpV501CostSlipMinN { get; set; }

            [Parameter("InpV501CostMarginR", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 0.10)] // MQL5:6375 v5.01: net edge must clear 2x slip-p90 by this many R
            public double InpV501CostMarginR { get; set; }

            [Parameter("InpV501DriftEnable", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = true)] // MQL5:6376 v5.01 [AMS-4]: per-symbol drift monitor with automatic throttle
            public bool InpV501DriftEnable { get; set; }

            [Parameter("InpV501DriftWin", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 20)] // MQL5:6377 v5.01: charged fleets per drift window (two windows compared)
            public int InpV501DriftWin { get; set; }

            [Parameter("InpV501DriftGapR", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = -0.30)] // MQL5:6378 v5.01: recent-window mean minus prior-window mean at/below this -> THROTTLE
            public double InpV501DriftGapR { get; set; }

            [Parameter("InpV501DriftPsi", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 0.25)] // MQL5:6379 v5.01: PSI on the feature vector at/above this -> THROTTLE (0.1 = small shift, 0.25 = major)
            public double InpV501DriftPsi { get; set; }

            [Parameter("InpV501DriftThrottleX", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 0.50)] // MQL5:6380 v5.01: size multiplier while throttled
            public double InpV501DriftThrottleX { get; set; }

            [Parameter("InpV501AllocEnable", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = true)] // MQL5:6381 v5.01 [AMS-5]: bounded adaptive archetype allocator
            public bool InpV501AllocEnable { get; set; }

            [Parameter("InpV501AllocMinN", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 10)] // MQL5:6382 v5.01: charged fleets on an archetype before allocation may leave 1.0x
            public int InpV501AllocMinN { get; set; }

            [Parameter("InpV501AllocTau", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 0.35)] // MQL5:6383 v5.01: EW edge half-life in charged fleets (decays, adapts to regime not last trade)
            public double InpV501AllocTau { get; set; }

            [Parameter("InpV501AllocLo", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 0.25)] // MQL5:6384 v5.01: hard lower bound of the allocation multiplier
            public double InpV501AllocLo { get; set; }

            [Parameter("InpV501AllocHi", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 1.50)] // MQL5:6385 v5.01: hard upper bound of the allocation multiplier
            public double InpV501AllocHi { get; set; }

            [Parameter("InpV501AllocMaxChg", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = 0.25)] // MQL5:6386 v5.01: max multiplier change per 7 days (10080 min)
            public double InpV501AllocMaxChg { get; set; }

            [Parameter("InpV88HourLearnR", Group = "=== v5.01 AMS - ADAPTIVE MEASUREMENT SHIELD (understanding build, part 2) ===", DefaultValue = -0.25)] // MQL5:6387 v4.88 [P4]: in-run hard block - mean R at/below this closes the (symbol,hour) for the run day (the -4.0R portfolio day cap stays separate). The v4.67 bad days were symbol days: US30 Jan-08 0/4 -2.99R, USTEC -1.85R, GBPUSD Jan-06 -1.73R, EURUSD Jan-05/06 0/3 both; 7 trips on the tape, +$1.13 direct counterfactual, XAU NEVER tripped (all 4 days positive R). 0 = off
            public double InpV88HourLearnR { get; set; }

            #endregion

            #region "=== v4.99 SESSION DOCTRINE GATE (20261116 autopsy) ===" (4 params)
            [Parameter("InpV99SessionGate", Group = "=== v4.99 SESSION DOCTRINE GATE (20261116 autopsy) ===", DefaultValue = true)] // MQL5:6390 v4.99 [V99-1]: outcome-backed session gate - FX+metals 06:00-16:59, synthetics 06:00-23:59 (blocks the 00-05 rollover). Replaces the V88 volatility-median book as the GATE (the book stays as a sensor). Evidence: night book (21-05) PF 0.37 (-$32.37) vs day (06-20) PF 1.09; hour 17 -$12.27; SYN 00-05: 11 fleets -$10.30; replay blocks 29 fleets worth -$37.35
            public bool InpV99SessionGate { get; set; }

            [Parameter("InpV99FxOpenH", Group = "=== v4.99 SESSION DOCTRINE GATE (20261116 autopsy) ===", DefaultValue = 6)] // MQL5:6391 v4.99 [V99-1]: FX/metals session open hour (server time)
            public int InpV99FxOpenH { get; set; }

            [Parameter("InpV99FxCloseH", Group = "=== v4.99 SESSION DOCTRINE GATE (20261116 autopsy) ===", DefaultValue = 17)] // MQL5:6392 v4.99 [V99-1]: FX/metals session close hour (exclusive; 17 = last tradeable hour 16:59)
            public int InpV99FxCloseH { get; set; }

            [Parameter("InpV99SynCloseH", Group = "=== v4.99 SESSION DOCTRINE GATE (20261116 autopsy) ===", DefaultValue = 24)] // MQL5:6393 v4.99 [V99-1]: synthetics close hour (exclusive; 24 = trade 06:00-23:59, block 00-05 rollover)
            public int InpV99SynCloseH { get; set; }

            #endregion

            #region "=== Adaptive volume unlock (v4.56) ===" (14 params)
            [Parameter("InpFVGRShadowRoute", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = false)] // MQL5:6395 v5.00 [U-5]: RETIRED - trades under the same cost floor + CEG evidence as every archetype
            public bool InpFVGRShadowRoute { get; set; }

            [Parameter("InpFVGRShadowMinN", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 30)] // MQL5:6396 Min shadow resolutions before a graduation verdict
            public int InpFVGRShadowMinN { get; set; }

            [Parameter("InpFVGRShadowWR", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 50.0)] // MQL5:6397 Shadow win-rate needed to graduate (%)
            public double InpFVGRShadowWR { get; set; }

            [Parameter("InpFVGRShadowAvgR", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 0.10)] // MQL5:6398 Shadow avg R needed to graduate
            public double InpFVGRShadowAvgR { get; set; }

            [Parameter("InpFVGRGradSizeX", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 0.5)] // MQL5:6399 Size while graduated-live (full size at WR >= 55%)
            public double InpFVGRGradSizeX { get; set; }

            [Parameter("InpFVGRShadowTTLMin", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 90)] // MQL5:6400 Shadow resolution timeout (minutes)
            public int InpFVGRShadowTTLMin { get; set; }

            [Parameter("InpChochPlainSizeX", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 0.5)] // MQL5:6401 v4.56 [P2.2]: context-free CHOCH_REV size (with sweep/pool/disp = full)
            public double InpChochPlainSizeX { get; set; }

            [Parameter("InpHourLadderX1", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 0.5)] // MQL5:6402 v4.56 [P2.3]: learned-hour size at meanR <= ladder R1
            public double InpHourLadderX1 { get; set; }

            [Parameter("InpHourLadderR1", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = -0.15)] // MQL5:6403 Ladder rung 1 (learned mean R)
            public double InpHourLadderR1 { get; set; }

            [Parameter("InpHourLadderX2", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 0.35)] // MQL5:6404 Ladder rung 2 (deepest de-size)
            public double InpHourLadderX2 { get; set; }

            [Parameter("InpHourLadderR2", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = -0.40)] // MQL5:6405 Ladder rung 2 (learned mean R)
            public double InpHourLadderR2 { get; set; }

            [Parameter("InpHourLadderR3", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = -1.00)] // MQL5:6406 Toxic rung: zero-sized ONLY on deep proof
            public double InpHourLadderR3 { get; set; }

            [Parameter("InpHourLadderN3", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 8)] // MQL5:6407 Samples required before a hour may be zero-sized
            public int InpHourLadderN3 { get; set; }

            [Parameter("InpHourLadderMinN", Group = "=== Adaptive volume unlock (v4.56) ===", DefaultValue = 4)] // MQL5:6408 Min samples per (symbol,hour) for the ladder
            public int InpHourLadderMinN { get; set; }

            #endregion

            #region "=== Adaptive exits (v4.56) ===" (4 params)
            [Parameter("InpBEAdaptEnable", Group = "=== Adaptive exits (v4.56) ===", DefaultValue = true)] // MQL5:6411 v4.56 [P3]: BE-buffer learns from would-be-TP1 leaks
            public bool InpBEAdaptEnable { get; set; }

            [Parameter("InpBEWouldTP1R", Group = "=== Adaptive exits (v4.56) ===", DefaultValue = 1.2)] // MQL5:6412 Post-BE MFE (R) that counts as a leaked winner
            public double InpBEWouldTP1R { get; set; }

            [Parameter("InpBEBufMin", Group = "=== Adaptive exits (v4.56) ===", DefaultValue = 0.4)] // MQL5:6413 Adaptive BE buffer floor (ATR)
            public double InpBEBufMin { get; set; }

            [Parameter("InpBEBufMax", Group = "=== Adaptive exits (v4.56) ===", DefaultValue = 0.9)] // MQL5:6414 Adaptive BE buffer cap (ATR)
            public double InpBEBufMax { get; set; }

            #endregion

            #region "=== Break-Even v5.00: cost awareness (the supported upgrade) ===" (5 params)
            [Parameter("InpBESprMedMult", Group = "=== Break-Even v5.00: cost awareness (the supported upgrade) ===", DefaultValue = 1.60)] // MQL5:6417 Lock floor >= x session-median spread  <-- main v5 win
            public double InpBESprMedMult { get; set; }

            [Parameter("InpBESprP90Mult", Group = "=== Break-Even v5.00: cost awareness (the supported upgrade) ===", DefaultValue = 1.15)] // MQL5:6418 Lock floor >= x session-p90 spread (the breathing case)
            public double InpBESprP90Mult { get; set; }

            [Parameter("InpBESprSpikeX", Group = "=== Break-Even v5.00: cost awareness (the supported upgrade) ===", DefaultValue = 2.20)] // MQL5:6419 Live spread > this x median = spike: do not re-price
            public double InpBESprSpikeX { get; set; }

            [Parameter("InpBESprBlockArm", Group = "=== Break-Even v5.00: cost awareness (the supported upgrade) ===", DefaultValue = true)] // MQL5:6420 Refuse to arm the lock during a spread spike
            public bool InpBESprBlockArm { get; set; }

            [Parameter("InpBESprLookback", Group = "=== Break-Even v5.00: cost awareness (the supported upgrade) ===", DefaultValue = 96)] // MQL5:6421 Spread samples retained per symbol
            public int InpBESprLookback { get; set; }

            #endregion

            #region "=== Break-Even v5.00: staging by trade geometry ===" (6 params)
            [Parameter("InpBERegimeAware", Group = "=== Break-Even v5.00: staging by trade geometry ===", DefaultValue = true)] // MQL5:6423 Stage by the trade's own stop distance in ATR
            public bool InpBERegimeAware { get; set; }

            [Parameter("InpBEStage2LockR", Group = "=== Break-Even v5.00: staging by trade geometry ===", DefaultValue = 0.25)] // MQL5:6424 v5: stage-2 lock in R (mirrors InpBELockR; full legacy lock after InpBEStage2ArmR proof)
            public double InpBEStage2LockR { get; set; }

            [Parameter("InpBEScalpStopATR", Group = "=== Break-Even v5.00: staging by trade geometry ===", DefaultValue = 0.85)] // MQL5:6425 stop <= this x ATR  => SCALP staging
            public double InpBEScalpStopATR { get; set; }

            [Parameter("InpBRunnerStopATR", Group = "=== Break-Even v5.00: staging by trade geometry ===", DefaultValue = 1.70)] // MQL5:6426 stop >= this x ATR  => RUNNER staging
            public double InpBRunnerStopATR { get; set; }

            [Parameter("InpBERunnerArmX", Group = "=== Break-Even v5.00: staging by trade geometry ===", DefaultValue = 1.20)] // MQL5:6427 RUNNER: arm multiplier (slightly later)
            public double InpBERunnerArmX { get; set; }

            [Parameter("InpBEScalpArmX", Group = "=== Break-Even v5.00: staging by trade geometry ===", DefaultValue = 0.85)] // MQL5:6428 SCALP: arm multiplier (slightly earlier)
            public double InpBEScalpArmX { get; set; }

            #endregion

            #region "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===" (11 params)
            [Parameter("InpBEThrottleEnable", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = false)] // MQL5:6430 Bank the remainder when price gives back X% of the peak
            public bool InpBEThrottleEnable { get; set; }

            [Parameter("InpBEThrottleFrac", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = 0.35)] // MQL5:6431 ...this fraction of the peak
            public double InpBEThrottleFrac { get; set; }

            [Parameter("InpBEThrottleMinR", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = 0.45)] // MQL5:6432 ...but never a tighter guard than this in R
            public double InpBEThrottleMinR { get; set; }

            [Parameter("InpBEExtendEnable", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = false)] // MQL5:6433 Tighten when no NEW high for N bars after a peak
            public bool InpBEExtendEnable { get; set; }

            [Parameter("InpBEExtendBars", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = 4)] // MQL5:6434 ...N bars
            public int InpBEExtendBars { get; set; }

            [Parameter("InpBEExtendMinR", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = 1.00)] // MQL5:6435 ...only after this MFE
            public double InpBEExtendMinR { get; set; }

            [Parameter("InpBENoiseArmEnable", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = false)] // MQL5:6436 Arm via a noise-band rule instead of the R floor
            public bool InpBENoiseArmEnable { get; set; }

            [Parameter("InpBEArmZ", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = 1.25)] // MQL5:6437 ...Z x the measured excursion sigma
            public double InpBEArmZ { get; set; }

            [Parameter("InpBEMinSamples", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = 8)] // MQL5:6438 Fills before any per-symbol statistic is trusted
            public int InpBEMinSamples { get; set; }

            [Parameter("InpBEAdaptK", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = 0.35)] // MQL5:6439 Per-symbol statistic update speed
            public double InpBEAdaptK { get; set; }

            [Parameter("InpBESigmaWarnR", Group = "=== Break-Even v5.00: EXPERIMENTS - default OFF, each measured as a LOSS ===", DefaultValue = 0.55)] // MQL5:6440 Report-only: sigma above this says the lock may be tight
            public double InpBESigmaWarnR { get; set; }

            #endregion

            #region "=== Execution robustness (v4.56) ===" (3 params)
            [Parameter("InpMktClosedBackoffMin", Group = "=== Execution robustness (v4.56) ===", DefaultValue = 10)] // MQL5:6443 v4.56 [P4]: send backoff after MARKET_CLOSED retcode (minutes)
            public int InpMktClosedBackoffMin { get; set; }

            [Parameter("InpQuoteAgeMaxSec", Group = "=== Execution robustness (v4.56) ===", DefaultValue = 120)] // MQL5:6444 v4.56 [P4]: defer entries on stale quotes (seconds)
            public int InpQuoteAgeMaxSec { get; set; }

            [Parameter("InpSLClampSpreadX", Group = "=== Execution robustness (v4.56) ===", DefaultValue = 1.5)] // MQL5:6445 v4.56 [P4]: implicit stops-distance floor (x spread) when broker reports 0
            public double InpSLClampSpreadX { get; set; }

            #endregion

            #region "=== Event identity + soft participation (v4.57) ===" (12 params)
            [Parameter("InpBrkReclaimAuth", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = true)] // MQL5:6448 v4.57 [A]: FSM reclaim of THIS break overrides registry acceptance
            public bool InpBrkReclaimAuth { get; set; }

            [Parameter("InpBrkInvScope", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = true)] // MQL5:6449 v4.57 [B]: failed-break invalidation scoped to the SAME break event
            public bool InpBrkInvScope { get; set; }

            [Parameter("InpBrkRVOLMode", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = 1)] // MQL5:6450 v4.57 [D]: 0 = legacy hard RVOL floor, 1 = soft symbol-relative percentile
            public int InpBrkRVOLMode { get; set; }

            [Parameter("InpBrkRVOLHistMin", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = 12)] // MQL5:6451 v4.57 [D]: min own-symbol RVOL samples before the percentile is trusted
            public int InpBrkRVOLHistMin { get; set; }

            [Parameter("InpBrkCompPre", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = true)] // MQL5:6452 v4.57 [C]: compression measured on PRE-break bars only
            public bool InpBrkCompPre { get; set; }

            [Parameter("InpBrkCompFuelMin", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = 0.85)] // MQL5:6453 v4.57 [C]: pre-break contraction below this = positive fuel evidence
            public double InpBrkCompFuelMin { get; set; }

            [Parameter("InpFVGZoneRank", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = true)] // MQL5:6454 v4.57 [F]: FVG zones scored and ranked (false = legacy newest-wins)
            public bool InpFVGZoneRank { get; set; }

            [Parameter("InpSweepSoftQ", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = true)] // MQL5:6455 v4.57 [G]: SWEEP_REV moderate-quality band = priced size, not reject
            public bool InpSweepSoftQ { get; set; }

            [Parameter("InpSweepSoftQBand", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = 0.10)] // MQL5:6456 v4.57 [G]: band below the quality floor treated as moderate
            public double InpSweepSoftQBand { get; set; }

            [Parameter("InpSweepSoftQX", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = 0.70)] // MQL5:6457 v4.57 [G]: size multiplier inside the moderate band
            public double InpSweepSoftQX { get; set; }

            [Parameter("InpHourArchBook", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = true)] // MQL5:6458 v4.57 [E]: per-(archetype,symbol,hour) statistics (no cross-strategy leakage)
            public bool InpHourArchBook { get; set; }

            [Parameter("InpRiskAuditTolX", Group = "=== Event identity + soft participation (v4.57) ===", DefaultValue = 1.35)] // MQL5:6459 v4.57 [G]: closed loss above planned risk x this = audit flag
            public double InpRiskAuditTolX { get; set; }

            #endregion

            #region "=== FX doctrine TF (v4.56) ===" (2 params)
            [Parameter("InpFXTFEnable", Group = "=== FX doctrine TF (v4.56) ===", DefaultValue = true)] // MQL5:6462 v4.56 [P2.4]: FX class runs its own doctrine TF
            public bool InpFXTFEnable { get; set; }

            [Parameter("InpFXDoctrineTF", Group = "=== FX doctrine TF (v4.56) ===", DefaultValue = "Minute5")] // MQL5:6463 FX doctrine map (metals/indices keep InpSMC15_DoctrineTF)
            public TimeFrame InpFXDoctrineTF { get; set; }

            #endregion

            #region "=== IFVG Inversion Engine (v5.00-R3) ===" (14 params)
            [Parameter("InpEnableIFVG", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = true)] // MQL5:6466 IFVG: trade failed-FVG inversions
            public bool InpEnableIFVG { get; set; }

            [Parameter("InpIFVGMetalOff", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = true)] // MQL5:6467 v4.99 [V99-3]: IFVG v5 STANDS DOWN on metals (XAU/XAG). 20261116 evidence: 6/6 XAUUSD fleet losses (-$16.22, all BUY, all HTFSAND subtype, 02:51/12:49/17:22 clusters); the engine's own book: HTFSAND 8 fills -6.11R. The engine keeps learning on metals in SHADOW; lift this only after the deinit book shows a positive metal subtype cohort
            public bool InpIFVGMetalOff { get; set; }

            [Parameter("InpIFVGShadowOnly", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = false)] // MQL5:6468 Shadow: detect+score+log, never place orders
            public bool InpIFVGShadowOnly { get; set; }

            [Parameter("InpIFVGMinCloseATR", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 0.10)] // MQL5:6469 Min close-through beyond the far edge, x ATR
            public double InpIFVGMinCloseATR { get; set; }

            [Parameter("InpIFVGStabilizeBars", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 1)] // MQL5:6470 Closed bars after the inversion before arming
            public int InpIFVGStabilizeBars { get; set; }

            [Parameter("InpIFVGFastMaxBars", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 3)] // MQL5:6471 Fast-route window after the inversion close
            public int InpIFVGFastMaxBars { get; set; }

            [Parameter("InpIFVGFastMaxExtATR", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 1.20)] // MQL5:6472 Fast-route max extension beyond the zone, x ATR
            public double InpIFVGFastMaxExtATR { get; set; }

            [Parameter("InpIFVGFastMinScore", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 0.62)] // MQL5:6473 Fast-route minimum confidence
            public double InpIFVGFastMinScore { get; set; }

            [Parameter("InpIFVGRetestMinScore", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 0.50)] // MQL5:6474 Retest-route minimum confidence
            public double InpIFVGRetestMinScore { get; set; }

            [Parameter("InpIFVGMaxAgeBars", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 90)] // MQL5:6475 Max parent-zone age at the inversion
            public int InpIFVGMaxAgeBars { get; set; }

            [Parameter("InpIFVGExpiryBars", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 60)] // MQL5:6476 IFVG record lifetime, bars
            public int InpIFVGExpiryBars { get; set; }

            [Parameter("InpIFVGMaxRecords", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 24)] // MQL5:6477 Bounded registry per symbol (4..24)
            public int InpIFVGMaxRecords { get; set; }

            [Parameter("InpIFVGRetMaxPenPct", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = 70.0)] // MQL5:6478 Retest degradation penetration, % of zone span
            public double InpIFVGRetMaxPenPct { get; set; }

            [Parameter("InpIFVGSweepBonus", Group = "=== IFVG Inversion Engine (v5.00-R3) ===", DefaultValue = true)] // MQL5:6479 Sweep / CHoCH context raises confidence
            public bool InpIFVGSweepBonus { get; set; }

            #endregion

            #region "=== IFVG Pro Model (v4.49 lineage, kept) ===" (14 params)
            [Parameter("InpIFVGProModel", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = true)] // MQL5:6482 Master professional gate chain
            public bool InpIFVGProModel { get; set; }

            [Parameter("InpIFVGRetraceFirst", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = true)] // MQL5:6483 Route A entries demoted to shadow telemetry
            public bool InpIFVGRetraceFirst { get; set; }

            [Parameter("InpIFVGSweepMode", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = IFVG_GATE_SOFT)] // MQL5:6484
            public ENUM_IFVG_GATE_MODE InpIFVGSweepMode { get; set; }

            [Parameter("InpIFVGRequireChoch", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = true)] // MQL5:6485 Live eligibility needs same-direction CHoCH
            public bool InpIFVGRequireChoch { get; set; }

            [Parameter("InpIFVGSpikeATR", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 3.0)] // MQL5:6486 Spike veto: inversion bar range > x ATR (0=off)
            public double InpIFVGSpikeATR { get; set; }

            [Parameter("InpIFVGKZMode", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = IFVG_GATE_SOFT)] // MQL5:6487
            public ENUM_IFVG_GATE_MODE InpIFVGKZMode { get; set; }

            [Parameter("InpIFVGConflMin", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 2)] // MQL5:6488 Confluence floor (of 6)
            public int InpIFVGConflMin { get; set; }

            [Parameter("InpIFVGSweepBonusConf", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 0.06)] // MQL5:6489 Confidence bonus: causal sweep present
            public double InpIFVGSweepBonusConf { get; set; }

            [Parameter("InpIFVGKZBonusConf", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 0.04)] // MQL5:6490 Confidence bonus: inside killzone
            public double InpIFVGKZBonusConf { get; set; }

            [Parameter("InpIFVGSoftSizeX", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 0.70)] // MQL5:6491 Size when a SOFT gate's evidence is missing
            public double InpIFVGSoftSizeX { get; set; }

            [Parameter("InpIFVGSlowHoldBars", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 2)] // MQL5:6492 Route B-slow: min hold-evidence bars
            public int InpIFVGSlowHoldBars { get; set; }

            [Parameter("InpIFVGRetestMinHold", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 2)] // MQL5:6493 Route B STD: min hold bars
            public int InpIFVGRetestMinHold { get; set; }

            [Parameter("InpIFVGAdaptFloor", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 0.15)] // MQL5:6494 Max learned-edge penalty on score floors
            public double InpIFVGAdaptFloor { get; set; }

            [Parameter("InpBrkSpikeVeto", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = true)] // MQL5:6495 BREAKOUT: veto breaks whose initiating bar is a news spike
            public bool InpBrkSpikeVeto { get; set; }

            #endregion

            #region "=== IFVG Video Model (v4.50 lineage, kept) ===" (8 params)
            [Parameter("InpIFVGImpulsiveReq", Group = "=== IFVG Video Model (v4.50 lineage, kept) ===", DefaultValue = true)] // MQL5:6498 Gate: disrespect move must be IMPULSIVE
            public bool InpIFVGImpulsiveReq { get; set; }

            [Parameter("InpIFVGImpulsMin", Group = "=== IFVG Video Model (v4.50 lineage, kept) ===", DefaultValue = 0.55)] // MQL5:6499 Min impulsiveness 0..1
            public double InpIFVGImpulsMin { get; set; }

            [Parameter("InpIFVGImpDriftBars", Group = "=== IFVG Video Model (v4.50 lineage, kept) ===", DefaultValue = 4)] // MQL5:6500 Pre-move drift measure window
            public int InpIFVGImpDriftBars { get; set; }

            [Parameter("InpIFVGLocationGate", Group = "=== IFVG Video Model (v4.50 lineage, kept) ===", DefaultValue = true)] // MQL5:6501 Gate: major pool OR HTF-FVG confluence
            public bool InpIFVGLocationGate { get; set; }

            [Parameter("InpIFVGPoolMin", Group = "=== IFVG Video Model (v4.50 lineage, kept) ===", DefaultValue = 0.70)] // MQL5:6502 Min swept-pool significance
            public double InpIFVGPoolMin { get; set; }

            [Parameter("InpIFVGHTFFVGReq", Group = "=== IFVG Video Model (v4.50 lineage, kept) ===", DefaultValue = false)] // MQL5:6503 Strict: require HTF-FVG confluence outright
            public bool InpIFVGHTFFVGReq { get; set; }

            [Parameter("InpIFVGHTFFVGTolATR", Group = "=== IFVG Video Model (v4.50 lineage, kept) ===", DefaultValue = 1.0)] // MQL5:6504 HTF-FVG proximity tolerance, x doctrine ATR
            public double InpIFVGHTFFVGTolATR { get; set; }

            [Parameter("InpIFVGHTFFVGMaxAge", Group = "=== IFVG Video Model (v4.50 lineage, kept) ===", DefaultValue = 96)] // MQL5:6505 Doctrine-TF FVG lifetime, TF bars
            public int InpIFVGHTFFVGMaxAge { get; set; }

            #endregion

            #region "=== IFVG v5.00 ADAPTIVE: quality & traps ===" (15 params)
            [Parameter("InpIFVGQRouter", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = true)] // MQL5:6508 Master: quality router replaces binary pass/fail
            public bool InpIFVGQRouter { get; set; }

            [Parameter("InpIFVGQFloor", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 0.42)] // MQL5:6509 Min composite quality to trade a NON-trap setup (0..1)
            public double InpIFVGQFloor { get; set; }

            [Parameter("InpIFVGQTrapFloor", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 0.34)] // MQL5:6510 Min composite for a TRAP_FADE setup (carries its own proof)
            public double InpIFVGQTrapFloor { get; set; }

            [Parameter("InpIFVGTrapEnable", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = true)] // MQL5:6511 Hunt failed fake-outs explicitly (highest-expectancy class)
            public bool InpIFVGTrapEnable { get; set; }

            [Parameter("InpIFVGTrapWickMult", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 1.10)] // MQL5:6512 Needle: wick beyond the edge > x ATR
            public double InpIFVGTrapWickMult { get; set; }

            [Parameter("InpIFVGTrapReclaimN", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 3)] // MQL5:6513 Trap-fade: closes back inside needed within N bars
            public int InpIFVGTrapReclaimN { get; set; }

            [Parameter("InpIFVGTrapMinScore", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 0.55)] // MQL5:6514 Min trapScore to label the event a trap
            public double InpIFVGTrapMinScore { get; set; }

            [Parameter("InpIFVGNeedleVeto", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = true)] // MQL5:6515 A needle not immediately rejected is a trap for YOU
            public bool InpIFVGNeedleVeto { get; set; }

            [Parameter("InpIFVGAbsorbVeto", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 0.72)] // MQL5:6516 Absorption index above this = no follow-through, skip
            public double InpIFVGAbsorbVeto { get; set; }

            [Parameter("InpIFVGPrimaryOnly", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = true)] // MQL5:6517 Only the FIRST retest of the flipped zone scores
            public bool InpIFVGPrimaryOnly { get; set; }

            [Parameter("InpIFVGLateR", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 0.55)] // MQL5:6518 >= this much MFE before the retest = reaction is late
            public double InpIFVGLateR { get; set; }

            [Parameter("InpIFVGMinStableBars", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 2)] // MQL5:6519 Bars the inversion must survive before any live entry
            public int InpIFVGMinStableBars { get; set; }

            [Parameter("InpIFVGLocWeight", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 0.30)] // MQL5:6520 qLocation weight inside qComposite
            public double InpIFVGLocWeight { get; set; }

            [Parameter("InpIFVGInvWeight", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 0.40)] // MQL5:6521 qInversion weight
            public double InpIFVGInvWeight { get; set; }

            [Parameter("InpIFVGOppWeight", Group = "=== IFVG v5.00 ADAPTIVE: quality & traps ===", DefaultValue = 0.30)] // MQL5:6522 opportunity/freshness weight
            public double InpIFVGOppWeight { get; set; }

            #endregion

            #region "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===" (11 params)
            [Parameter("InpIFVGMaxSpreadATR", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 0.18)] // MQL5:6525 HARD: spread > this x ATR = engine stands down on that symbol
            public double InpIFVGMaxSpreadATR { get; set; }

            [Parameter("InpIFVGStressSprATR", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 0.11)] // MQL5:6526 soft: from here size/score degrade
            public double InpIFVGStressSprATR { get; set; }

            [Parameter("InpIFVGSprSizeFloorX", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 0.45)] // MQL5:6527 size floor when the spread eats the edge
            public double InpIFVGSprSizeFloorX { get; set; }

            [Parameter("InpIFVGSprLookback", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 240)] // MQL5:6528 bars for the spread percentile
            public int InpIFVGSprLookback { get; set; }

            [Parameter("InpIFVGFeedDoctor", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = true)] // MQL5:6529 Detect synthetic/CFD feeds and adapt
            public bool InpIFVGFeedDoctor { get; set; }

            [Parameter("InpIFVGSynthSprATR", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 0.07)] // MQL5:6530 spread/ATR above this + wick asymmetry = synthetic
            public double InpIFVGSynthSprATR { get; set; }

            [Parameter("InpIFVGVolScaler", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = true)] // MQL5:6531 size ~ f(1/sqrt(stopATR)): R-constant across instruments
            public bool InpIFVGVolScaler { get; set; }

            [Parameter("InpIFVGVolRefATR", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 1.00)] // MQL5:6532 reference stop in ATR for the scaler
            public double InpIFVGVolRefATR { get; set; }

            [Parameter("InpIFVGSessionMinX", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 0.60)] // MQL5:6533 off-killzone / dead-session size floor
            public double InpIFVGSessionMinX { get; set; }

            [Parameter("InpIFVGBleedSizeX", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 0.55)] // MQL5:6534 size when the PORTFOLIO is bleeding
            public double InpIFVGBleedSizeX { get; set; }

            [Parameter("InpIFVGMaxOpenSameDir", Group = "=== IFVG v5.00 ADAPTIVE: cost, feed & sizing ===", DefaultValue = 2)] // MQL5:6535 max concurrent IFVG positions in one direction
            public int InpIFVGMaxOpenSameDir { get; set; }

            #endregion

            #region "=== IFVG v5.00 ADAPTIVE: exits & learning ===" (13 params)
            [Parameter("InpIFVGExcursionExit", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = true)] // MQL5:6538 Bail when the premise is punished beyond recoverable
            public bool InpIFVGExcursionExit { get; set; }

            [Parameter("InpIFVGAffirmATR", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 0.35)] // MQL5:6539 Excursion in the trade direction that AFFIRMS the flip
            public double InpIFVGAffirmATR { get; set; }

            [Parameter("InpIFVGDoubtATR", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 0.60)] // MQL5:6540 Excursion AGAINST by this much with no affirmation = dead
            public double InpIFVGDoubtATR { get; set; }

            [Parameter("InpIFVGQBreak", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 0.28)] // MQL5:6541 Live record: composite falls here -> abandon
            public double InpIFVGQBreak { get; set; }

            [Parameter("InpIFVGQBreakExit", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = true)] // MQL5:6542 Close an open trade when its composite quality breaks
            public bool InpIFVGQBreakExit { get; set; }

            [Parameter("InpIFVGSuperGraceBars", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 3)] // MQL5:6543 Bars in trade before the supervisor may judge doubt
            public int InpIFVGSuperGraceBars { get; set; }

            [Parameter("InpIFVGDeadBars", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 12)] // MQL5:6544 Close a trade that has not moved at all after N bars
            public int InpIFVGDeadBars { get; set; }

            [Parameter("InpIFVGLearnMinN", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 12)] // MQL5:6545 Min fills before a learned bucket may move the floor
            public int InpIFVGLearnMinN { get; set; }

            [Parameter("InpIFVGLearnHalfLife", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 40)] // MQL5:6546 Exponential halflife (fills) of the learned edge
            public int InpIFVGLearnHalfLife { get; set; }

            [Parameter("InpIFVGSessionLearn", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = true)] // MQL5:6547 learn per session bucket as well as per feed class
            public bool InpIFVGSessionLearn { get; set; }

            [Parameter("InpIFVGMetaFloor", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 0.35)] // MQL5:6548 Meta-floor: if the whole archetype bleeds, raise the bar
            public double InpIFVGMetaFloor { get; set; }

            [Parameter("InpIFVGCoolMinV5", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = 15)] // MQL5:6549 Re-entry cooldown after an IFVG loss, minutes (supersedes V66)
            public int InpIFVGCoolMinV5 { get; set; }

            [Parameter("InpBrkImpulseVeto", Group = "=== IFVG v5.00 ADAPTIVE: exits & learning ===", DefaultValue = true)] // MQL5:6550 BREAKOUT: veto drift-breaks (shared impulsive measure)
            public bool InpBrkImpulseVeto { get; set; }

            #endregion

            #region "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===" (16 params)
            [Parameter("InpVPEnableV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = true)] // MQL5:6566 v4.97 [VP-1]: master - session volume profile engine (false = exact v4.96)
            public bool InpVPEnableV97 { get; set; }

            [Parameter("InpVPRowTicksV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 25)] // MQL5:6567 v4.97 [VP-1]: profile row height in TICKS (row = price grid; smaller = finer, more objects)
            public int InpVPRowTicksV97 { get; set; }

            [Parameter("InpVPVASizePctV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 70)] // MQL5:6568 v4.97 [VP-1]: value-area target, % of session volume (classic 70%)
            public int InpVPVASizePctV97 { get; set; }

            [Parameter("InpVPHVNRatioV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 150)] // MQL5:6569 v4.97 [VP-1]: HVN row threshold, % of mean row volume (>= this = high-volume node)
            public int InpVPHVNRatioV97 { get; set; }

            [Parameter("InpVPLVNRatioV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 50)] // MQL5:6570 v4.97 [VP-1]: LVN row threshold, % of mean row volume (<= this = low-volume node)
            public int InpVPLVNRatioV97 { get; set; }

            [Parameter("InpVPLVNMaxRowsV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 2)] // MQL5:6571 v4.97 [VP-1]: max consecutive thin rows that may carry an LVN marker (noise guard)
            public int InpVPLVNMaxRowsV97 { get; set; }

            [Parameter("InpVPHVNMaxRowsV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 3)] // MQL5:6572 v4.97 [VP-1]: max HVN node markers kept on the profile
            public int InpVPHVNMaxRowsV97 { get; set; }

            [Parameter("InpVPSubClockFoldV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = true)] // MQL5:6573 v4.97 [VP-2]: fold the FORMING minute's partial volume on the 20/30s sub-clock (live preview; committed rows fold once)
            public bool InpVPSubClockFoldV97 { get; set; }

            [Parameter("InpVPDrawProfileV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = true)] // MQL5:6574 v4.97 [VP-3]: chart-symbol histogram + POC/VAH/VAL lines + VA tint
            public bool InpVPDrawProfileV97 { get; set; }

            [Parameter("InpVPDrawNodesV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = true)] // MQL5:6575 v4.97 [VP-3]: HVN/LVN node markers on the profile
            public bool InpVPDrawNodesV97 { get; set; }

            [Parameter("InpVPDrawBubblesV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = true)] // MQL5:6576 v4.97 [VP-3]: absorption bubbles (buy=cyan / sell=magenta) with volume numbers
            public bool InpVPDrawBubblesV97 { get; set; }

            [Parameter("InpVPDrawPlateV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = true)] // MQL5:6577 v4.97 [VP-3]: POC/VAH/VAL + session delta readout plate (top-left, below panel)
            public bool InpVPDrawPlateV97 { get; set; }

            [Parameter("InpVPMaxHistRowsV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 18)] // MQL5:6578 v4.97 [VP-3]: max histogram rows drawn (top-N volume rows; 18 keeps the whole VP kit <= ~40 of the 160-object watchdog budget)
            public int InpVPMaxHistRowsV97 { get; set; }

            [Parameter("InpVPBubbleMaxV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 6)] // MQL5:6579 v4.97 [VP-3]: max absorption bubbles kept (newest first, FP hist depth)
            public int InpVPBubbleMaxV97 { get; set; }

            [Parameter("InpVPBubbleVolXV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 2.0)] // MQL5:6580 v4.97 [VP-3]: bubble print threshold, x average footprint-bar volume
            public double InpVPBubbleVolXV97 { get; set; }

            [Parameter("InpVPBubbleMinRunV97", Group = "=== v4.97 VOLUME PROFILE (video model: POC/VAH/VAL/HVN/LVN + VA reversal) ===", DefaultValue = 2)] // MQL5:6581 v4.97 [VP-3]: bubble needs >= this many consecutive absorbed/stacked levels (evidence depth)
            public int InpVPBubbleMinRunV97 { get; set; }

            #endregion

            #region "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===" (9 params)
            [Parameter("InpVPArchEnableV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = true)] // MQL5:6583 v4.97 [VP-4]: trade the VA reversal model (false = profile + visuals only, exact v4.96 flow)
            public bool InpVPArchEnableV97 { get; set; }

            [Parameter("InpVPLevelTolATRV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = 30)] // MQL5:6584 v4.97 [VP-4]: level proximity tolerance, % of ATR (how close price must be to VAH/VAL/POC/HVN/LVN)
            public int InpVPLevelTolATRV97 { get; set; }

            [Parameter("InpVPMaxOvershootATRV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = 45)] // MQL5:6585 v4.97 [VP-4]: max level overshoot, % of ATR (deeper = level broken, no fade)
            public int InpVPMaxOvershootATRV97 { get; set; }

            [Parameter("InpVPEvidenceBarsV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = 3)] // MQL5:6586 v4.97 [VP-4]: absorption/trap evidence window, M1 bars
            public int InpVPEvidenceBarsV97 { get; set; }

            [Parameter("InpVPMinQualityV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = 0.30)] // MQL5:6587 v4.97 [VP-4]: min composite evidence quality 0..1 (absorption x freshness x control)
            public double InpVPMinQualityV97 { get; set; }

            [Parameter("InpVPCoolMinV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = 20)] // MQL5:6588 v4.97 [VP-4]: VA_REV cooldown after an entry, minutes (level re-fade guard)
            public int InpVPCoolMinV97 { get; set; }

            [Parameter("InpVPAllowVAPocV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = true)] // MQL5:6589 v4.97 [VP-4]: allow POC as a tradable level (false = VAH/VAL/HVN/LVN only)
            public bool InpVPAllowVAPocV97 { get; set; }

            [Parameter("InpVPAllowVANodesV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = true)] // MQL5:6590 v4.97 [VP-4]: allow HVN/LVN nodes as tradable levels (false = VAH/VAL/POC only)
            public bool InpVPAllowVANodesV97 { get; set; }

            [Parameter("InpVPQualityBoostV97", Group = "=== v4.97 VA REVERSAL ARCHETYPE (video entry model - live) ===", DefaultValue = 10.0)] // MQL5:6591 v4.97 [VP-4]: symmetric score boost x (2q-1) on evidence quality (sweep-pattern)
            public double InpVPQualityBoostV97 { get; set; }

            #endregion

            #region "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===" (35 params)
            [Parameter("InpFPEnable", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = true)] // MQL5:6594 Master: tick-built footprint evidence (SENSOR-ONLY - soft, never blocks)
            public bool InpFPEnable { get; set; }

            [Parameter("InpFPTF", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = "Minute")] // MQL5:6595 Footprint bar TF (FLAT mode; AUTO profiles override per class)
            public TimeFrame InpFPTF { get; set; }

            [Parameter("InpFPSubBarSecV96", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 30)] // MQL5:6596 v4.96: sub-M1 footprint bar seconds 10/12/15/20/30 - the sensor reads the forming minute 2-3x BEFORE the M1 close (0 = off = exact v4.95; M1-clock engines only, synthetics keep the M5 floor)
            public int InpFPSubBarSecV96 { get; set; }

            [Parameter("InpFPWarmupBars", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 40)] // MQL5:6597 Warm-up bars (FLAT mode; AUTO profiles override per class)
            public int InpFPWarmupBars { get; set; }

            [Parameter("InpFPMinClusterTicks", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 5)] // MQL5:6598 Min cluster height (symbol ticks)
            public int InpFPMinClusterTicks { get; set; }

            [Parameter("InpFPClusterDiv", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 8.0)] // MQL5:6599 Cluster height = footprint-ATR / divisor (adaptive)
            public double InpFPClusterDiv { get; set; }

            [Parameter("InpFPATRPeriod", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 14)] // MQL5:6600 Footprint ATR period
            public int InpFPATRPeriod { get; set; }

            [Parameter("InpFPATRWilderV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = true)] // MQL5:6601 v4.94 [F94-7]: Wilder-smooth the footprint ATR (FlowForge recommended)
            public bool InpFPATRWilderV94 { get; set; }

            [Parameter("InpFPImbRatio", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 3.0)] // MQL5:6602 Diagonal imbalance ratio
            public double InpFPImbRatio { get; set; }

            [Parameter("InpFPImbMinVolFrac", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 0.03)] // MQL5:6603 Min imbalance volume = frac x avg bar volume
            public double InpFPImbMinVolFrac { get; set; }

            [Parameter("InpFPImbMinVolAbs", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 2.0)] // MQL5:6604 Absolute min imbalance volume
            public double InpFPImbMinVolAbs { get; set; }

            [Parameter("InpFPStackMin", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 3)] // MQL5:6605 Stacked imbalance levels required
            public int InpFPStackMin { get; set; }

            [Parameter("InpFPVolAvgBars", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 20)] // MQL5:6606 Average-volume baseline bars
            public int InpFPVolAvgBars { get; set; }

            [Parameter("InpFPAbsVolMult", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 1.5)] // MQL5:6607 Absorption: volume >= mult x average
            public double InpFPAbsVolMult { get; set; }

            [Parameter("InpFPAbsRangeATR", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 1.0)] // MQL5:6608 Absorption: bar range <= x ATR
            public double InpFPAbsRangeATR { get; set; }

            [Parameter("InpFPAbsDeltaRatio", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 0.25)] // MQL5:6609 Absorption: |delta|/volume >=
            public double InpFPAbsDeltaRatio { get; set; }

            [Parameter("InpFPExtremeLookback", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 12)] // MQL5:6610 Local extreme lookback bars
            public int InpFPExtremeLookback { get; set; }

            [Parameter("InpFPExtremeTolATR", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 0.35)] // MQL5:6611 Local extreme tolerance (x ATR)
            public double InpFPExtremeTolATR { get; set; }

            [Parameter("InpFPDivLookback", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 10)] // MQL5:6612 CVD divergence lookback bars
            public int InpFPDivLookback { get; set; }

            [Parameter("InpFPMinScore", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 3)] // MQL5:6613 Min flow confluence score (FLAT mode; AUTO profiles override per class)
            public int InpFPMinScore { get; set; }

            [Parameter("InpFPStrictQuoteV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = true)] // MQL5:6614 v4.94 [F94-2]: QUOTE_MID feeds - absorption-only bars need divergence to signal
            public bool InpFPStrictQuoteV94 { get; set; }

            [Parameter("InpFPSigValidSecV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 0)] // MQL5:6615 v4.94 [F94-10]: flow signal freshness, s (0 = auto = 3 x bar seconds)
            public int InpFPSigValidSecV94 { get; set; }

            [Parameter("InpFPScoreMaxAdj", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 7.0)] // MQL5:6616 ScoreCandidate soft adjustment, +pts (0 = off)
            public double InpFPScoreMaxAdj { get; set; }

            [Parameter("InpFPOpposeFrac", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 0.50)] // MQL5:6617 Opposed-flow fraction of the adjustment (asymmetric)
            public double InpFPOpposeFrac { get; set; }

            [Parameter("InpFPTimingShare", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 0.15)] // MQL5:6618 AC confidence-engine timing share (0 = off)
            public double InpFPTimingShare { get; set; }

            [Parameter("InpFPZoneReactBoost", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = true)] // MQL5:6619 Absorption inside the zone = reaction proof
            public bool InpFPZoneReactBoost { get; set; }

            [Parameter("InpFPZoneReactMax", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 20.0)] // MQL5:6620 Max zone reaction bonus pts (0..100 scale)
            public double InpFPZoneReactMax { get; set; }

            [Parameter("InpFPExitTighten", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = true)] // MQL5:6621 Opposite flow soft-tightens the trail (green positions only)
            public bool InpFPExitTighten { get; set; }

            [Parameter("InpFPExitTightMax", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 0.25)] // MQL5:6622 Max trail distance reduction fraction (0..0.5)
            public double InpFPExitTightMax { get; set; }

            [Parameter("InpFPExitFreshSecV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 0)] // MQL5:6623 v4.94 [F94-10]: exit freshness, s (0 = auto = half the entry window)
            public int InpFPExitFreshSecV94 { get; set; }

            [Parameter("InpFPMaxWarmTicksV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 250000)] // MQL5:6624 v4.94 [F94-3]: warm-up tick-pull safety cap (FlowForge maxWarmTicks)
            public int InpFPMaxWarmTicksV94 { get; set; }

            [Parameter("InpFPMaxPollTicksV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 100000)] // MQL5:6625 v4.94 [F94-3]: live poll tick-pull safety cap (FlowForge maxTicksPerPoll)
            public int InpFPMaxPollTicksV94 { get; set; }

            [Parameter("InpFPSpikeATRXV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 4.0)] // MQL5:6626 v4.94 [F94-6]: spike guard - bar range > x ATR arms cooldown (0 = off)
            public double InpFPSpikeATRXV94 { get; set; }

            [Parameter("InpFPSpikeCoolV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = 5)] // MQL5:6627 v4.94 [F94-6]: spike cooldown bars
            public int InpFPSpikeCoolV94 { get; set; }

            [Parameter("InpFPSpikeSynthOnlyV94", Group = "=== v4.91 FLOW FORGE footprint sensor (order-flow confirmation) ===", DefaultValue = true)] // MQL5:6628 v4.94 [F94-6]: spike guard scoped to synthetics only (off = all symbols)
            public bool InpFPSpikeSynthOnlyV94 { get; set; }

            #endregion

            #region "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===" (13 params)
            [Parameter("InpFPProfileV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = FP_PROF_AUTO)] // MQL5:6630 v4.94 [F94-9]: per-symbol profile source (AUTO = SymCtx.class map)
            public ENUM_FP_PROFILE InpFPProfileV94 { get; set; }

            [Parameter("InpFPTFSynthV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = "Minute5")] // MQL5:6631 SYNTHETIC preset: footprint TF (M5 floor - V75 measured: M1 is noise)
            public TimeFrame InpFPTFSynthV94 { get; set; }

            [Parameter("InpFPWarmSynthV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = 120)] // MQL5:6632 SYNTHETIC preset: warm-up bars (120 M5 ~ 10h of ticks)
            public int InpFPWarmSynthV94 { get; set; }

            [Parameter("InpFPScoreSynthV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = 4)] // MQL5:6633 SYNTHETIC preset: min score (random-walk feed - raise the bar)
            public int InpFPScoreSynthV94 { get; set; }

            [Parameter("InpFPTFFxV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = "Minute")] // MQL5:6634 FOREX preset: footprint TF
            public TimeFrame InpFPTFFxV94 { get; set; }

            [Parameter("InpFPWarmFxV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = 90)] // MQL5:6635 FOREX preset: warm-up bars
            public int InpFPWarmFxV94 { get; set; }

            [Parameter("InpFPScoreFxV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = 3)] // MQL5:6636 FOREX preset: min score
            public int InpFPScoreFxV94 { get; set; }

            [Parameter("InpFPTFIdxV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = "Minute")] // MQL5:6637 INDEX preset: footprint TF
            public TimeFrame InpFPTFIdxV94 { get; set; }

            [Parameter("InpFPWarmIdxV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = 90)] // MQL5:6638 INDEX preset: warm-up bars
            public int InpFPWarmIdxV94 { get; set; }

            [Parameter("InpFPScoreIdxV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = 4)] // MQL5:6639 INDEX preset: min score (indices slam harder)
            public int InpFPScoreIdxV94 { get; set; }

            [Parameter("InpFPTFMetalV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = "Minute")] // MQL5:6640 METAL preset: footprint TF
            public TimeFrame InpFPTFMetalV94 { get; set; }

            [Parameter("InpFPWarmMetalV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = 90)] // MQL5:6641 METAL preset: warm-up bars
            public int InpFPWarmMetalV94 { get; set; }

            [Parameter("InpFPScoreMetalV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = 4)] // MQL5:6642 METAL preset: min score
            public int InpFPScoreMetalV94 { get; set; }

            #endregion

            #region "=== Dynamic Entry Engine (EE v1.10) ===" (19 params)
            [Parameter("InpEEEnable", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = true)] // MQL5:31063 Master switch (false = exact v4.33 entries)
            public bool InpEEEnable { get; set; }

            [Parameter("InpEEConfirmBreakout", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = true)] // MQL5:31064 BREAKOUT touch entries wait for confirmation
            public bool InpEEConfirmBreakout { get; set; }

            [Parameter("InpEEConfirmChoch", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = true)] // MQL5:31065 CHOCH_REV touch entries wait for confirmation
            public bool InpEEConfirmChoch { get; set; }

            [Parameter("InpEEConfirmSweep", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = true)] // MQL5:31066 SWEEP_REV touch entries wait for confirmation
            public bool InpEEConfirmSweep { get; set; }

            [Parameter("InpEEConfirmSessDisp", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = true)] // MQL5:31067 SESS_DISP touch entries wait for confirmation
            public bool InpEEConfirmSessDisp { get; set; }

            [Parameter("InpEEFastTurn", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = true)] // MQL5:31068 Allow tick-level micro-turn confirmation (auto-disabled if it underperforms)
            public bool InpEEFastTurn { get; set; }

            [Parameter("InpEEMaxProbeBars", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 5)] // MQL5:31069 Max closed M1 bars to wait for a confirmation after the touch
            public int InpEEMaxProbeBars { get; set; }

            [Parameter("InpEEBaseMinScore", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 46.0)] // MQL5:31070 Bar-confirmation score threshold, 0..100 (lenient default)
            public double InpEEBaseMinScore { get; set; }

            [Parameter("InpEEFastMinScore", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 56.0)] // MQL5:31071 Micro-turn score threshold, 0..100
            public double InpEEFastMinScore { get; set; }

            [Parameter("InpEEMaxPenATR", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 0.90)] // MQL5:31072 Knife depth: price pushed this far beyond the level (x ATR, vol-scaled)
            public double InpEEMaxPenATR { get; set; }

            [Parameter("InpEEKnifeATR5", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 0.35)] // MQL5:31073 Knife in progress: adverse move over 5 s (x ATR, vol-scaled)
            public double InpEEKnifeATR5 { get; set; }

            [Parameter("InpEEKnifeATR20", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 0.80)] // MQL5:31074 Knife in progress: adverse move over 20 s (x ATR, vol-scaled)
            public double InpEEKnifeATR20 { get; set; }

            [Parameter("InpEEMaxChaseATR", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 0.70)] // MQL5:31075 Late-entry guard: max entry distance from the level (x ATR, vol-scaled)
            public double InpEEMaxChaseATR { get; set; }

            [Parameter("InpEEMaxSpreadStress", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 2.5)] // MQL5:31076 Hold entries while spread > this x baseline
            public double InpEEMaxSpreadStress { get; set; }

            [Parameter("InpEEHoldV60", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 90)] // MQL5:31077 v4.60 [X1]: RENAMED cache-proof (the stale .set re-loaded 25 and the 148 LATE kills recurred). Confirmation validity: was 25 - killed 146 confirmed candidates as LATE before the pullback could arrive
            public int InpEEHoldV60 { get; set; }

            [Parameter("InpEETapeVeto", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = true)] // MQL5:31078 Brief veto of MARKET entries during an adverse burst
            public bool InpEETapeVeto { get; set; }

            [Parameter("InpEEVetoMaxSec", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 8)] // MQL5:31079 Max tape-veto duration per candidate
            public int InpEEVetoMaxSec { get; set; }

            [Parameter("InpEEMaxProbesPerSym", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 3)] // MQL5:31080 Max simultaneous probes per symbol (extra touches wait, not die)
            public int InpEEMaxProbesPerSym { get; set; }

            [Parameter("InpEETapeStaleSec", Group = "=== Dynamic Entry Engine (EE v1.10) ===", DefaultValue = 10)] // MQL5:31081 Tape older than this gives no opinion
            public int InpEETapeStaleSec { get; set; }

            #endregion

            #region "=== EE flow governor (protects signal count) ===" (2 params)
            [Parameter("InpEEMinPassRate", Group = "=== EE flow governor (protects signal count) ===", DefaultValue = 0.60)] // MQL5:31083 Never veto more than (1-x) of probes: 0 = governor off
            public double InpEEMinPassRate { get; set; }

            [Parameter("InpEEFlowRelaxMax", Group = "=== EE flow governor (protects signal count) ===", DefaultValue = 14.0)] // MQL5:31084 Max score points the governor can give back
            public double InpEEFlowRelaxMax { get; set; }

            #endregion

            #region "=== EE adaptive learning ===" (14 params)
            [Parameter("InpEEAdaptive", Group = "=== EE adaptive learning ===", DefaultValue = true)] // MQL5:31086 Adaptive strictness (death-rate + regret feedback)
            public bool InpEEAdaptive { get; set; }

            [Parameter("InpEEMinSamples", Group = "=== EE adaptive learning ===", DefaultValue = 10)] // MQL5:31087 Evidence needed before the controller moves
            public int InpEEMinSamples { get; set; }

            [Parameter("InpEEDeathTarget", Group = "=== EE adaptive learning ===", DefaultValue = 0.10)] // MQL5:31088 Target share of "instant deaths" among fired trades
            public double InpEEDeathTarget { get; set; }

            [Parameter("InpEEDeathSec", Group = "=== EE adaptive learning ===", DefaultValue = 180)] // MQL5:31089 Instant death = full loss within this many seconds
            public int InpEEDeathSec { get; set; }

            [Parameter("InpEERegimeAdapt", Group = "=== EE adaptive learning ===", DefaultValue = true)] // MQL5:31090 Regime + session conditioning (learned deltas + small priors)
            public bool InpEERegimeAdapt { get; set; }

            [Parameter("InpEEPriorStrength", Group = "=== EE adaptive learning ===", DefaultValue = 1.0)] // MQL5:31091 Scale of the structural regime priors (0 = learned only)
            public double InpEEPriorStrength { get; set; }

            [Parameter("InpEEEvidenceHalfLifeH", Group = "=== EE adaptive learning ===", DefaultValue = 72.0)] // MQL5:31092 Evidence half-life, hours (time-based decay)
            public double InpEEEvidenceHalfLifeH { get; set; }

            [Parameter("InpEEVolAdapt", Group = "=== EE adaptive learning ===", DefaultValue = true)] // MQL5:31093 Scale knife / depth / chase by volatility state
            public bool InpEEVolAdapt { get; set; }

            [Parameter("InpEEShadow", Group = "=== EE adaptive learning ===", DefaultValue = true)] // MQL5:31094 Shadow-track raw touch entries (measures the filter)
            public bool InpEEShadow { get; set; }

            [Parameter("InpEEShadowMinutes", Group = "=== EE adaptive learning ===", DefaultValue = 45)] // MQL5:31095 Shadow outcome horizon, minutes
            public int InpEEShadowMinutes { get; set; }

            [Parameter("InpEEEarlyMarkMin", Group = "=== EE adaptive learning ===", DefaultValue = 8)] // MQL5:31096 Early-mark checkpoint, minutes (0 = mark at resolution only)
            public int InpEEEarlyMarkMin { get; set; }

            [Parameter("InpEEShadowSlipSpread", Group = "=== EE adaptive learning ===", DefaultValue = 0.30)] // MQL5:31097 Shadow slippage, x spread
            public double InpEEShadowSlipSpread { get; set; }

            [Parameter("InpEESizeScale", Group = "=== EE adaptive learning ===", DefaultValue = true)] // MQL5:31098 Scale lots by entry quality (never above 1.0x)
            public bool InpEESizeScale { get; set; }

            [Parameter("InpEESizeFloor", Group = "=== EE adaptive learning ===", DefaultValue = 0.70)] // MQL5:31099 Smallest EE size multiplier
            public double InpEESizeFloor { get; set; }

            #endregion

            #region "=== EE news / persistence / log ===" (6 params)
            [Parameter("InpEENewsVeto", Group = "=== EE news / persistence / log ===", DefaultValue = true)] // MQL5:31101 Refuse probes around high-impact news
            public bool InpEENewsVeto { get; set; }

            [Parameter("InpEENewsBeforeMin", Group = "=== EE news / persistence / log ===", DefaultValue = 2)] // MQL5:31102 Veto starts this many minutes before an event
            public int InpEENewsBeforeMin { get; set; }

            [Parameter("InpEENewsAfterMin", Group = "=== EE news / persistence / log ===", DefaultValue = 3)] // MQL5:31103 ... and lasts this many minutes after
            public int InpEENewsAfterMin { get; set; }

            [Parameter("InpEEPersist", Group = "=== EE news / persistence / log ===", DefaultValue = true)] // MQL5:31104 Save / restore learned state (live)
            public bool InpEEPersist { get; set; }

            [Parameter("InpEEPersistTester", Group = "=== EE news / persistence / log ===", DefaultValue = false)] // MQL5:31105 Also persist inside the Strategy Tester (off keeps A/B runs clean)
            public bool InpEEPersistTester { get; set; }

            [Parameter("InpEELog", Group = "=== EE news / persistence / log ===", DefaultValue = true)] // MQL5:31106 Write ELS3_entry_engine_v11.csv
            public bool InpEELog { get; set; }

            #endregion

            #region "=== EE per-symbol strictness (v4.41) ===" (4 params)
            [Parameter("InpEEPerSymbol", Group = "=== EE per-symbol strictness (v4.41) ===", DefaultValue = true)] // MQL5:31108 Per-symbol strictness overlay (class stats stay authoritative)
            public bool InpEEPerSymbol { get; set; }

            [Parameter("InpEESymMinSamples", Group = "=== EE per-symbol strictness (v4.41) ===", DefaultValue = 12)] // MQL5:31109 Symbol closes needed before the overlay engages
            public int InpEESymMinSamples { get; set; }

            [Parameter("InpEESymMaxWeight", Group = "=== EE per-symbol strictness (v4.41) ===", DefaultValue = 0.65)] // MQL5:31110 Cap on the symbol overlay's blend weight
            public double InpEESymMaxWeight { get; set; }

            [Parameter("InpEESymTargetR", Group = "=== EE per-symbol strictness (v4.41) ===", DefaultValue = 0.05)] // MQL5:31111 Symbol mean-R target (sustained-bleed pressure)
            public double InpEESymTargetR { get; set; }

            #endregion

            #region "=== TP1 reach-rate governor (exit twin, v4.41) ===" (6 params)
            [Parameter("InpTP1GovEnable", Group = "=== TP1 reach-rate governor (exit twin, v4.41) ===", DefaultValue = true)] // MQL5:31113 Master switch (false = static v4.40 TP1 distances)
            public bool InpTP1GovEnable { get; set; }

            [Parameter("InpTP1GovTargetRate", Group = "=== TP1 reach-rate governor (exit twin, v4.41) ===", DefaultValue = 0.30)] // MQL5:31114 Target TP1-reach rate (partial economics need ~0.19)
            public double InpTP1GovTargetRate { get; set; }

            [Parameter("InpTP1GovMinMult", Group = "=== TP1 reach-rate governor (exit twin, v4.41) ===", DefaultValue = 0.60)] // MQL5:31115 Floor multiplier on TP1 distance
            public double InpTP1GovMinMult { get; set; }

            [Parameter("InpTP1GovMaxMult", Group = "=== TP1 reach-rate governor (exit twin, v4.41) ===", DefaultValue = 1.30)] // MQL5:31116 Cap multiplier on TP1 distance
            public double InpTP1GovMaxMult { get; set; }

            [Parameter("InpTP1GovMinSamples", Group = "=== TP1 reach-rate governor (exit twin, v4.41) ===", DefaultValue = 12)] // MQL5:31117 Reach evidence needed before the controller moves
            public int InpTP1GovMinSamples { get; set; }

            [Parameter("InpTP1GovGain", Group = "=== TP1 reach-rate governor (exit twin, v4.41) ===", DefaultValue = 0.35)] // MQL5:31118 Controller gain (per-close step = gain x rate error)
            public double InpTP1GovGain { get; set; }

            #endregion

        }

    // ---- Enums.Generated.cs ----
        // MQL5:1952
        public enum ENUM_LIQ_TIER
        {
        LIQ_TIER_4_MINOR    = 0,   // weak micro-swing
        LIQ_TIER_3_INTERNAL = 1,   // ordinary M1/M5 swing
        LIQ_TIER_2_SESSION  = 2,   // Asia/London/NY extreme, EQH/EQL
        LIQ_TIER_1_EXTERNAL = 3    // PDH/PDL/PWH/PWL, major HTF swing
        }

        // MQL5:1960
        public enum ENUM_LIQ_KIND
        {
        LIQ_KIND_SWING_HIGH = 0,
        LIQ_KIND_SWING_LOW  = 1,
        LIQ_KIND_EQH        = 2,
        LIQ_KIND_EQL        = 3,
        LIQ_KIND_PDH        = 4,
        LIQ_KIND_PDL        = 5,
        LIQ_KIND_PWH        = 6,
        LIQ_KIND_PWL        = 7,
        LIQ_KIND_ASIA_H     = 8,
        LIQ_KIND_ASIA_L     = 9
        }

        // MQL5:1974
        public enum ENUM_LIQ_LIFECYCLE
        {
        LIQ_LC_CREATED       = 0,
        LIQ_LC_ACTIVE        = 1,
        LIQ_LC_APPROACHED    = 2,
        LIQ_LC_ATTACKED      = 3,
        LIQ_LC_RAIDED        = 4,
        LIQ_LC_RECLAIM_PEND  = 5,
        LIQ_LC_RECLAIMED     = 6,
        LIQ_LC_BREAK_ACCEPT  = 7,
        LIQ_LC_EXPIRED       = 8,
        LIQ_LC_CONSUMED      = 9
        }

        // MQL5:1989
        public enum ENUM_FVG_LIFECYCLE
        {
        FVG_LC_FRESH          = 0,
        FVG_LC_QUALIFIED      = 1,
        FVG_LC_APPROACHED     = 2,
        FVG_LC_RETESTING      = 3,
        FVG_LC_REACTION_PEND  = 4,
        FVG_LC_REACTION_CONF  = 5,
        FVG_LC_PARTIAL_MIT    = 6,
        FVG_LC_DEEP_MIT       = 7,
        FVG_LC_ACCEPTED       = 8,
        FVG_LC_INVALID        = 9,
        FVG_LC_EXPIRED        = 10
        }

        // MQL5:2004
        public enum ENUM_FVG_PEN_CLASS
        {
        FVG_PEN_NONE       = 0,   // no touch yet
        FVG_PEN_SHALLOW    = 1,   // top 30% of zone
        FVG_PEN_NORMAL     = 2,   // 30-60%
        FVG_PEN_DEEP       = 3,   // 60-85%
        FVG_PEN_ACCEPTANCE = 4,   // multiple closes deep inside
        FVG_PEN_INVALID    = 5    // close through the far edge
        }

        // MQL5:2017
        public enum ENUM_STRUCT_LEVEL
        {
        STRUCT_LEVEL_MICRO    = 0,
        STRUCT_LEVEL_INTERNAL = 1,
        STRUCT_LEVEL_SWING    = 2,
        STRUCT_LEVEL_EXTERNAL = 3,
        STRUCT_LEVEL_HTF      = 4
        }

        // MQL5:2026
        public enum ENUM_BREAK_QUALITY
        {
        BREAK_FAILED          = 0,
        BREAK_WEAK_BOS        = 1,
        BREAK_VALID_BOS       = 2,
        BREAK_STRONG_BOS      = 3,
        BREAK_POTENTIAL_CHOCH = 4,
        BREAK_CONFIRMED_CHOCH = 5
        }

        // MQL5:2087
        public enum SMC15_TIER
        {
        SMC15_TIER_NONE=0,
        SMC15_TIER_1=1,
        SMC15_TIER_2=2,
        SMC15_TIER_3=3,
        }

        // MQL5:2088
        public enum SMC15_DIR
        {
        SMC15_LONG=0,
        SMC15_SHORT=1,
        }

        // MQL5:2089
        public enum SMC15_BIAS
        {
        SMC15_BIAS_NONE=0,
        SMC15_BIAS_BULL=1,
        SMC15_BIAS_BEAR=2,
        }

        // MQL5:2090
        public enum SMC15_PD
        {
        SMC15_PD_DISCOUNT=0,
        SMC15_PD_EQ=1,
        SMC15_PD_PREMIUM=2,
        }

        // MQL5:2091
        public enum SMC15_POOL_KIND
        {
        POOL_PDH=0, POOL_PDL=1, POOL_PWH=2, POOL_PWL=3,
        POOL_ASIA_H=4, POOL_ASIA_L=5, POOL_EQH=6, POOL_EQL=7
        }

        // MQL5:3086
        public enum ENUM_SESSION_QUALITY
        {
        SESSION_CLOSED   = 0,   // market closed / weekend guard
        SESSION_LOW      = 1,   // asian hours, deep off-hours
        SESSION_EXTENDED = 2,   // regular london/ny hours outside kill zones
        SESSION_CORE     = 3    // kill zones + london/ny overlap
        }

        // MQL5:3094
        public enum ENUM_VOLUME_REGIME
        {
        VOL_THIN     = 0,       // < 0.65 x baseline
        VOL_NORMAL   = 1,       // 0.65 .. 1.60 x baseline
        VOL_ELEVATED = 2,       // 1.60 .. 3.00 x baseline
        VOL_EXTREME  = 3        // > 3.00 x baseline
        }

        // MQL5:3102
        public enum ENUM_HTF_BIAS
        {
        HTF_BEAR    = -1,
        HTF_NEUTRAL = 0,
        HTF_BULL    = 1
        }

        // MQL5:3109
        public enum ENUM_STRUCT_DIR
        {
        STRUCT_BEAR    = -1,
        STRUCT_NEUTRAL = 0,
        STRUCT_BULL    = 1
        }

        // MQL5:3117
        public enum ENUM_EVENT_TYPE
        {
        EV_NONE = 0,
        EV_SWEEP_BSL,          // buy-side liquidity raided (bearish implication)
        EV_SWEEP_SSL,          // sell-side liquidity raided (bullish implication)
        EV_DISP_UP,            // bullish displacement candle closed
        EV_DISP_DN,            // bearish displacement candle closed
        EV_BOS_UP,             // bullish break of structure
        EV_BOS_DN,             // bearish break of structure
        EV_CHOCH_UP,           // bullish change of character
        EV_CHOCH_DN,           // bearish change of character
        EV_FVG_UP_CREATED,     // bullish FVG formed
        EV_FVG_UP_RETEST,      // price returned into bullish FVG
        EV_FVG_DN_CREATED,     // bearish FVG formed
        EV_FVG_DN_RETEST,      // price returned into bearish FVG
        EV_OB_UP_CREATED,      // bullish order block identified
        EV_OB_UP_RETEST,       // price returned into bullish OB
        EV_OB_DN_CREATED,      // bearish order block identified
        EV_OB_DN_RETEST,       // price returned into bearish OB
        EV_SESS_CORE_OPEN      // core session (kill zone) just opened
        }

        // MQL5:3139
        public enum ENUM_ZONE_TYPE
        {
        ZONE_FVG = 0,
        ZONE_OB
        }

        // MQL5:3145
        public enum ENUM_ZONE_STATE
        {
        ZONE_FRESH    = 0,     // created, not yet revisited
        ZONE_RETESTED = 1,     // price returned into the zone, still valid
        ZONE_FILLED   = 2,     // traded through - invalid (FVG filled / OB mitigated)
        ZONE_EXPIRED  = 3      // aged out
        }

        // MQL5:3153
        public enum ENUM_ARCHETYPE
        {
        ARCH_NONE = 0,
        ARCH_SWEEP_REV,        // liquidity sweep reversal
        ARCH_FVG_RETEST,       // FVG retest continuation
        ARCH_OB_REJECT,        // order-block rejection
        ARCH_BREAKOUT,         // BOS breakout continuation
        ARCH_CHOCH_REV,        // change-of-character reversal
        ARCH_SESS_DISP,        // session-open displacement
        ARCH_IFVG,             // v4.47 [IFVG]: inverse FVG - failed-FVG reversal engine
        ARCH_VA_REV,           // v4.97 [VP-4]: volume-profile value-area reversal (video model)
        ARCH_COUNT             // sentinel - must be last
        }

        // MQL5:3167
        public enum ENUM_TIER
        {
        TIER_NONE  = 0,
        TIER_WATCH = 1,        // logged only by default
        TIER_B     = 2,        // tradeable if enabled and conditions allow
        TIER_A     = 3,        // tradeable
        TIER_APLUS = 4         // tradeable anywhere, overrides soft blocks
        }

        // MQL5:3177
        public enum ENUM_REJECT
        {
        REJ_NONE = 0,
        REJ_SESSION,
        REJ_SPREAD,
        REJ_VOLUME,
        REJ_NEWS,
        REJ_SCORE,
        REJ_RR,
        REJ_HTF,
        REJ_STRUCTURE,
        REJ_LIQUIDITY,
        REJ_STATE,
        REJ_DD,
        REJ_CONSEC,
        REJ_MARGIN,
        REJ_EXPOSURE,
        REJ_DUPLICATE,
        REJ_DAILY_LIMIT,
        REJ_CAMPAIGN,
        REJ_BROKER,
        REJ_EXECUTION,
        REJ_MARKET_CLOSED,
        REJ_EXPIRED,
        REJ_INVALIDATED,
        REJ_AT_BAN,            // v3.10: algo-trading disable detected (exec level)
        REJ_KILL,              // v4.42: symbol kill-switch (proven negative expectancy)
        REJ_COUNT              // sentinel - must be last
        }

        // MQL5:3207
        public enum ENUM_TRIG
        {
        TRIG_MARKET    = 0,    // enter at market on detection
        TRIG_TOUCH_DN  = 1,    // wait for price to fall to trig_level (buy side)
        TRIG_TOUCH_UP  = 2     // wait for price to rise to trig_level (sell side)
        }

        // MQL5:3214
        public enum ENUM_CAND_STATE
        {
        CAND_ACTIVE = 0,
        CAND_FIRED,
        CAND_EXPIRED,
        CAND_INVALID,
        CAND_BLOCKED       // permanent block (risk policy) - kept for telemetry
        }

        // MQL5:3223
        public enum ENUM_VOL_MODE
        {
        VOL_SOFT = 0,          // volume is a quality factor only
        VOL_HARD = 1           // volume additionally hard-gates THIN regime
        }

        // MQL5:3230
        public enum ENUM_DRAW_THEME
        {
        DRAW_THEME_DARK  = 0,   // DARK (tuned for dark charts, spec default)
        DRAW_THEME_LIGHT = 1    // LIGHT (light-chart preset)
        }

        // MQL5:3236
        public enum ENUM_DRAW_TIER_MIN
        {
        DRAW_MIN_WATCH = 1,     // WATCH and above
        DRAW_MIN_B     = 2,     // B and above
        DRAW_MIN_A     = 3,     // A and above
        DRAW_MIN_APLUS = 4      // A+ only
        }

        // MQL5:3244
        public enum ENUM_SESS_MODE
        {
        SESS_QUALITY  = 0,     // core/extended/low quality model
        SESS_KILLZONE = 1,     // core sessions only
        SESS_ANYTIME  = 2      // session never blocks (still logged)
        }

        // MQL5:3251
        public enum ENUM_THR_MODE
        {
        THR_FIXED    = 0,      // static threshold, tuner disabled
        THR_ADAPTIVE = 1       // bounded adaptive threshold
        }

        // MQL5:3260
        public enum ENUM_IFVG_GATE_MODE
        {
        IFVG_GATE_HARD = 0,    // legacy hard reject (v4.49 A/B baseline)
        IFVG_GATE_SOFT = 1,    // default: evidence buys size, absence downsizes
        IFVG_GATE_OFF  = 2     // gate disabled
        }

        // MQL5:3273
        public enum ENUM_IFVG_TRAP
        {
        IFVG_TRAP_NONE     = 0,   // clean close-through: no fake-out signature
        IFVG_TRAP_NEEDLE   = 1,   // long wick beyond the far edge, body inside = liquidity raid
        IFVG_TRAP_ABSORB   = 2,   // absorption bar: big range, tiny close-progress, heavy wick balance
        IFVG_TRAP_DRIFT    = 3,   // multiple small bodies walking through = indecision, not reversal
        IFVG_TRAP_EXHAUST  = 4,   // move already travelled > K x ATR before the close-through
        IFVG_TRAP_CHOP     = 5,   // inverse efficiency << 1 : two-way traffic, no displacement
        IFVG_TRAP_SQUEEZE  = 6    // synthetic/CFD-only: feed extends beyond the real print
        }

        // MQL5:3284
        public enum ENUM_IFVG_SUBTYPE
        {
        IFVG_SUB_SWEEP_REVERSAL = 0,  // swept a major pool, then flipped  -> premium geometry
        IFVG_SUB_HTF_SANDWICH   = 1,  // M1 inversion AT a doctrine-TF FVG    -> premium geometry
        IFVG_SUB_TREND_CONT     = 2,  // inversion agrees with HTF bias       -> trend continuation
        IFVG_SUB_RANGE_FADE     = 3,  // inversion at the edge of a proven range
        IFVG_SUB_TRAP_FADE      = 4,  // a TRAP was printed and then failed   -> highest win-rate class
        IFVG_SUB_MINOR          = 5   // nothing special: smallest size, widest filters
        }

        // MQL5:3294
        public enum ENUM_IFVG_EXITMODE
        {
        IFVG_EXIT_STANDARD = 0,  // legacy TP1/TP2 geometry
        IFVG_EXIT_SCALP_1R = 1,  // bank ~1R and leave: for chop-prone symbols
        IFVG_EXIT_RUNNER   = 2   // wide TP2, let the trail harvest
        }

        // MQL5:3301
        public enum ENUM_IFVG_FEED
        {
        IFVG_FEED_NA       = 0,   // not scanned yet / branch disabled
        IFVG_FEED_CLEAN    = 1,   // spread/ATR and wick ratios inside a real-market band
        IFVG_FEED_SYNTH    = 2,   // synthetic-style feed (price grid, late prints)
        IFVG_FEED_BROKEN   = 3    // tick data unusable this session: do not open new risk
        }

        // MQL5:3336
        public enum ENUM_NEWS_MODE
        {
        NEWS_OFF    = 0,       // filter disabled
        NEWS_FILE   = 1,       // CSV calendar file
        NEWS_STRICT = 2        // CSV calendar, hard block around events
        }

        // MQL5:3346
        public enum ENUM_RISK_BASE
        {
        RISK_BASE_BALANCE = 0, // size from account balance (deposited)
        RISK_BASE_EQUITY  = 1  // size from floating equity (v2 behaviour)
        }

        // MQL5:3354
        public enum ENUM_SYM_CLASS
        {
        SYM_FX    = 0,         // 6-letter FX pair
        SYM_INDEX = 1,         // equity / cash index CFD
        SYM_METAL = 2,         // gold, silver, platinum, palladium
        SYM_ENERGY= 3,         // oil / gas CFDs
        SYM_SYNTHETIC = 4,     // v4.92: synthetic index (Boom/Crash/Volatility/Step...)
        SYM_OTHER = 5          // anything else the user lists
        }

        // MQL5:3365
        public enum ENUM_SYM_STATE
        {
        SYM_OFF     = 0,       // disabled / unresolvable
        SYM_WARMUP  = 1,       // history backfill in progress
        SYM_STALE   = 2,       // no fresh ticks (closed market / feed gap)
        SYM_SCANNING= 3,       // armed, no active candidate
        SYM_ARMED   = 4,       // active candidate(s) waiting for trigger
        SYM_INPOS   = 5        // holding position(s) on this symbol
        }

        // MQL5:3379
        public enum ENUM_REGIME
        {
        REGIME_TRENDING    = 0,   // directional efficiency high, structure aligned
        REGIME_RANGING     = 1,   // low efficiency, range boundaries dominate
        REGIME_EXPANSION   = 2,   // volatility percentile high, ranges expanding
        REGIME_CONTRACTION = 3,   // volatility percentile low, ranges compressing
        REGIME_TRANSITION  = 4    // candidate regime pending confirmation
        }

        // MQL5:3389
        public enum ENUM_SWEEP_STATE
        {
        SWST_NONE              = 0,
        SWST_RAIDED            = 1,   // liquidity taken, outcome unknown yet
        SWST_RECLAIM_PENDING   = 2,   // first close back inside the level
        SWST_RECLAIM_CONFIRMED = 3,   // reclaim + opposite displacement / micro BOS
        SWST_REACTION_CONFIRMED= 4,   // strong reaction beyond the level (entry grade)
        SWST_BREAKOUT_ACCEPTED = 5,   // repeated closes beyond: genuine break
        SWST_FAILED            = 6,   // reclaim failed, price accepted beyond
        SWST_EXPIRED           = 7    // tracking window elapsed
        }

        // MQL5:3402
        public enum ENUM_SWEEP_CLASS
        {
        SWCLS_NONE      = 0,
        SWCLS_REVERSAL  = 1,         // raid + reclaim + opposite displacement
        SWCLS_BREAKOUT  = 2,         // acceptance beyond the level
        SWCLS_AMBIGUOUS = 3          // evidence conflicts: WAIT
        }

        // MQL5:3411
        public enum ENUM_LIQ_CLASS
        {
        LIQ_INTERNAL = 0,            // ordinary M1 internal swing
        LIQ_EXTERNAL = 1,            // far / long-standing major level
        LIQ_EQUAL    = 2,            // equal highs / lows cluster (2+ touches)
        LIQ_SESSION  = 3             // young level formed this session
        }

        // MQL5:3420
        public enum ENUM_OP_MODE
        {
        OPMODE_AGGRESSIVE = 0,
        OPMODE_BALANCED   = 1,
        OPMODE_DEFENSIVE  = 2
        }

        // MQL5:3428
        public enum ENUM_CAND_STAGE
        {
        STAGE_DETECTED   = 0,        // pattern recognised, gates pending
        STAGE_QUALIFYING = 1,        // archetype gates passed, scoring in progress
        STAGE_ARMED      = 2,        // validated + stored, awaiting trigger
        STAGE_READY      = 3         // trigger conditions met this pass
        }

        // MQL5:3778
        public enum ENUM_SYN_FAMILY
        {
        SYNFAM_NONE = 0,      // not a synthetic (real FX / index / metal / energy)
        SYNFAM_VOL,           // Volatility NN Index (incl. "VIX"-named volatility symbols)
        SYNFAM_BOOM,          // Boom NN Index   (drifts down, spikes up)
        SYNFAM_CRASH,         // Crash NN Index  (drifts up,  spikes down)
        SYNFAM_STEP,          // Step Index      (fixed-step tick moves)
        SYNFAM_JUMP,          // Jump NN Index   (jump-diffusion process)
        SYNFAM_RANGE          // Range Break NN Index
        }

        // MQL5:6555
        public enum ENUM_FP_PROFILE
        {
        FP_PROF_FLAT  = 0,     // flat TF/warm-up/min-score inputs
        FP_PROF_AUTO  = 1,     // per-symbol map: SymCtx.class -> market preset
        FP_PROF_SYNTH = 2,     // force the SYNTHETIC preset on every symbol
        FP_PROF_FOREX = 3,     // force the FOREX preset on every symbol
        FP_PROF_INDEX = 4,     // force the INDEX preset on every symbol
        FP_PROF_METAL = 5      // force the METAL preset on every symbol
        }

        // MQL5:11573
        public enum ENUM_IFVG_CLASS
        {
        IFC_FX_MAJOR = 0,   // EURUSD, GBPUSD, USDJPY ...
        IFC_FX_CROSS = 1,   // EURGBP, GBPJPY, AUDCAD ...
        IFC_METAL    = 2,   // XAUUSD, XAGUSD
        IFC_INDEX    = 3,   // US30, NAS100, GER40, SPX
        IFC_SYNTH    = 4,   // Boom/Crash, Volatility 75, Step, Jump ...
        IFC_CRYPTO   = 5,
        IFC_OTHER    = 6
        }

    // ---- Constants.Generated.cs ----
        public static class ElsConstants
        {
            public const bool SMC_DOCTRINE_15_MQH = true; // was a bare #define flag // MQL5:1847
            public const int SMC15_ZONE_CAP = 256; // MQL5:1849
            public const int SMC15_POOL_SLOTS = 8; // MQL5:1850
            public const int SMC15_FVG_MAX = 8; // MQL5:1851 v4.50 [IFVG VIDEO]: live doctrine-TF FVGs per symbol
            public const int CEG_LIVE = 0; // MQL5:1859 cohort cell is fully live
            public const int CEG_PROB = 1; // MQL5:1860 probation: reduced size
            public const int CEG_QUAR = 2; // MQL5:1861 quarantine: entries blocked
            public const int CEG_PAROLE = 3; // MQL5:1862 parole: probe fleet allowed
            public const double TIER_MULT_APLUS = 1.00; // MQL5:1869 A+ trades anywhere at full size
            public const double TIER_MULT_A = 0.85; // MQL5:1870 A tier: near-full size in any session
            public const double TIER_MULT_B_CORE = 0.75; // MQL5:1871 B tier inside kill zones
            public const double TIER_MULT_B_EXT = 0.50; // MQL5:1872 B tier in extended hours
            public const double TIER_MULT_B_LOW = 0.30; // MQL5:1873 B tier in LOW session (was a hard 0)
            public const double TIER_MULT_WATCH = 0.50; // MQL5:1874 v4.56 [P1.2]: WATCH CORE size (EXT 0.35 / LOW 0.25 in TierSizeMultiplier)
            public const int SPREAD_RING_SIZE = 500; // MQL5:1876 rolling tick samples per symbol
            public const int SPREAD_RANK_MIN = 50; // MQL5:1877 samples before percentile is trusted
            public const int SPREAD_SORT_SEC = 30; // MQL5:1878 re-rank interval, seconds
            public const int SPREAD_PCT_HARD = 97; // MQL5:1879 hard block: broker stress percentile
            public const int SPREAD_PCT_OFFHRS = 85; // MQL5:1880 off-hours soft-block percentile
            public const double DOCTRINE_PEN_IMB = 8.0; // MQL5:1882 missing imbalance footprint
            public const double DOCTRINE_PEN_IDM = 6.0; // MQL5:1883 IDM not swept yet
            public const double DOCTRINE_PEN_T3 = 5.0; // MQL5:1884 T3 confluence shortfall
            public const double DOCTRINE_PEN_PD = 4.0; // MQL5:1885 wrong side of equilibrium
            public const double DOCTRINE_PEN_BIAS = 5.0; // MQL5:1886 counter HTF structure
            public const double DOCTRINE_PEN_KZ = 5.0; // MQL5:1887 outside kill zones
            public const double VWAP_SIGMA_NEUTRAL = 0.25; // MQL5:1889 |z| below this = neutral (no adjust)
            public const double VWAP_SIGMA_VETO = 2.0; // MQL5:1890 hard veto: 2-sigma counter-VWAP extension
            public const double VWAP_SCORE_ADJ = 5.0; // MQL5:1891 aligned + / opposed -
            public const int PCT_RANK_LOOKBACK = 200; // MQL5:1893 ranking window, bars
            public const int ATR_PCT_LOW = 20; // MQL5:1894 dead-vol percentile floor
            public const int ATR_PCT_HIGH = 80; // MQL5:1895 climax-vol percentile ceiling
            public const double ATR_THR_ADJ = 3.0; // MQL5:1896 threshold adj at percentile extremes
            public const int BBW_PCT_COMPRESS = 15; // MQL5:1897 compression percentile
            public const int BBW_PCT_EXPAND = 85; // MQL5:1898 exhaustion percentile
            public const int BBW_PCT_BREAK_MAX = 40; // MQL5:1899 BREAKOUT requires width rank below this
            public const double BBW_BOOST_COMPRESS = 8.0; // MQL5:1900 breakout-class boost in compression
            public const double BBW_PENALTY_EXPAND = 10.0; // MQL5:1901 breakout suppression at exhaustion
            public const int RSI_PERIOD = 14; // MQL5:1903
            public const int RSI_DIV_FRESH_BARS = 30; // MQL5:1904 divergence validity after confirmation
            public const double RSI_DIV_BOOST_SWP = 10.0; // MQL5:1905 SWEEP_REV divergence boost
            public const double RSI_DIV_BOOST_REV = 8.0; // MQL5:1906 CHOCH_REV divergence boost
            public const int H4_ATR_LOW_PCT = 20; // MQL5:1908 only reversal archetypes below this
            public const int H4_ATR_HIGH_PCT = 80; // MQL5:1909 reversal archetypes pause above this
            public const int RS_LOOKBACK_BARS = 20; // MQL5:1911
            public const double RS_LEAD_UP = 1.05; // MQL5:1912 leader threshold for BUY boosts
            public const double RS_LEAD_DN = 0.95; // MQL5:1913 laggard threshold for SELL boosts
            public const double RS_LEAD_BOOST = 5.0; // MQL5:1914
            public const int MAX_SWEEP_TRACK = 12; // MQL5:1917 concurrent sweep-state tracks per symbol
            public const int CTXSTAT_NODES = 240; // MQL5:1918 (arch, regime, session, dir) stat nodes
            public const int CTXSTAT_MIN_GLOB = 30; // MQL5:1919 min combined samples for contextual trust
            public const int RECENT_R_RING = 64; // MQL5:1920 closed-trade R ring (operating mode)
            public const double SWST_RECLAIM_ATR = 0.10; // MQL5:1921 close back inside by >= 0.10 ATR = reclaim
            public const double SWST_REACT_ATR = 0.30; // MQL5:1922 reaction closes >= 0.30 ATR beyond level
            public const double SWST_FAIL_ATR = 0.15; // MQL5:1923 post-reclaim acceptance depth = FAILED
            public const double SWST_BEYOND_ATR = 0.25; // MQL5:1924 maintained distance for breakout acceptance
            public const int CHAIN_MAX_SPREAD = 12; // MQL5:1925 bars across which a causal chain stays coherent
            public const double CHAIN_BONUS = 2.5; // MQL5:1926 points per coherent chain link (max +12.5)
            public const double CHAIN_DISC2 = 0.75; // MQL5:1927 2nd strongest chained factor keeps 75%
            public const double CHAIN_DISC3 = 0.60; // MQL5:1928 3rd keeps 60%
            public const double CHAIN_DISC4 = 0.50; // MQL5:1929 4th+ keeps 50%
            public const double ENV_MOD_MIN_DFLT = 0.75; // MQL5:1930 environment modifier floor
            public const double ENV_MOD_MAX_DFLT = 1.25; // MQL5:1931 environment modifier ceiling
            public const double LIQ_EXT_SEP_ATR = 3.00; // MQL5:1932 EXTERNAL classification separation, x ATR
            public const int LIQ_EXT_AGE = 90; // MQL5:1933 EXTERNAL classification age, bars
            public const int LIQ_SESS_AGE = 60; // MQL5:1934 SESSION classification age, bars
            public const int LIQ_QUAL_FLOOR = 35; // MQL5:1935 aggregates: below this = minor liquidity
            public const double OPMODE_THR_AGG = -4.0; // MQL5:1936 aggressive posture threshold credit
            public const double OPMODE_THR_DEF = 6.0; // MQL5:1937 defensive posture threshold charge
            public const double OPMODE_SIZE_DEF = 0.60; // MQL5:1938 defensive posture size multiplier
            public const double OPMODE_EXP_HOT = 3.0; // MQL5:1939 +R over ring window enters aggressive
            public const double OPMODE_EXP_COLD = -3.0; // MQL5:1940 -R over ring window enters defensive
            public const int MTF_H4_THR_SEC = 900; // MQL5:1941 H4 bias refresh throttle
            public const int MTF_H1_THR_SEC = 300; // MQL5:1942 H1 bias refresh throttle
            public const int MTF_M5_THR_SEC = 60; // MQL5:1943 M5 bias refresh throttle
            public const int MTF_COPY_BARS = 34; // MQL5:1944 bars copied per MTF EMA pass
            public const double CTX_SCORE_CAP = 5.0; // MQL5:1945 contextual expectancy score cap (+/-)
            public const int LIQ_POOL_CAP = 96; // MQL5:1947 per-symbol persistent pool capacity
            public const double LIQ_DECAY_HL_HRS = 24.0; // MQL5:1948 quality-score half-life, hours (default input)
            public const double LIQ_MIN_SCORE_TR = 25.0; // MQL5:1949 min score to be a valid trading target (default input)
            public const double LIQ_TGT_DIST_MAX = 12.0; // MQL5:1950 max target distance, x ATR (default input)
            public const int STRUCT_BREAK_CAP = 64; // MQL5:2015
            public const int DISP_EVENT_CAP = 64; // MQL5:2037
            public const double LIQ_RAID_CLOSE_ATR = 0.05; // MQL5:2040 pool RAIDED when a CLOSE passes this far beyond
            public const double LIQ_RECLAIM_ATR = 0.10; // MQL5:2041 RAIDED -> RECLAIM_PENDING close-back distance
            public const int LIQ_RECLAIM_BARS = 2; // MQL5:2042 reclaim persistence for RECLAIMED
            public const double LIQ_CONSUME_ATR = 0.30; // MQL5:2043 deep acceptance -> CONSUMED (never a target again)
            public const int CTX_RICH_NODES = 320; // MQL5:2044 rich contextual leaf nodes (L5 hierarchy)
            public const int META_ACC_RING = 64; // MQL5:2045 meta v2 rolling prediction-vs-label window
            public const double ZREACT_WICK_MAX = 30.0; // MQL5:2046 shared reaction score component weights
            public const double ZREACT_ENGULF_MAX = 20.0; // MQL5:2047
            public const double ZREACT_MOMENTUM_MAX = 20.0; // MQL5:2048
            public const double ZREACT_VELOCITY_MAX = 15.0; // MQL5:2049
            public const double ZREACT_FOLLOW_MAX = 15.0; // MQL5:2050
            public const int SCAN_FAST_MS = 250; // MQL5:2051 adaptive scan: approach-mode timer period
            public const int SCAN_SLOW_MS = 1000; // MQL5:2052 adaptive scan: idle-mode timer period
            public const double SCAN_APPROACH_ATR = 1.00; // MQL5:2053 v4.62 [S1]: armed candidate within this -> fast scan (0.50 -> 1.00: the 250ms fast scan engages twice as early - think fast)
            public const int SCAN_SLOW_AFTER_SEC = 5; // MQL5:2054 hysteresis: seconds of clear runway before slowing
            public const int META_HOLDOUT_CAP = 32; // MQL5:2057 walk-forward holdout ring capacity (outcomes)
            public const int META_OOS_RING = 64; // MQL5:2058 rolling TRUE out-of-sample accuracy ring (gate authority)
            public const int META_FEATURE_N = 24; // MQL5:2064 v4.41: 20 -> 24 (+ EE bridge: probe score, path, regime, strict)
            public const double META_LOGIT_CLAMP = 12.0; // MQL5:2065 v4.31: |logit| clamp for Platt calibration math
            public const int PENDING_FILL_CAP = 16; // MQL5:2068
            public const int PENDING_FILL_TTL = 120; // MQL5:2069 seconds before an unconfirmed send is dropped
            public const int SMC15_C_IDM_SWEPT = 25; // MQL5:2073
            public const int SMC15_C_TIER = 26; // MQL5:2074
            public const int SMC15_C_PD_STATE = 27; // MQL5:2075
            public const int SMC15_C_HTF_BIAS = 28; // MQL5:2076
            public const int SMC15_C_KZ_STATE = 29; // MQL5:2077
            public const int SMC15_C_POOL_SWEPT = 30; // MQL5:2078
            public const int SMC15_C_ASIA_RANGE = 31; // MQL5:2079
            public const int SMC15_C_SMT = 32; // MQL5:2080
            public const int SMC15_C_AMD = 33; // MQL5:2081
            public const int SMC15_C_IFC_TARGET = 34; // MQL5:2082
            public const int SMC15_C_GATE_BLOCK = 35; // MQL5:2083
            public const int SMC15_C_PREFLIGHT = 36; // MQL5:2084
            public const string ELS_VERSION_STR = "5.01"; // MQL5:3439
            public const int MAX_EVENTS = 256; // MQL5:3440 event journal ring capacity (per symbol)
            public const int MAX_SWINGS = 64; // MQL5:3441 swing high/low history capacity
            public const int MAX_ZONES = 48; // MQL5:3442 FVG/OB zone store capacity
            public const int MAX_CANDIDATES = 12; // MQL5:3443 concurrent setup candidates (per symbol)
            public const int MAX_POS_TRACK = 96; // MQL5:3444 tracked positions (portfolio)
            public const int MAX_NEWS = 256; // MQL5:3445 news events from CSV
            public const int VOL_WINDOW = 60; // MQL5:3446 M1 bars for volume baseline
            public const int M1_HISTORY = 300; // MQL5:3447 M1 bars copied per update
            public const int M15_HISTORY = 64; // MQL5:3448 M15 bars copied per update
            public const int BACKFILL_BARS = 240; // MQL5:3449 bars replayed on first run (4 hours M1)
            public const int DEAL_DEDUP_CAP = 256; // MQL5:3450 processed deal tickets kept
            public const int SECONDS_PER_M1 = 60; // MQL5:3451
            public const int SECONDS_PER_M15 = 900; // MQL5:3452
            public const int DASH_MAX_OBJ = 420; // MQL5:3453 dashboard object registry capacity
            public const int MAX_SYMBOLS = 24; // MQL5:3454 hard cap on symbol contexts
            public const int GRID_ROWS = 14; // MQL5:3455 dashboard grid rows rendered
            public const int MAX_ALIASES = 8; // MQL5:3456 alias candidates per canonical name
            public const int MAX_SUFFIXES = 12; // MQL5:3457 broker suffix candidates
            public const int STALE_TICK_SEC = 180; // MQL5:3458 symbol considered stale after this
            public const int MAX_CATCHUP_BARS = 60; // MQL5:3459 C3 fix: max M1 bars replayed per pass gap
            public const int DIAG_RING = 256; // MQL5:3460 v3.11 diagnostics ring buffer capacity
            public const int DIAG_INFO = 0; // MQL5:3461 v3.11 severity: low-value detail
            public const int DIAG_WARN = 1; // MQL5:3462 v3.11 severity: needs attention
            public const int DIAG_ERR = 2; // MQL5:3463 v3.11 severity: fault
            public const int DIAG_TRADE = 3; // MQL5:3464 v3.11 severity: position lifecycle
            public const int DIAG_SYS = 4; // MQL5:3465 v3.11 severity: engine state change
            public static readonly System.Drawing.Color C_DASH_BG = System.Drawing.Color.FromArgb(16, 22, 34); // MQL5:3471 panel backdrop
            public static readonly System.Drawing.Color C_DASH_HDR = System.Drawing.Color.FromArgb(28, 40, 60); // MQL5:3472 header bar
            public static readonly System.Drawing.Color C_DASH_SECTION = System.Drawing.Color.FromArgb(26, 34, 52); // MQL5:3473 section title strip
            public static readonly System.Drawing.Color C_DASH_EDGE = System.Drawing.Color.FromArgb(54, 74, 106); // MQL5:3474 borders
            public static readonly System.Drawing.Color C_DASH_TXT = System.Drawing.Color.FromArgb(168, 182, 200); // MQL5:3475 label text
            public static readonly System.Drawing.Color C_DASH_VAL = System.Drawing.Color.FromArgb(228, 234, 242); // MQL5:3476 value text
            public static readonly System.Drawing.Color C_DASH_GOLD = System.Drawing.Color.FromArgb(216, 178, 74); // MQL5:3477 titles / A+ tier / armed
            public static readonly System.Drawing.Color C_DASH_OK = System.Drawing.Color.FromArgb(62, 204, 118); // MQL5:3478 positive / active / in-pos
            public static readonly System.Drawing.Color C_DASH_BAD = System.Drawing.Color.FromArgb(232, 88, 72); // MQL5:3479 negative / halt
            public static readonly System.Drawing.Color C_DASH_WARN = System.Drawing.Color.FromArgb(232, 184, 64); // MQL5:3480 caution / stale
            public static readonly System.Drawing.Color C_DASH_MUTED = System.Drawing.Color.FromArgb(118, 130, 148); // MQL5:3481 inactive / neutral / off
            public static readonly System.Drawing.Color C_DASH_INFO = System.Drawing.Color.FromArgb(86, 170, 235); // MQL5:3482 informational / scanning
            public static readonly System.Drawing.Color C_DASH_BAR_BG = System.Drawing.Color.FromArgb(10, 14, 22); // MQL5:3483 progress bar track
            public const int DRAW_ZONES = 1; // MQL5:3486 zone state pass ran (per closed bar)
            public const int DRAW_EVENTS = 2; // MQL5:3487 event journal appended
            public const int DRAW_CANDS = 4; // MQL5:3488 candidate armed / fired / expired / invalidated
            public const int DRAW_POS = 8; // MQL5:3489 position opened or closed
            public const int VIZ_CAP_FVG = 12; // MQL5:3490 live FVG rectangles kept (spec Table 1)
            public const int VIZ_CAP_OB = 12; // MQL5:3491 live OB rectangles kept
            public const int VIZ_CAP_LIQ = 8; // MQL5:3492 EQH/EQL pool lines kept
            public const int VIZ_CAP_SWP = 20; // MQL5:3493 sweep arrows kept
            public const int VIZ_CAP_DSP = 20; // MQL5:3494 displacement tags kept
            public const int VIZ_CAP_STR = 10; // MQL5:3495 CHoCH/BOS line+label pairs kept
            public const int VIZ_CAP_CAND = 3; // MQL5:3496 armed-candidate line sets kept
            public const int VIZ_CAP_POS = 6; // MQL5:3497 position tags kept
            public const int VIZ_STRUCT_EXT = 1800; // MQL5:3498 structure line extension, seconds
            public const int VIZ_LIQ_EXT = 900; // MQL5:3499 liquidity line extension, seconds
            public const int DRAW_SMC15 = 16; // MQL5:3500 v3.15: SMC doctrine layer state changed
            public const int VIZ_CAP_S15Z = 12; // MQL5:3501 v3.15: doctrine zone tier tags kept
            public const int VIZ_S15_EXT = 2700; // MQL5:3502 v3.15: doctrine line extension, seconds
            public const int DRAW_IFVG = 32; // MQL5:3504 v4.48: IFVG registry state changed
            public const int DRAW_VP = 64; // MQL5:3505 v4.97 [VP-3]: volume-profile state changed
            public const int VIZ_CAP_IFVG = 8; // MQL5:3506 live IFVG zone kits kept (newest first)
            public const int VIZ_IFVG_STOP_EXT = 900; // MQL5:3507 dotted stop-base line extension, seconds
            public const int VIZ_FAST_MS = 250; // MQL5:3508 adaptive hot-cadence floor, ms
            public const int VIZ_HOT_WINDOW_MS = 30000; // MQL5:3509 hot state persists this long, ms
            public const int IFVG_MAX = 24; // MQL5:4160 hard registry bound (per symbol)
            public const int IFVG_ST_INVERTED = 0; // MQL5:4161 far-edge close confirmed, stabilizing
            public const int IFVG_ST_ARMED = 1; // MQL5:4162 eligible: fast route / awaiting the retest
            public const int IFVG_ST_RETEST = 2; // MQL5:4163 price is back inside the flipped zone
            public const int IFVG_ST_CONSUMED = 3; // MQL5:4164 traded (confirmed fill)
            public const int IFVG_ST_INVALID = 4; // MQL5:4165 double inversion / premise dead
            public const int IFVG_ST_EXPIRED = 5; // MQL5:4166 aged out
            public const int META_MIN_TRAIN = 120; // MQL5:4558
            public const int CORR_GROUP_COUNT = 11; // MQL5:4944
            public const int VP_MAX_ROWS = 512; // MQL5:6654 hard row-array bound (price grid rows)
            public const int VP_LEVELS_MAX = 16; // MQL5:6655 VAH/VAL/POC + HVN/LVN node cap combined
            public const int FP_HIST_SIZE = 300; // MQL5:6994
            public const int FP_MAX_LEVELS = 4000; // MQL5:6995
            public const int AC_RT_STD = 0; // MQL5:8402 legacy route
            public const int AC_RT_FAST = 1; // MQL5:8403 BREAKOUT fast continuation
            public const int AC_RT_RETEST = 2; // MQL5:8404 BREAKOUT retest (provisional / near-accepted)
            public const int AC_RT_EARLY = 3; // MQL5:8405 CHOCH_REV early reversal
            public const int AC_RT_SLOW = 4; // MQL5:8406 FVG_RETEST moderate zone (confirm on touch)
            public const int AC_RT_N = 5; // MQL5:8407
            public const int AC_AK_N = 45; // MQL5:8408 v4.97 [VP-5]: 9 archetype slots x 5 routes
            public const int AC_CLS_N = 5; // MQL5:8409
            public const int AC_RG_N = 5; // MQL5:8410
            public const int AC_SS_N = 4; // MQL5:8411
            public const int AC_PX_CAP = 64; // MQL5:8412
            public const int AC_PEND_CAP = 24; // MQL5:8413
            public const int AC_SLM_STRUCT = 0; // MQL5:8415 structure as detected
            public const int AC_SLM_WIDEN = 1; // MQL5:8416 widened to the min / noise floor
            public const int AC_SLM_WIDE = 2; // MQL5:8417 structural stop kept beyond InpMaxSLATR
            public const int AC_SLM_CLAMP = 3; // MQL5:8418 legacy clamp (nothing wider was possible)
            public const int AC_SLM_FALLBACK = 4; // MQL5:8419 legacy clamp used because the structural stop could not be sized / met RR
            public const int AC_FN_RAW = 0; // MQL5:8421 detector produced a setup
            public const int AC_FN_QUAL = 1; // MQL5:8422 passed score / tier
            public const int AC_FN_ARMED = 2; // MQL5:8423 validated, armed candidate
            public const int AC_FN_TRIG = 3; // MQL5:8424 trigger fired / entry route released it
            public const int AC_FN_PLAN = 4; // MQL5:8425 executable plan built
            public const int AC_FN_SUBMIT = 5; // MQL5:8426 order submitted
            public const int AC_FN_FILL = 6; // MQL5:8427 confirmed fill
            public const int AC_FN_CLOSED = 7; // MQL5:8428 position completed
            public const int AC_FN_N = 8; // MQL5:8429
            public const int AC_NR_NOEVENT = 0; // MQL5:8431 near-miss codes (detector gate that stopped a setup)
            public const int AC_NR_NOLINK = 1; // MQL5:8432
            public const int AC_NR_STRUCT = 2; // MQL5:8433
            public const int AC_NR_NOACCEPT = 3; // MQL5:8434
            public const int AC_NR_RECLAIM = 4; // MQL5:8435
            public const int AC_NR_SWEEPREV = 5; // MQL5:8436
            public const int AC_NR_NOZONE = 6; // MQL5:8437
            public const int AC_NR_LOWSCORE = 7; // MQL5:8438
            public const int AC_NR_OPPOSING = 8; // MQL5:8439
            public const int AC_NR_FVGQ = 9; // MQL5:8440
            public const int AC_NR_FVGREACT = 10; // MQL5:8441
            public const int AC_NR_FVGDEPTH = 11; // MQL5:8442
            public const int AC_NR_FVGSTRUCT = 12; // MQL5:8443
            public const int AC_NR_RR = 13; // MQL5:8444
            public const int AC_NR_IFVGSTATE = 14; // MQL5:8445 v4.47 [IFVG]: no eligible inversion record
            public const int AC_NR_IFVGQ = 15; // MQL5:8446 v4.47 [IFVG]: confidence below the route floor
            public const int AC_NR_IFVGEXT = 16; // MQL5:8447 v4.47 [IFVG]: too extended beyond the zone
            public const int AC_NR_SWEEPNOEVT = 17; // MQL5:8448 v4.57 [G]: SWEEP_REV - no sweep event in the window
            public const int AC_NR_SWEEPCLS = 18; // MQL5:8449 v4.57 [G]: SWEEP_REV - classified accepted-continuation (never faded) / ambiguous (WAIT)
            public const int AC_NR_SWEEPMAG = 19; // MQL5:8450 v4.57 [G]: SWEEP_REV - magnitude envelope (noise pierce / real-break depth)
            public const int AC_NR_SWEEPCB = 20; // MQL5:8451 v4.57 [G]: SWEEP_REV - close-back below the reclaim threshold
            public const int AC_NR_SWEEPSIG = 21; // MQL5:8452 v4.57 [G]: SWEEP_REV - swept level not significant
            public const int AC_NR_SWEEPQ = 22; // MQL5:8453 v4.57 [G]: SWEEP_REV - FSM quality floor
            public const int AC_NR_SWEEPDISP = 23; // MQL5:8454 v4.57 [G]: SWEEP_REV - no post-sweep displacement confirmation
            public const int AC_NR_SWEEPCONF = 24; // MQL5:8455 v4.57 [G]: SWEEP_REV - neither CHoCH nor zone to confirm
            public const int AC_NR_VALEVEL = 25; // MQL5:8456 v4.97 [VP]: VA_REV - price not at any profile level
            public const int AC_NR_VAAPPROACH = 26; // MQL5:8457 v4.97 [VP]: VA_REV - level seen but approach too fast (overshoot)
            public const int AC_NR_VAEVIDENCE = 27; // MQL5:8458 v4.97 [VP]: VA_REV - no absorption/trap evidence at the level
            public const int AC_NR_VACONTROL = 28; // MQL5:8459 v4.97 [VP]: VA_REV - no control-shift (delta flip / fresh signal)
            public const int AC_NR_N = 29; // MQL5:8460
            public const int BRK_RVOL_HIST = 64; // MQL5:8462 break-bar RVOL samples per symbol (own distribution)
            public const int BRK_FAIL_RING = 8; // MQL5:8463 deduplicated failed-break event ids per symbol
            public const int IFVG_LBUCKETS = 24; // MQL5:11543
            public const int IFVG_SUBMAP_SLOTS = 128; // MQL5:11558
            public const int CEG_AK = 9; // MQL5:13894 must equal ARCH_COUNT (guarded in CEG_Init); v4.97 [VP-5]: 8 -> 9 (ARCH_VA_REV)
            public const int CEG_CELLS = (MAX_SYMBOLS * CEG_AK); // MQL5:13895
            public const int V501_FDIM = 9; // MQL5:14087
            public const int V501_DIST_RING = 512; // MQL5:14088
            public const int V501_SLIP_RING = 64; // MQL5:14252
            public const string POSSTATE_FILE = "ELS3_pos_v1.csv"; // MQL5:16725
            public const int POSSTATE_VER = 1; // MQL5:16726
            public const int POSSTATE_COLS = 35; // MQL5:16727
            public const int POSSTATE_SAVE_SEC = 60; // MQL5:16728
            public const int BEV5_SLOTS = 96; // MQL5:26853
            public const int VP_HISTO_MAX_ROWS = 24; // MQL5:29496 v4.97 PART6: hard ceiling for InpVPMaxHistRowsV97 (watchdog budget)
            public const int VP_BUBBLE_CAP = 6; // MQL5:29497 hard cap == InpVPBubbleMaxV97 default
            public const int DASH_W = 560; // MQL5:29959 panel width, px
            public const int DASH_HDR_H = 26; // MQL5:29960 header height
            public const int DASH_TITLE_H = 17; // MQL5:29961 section title strip height
            public const int DASH_ROW_H = 15; // MQL5:29962 standard row height
            public const int DASH_PAD_X = 10; // MQL5:29963 horizontal padding
            public const int DASH_GAP = 5; // MQL5:29964 gap between sections
            public const int DASH_LED_X = 16; // MQL5:29965 status LED size
            public const bool ELS_ENTRY_ENGINE_MQH = true; // was a bare #define flag // MQL5:31055
            public const bool EE_USE_CALENDAR = true; // was a bare #define flag // MQL5:31057 live news veto via the MQL5 economic calendar (not available in the tester)
            public const int EE_TAPE_CAP = 384; // MQL5:31123
            public const int EE_SHADOW_CAP = 40; // MQL5:31124
            public const int EE_SNAP_CAP = 32; // MQL5:31125
            public const int EE_STAT_N = 40; // MQL5:31126 5 asset classes x 8 archetype slots
            public const int EE_ARCH_STRIDE = 8; // MQL5:31127
            public const int EE_ACCEPT_CLOSES = 2; // MQL5:31128 closes beyond the level = acceptance against the trade
            public const int EE_STATE_N = (MAX_SYMBOLS*MAX_CANDIDATES); // MQL5:31129
            public const int EE_STATE_VER = 120; // MQL5:31130 v4.41: + per-symbol overlay block (v110 files still load)
            public const int EE_STAT_FIELDS = 17; // MQL5:31131
            public const int EE_ST_IDLE = 0; // MQL5:31133
            public const int EE_ST_PROBING = 1; // MQL5:31134
            public const int EE_ST_CONFIRMED = 2; // MQL5:31135
            public const int EE_ST_DONE = 3; // MQL5:31136
            public const int EE_PATH_NONE = 0; // MQL5:31138
            public const int EE_PATH_BAR = 1; // MQL5:31139
            public const int EE_PATH_FAST = 2; // MQL5:31140
            public const int EE_PATH_PASS = 3; // MQL5:31141
            public const int EE_AB_NONE = 0; // MQL5:31143
            public const int EE_AB_KNIFE = 1; // MQL5:31144
            public const int EE_AB_TIMEOUT = 2; // MQL5:31145
            public const int EE_AB_ACCEPT = 3; // MQL5:31146
            public const int EE_AB_LATE = 4; // MQL5:31147
            public const int EE_AB_HOLD = 5; // MQL5:31148
            public const int EE_AB_INVALID = 6; // MQL5:31149
            public const int EE_AB_NEWS = 7; // MQL5:31150
            public const int EE_RG_CHOP = 0; // MQL5:31152
            public const int EE_RG_DRIFT_W = 1; // MQL5:31153 drift WITH the trade direction
            public const int EE_RG_DRIFT_A = 2; // MQL5:31154 drift AGAINST the trade direction
            public const int EE_RG_QUIET = 3; // MQL5:31155
            public const int EE_RG_BURST = 4; // MQL5:31156
            public const int EE_RG_N = 5; // MQL5:31157
            public const int EE_SS_N = 4; // MQL5:31158 ASIA / LONDON / NY / LATE
            public const int TP1GOV_VER = 100; // MQL5:33194
            public const int TP1GOV_FIELDS = 3; // MQL5:33195 mult, att, hit per node
            public const int TG_VER = 100; // MQL5:33432
            public const int TG_H_N = (5 * 24); // MQL5:33433
            public const int TG_D_N = (5 * 5); // MQL5:33434
            public const int KS_VER = 100; // MQL5:33654
            public const int KS_CLEAN = 0; // MQL5:33655
            public const int KS_KILLED = 1; // MQL5:33656
            public const int KS_PAROLE = 2; // MQL5:33657
            public const int KS_FIELDS = 9; // MQL5:33658
            public const int RRC_VER = 100; // MQL5:34022
            public const int RRC_FIELDS = 10; // MQL5:34023
        }

    // ---- MqlCompat.cs ----
        // MQL5 MqlRates equivalent (series arrays are newest-first: [0] = forming bar).
        public struct MqlRates
        {
            public DateTime Time;
            public double Open;
            public double High;
            public double Low;
            public double Close;
            public long TickVolume;
            public int Spread;
            public long RealVolume;
        }

        // MQL5 MqlTick equivalent.
        public struct MqlTick
        {
            public DateTime Time;
            public double Bid;
            public double Ask;
            public double Last;
            public long Volume;
            public long TimeMsc;
            public uint Flags;
        }

        // MQL5 MqlDateTime (TimeToStruct) equivalent.
        public struct MqlDateTimeParts
        {
            public int Year, Mon, Day, Hour, Min, Sec, DayOfWeek, DayOfYear;
        }

        public static class MqlMath
        {
            // MQL5 NormalizeDouble: round to `digits` decimals, halves AWAY from zero.
            public static double NormalizeDouble(double value, int digits)
            {
                if (double.IsNaN(value) || double.IsInfinity(value)) return value;
                if (digits < 0) digits = 0;
                if (digits > 15) digits = 15;
                return Math.Round(value, digits, MidpointRounding.AwayFromZero);
            }

            // MQL5 MathRound: nearest integer, halves away from zero. Returns double in MQL5.
            public static double MathRound(double value)
            {
                return Math.Round(value, MidpointRounding.AwayFromZero);
            }

            public static double MathFloor(double value) { return Math.Floor(value); }
            public static double MathCeil(double value) { return Math.Ceiling(value); }
            public static double MathAbs(double value) { return Math.Abs(value); }
            public static int MathAbs(int value) { return Math.Abs(value); }
            public static long MathAbs(long value) { return Math.Abs(value); }
            public static double MathMax(double a, double b) { return Math.Max(a, b); }
            public static int MathMax(int a, int b) { return Math.Max(a, b); }
            public static long MathMax(long a, long b) { return Math.Max(a, b); }
            public static double MathMin(double a, double b) { return Math.Min(a, b); }
            public static int MathMin(int a, int b) { return Math.Min(a, b); }
            public static long MathMin(long a, long b) { return Math.Min(a, b); }
            public static double MathPow(double b, double e) { return Math.Pow(b, e); }
            public static double MathSqrt(double v) { return Math.Sqrt(v); }
            public static double MathLog(double v) { return Math.Log(v); }
            public static double MathExp(double v) { return Math.Exp(v); }
            public static bool MathIsValidNumber(double v)
            {
                return !double.IsNaN(v) && !double.IsInfinity(v);
            }

            // EA's own Clamp (MQL5:5434): double Clamp(const double v, const double lo, const double hi)
            public static double Clamp(double v, double lo, double hi)
            {
                if (v < lo) return lo;
                if (v > hi) return hi;
                return v;
            }

            public static int Clamp(int v, int lo, int hi)
            {
                if (v < lo) return lo;
                if (v > hi) return hi;
                return v;
            }

            public static long Clamp(long v, long lo, long hi)
            {
                if (v < lo) return lo;
                if (v > hi) return hi;
                return v;
            }
        }

        public static class MqlString
        {
            private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

            public static int StringLen(string s) { return s == null ? 0 : s.Length; }

            // MQL5 StringSubstr(string, start, length=-1). Out-of-range -> "" (no throw).
            public static string StringSubstr(string s, int start, int length = -1)
            {
                if (string.IsNullOrEmpty(s)) return "";
                if (start < 0) start = 0;
                if (start >= s.Length) return "";
                if (length < 0 || start + length > s.Length) length = s.Length - start;
                return s.Substring(start, length);
            }

            // MQL5 StringFind returns 0-based position or -1.
            public static int StringFind(string s, string sub, int startPos = 0)
            {
                if (s == null || sub == null) return -1;
                if (startPos < 0) startPos = 0;
                if (startPos > s.Length) return -1;
                return s.IndexOf(sub, startPos, StringComparison.Ordinal);
            }

            // MQL5 StringSplit(src, sep(ushort code), out[] parts) returns part count.
            // sep is a UTF-16 code; sep==0 splits into characters.
            public static int StringSplit(string src, ushort sep, List<string> parts)
            {
                parts.Clear();
                if (src == null) return 0;
                if (sep == 0)
                {
                    foreach (char c in src) parts.Add(c.ToString());
                    return parts.Count;
                }
                char ch = (char)sep;
                // MQL5 keeps empty tokens (StringSplit does NOT drop empties).
                foreach (string p in src.Split(new char[] { ch }, StringSplitOptions.None))
                    parts.Add(p);
                return parts.Count;
            }

            public static string StringTrimLeft(string s) { return s == null ? "" : s.TrimStart(); }
            public static string StringTrimRight(string s) { return s == null ? "" : s.TrimEnd(); }
            public static string StringToUpper(string s) { return s == null ? "" : s.ToUpperInvariant(); }
            public static string StringToLower(string s) { return s == null ? "" : s.ToLowerInvariant(); }

            public static double StringToDouble(string s)
            {
                if (string.IsNullOrWhiteSpace(s)) return 0.0;
                double v;
                if (double.TryParse(s.Trim(), NumberStyles.Float, Inv, out v)) return v;
                return 0.0;
            }

            public static long StringToInteger(string s)
            {
                if (string.IsNullOrWhiteSpace(s)) return 0;
                // MQL5 parses a leading-integer prefix ("12ab" -> 12); emulate prefix parse.
                string t = s.Trim();
                int n = 0;
                while (n < t.Length && (char.IsDigit(t[n]) || (n == 0 && (t[n] == '+' || t[n] == '-')))) n++;
                long v;
                if (n > 0 && long.TryParse(t.Substring(0, n), NumberStyles.Integer, Inv, out v)) return v;
                return 0;
            }

            public static string IntegerToString(long v) { return v.ToString(Inv); }
            public static string DoubleToString(double v, int digits = 8)
            {
                return MqlMath.NormalizeDouble(v, digits).ToString("F" + digits, Inv);
            }

            // MQL5 StringReplace(subject, search, replacement): replaces ALL, returns count.
            public static int StringReplace(ref string subject, string search, string replacement)
            {
                if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(search)) return 0;
                int count = 0, idx = 0;
                var sb = new StringBuilder();
                while (true)
                {
                    int p = subject.IndexOf(search, idx, StringComparison.Ordinal);
                    if (p < 0) { sb.Append(subject, idx, subject.Length - idx); break; }
                    sb.Append(subject, idx, p - idx);
                    sb.Append(replacement);
                    count++;
                    idx = p + search.Length;
                }
                subject = sb.ToString();
                return count;
            }

            // MQL5 StringGetCharacter(string, pos): UTF-16 code or -1... MQL5 returns 0 on error.
            public static ushort StringGetCharacter(string s, int pos)
            {
                if (string.IsNullOrEmpty(s) || pos < 0 || pos >= s.Length) return 0;
                return (ushort)s[pos];
            }

            // MQL5-printf subset used by v501 (census-verified): %d %i %u %s %f %%,
            // flags '-', '+', ' ', '0', width, precision. Invariant culture (MQL5 uses '.').
            public static string StringFormat(string format, params object[] args)
            {
                if (format == null) return "";
                var sb = new StringBuilder(format.Length + 32);
                int ai = 0, i = 0;
                while (i < format.Length)
                {
                    char c = format[i];
                    if (c != '%') { sb.Append(c); i++; continue; }
                    int j = i + 1;
                    if (j < format.Length && format[j] == '%') { sb.Append('%'); i += 2; continue; }
                    bool left = false, plus = false, space = false, zero = false;
                    while (j < format.Length && (format[j] == '-' || format[j] == '+' || format[j] == ' ' || format[j] == '0' || format[j] == '#'))
                    {
                        if (format[j] == '-') left = true;
                        else if (format[j] == '+') plus = true;
                        else if (format[j] == ' ') space = true;
                        else if (format[j] == '0') zero = true;
                        j++;
                    }
                    int width = 0;
                    while (j < format.Length && char.IsDigit(format[j])) { width = width * 10 + (format[j] - '0'); j++; }
                    int prec = -1;
                    if (j < format.Length && format[j] == '.')
                    {
                        j++; prec = 0;
                        while (j < format.Length && char.IsDigit(format[j])) { prec = prec * 10 + (format[j] - '0'); j++; }
                    }
                    // length modifiers (l, ll, h, I64): skip
                    if (j < format.Length && (format[j] == 'l' || format[j] == 'h' || format[j] == 'L')) j++;
                    if (j < format.Length && format[j] == 'l') j++;
                    if (j + 2 < format.Length && format[j] == 'I' && format[j + 1] == '6' && format[j + 2] == '4') j += 3;
                    if (j >= format.Length) break;
                    char spec = format[j]; j++;
                    object a = ai < args.Length ? args[ai++] : null;
                    string s;
                    switch (spec)
                    {
                        case 'd':
                        case 'i':
                        case 'u':
                            {
                                long v = ToLong(a);
                                if (spec == 'u' && v < 0) v = (long)(uint)v;
                                s = v.ToString(Inv);
                                if (v >= 0) { if (plus) s = "+" + s; else if (space) s = " " + s; }
                                s = ApplyWidth(s, width, left, zero && !left);
                                break;
                            }
                        case 's':
                            s = a == null ? "(null)" : Convert.ToString(a, Inv);
                            if (prec >= 0 && s.Length > prec) s = s.Substring(0, prec);
                            s = ApplyWidth(s, width, left, false);
                            break;
                        case 'f':
                        case 'F':
                            {
                                double v = ToDouble(a);
                                int p = prec >= 0 ? prec : 6;
                                s = v.ToString("F" + p, Inv);
                                if (v >= 0 || (v == 0.0 && !IsNegativeZero(v)))
                                { if (plus) s = "+" + s; else if (space) s = " " + s; }
                                s = ApplyWidth(s, width, left, zero && !left);
                                break;
                            }
                        case 'c':
                            s = a == null ? "" : (Convert.ToChar(a).ToString());
                            s = ApplyWidth(s, width, left, false);
                            break;
                        default:
                            // Unknown specifier: emit literally (static-review will flag new ones).
                            s = "%" + spec;
                            break;
                    }
                    sb.Append(s);
                    i = j;
                }
                return sb.ToString();
            }

            private static string ApplyWidth(string s, int width, bool left, bool zeroPad)
            {
                if (s.Length >= width) return s;
                char pad = zeroPad ? '0' : ' ';
                // zero-pad goes after a leading sign, like printf
                if (zeroPad && s.Length > 0 && (s[0] == '+' || s[0] == '-' || s[0] == ' '))
                    return s[0] + new string('0', width - s.Length) + s.Substring(1);
                string p = new string(pad, width - s.Length);
                return left ? s + p : p + s;
            }

            private static long ToLong(object a)
            {
                if (a == null) return 0;
                if (a is long) return (long)a;
                if (a is int) return (int)a;
                if (a is uint) return (uint)a;
                if (a is ulong) return (long)(ulong)a;
                if (a is short) return (short)a;
                if (a is byte) return (byte)a;
                if (a is double) return (long)(double)a;
                if (a is bool) return ((bool)a) ? 1 : 0;
                if (a is DateTime) return MqlTime.ToUnix((DateTime)a);
                if (a is Enum) return Convert.ToInt64(a, Inv);
                long v;
                if (long.TryParse(Convert.ToString(a, Inv), NumberStyles.Any, Inv, out v)) return v;
                return 0;
            }

            private static double ToDouble(object a)
            {
                if (a == null) return 0.0;
                if (a is double) return (double)a;
                if (a is float) return (float)a;
                if (a is int) return (int)a;
                if (a is long) return (long)a;
                double v;
                if (double.TryParse(Convert.ToString(a, Inv), NumberStyles.Any, Inv, out v)) return v;
                return 0.0;
            }

            private static bool IsNegativeZero(double v)
            {
                return v == 0.0 && 1.0 / v < 0;
            }
        }

        public static class MqlTime
        {
            private static readonly DateTime UnixEpoch =
                new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            public static long ToUnix(DateTime dt)
            {
                DateTime u = dt.Kind == DateTimeKind.Utc ? dt : dt.ToUniversalTime();
                return (long)(u - UnixEpoch).TotalSeconds;
            }

            public static DateTime FromUnix(long seconds)
            {
                return UnixEpoch.AddSeconds(seconds);
            }

            public static long ToUnixMs(DateTime dt)
            {
                DateTime u = dt.Kind == DateTimeKind.Utc ? dt : dt.ToUniversalTime();
                return (long)(u - UnixEpoch).TotalMilliseconds;
            }

            public static DateTime FromUnixMs(long ms)
            {
                return UnixEpoch.AddMilliseconds(ms);
            }

            // MQL5 TimeToStruct: Sunday=0 .. Saturday=6; DayOfYear is 0-based in MQL5? No:
            // MQL5 day_of_year is 0-based (Jan 1 = 0). .NET DayOfYear is 1-based. Adjust.
            public static MqlDateTimeParts TimeToStruct(DateTime dt)
            {
                MqlDateTimeParts p;
                p.Year = dt.Year; p.Mon = dt.Month; p.Day = dt.Day;
                p.Hour = dt.Hour; p.Min = dt.Minute; p.Sec = dt.Second;
                p.DayOfWeek = (int)dt.DayOfWeek;
                p.DayOfYear = dt.DayOfYear - 1;
                return p;
            }

            // MQL5 TimeToString(dt, TIME_DATE|TIME_MINUTES|TIME_SECONDS).
            public static string TimeToString(DateTime dt, int mode)
            {
                const int TIME_DATE = 1, TIME_MINUTES = 2, TIME_SECONDS = 4;
                string s = "";
                if ((mode & TIME_DATE) != 0) s += dt.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture);
                if ((mode & (TIME_MINUTES | TIME_SECONDS)) != 0)
                {
                    if (s.Length > 0) s += " ";
                    s += ((mode & TIME_SECONDS) != 0)
                        ? dt.ToString("HH:mm:ss", CultureInfo.InvariantCulture)
                        : dt.ToString("HH:mm", CultureInfo.InvariantCulture);
                }
                return s;
            }

            // MQL5 StructToTime: interpret parts as UTC (EA uses server-time parts; caller converts).
            public static DateTime StructToTime(MqlDateTimeParts p)
            {
                return new DateTime(p.Year, p.Mon, p.Day, p.Hour, p.Min, p.Sec, DateTimeKind.Utc);
            }
        }

        // Volume/lots parity: MQL5 lots (double, e.g. 0.01) <-> cTrader units (long).
        public static class VolumeCompat
        {
            public const double UnitsPerLotFx = 100000.0;

            // Lots -> units for a symbol with arbitrary VolumeMin/VolumeStep (cTrader units).
            public static long LotsToUnits(Symbol symbol, double lots)
            {
                double units = lots * symbol.QuantityToVolumeInUnits(1.0);
                return (long)Math.Round(units, MidpointRounding.AwayFromZero);
            }

            public static double UnitsToLots(Symbol symbol, long units)
            {
                double perLot = symbol.QuantityToVolumeInUnits(1.0);
                if (perLot <= 0) return 0.0;
                return units / perLot;
            }

            // Normalize a LOTS value to the broker step/min/max (mirrors EA NormalizeLots,
            // but expressed in lots; callers convert to units at the execution boundary).
            public static double NormalizeLots(double lots, double volMin, double volMax, double volStep, bool allowMinOverride)
            {
                double step = volStep;
                if (step <= 0.0) step = volMin > 0.0 ? volMin : 0.01;
                lots = Math.Floor(lots / step + 0.000000001) * step;
                if (lots < volMin)
                {
                    if (allowMinOverride) lots = volMin;
                    else return 0.0;
                }
                if (volMax > 0.0 && lots > volMax) lots = volMax;
                return MqlMath.NormalizeDouble(lots, 8);
            }
        }

        // Logging parity: MQL5 Print() -> cTrader Print(); identical message text.
        public class MqlLog
        {
            private readonly Robot _robot;
            public MqlLog(Robot robot) { _robot = robot; }
            public void Print(string message) { _robot.Print(message); }
            public void PrintFormat(string format, params object[] args)
            {
                _robot.Print(MqlString.StringFormat(format, args));
            }
        }

        // MQL5 GetMicrosecondCount parity (monotonic).
        public static class MqlPerf
        {
            private static readonly Stopwatch Sw = Stopwatch.StartNew();
            public static ulong GetMicrosecondCount()
            {
                return (ulong)(Sw.ElapsedTicks * 1000000L / Stopwatch.Frequency);
            }
        }

    // ---- RobotShell.cs ----
        [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- parsed/derived from Parameters (resolved once in OnStart) ----
            private long _magicNumber;          // from InpMagicNumber (string param)
            private bool _isNetting;            // Account.IsNetting snapshot
            private bool _isHedging;            // !IsNetting
            private MqlLog _log;

            // ---- account snapshot (mirrors g_equity/g_balance/g_freeMargin) ----
            private double _equity;
            private double _balance;
            private double _freeMargin;

            // ---- scan cadence (mirrors SCAN_SLOW_MS/SCAN_FAST_MS + hysteresis) ----
            private int _scanPeriodMs = 1000;
            private long _scanLastFlipUnix;

            protected override void OnStart()
            {
                _log = new MqlLog(this);

                // MQL5:15052 OnInit — version guard banner first (v4.61 deployment guard).
                _log.Print("ELS3 v5.01-cT: EliteLiquidityScalper Pro v3 MultiSymbol (cTrader port) starting.");
                _log.Print(MqlString.StringFormat("ELS3 VERSION GUARD: executing cBot '%s' on %s %s | cTrader build parity target: MT5 v501",
                    "EliteLiquidityScalperProV3", Symbol.Name, Chart.TimeFrame.ToString()));

                // Magic number: string parameter -> long (full 64-bit fidelity).
                if (!long.TryParse((InpMagicNumber ?? "").Trim(), out _magicNumber))
                {
                    _magicNumber = 860103;
                    _log.Print("ELS3 WARNING: InpMagicNumber unparseable - using 860103");
                }

                // Account model detection (v4.70 [V70-4] guard equivalent).
                _isNetting = Account.IsNetting;
                _isHedging = !_isNetting;
                _log.Print(MqlString.StringFormat("ELS3 ACCOUNT: type=%s hedging=%s (basket/fleet require hedging)",
                    _isNetting ? "NETTING" : "HEDGING", _isHedging ? "YES" : "NO"));
                if (_isNetting && InpBasketEnableV70)
                {
                    _log.Print("ELS3 v4.70 WARNING: BASKET SCALE requested but the account is NETTING - " +
                        "basket/fleet layers force-disabled (single-position legacy management applies).");
                }

                RefreshAccountSnapshot();

                // MODULE INIT SEQUENCE (each module's Init is implemented in its own file):
                //   01 ProfileAudit  02 Universe/aliases  03 SymbolContexts+data  04 Files/state
                //   05 SMC15 doctrine 06 Session/vol/spread 07 Structure/liquidity 08 EE engine
                //   09 Governors  10 AC/meta  11 Sensors(FP/VP)  12 UI/panel
                // Status: IN PROGRESS — modules land file-by-file; see TRACEABILITY_MATRIX.csv.
                ModuleInit();

                // Baseline 1 Hz timer (UpdateScanPeriod re-arms to 250 ms when armed).
                Timer.Start(1);
                _log.Print("ELS3 INIT COMPLETE: timer=1Hz adaptive, symbols pending universe build.");
            }

            protected override void OnStop()
            {
                // MQL5:15654 OnDeinit — ordered teardown.
                try { Timer.Stop(); } catch { /* already stopped */ }
                ModuleDeinit();
                _log.Print("ELS3 STOP: deinit report + RUN FINGERPRINT (see telemetry).");
            }

            protected override void OnTick()
            {
                // MQL5:15701 OnTick — chart-symbol fast path + account refresh + panel.
                RefreshAccountSnapshot();
                ChartSymbolFastPass();
                PanelFastUpdate();
            }

            protected override void OnTimer()
            {
                // MQL5:15767 OnTimer — full portfolio pass. Re-armed adaptively by
                // UpdateScanPeriod (250 ms fast mode near triggers).
                PortfolioPass();
                SymbolPassLoop();
                DrawSchedulerTick();
                DiagHeartbeatTick();
                PanelUpdate(false);
                UpdateScanPeriod();
                HousekeepingTick();
            }

            protected override void OnBar()
            {
                // New-bar hook on the CHART symbol/timeframe. The engine's bar-close
                // discipline (K1 rule) is enforced per-symbol in SymbolPass via
                // newest-first bar arrays; this hook only wakes the chart context.
                ChartNewBarHook();
            }

            // ---- account snapshot ----
            private void RefreshAccountSnapshot()
            {
                _equity = Account.Equity;
                _balance = Account.Balance;
                _freeMargin = Account.FreeMargin;
            }

            // ---- module attachment points (implemented per-module in later drops) ----
            partial void ModuleInit();
            partial void ModuleDeinit();
            partial void PortfolioPass();
            partial void SymbolPassLoop();
            partial void ChartSymbolFastPass();
            partial void ChartNewBarHook();
            partial void DrawSchedulerTick();
            partial void DiagHeartbeatTick();
            partial void PanelFastUpdate();
            partial void PanelUpdate(bool force);
            partial void UpdateScanPeriod();
            partial void HousekeepingTick();
        }

}
