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
using System.IO;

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

            [Parameter("InpPanelCorner", Group = "=== General ===", DefaultValue = ENUM_BASE_CORNER.CORNER_LEFT_UPPER)] // MQL5:3524 Dashboard corner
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

            [Parameter("InpDrawCandMinTier", Group = "=== Chart visualization (v3.14) ===", DefaultValue = ENUM_DRAW_TIER_MIN.DRAW_MIN_WATCH)] // MQL5:3538 Draw candidates at/above tier
            public ENUM_DRAW_TIER_MIN InpDrawCandMinTier { get; set; }

            [Parameter("InpDrawPositions", Group = "=== Chart visualization (v3.14) ===", DefaultValue = true)] // MQL5:3539 Draw open-position entry tags
            public bool InpDrawPositions { get; set; }

            [Parameter("InpDrawTheme", Group = "=== Chart visualization (v3.14) ===", DefaultValue = ENUM_DRAW_THEME.DRAW_THEME_DARK)] // MQL5:3540 Color preset (DARK / LIGHT)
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
            [Parameter("InpRiskBase", Group = "=== Portfolio risk (v3) ===", DefaultValue = ENUM_RISK_BASE.RISK_BASE_BALANCE)] // MQL5:3559 Sizing base: deposited balance / equity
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

            [Parameter("InpOpModeFixed", Group = "=== Signal Intelligence Core (v4.0) ===", DefaultValue = ENUM_OP_MODE.OPMODE_BALANCED)] // MQL5:3681 Fixed posture when adaptation off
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
            [Parameter("InpSessionMode", Group = "=== Session engine (fixes #9, NEW-G) ===", DefaultValue = ENUM_SESS_MODE.SESS_QUALITY)] // MQL5:3740 v4.55 [AWARE]: RENAMED; QUALITY grades every session through size (KILLZONE = opt-in block)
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
            [Parameter("InpVolumeMode", Group = "=== Volume engine (fixes K2/NEW-K - soft factor) ===", DefaultValue = ENUM_VOL_MODE.VOL_SOFT)] // MQL5:3754 Volume gating model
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
            [Parameter("InpThresholdMode", Group = "=== Scoring and tiers (fixes NEW-J) ===", DefaultValue = ENUM_THR_MODE.THR_ADAPTIVE)] // MQL5:3905 Threshold model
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
            [Parameter("InpNewsMode", Group = "=== News filter (fixes K5/NEW-Q) ===", DefaultValue = ENUM_NEWS_MODE.NEWS_OFF)] // MQL5:4075 News filter model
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

            [Parameter("InpIFVGSweepMode", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = ENUM_IFVG_GATE_MODE.IFVG_GATE_SOFT)] // MQL5:6484
            public ENUM_IFVG_GATE_MODE InpIFVGSweepMode { get; set; }

            [Parameter("InpIFVGRequireChoch", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = true)] // MQL5:6485 Live eligibility needs same-direction CHoCH
            public bool InpIFVGRequireChoch { get; set; }

            [Parameter("InpIFVGSpikeATR", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = 3.0)] // MQL5:6486 Spike veto: inversion bar range > x ATR (0=off)
            public double InpIFVGSpikeATR { get; set; }

            [Parameter("InpIFVGKZMode", Group = "=== IFVG Pro Model (v4.49 lineage, kept) ===", DefaultValue = ENUM_IFVG_GATE_MODE.IFVG_GATE_SOFT)] // MQL5:6487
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
            [Parameter("InpFPProfileV94", Group = "=== v4.94 FLOW FORGE market-class profiles (FFPresets port) ===", DefaultValue = ENUM_FP_PROFILE.FP_PROF_AUTO)] // MQL5:6630 v4.94 [F94-9]: per-symbol profile source (AUTO = SymCtx.class map)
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
        POOL_PDH = 0,
        POOL_PDL = 1,
        POOL_PWH = 2,
        POOL_PWL = 3,
        POOL_ASIA_H = 4,
        POOL_ASIA_L = 5,
        POOL_EQH = 6,
        POOL_EQL = 7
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

    // ---- BuiltinEnums.cs ----
        // MQL5 ENUM_BASE_CORNER (chart corner for objects/panel placement).
        public enum ENUM_BASE_CORNER
        {
            CORNER_LEFT_LOWER = 0,
            CORNER_LEFT_UPPER = 1,
            CORNER_RIGHT_LOWER = 2,
            CORNER_RIGHT_UPPER = 3
        }

        // MQL5 ENUM_TIMEFRAMES (chart/time-series periods). D3b: TfCloses switch.
        public enum ENUM_TIMEFRAMES
        {
            PERIOD_CURRENT = 0,
            PERIOD_M1 = 1,
            PERIOD_M2 = 2,
            PERIOD_M3 = 3,
            PERIOD_M4 = 4,
            PERIOD_M5 = 5,
            PERIOD_M6 = 6,
            PERIOD_M10 = 10,
            PERIOD_M12 = 12,
            PERIOD_M15 = 15,
            PERIOD_M20 = 20,
            PERIOD_M30 = 30,
            PERIOD_H1 = 16385,
            PERIOD_H2 = 16386,
            PERIOD_H3 = 16387,
            PERIOD_H4 = 16388,
            PERIOD_H6 = 16390,
            PERIOD_H8 = 16392,
            PERIOD_H12 = 16396,
            PERIOD_D1 = 16408,
            PERIOD_W1 = 32769,
            PERIOD_MN1 = 49153
        }

        // MQL5 TimeToString mode flags (int constants in MQL5). D3b: Dtm.
        public static class MqlTimeFmt
        {
            public const int TIME_DATE = 1;
            public const int TIME_MINUTES = 2;
            public const int TIME_SECONDS = 4;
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
            public const int M5_HISTORY = 48; // D3b: M5 bars copied per update (MTF bias needs 34)
            public const int H1_HISTORY = 64; // D3b: H1 bars copied per update (MTF bias needs 34)
            public const int H4_HISTORY = 264; // D3b: H4 bars copied per update (200-cell percentile + 60 ATR headroom + guards)
            public const int D1_HISTORY = 16; // D3b: D1 bars copied per update (prior-day extremes + SMC15 doctrine)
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
            public const int ARCH_COUNT = 9; // D4a: ENUM_ARCHETYPE slots incl ARCH_NONE (8 archetypes + NONE); CEG_AK must equal this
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

            // MQL5 StringToTime: parses "yyyy.mm.dd hh:mi[:ss]" (and ISO dashes).
            // Unparseable -> DateTime.MinValue (MQL5's 0); Kind Unspecified =
            // server time, matching MQL5 datetime semantics.
            public static DateTime StringToTime(string s)
            {
                if (string.IsNullOrEmpty(s)) return DateTime.MinValue;
                string[] fmts = { "yyyy.MM.dd HH:mm:ss", "yyyy.MM.dd HH:mm", "yyyy.MM.dd",
                                  "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd" };
                DateTime v;
                if (DateTime.TryParseExact(s.Trim(), fmts, Inv, DateTimeStyles.None, out v)) return v;
                return DateTime.MinValue;
            }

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

            // Lots -> units for a symbol with arbitrary VolumeInUnitsMin/Step (cTrader units).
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
            private bool _isNetting;            // AccountType.Netted snapshot
            private bool _isHedging;            // account model is Hedged
            private MqlLog _log;

            // ---- account snapshot (mirrors g_equity/g_balance/g_freeMargin) ----
            private double _equity;
            private double _balance;
            private double _freeMargin;

            // ---- scan cadence (mirrors SCAN_SLOW_MS/SCAN_FAST_MS + hysteresis) ----
            // D3 seam: UpdateScanPeriod (adaptive 1 Hz / 250 ms flip) reads/writes
            // these. Suppression is temporary and is removed when D3 lands (SR-023).
    #pragma warning disable 169, 414
            private int _scanPeriodMs = 1000;
            private long _scanLastFlipUnix;
    #pragma warning restore 169, 414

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
                _isNetting = Account.AccountType == AccountType.Netted;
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

    // ---- Engines/ACDetectEngine.cs ----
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

    // ---- Engines/BarPassEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- D3b globals (MQL5 g_*) ----
            private ulong g_ifvgVizSig = 0;   // MQL5:5426 IFVG walk signature (VIZ redraw gate)

            // Seams: implemented by their owning drops (calls compile away until then).
            partial void IFVG_Update(SymCtx S, int i);
            partial void IFVG_UpdateRegime(SymCtx S, int i);

            // MQL5:18795.
            partial void ProcessClosedBar(SymCtx S, int shift)
            {
                int i = shift;
                int n = S.m1.Count;
                if (i < 1 || i + 3 >= n) return;

                UpdateVolumeWindow(S, i);
                UpdateVWAP(S, i);                              // v3.16: VWAP accumulation (closed bars)
                double atr_i = LocalATR(S, i, InpATRPeriod);

                UpdateFastSlowState(S, i, atr_i);               // v4.0: fast/slow range EWMA

                ConfirmSwings(S, i + 1, atr_i);                  // fractal center at i+1
                UpdateSweepLiquidity(S, i, atr_i);
                UpdateStructureOnBar(S, i);
                StructureBreakEngine(S, i, atr_i);          // v4.1 PATCH 3

                int dispDir = UpdateDisplacement(S, i, atr_i);
                if (dispDir != 0) DetectNewOB(S, i, dispDir);
                DetectNewFVG(S, i, atr_i);
                UpdateZones(S, i);
                IFVG_Update(S, i);                           // v4.47 [IFVG]: inversion lifecycle (closed bars only)
                IFVG_UpdateRegime(S, i);                     // v5.00 [IFVG-R3]: regime box per closed bar, BEFORE the detector pass
                if (S.selfIdx == g_chartCtxIdx)               // v4.48 [VIZ]: IFVG walk, cheap signature
                {
                    ulong isig = (ulong)S.ifvgCount;
                    for (int q = 0; q < S.ifvgCount; q++)
                        isig = isig * 33 + (ulong)S.ifvgs[q].id * 7
                             + (ulong)(S.ifvgs[q].state + 1) * 3
                             + (ulong)(int)(S.ifvgs[q].retestPen * 100.0);
                    if (isig != g_ifvgVizSig)
                    {
                        g_ifvgVizSig = isig;
                        g_drawDirty |= ElsConstants.DRAW_IFVG;
                    }
                }
                InvalidateEventsByPrice(S, i);
                RefreshStructureRefs(S, S.m1[i].Close);

                // v4.0 [shared market state]: the per-bar intelligence updates run
                // AFTER the classic engines so they observe the bar's final state -
                // regime (hysteresis), sweep aftermath tracking and the liquidity
                // hierarchy aggregates. All read CLOSED bars only: non-repainting
                // and backfill-deterministic by construction.
                UpdateRegimeEngine(S, i);
                UpdateSweepTracking(S, i);
                UpdateLiquidityHierarchy(S, i, atr_i);
                LiquidityRegistryEngine(S, i, atr_i);       // v4.1 PATCH 1

                // v4.1 PATCH 4: publish the displacement AFTER the bar's zones /
                // structure / sweep state is final (same-bar FVG visibility)
                if (dispDir != 0)
                    DisplacementPublish(S, dispDir, i, atr_i);
            }

            // MQL5:18848. C3 fix (v3.10): replay EVERY closed bar missed since
            // the last engine pass. Previously exactly one bar (shift 1) was
            // processed per pass, so if a timer stall / slow VPS / reconnect
            // made the inter-pass gap for this symbol exceed 60 s, whole bars of
            // structure / sweep / zone evolution silently vanished. Bars are
            // replayed oldest-first (the engines are deterministic functions of
            // the bar index), the backlog is capped so a terminal-wide freeze
            // cannot stall the pass, and any skipped remainder is counted.
            // IBarShift counts REAL bars, so a weekend gap produces a small,
            // correct backlog instead of a calendar-time blow-up.
            private void RunM1CloseEngines(SymCtx S)
            {
                int n = S.m1.Count;
                if (n < 2) return;
                DateTime newest = S.m1[1].Time;              // newest CLOSED bar
                if (S.lastEngBar > Unix0 && newest <= S.lastEngBar)
                    return;                                   // nothing new closed

                int backlog = 1;                             // at least the newest bar
                if (S.lastEngBar > Unix0)
                {
                    int lastShift = IBarShift(S, S.lastEngBar);
                    if (lastShift > 1)
                        backlog = lastShift - 1;               // closed bars newer than anchor
                }
                if (backlog > ElsConstants.MAX_CATCHUP_BARS)
                {
                    S.skippedBars += backlog - ElsConstants.MAX_CATCHUP_BARS;
                    DiagLog(ElsConstants.DIAG_WARN, S.sym, "pass gap of " + MqlString.IntegerToString(backlog) +
                        " closed bars - replaying newest " + MqlString.IntegerToString(ElsConstants.MAX_CATCHUP_BARS) +
                        ", skipping " + MqlString.IntegerToString(backlog - ElsConstants.MAX_CATCHUP_BARS));
                    backlog = ElsConstants.MAX_CATCHUP_BARS;
                }
                if (backlog > 1)
                    S.caughtUpBars += backlog - 1;

                for (int i = backlog; i >= 1; i--)
                    ProcessClosedBar(S, i);
                S.lastEngBar = newest;
                UpdateDynamicIndicators(S);                   // v3.16: percentile ranks + RS refresh
                UpdateMTFContext(S);                          // v4.0: H4/H1/M15/M5/M1 bias hierarchy
            }
        }

    // ---- Engines/Clock.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:TimeCurrent / TimeTradeServer live in MarketData.cs (D2) -
            // this file adds only the clock built-ins D2 did not need.

            // MQL5:TimeGMT (SR-028: == Server.Time, see header).
            private DateTime TimeGMT()
            {
                return Server.Time;
            }

            // MQL5:GetTickCount.
            private uint GetTickCount()
            {
                return (uint)Environment.TickCount;
            }

            // MQL5:5458.
            private DateTime DayKeyOf(DateTime t)
            {
                return new DateTime(t.Ticks - (t.Ticks % TimeSpan.TicksPerDay), DateTimeKind.Utc);
            }
        }

    // ---- Engines/CtxStatsEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:22358. Contextual statistics with shrinkage (Modules 30/31).
            private void RecordCtxStat(ENUM_ARCHETYPE arch, int regime, int sessQ, int dir, double R)
            {
                if (!InpStatsCtxEnable) return;
                int a = (int)arch;
                if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return;
                for (int k = 0; k < g_ctxStatCount; k++)
                    if (g_ctxStats[k].arch == a && g_ctxStats[k].regime == regime &&
                        g_ctxStats[k].sessQ == sessQ && g_ctxStats[k].dir == dir)
                    {
                        g_ctxStats[k].trades++;
                        if (R > 0.0) g_ctxStats[k].wins++;
                        g_ctxStats[k].sumR += R;
                        return;
                    }
                if (g_ctxStatCount >= ElsConstants.CTXSTAT_NODES) return;
                CtxStatNode nd = new CtxStatNode();
                nd.arch = a; nd.regime = regime; nd.sessQ = sessQ; nd.dir = dir;
                nd.trades = 1; nd.wins = (R > 0.0) ? 1 : 0; nd.sumR = R;
                g_ctxStats[g_ctxStatCount++] = nd;
            }

            // MQL5:22386. Shrunk contextual expectancy: node statistic blended
            // toward the archetype GLOBAL by sample weight vs InpStatsShrinkK.
            private double ContextualExpectancy(ENUM_ARCHETYPE arch, int regime,
                int sessQ, int dir, ref int samples)
            {
                samples = 0;
                int a = (int)arch;
                if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return 0.0;
                int nN = 0;
                double sumN = 0.0;
                for (int k = 0; k < g_ctxStatCount; k++)
                    if (g_ctxStats[k].arch == a && g_ctxStats[k].regime == regime &&
                        g_ctxStats[k].sessQ == sessQ && g_ctxStats[k].dir == dir)
                    { nN = g_ctxStats[k].trades; sumN = g_ctxStats[k].sumR; break; }
                int nG = g_arch[a].trades;
                double sumG = g_arch[a].sum_R;
                samples = nN + nG;
                if (samples < ElsConstants.CTXSTAT_MIN_GLOB) return 0.0;
                if (nN <= 0) return 0.0;
                double eN = sumN / (double)nN;
                double eG = (nG > 0) ? sumG / (double)nG : 0.0;
                double w = (double)nN / ((double)nN + InpStatsShrinkK);
                return w * eN + (1.0 - w) * eG;
            }

            // MQL5:22411. Shrinkage helper: a node statistic blended toward its
            // blended PARENT by sample weight n/(n+K).
            private double BlendStat(int n, double sum, double parentE, double K)
            {
                if (n <= 0) return parentE;
                double e = sum / (double)n;
                double w = (double)n / ((double)n + K);
                return w * e + (1.0 - w) * parentE;
            }

            // MQL5:22420. v4.20 [P2-10]: RICH hierarchical contextual expectancy.
            // L5 leaf -> L4 (+q) -> L3 (arch/regime/sess/dir) -> L2 (legacy pooled
            // nodes) -> L1 (archetype global), each level blending toward its parent.
            private double RichCtxExpectancy(ENUM_ARCHETYPE arch, int regime, int sessQ,
                int dir, int liqClass, int qBand, int rrBand, int symIdx, ref int samples)
            {
                samples = 0;
                int a = (int)arch;
                if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return 0.0;
                if (!InpStatsRichOn) return 0.0;

                int nG = g_arch[a].trades;
                double eG = (nG > 0) ? g_arch[a].sum_R / (double)nG : 0.0;

                int nL2 = 0; double sumL2 = 0.0;
                for (int k = 0; k < g_ctxStatCount; k++)
                    if (g_ctxStats[k].arch == a && g_ctxStats[k].regime == regime &&
                        g_ctxStats[k].sessQ == sessQ && g_ctxStats[k].dir == dir)
                    { nL2 = g_ctxStats[k].trades; sumL2 = g_ctxStats[k].sumR; break; }
                double eL2 = BlendStat(nL2, sumL2, eG, 8.0);

                int nL3 = 0; double sumL3 = 0.0;
                for (int k = 0; k < g_richCount; k++)
                    if (g_rich[k].arch == a && g_rich[k].regime == regime &&
                        g_rich[k].sessQ == sessQ && g_rich[k].dir == dir)
                    { nL3 += g_rich[k].trades; sumL3 += g_rich[k].sumR; }
                double eL3 = BlendStat(nL3, sumL3, eL2, 6.0);

                int nL4 = 0; double sumL4 = 0.0;
                if (qBand >= 0)
                    for (int k = 0; k < g_richCount; k++)
                        if (g_rich[k].arch == a && g_rich[k].regime == regime && g_rich[k].sessQ == sessQ &&
                            g_rich[k].dir == dir && g_rich[k].qBand == qBand)
                        { nL4 += g_rich[k].trades; sumL4 += g_rich[k].sumR; }
                double eL4 = (qBand >= 0) ? BlendStat(nL4, sumL4, eL3, 8.0) : eL3;

                int nL5 = 0; double sumL5 = 0.0;
                if (qBand >= 0 && rrBand >= 0 && liqClass >= 0)
                    for (int k = 0; k < g_richCount; k++)
                        if (g_rich[k].arch == a && g_rich[k].regime == regime && g_rich[k].sessQ == sessQ &&
                            g_rich[k].dir == dir && g_rich[k].qBand == qBand &&
                            g_rich[k].liqClass == liqClass && g_rich[k].rrBand == rrBand &&
                            (g_rich[k].symIdx < 0 || symIdx < 0 || g_rich[k].symIdx == symIdx))
                        { nL5 += g_rich[k].trades; sumL5 += g_rich[k].sumR; }
                double eL5 = (qBand >= 0 && rrBand >= 0 && liqClass >= 0)
                             ? BlendStat(nL5, sumL5, eL4, InpStatsRichK) : eL4;

                samples = nG + nL3;
                if (nG + nL3 < ElsConstants.CTXSTAT_MIN_GLOB) return 0.0;
                return eL5;
            }

            // MQL5:22488. Record a closed trade into the rich leaf store (bounded;
            // a full store evicts the fewest-trades node).
            private void RichRecordCtxStat(ENUM_ARCHETYPE arch, int regime, int sessQ,
                int dir, int liqClass, int qBand, int rrBand, int symIdx, double R)
            {
                if (!InpStatsRichOn || !InpStatsCtxEnable) return;
                int a = (int)arch;
                if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return;
                DateTime now = TimeCurrent();
                for (int k = 0; k < g_richCount; k++)
                    if (g_rich[k].arch == a && g_rich[k].regime == regime && g_rich[k].sessQ == sessQ &&
                        g_rich[k].dir == dir && g_rich[k].liqClass == liqClass && g_rich[k].qBand == qBand &&
                        g_rich[k].rrBand == rrBand && g_rich[k].symIdx == symIdx)
                    {
                        g_rich[k].trades++;
                        if (R > 0.0) g_rich[k].wins++;
                        g_rich[k].sumR += R;
                        g_rich[k].last_used = now;
                        return;
                    }
                if (g_richCount >= ElsConstants.CTX_RICH_NODES)
                {
                    int victim = 0;
                    for (int k = 1; k < g_richCount; k++)
                        if (g_rich[k].trades < g_rich[victim].trades) victim = k;
                    for (int q = victim; q < g_richCount - 1; q++) g_rich[q] = g_rich[q + 1];
                    g_richCount--;
                }
                RichCtxStatNode nd = new RichCtxStatNode();
                nd.arch = a; nd.regime = regime; nd.sessQ = sessQ; nd.dir = dir;
                nd.liqClass = liqClass; nd.qBand = qBand; nd.rrBand = rrBand; nd.symIdx = symIdx;
                nd.trades = 1; nd.wins = (R > 0.0) ? 1 : 0; nd.sumR = R; nd.last_used = now;
                g_rich[g_richCount++] = nd;
            }

            // MQL5:22524. v4.30 [P0-C]/v4.31 [audit-3c]: the pool's OWN liquidity
            // class, mapped from its own registry facts (tier, kind, cluster size).
            private int PoolLiqClass(LiquidityPool p)
            {
                if (p.tier == ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL) return (int)ENUM_LIQ_CLASS.LIQ_EXTERNAL;
                if (p.kind == ENUM_LIQ_KIND.LIQ_KIND_EQH || p.kind == ENUM_LIQ_KIND.LIQ_KIND_EQL || p.cluster_size >= 2.0)
                    return (int)ENUM_LIQ_CLASS.LIQ_EQUAL;
                if (p.tier == ENUM_LIQ_TIER.LIQ_TIER_2_SESSION) return (int)ENUM_LIQ_CLASS.LIQ_SESSION;
                return (int)ENUM_LIQ_CLASS.LIQ_INTERNAL;
            }

            // MQL5:22537. Setup-relevant liquidity class: swept side for reversals,
            // target side for continuations; the candidate's own registry links are
            // authoritative, the side aggregate is the fallback.
            private int SetupLiqClass(SymCtx S, SetupCandidate c)
            {
                bool reversal = (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV);
                int sideClass = reversal ? ((c.dir > 0) ? S.liqBelowClass : S.liqAboveClass)
                                         : ((c.dir > 0) ? S.liqAboveClass : S.liqBelowClass);
                if (!InpLiqRegistryOn) return sideClass;
                ulong pid = reversal ? c.pool_id : c.target_pool_id;
                if (pid == 0) pid = c.pool_id;
                if (pid > 0)
                    for (int k = 0; k < S.liqCount; k++)
                        if (S.liq[k].active && S.liq[k].pool_id == pid)
                            return PoolLiqClass(S.liq[k]);
                return sideClass;
            }

            // MQL5:22558. Bounded +/- CTX_SCORE_CAP score adjustment from the (rich)
            // shrunk contextual expectancy. The key mirrors exactly what
            // RegisterNewPosition captures at entry.
            private double ContextualScoreAdj(SymCtx S, SetupCandidate c, double preScore)
            {
                if (!InpStatsCtxEnable) return 0.0;
                int samples = 0;
                int liqCls = SetupLiqClass(S, c);
                double qScore = (c.pre_adj_score > 0.0) ? c.pre_adj_score : preScore;
                int qBand = (int)MqlMath.Clamp(MqlMath.MathFloor(qScore / 25.0), 0, 3);
                int rrBand = (c.rr > 0.0) ? (int)MqlMath.Clamp(MqlMath.MathFloor(c.rr / 1.5), 0, 3) : -1;
                int symIdx = (S.selfIdx >= 0) ? S.selfIdx : -1;
                double e = 0.0;
                if (InpStatsRichOn)
                    e = RichCtxExpectancy(c.arch, S.regime, (int)g_sessQuality, c.dir,
                                          liqCls, qBand, rrBand, symIdx, ref samples);
                else
                    e = ContextualExpectancy(c.arch, S.regime, (int)g_sessQuality, c.dir, ref samples);
                if (samples < ElsConstants.CTXSTAT_MIN_GLOB) return 0.0;
                return MqlMath.Clamp(e * 12.0, -ElsConstants.CTX_SCORE_CAP, ElsConstants.CTX_SCORE_CAP);
            }

            // MQL5:22594. Recent-expectancy ring push (close path D7 calls it).
            private void PushRecentR(double R)
            {
                g_recentR[g_recentRIdx] = R;
                g_recentRIdx = (g_recentRIdx + 1) % ElsConstants.RECENT_R_RING;
                if (g_recentRCnt < ElsConstants.RECENT_R_RING) g_recentRCnt++;
            }

            // MQL5:22601. AGGRESSIVE / BALANCED / DEFENSIVE posture from drawdown
            // pressure, consecutive losses and the recent-R ring. Implements the
            // PassEngine UpdateOperatingMode seam (MQL5:15853, 1 Hz).
            partial void UpdateOperatingMode()
            {
                int mode = (int)ENUM_OP_MODE.OPMODE_BALANCED;
                string why = "balanced";

                double ddPct = 0.0;
                if (g_dayStartEquity > 0.0)
                    ddPct = 100.0 * (g_dayStartEquity - g_equity) / g_dayStartEquity;
                double sumR = 0.0;
                for (int k = 0; k < g_recentRCnt; k++) sumR += g_recentR[k];
                int nR = g_recentRCnt;
                int maxCl = (InpMaxConsecLosses > 0) ? InpMaxConsecLosses : 99;

                if (ddPct >= InpMaxDailyLossPct * 0.5 || g_consecLosses >= MqlMath.MathMax(2, maxCl - 1))
                {
                    mode = (int)ENUM_OP_MODE.OPMODE_DEFENSIVE;
                    why = MqlString.StringFormat("dd {0}% / consec {1}", MqlString.DoubleToString(ddPct, 1), g_consecLosses);
                }
                else if (nR >= 20 && sumR >= ElsConstants.OPMODE_EXP_HOT && ddPct < InpMaxDailyLossPct * 0.25)
                {
                    mode = (int)ENUM_OP_MODE.OPMODE_AGGRESSIVE;
                    why = MqlString.StringFormat("recent +{0}R / {1} trades", MqlString.DoubleToString(sumR, 1), nR);
                }
                else if (nR >= 20 && sumR <= ElsConstants.OPMODE_EXP_COLD)
                {
                    mode = (int)ENUM_OP_MODE.OPMODE_DEFENSIVE;
                    why = MqlString.StringFormat("recent {0}R / {1} trades", MqlString.DoubleToString(sumR, 1), nR);
                }

                if (!InpOpModeEnable)
                {
                    g_opMode = (int)InpOpModeFixed;
                    g_opModeWhy = "fixed";
                    return;
                }
                if (mode != g_opMode)
                {
                    g_opMode = mode;
                    g_opModeWhy = why;
                    g_opModeStamp = TimeCurrent();
                    DiagLog(ElsConstants.DIAG_SYS, "-", "operating mode -> " + OpModeToString(mode) +
                        " (" + why + ")");
                }
            }

            // MQL5:27960. Portfolio-wide threshold auto-tuner (NEW-J fix): hard
            // bounds +/- InpTuneMaxAdj, moves in BOTH directions, rollback when a
            // loosening hurts measured expectancy. Close path (D7) calls it.
            private void AutoTuneOnClose(ENUM_ARCHETYPE arch, double R)
            {
                int a = (int)arch;
                if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return;
                g_arch[a].trades++;
                if (R > 0.0) g_arch[a].wins++;
                g_arch[a].sum_R += R;

                if (!InpAutoTuneEnabled || InpThresholdMode != ENUM_THR_MODE.THR_ADAPTIVE) return;
                if (g_arch[a].trades < InpTuneMinSample) return;
                if (g_arch[a].trades - g_arch[a].last_adj_trades < InpTuneCooldown) return;

                double exp = g_arch[a].sum_R / (double)MqlMath.MathMax(1, g_arch[a].trades);
                double adj = g_arch[a].thr_adj;

                if (exp < -0.05 && adj < InpTuneMaxAdj)
                {
                    g_arch[a].thr_adj = MqlMath.MathMin(adj + 2.0, InpTuneMaxAdj);
                    g_arch[a].last_adj_trades = g_arch[a].trades;
                    g_arch[a].prev_exp = exp;
                    _log.Print("ELS3 TUNER: " + ArchetypeToString(arch) + " expectancy " + MqlString.DoubleToString(exp, 2) +
                        "R - threshold adj +2 -> " + MqlString.DoubleToString(g_arch[a].thr_adj, 1));
                }
                else if (exp > 0.20 && adj > -InpTuneMaxAdj)
                {
                    g_arch[a].thr_adj = MqlMath.MathMax(adj - 2.0, -InpTuneMaxAdj);
                    g_arch[a].last_adj_trades = g_arch[a].trades;
                    g_arch[a].prev_exp = exp;
                    _log.Print("ELS3 TUNER: " + ArchetypeToString(arch) + " expectancy " + MqlString.DoubleToString(exp, 2) +
                        "R - threshold adj -2 -> " + MqlString.DoubleToString(g_arch[a].thr_adj, 1));
                }
                else if (adj < 0.0 && exp < g_arch[a].prev_exp - 0.15)
                {
                    g_arch[a].thr_adj = MqlMath.MathMin(0.0, adj + 2.0);
                    g_arch[a].last_adj_trades = g_arch[a].trades;
                    _log.Print("ELS3 TUNER: " + ArchetypeToString(arch) +
                        " rollback - threshold adj -> " + MqlString.DoubleToString(g_arch[a].thr_adj, 1));
                }

                double sum = 0.0; int n = 0;
                for (int k = 1; k < (int)ENUM_ARCHETYPE.ARCH_COUNT; k++)
                    if (g_arch[k].trades > 0) { sum += g_arch[k].thr_adj; n++; }
                g_thresholdNow = MqlMath.Clamp(InpBaseScore + (n > 0 ? sum / n : 0.0),
                                               InpThresholdMin, InpThresholdMax);
            }

            // MQL5:33450. v4.42 [FIX-3]: learned temporal offset - per-class
            // hour-of-day and day-of-week realized expectancy (shrunk toward the
            // class mean, dead-zoned, asymmetrically capped).
            private double TemporalGovOffset(SymCtx S)
            {
                if (!InpTGovEnable) return 0.0;
                int cls = (int)S.cls;
                if (cls < 0) cls = 0;
                if (cls > 4) cls = 4;
                MqlDateTimeParts gdt = MqlTime.TimeToStruct(TimeCurrent().AddSeconds(g_gmtOffset));
                double off = 0.0;

                int hour = gdt.Hour;
                if (hour >= 0 && hour < 24)
                {
                    double classN = 0.0, classSR = 0.0;
                    for (int h = 0; h < 24; h++)
                    {
                        classN += g_tgH[cls * 24 + h].n;
                        classSR += g_tgH[cls * 24 + h].sumR;
                    }
                    double prior = (classN >= 24.0) ? classSR / classN : 0.0;
                    double n = g_tgH[cls * 24 + hour].n;
                    if (n >= (double)InpHGovMinSamples)
                    {
                        double expR = (g_tgH[cls * 24 + hour].sumR + 12.0 * prior) / (n + 12.0);
                        if (MqlMath.MathAbs(expR) >= 0.05)
                            off += -MqlMath.Clamp(expR * InpHGovGain, -InpHGovLoosen, InpHGovTighten);
                    }
                }

                int dw = gdt.DayOfWeek;                      // 0=Sun..6=Sat
                if (dw >= 1 && dw <= 5)
                {
                    int dowI = dw - 1;
                    double classN = 0.0, classSR = 0.0;
                    for (int d2 = 0; d2 < 5; d2++)
                    {
                        classN += g_tgD[cls * 5 + d2].n;
                        classSR += g_tgD[cls * 5 + d2].sumR;
                    }
                    double prior = (classN >= 20.0) ? classSR / classN : 0.0;
                    double n = g_tgD[cls * 5 + dowI].n;
                    if (n >= (double)InpDowGovMinSamples)
                    {
                        double expR = (g_tgD[cls * 5 + dowI].sumR + 12.0 * prior) / (n + 12.0);
                        if (MqlMath.MathAbs(expR) >= 0.05)
                            off += -MqlMath.Clamp(expR * InpDowGovGain, -InpDowGovLoosen, InpDowGovTighten);
                    }
                }
                return off;
            }
        }

    // ---- Engines/D3Init.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:15524-15529 + decl defaults :4832-4835/:4971/:5365-5367/:5385.
            // Per-symbol engine state (spread/vol/ring/vwap/events) is reset by
            // InitSymCtx (D2, MQL5:InitSymCtx) - this covers the clock-scoped
            // globals only. EventSetMillisecondTimer has no cTrader equivalent at
            // this drop (the D11 scan scheduler owns cadence).
            partial void ModuleInitD3()
            {
                // --- GMT offset resolution (single time base everywhere: NEW-G fix) ---
                g_gmtAuto = (InpGMTOffsetHours <= -99);
                if (!g_gmtAuto)
                    g_gmtOffset = InpGMTOffsetHours * 3600;
                else
                    g_gmtOffset = (int)(TimeTradeServer() - TimeGMT()).TotalSeconds;

                g_sessQuality = ENUM_SESSION_QUALITY.SESSION_CLOSED;
                g_sessName = "CLOSED";
                g_vwapSessEpoch = Unix0;
                g_drawDirty = 0;
                g_lastEventStr = "";
                g_lastEventSym = "";
                g_lastEventTime = Unix0;
            }

            // MQL5 OnDeinit owns no engine state (file/chart teardown lives in
            // D10/D11) - the seam exists so the call chain stays complete.
            partial void ModuleDeinitD3()
            {
            }
        }

    // ---- Engines/D4State.cs ----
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
                        "FVG-R SHADOW open {0} @ {1} (live routing suspended pending proof)",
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
                                "FVG_RETEST shadow GRADUATED to live (n={0} wr={1}% avgR={2}) - trades at {3}x until WR>=55%",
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
                        "v4.68 symRRFloor override armed: admission floor {0} for this symbol (global {1})",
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
                    string fn = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "ELS3_telemetry.csv");
                    bool exists = File.Exists(fn);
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

    // ---- Engines/DetectEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:22973. 1. Liquidity sweep reversal (v3.18 quality-gated).
            private bool DetectSweepReversal(SymCtx S, int dir, DateTime now, SetupCandidate c)
            {
                if (S.m1.Count < 3) return false;
                int siSr = S.selfIdx;
                MarketEvent sw;
                if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_SWEEP_SSL : ENUM_EVENT_TYPE.EV_SWEEP_BSL, dir, now, InpSweepValidBars, out sw))
                { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPNOEVT); return false; }

                // v4.0 [M3]: sweep -> reclaim classification (WAIT semantics on
                // AMBIGUOUS; fail-open when no track exists yet).
                SweepClassOut scl = new SweepClassOut();
                scl.cls = (int)ENUM_SWEEP_CLASS.SWCLS_NONE; scl.revP = 0.0; scl.accP = 0.0;
                if (InpSweepFSMEnable && SweepClassify(S, dir, scl))
                {
                    if (scl.cls == (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT)
                    {
                        S.lastReject = ENUM_REJECT.REJ_STRUCTURE;
                        S.lastRejectTime = TimeCurrent();
                        AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPCLS);
                        return false;
                    }
                    if (scl.cls == (int)ENUM_SWEEP_CLASS.SWCLS_AMBIGUOUS) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPCLS); return false; }
                }

                if (InpSweepRequireKZ && g_sessQuality != ENUM_SESSION_QUALITY.SESSION_CORE) return false;

                if (sw.strength < InpSweepMinWickATR) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPMAG); return false; }
                if (sw.strength > InpSweepMaxDepthATR) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPMAG); return false; }

                double pierce = MqlMath.MathAbs(sw.aux - sw.level);
                if (pierce > 0.0)
                {
                    double curClose = (S.m1.Count > 1) ? S.m1[1].Close : 0.0;
                    if (curClose > 0.0)
                    {
                        double reclaimPct = 100.0 * ((sw.dir > 0) ? (curClose - sw.aux) / pierce
                                                                  : (sw.aux - curClose) / pierce);
                        if (reclaimPct < InpSweepCloseBackPct) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPCB); return false; }
                    }
                }

                if (InpSweepRequireSignif && !SweepIsSignificant(S, sw, CandATR(S)))
                { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPSIG); return false; }

                // v4.30 [P0-B]: AUTHORITATIVE sweep quality (FSM track owns the
                // event; legacy engine only as the no-track fail-safe).
                int trIdx = -1;
                for (int sq = 0; sq < S.swTrackCount; sq++)
                    if (S.swTrack[sq].tSweep == sw.time &&
                        MqlMath.MathAbs(S.swTrack[sq].level - sw.level) <= S.point)
                    { trIdx = sq; break; }
                double swQ;
                if (trIdx >= 0 && InpSweepFSMEnable)
                    swQ = SweepTrackQuality(S, S.swTrack[trIdx]);
                else
                    swQ = SweepQualityScore(S, sw);
                // v4.57 [USER-G]: moderate-quality sweeps are PRICED, not rejected.
                bool swSoftQ = false;
                if (swQ < InpSweepQualityFloor)
                {
                    if (InpSweepSoftQ && swQ >= InpSweepQualityFloor - InpSweepSoftQBand)
                        swSoftQ = true;
                    else { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPQ); return false; }
                }

                if (!SweepDisplacementConfirmed(S, sw, dir)) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPDISP); return false; }

                MarketEvent dp, ch;
                if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, dir, now, 8, out dp)) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPDISP); return false; }
                if (dp.time < sw.time) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPDISP); return false; }
                if (AgeBars(sw.time, dp.time) > 6) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPDISP); return false; }

                bool has_choch = FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, now, 10, out ch);
                ZoneObject z;
                bool has_zone = false;
                ENUM_ZONE_TYPE zt = ENUM_ZONE_TYPE.ZONE_FVG;
                if (GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, dir, InpFVGExpiryBars, now, out z)) { has_zone = true; zt = ENUM_ZONE_TYPE.ZONE_FVG; }
                else if (GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, dir, InpOBExpiryBars, now, out z)) { has_zone = true; zt = ENUM_ZONE_TYPE.ZONE_OB; }
                if (!has_choch && !has_zone) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_SWEEPCONF); return false; }

                InitCandidate(c, ENUM_ARCHETYPE.ARCH_SWEEP_REV, dir);
                if (swSoftQ) { c.aware_sizeX = InpSweepSoftQX; g_swpSoftQ++; }
                double atr = CandATR(S);
                double buf = InpSLBufferATR * atr;
                c.sl_struct = (dir > 0) ? (sw.aux - buf) : (sw.aux + buf);

                c.chain_id = (int)MqlTime.ToUnix(sw.time);
                c.sw_class = (InpSweepFSMEnable && scl.cls != (int)ENUM_SWEEP_CLASS.SWCLS_NONE) ? scl.cls : (int)ENUM_SWEEP_CLASS.SWCLS_NONE;
                c.zone_q = swQ;
                if (trIdx >= 0)
                {
                    c.sweep_id = (ulong)S.swTrack[trIdx].id;
                    c.pool_id = S.swTrack[trIdx].pool_id;
                }
                {
                    int dIdxSr = DisplacementFindIndex(S, dp.time, dir);
                    if (dIdxSr >= 0) c.disp_id = S.disps[dIdxSr].disp_id;
                }
                if (has_choch)
                    for (int bk = S.sbreakCount - 1; bk >= 0; bk--)
                        if (S.sbreak[bk].active && S.sbreak[bk].dir == dir &&
                            AgeBars(S.sbreak[bk].time, now) <= 12)
                        { c.break_id = S.sbreak[bk].break_id; break; }

                if (has_zone)
                {
                    c.entry_ref = (dir > 0) ? z.z_high : z.z_low;
                    c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                    c.trig_level = c.entry_ref;
                }
                else
                {
                    c.entry_ref = dp.level;
                    c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                    c.trig_level = dp.level;
                }

                if (!SetCommonTargets(S, c, false)) { AC_Near(siSr, (int)ENUM_ARCHETYPE.ARCH_SWEEP_REV, ElsConstants.AC_NR_RR); return false; }
                c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
                c.note = MqlString.StringFormat("sweep@{0} wick={1} disp={2}ATR q={3}{4}",
                    PriceToStr(S, sw.level), PriceToStr(S, sw.aux), MqlString.DoubleToString(dp.strength, 1),
                    MqlString.DoubleToString(swQ, 2), has_zone ? (zt == ENUM_ZONE_TYPE.ZONE_FVG ? " +FVG" : " +OB") : "");
                return true;
            }

            // MQL5:23128. 2. FVG retest continuation (v3.18 quality-gated).
            // Enters only on a CONFIRMED rejection: a RETESTED zone whose ACTIVE
            // retest happened within the last 2 bars -> market-on-confirmation.
            private bool DetectFVGRetest(SymCtx S, int dir, DateTime now, SetupCandidate c)
            {
                if (S.m1.Count < 3) return false;
                ZoneObject z = null;
                int max_age = (int)MqlMath.MathMin(InpFVGExpiryBars, InpFVGMaxAgeBars);

                bool found = false;
                for (int k = 0; k < S.zoneCount; k++)
                {
                    if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[k].dir != dir) continue;
                    if (S.zones[k].state != ENUM_ZONE_STATE.ZONE_RETESTED) continue;
                    if (AgeBars(S.zones[k].created, now) > max_age) continue;
                    if (AgeBars(ActiveRetestTime(S.zones[k]), now) > 2) continue;
                    if (!found || S.zones[k].created > z.created) { z = S.zones[k]; found = true; }
                }
                if (!found) return false;

                double reactS = -1.0;
                int rt = (ActiveRetestTime(z) > Unix0) ? IBarShift(S, ActiveRetestTime(z), false) : 1;
                if (InpZoneReactEngine)
                    reactS = MqlMath.MathMax(ZoneReactionScore(S, z, dir, rt),
                                             ZoneReactionScore(S, z, dir, 1));
                else if (InpFVGRequireReaction)
                {
                    if (!FVGRetestResponseAt(S, z, dir, rt) && !FVGRetestResponseAt(S, z, dir, 1))
                        return false;
                }

                double fvgQ = FVGQualityScore(S, z, dir, reactS);
                for (int zi = 0; zi < S.zoneCount; zi++)
                    if (S.zones[zi].id == z.id) { S.zones[zi].quality_score = fvgQ; break; }
                if (fvgQ < InpFVGQualityFloor) return false;

                if (InpFVGRequireHTFAlign && (int)S.htfBias != (int)ENUM_HTF_BIAS.HTF_NEUTRAL && (int)S.htfBias != dir) return false;
                if (InpZoneReactEngine && InpFVGRequireReaction && reactS < InpZoneReactMin) return false;
                if (!FVGFillDepthValid(S, z, dir, fvgQ, reactS)) return false;
                if ((int)S.structState == (dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BEAR : (int)ENUM_STRUCT_DIR.STRUCT_BULL)) return false;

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
                        long dsecB = (long)(S.sbreak[bk].time - z.created).TotalSeconds;
                        if (dsecB >= -3 * (long)ElsConstants.SECONDS_PER_M1 && dsecB <= 8 * (long)ElsConstants.SECONDS_PER_M1)
                        { c.break_id = S.sbreak[bk].break_id; break; }
                    }

                c.entry_ref = S.m1[1].Close;
                c.trig = ENUM_TRIG.TRIG_MARKET;
                c.trig_level = c.entry_ref;

                if (fvgQ >= 0.60)
                    c.sl_struct = (dir > 0) ? (0.5 * (z.z_low + z.z_high) - buf)
                                            : (0.5 * (z.z_low + z.z_high) + buf);
                else
                    c.sl_struct = (dir > 0) ? (z.z_low - buf) : (z.z_high + buf);

                if (!SetCommonTargets(S, c, false)) return false;

                // v3.18 [A4] + v4.20: quality- AND reaction-adaptive TTL.
                int ttlBars = (int)(InpRetestLifeBars * (0.7 + 0.4 * fvgQ + 0.2 * MqlMath.Clamp(reactS / 100.0, 0.0, 1.0)));
                c.expires = now.AddSeconds(ttlBars * ElsConstants.SECONDS_PER_M1);
                c.note = MqlString.StringFormat("FVG[{0},{1}] q={2} react={3} re#{4} age={5}bars",
                    PriceToStr(S, z.z_low), PriceToStr(S, z.z_high),
                    MqlString.DoubleToString(fvgQ, 2), MqlString.DoubleToString(reactS, 0),
                    MqlString.IntegerToString(z.retest_count), MqlString.IntegerToString(AgeBars(z.created, now)));
                return true;
            }

            // MQL5:23258. 3. Order-block rejection (v4.20 [P1-7] quality engine).
            // ONE confirmed-reaction pipeline shared with FVG: retest -> shared
            // reaction score -> adaptive penetration -> quality floor -> MARKET
            // entry with quality-adaptive SL and TTL. The v3.18 raw-touch path
            // (arming a TOUCH trigger on a FRESH OB) is REMOVED.
            private bool DetectOBRejection(SymCtx S, int dir, DateTime now, SetupCandidate c)
            {
                ZoneObject z = null;
                int max_age = InpOBExpiryBars;

                // newest RETESTED OB inside the confirmation window (a FRESH OB
                // has no retest reaction to confirm; older retests are stale).
                bool found = false;
                for (int k = 0; k < S.zoneCount; k++)
                {
                    if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_OB || S.zones[k].dir != dir) continue;
                    if (S.zones[k].state != ENUM_ZONE_STATE.ZONE_RETESTED) continue;
                    if (AgeBars(S.zones[k].created, now) > max_age) continue;
                    if (AgeBars(ActiveRetestTime(S.zones[k]), now) > 2) continue;
                    if (!found || S.zones[k].created > z.created) { z = S.zones[k]; found = true; }
                }
                if (!found) return false;

                // v4.30 [P0-A/#5]: ACTIVE retest bar + reaction-first ordering.
                double reactS = -1.0;
                int rt = (ActiveRetestTime(z) > Unix0) ? IBarShift(S, ActiveRetestTime(z), false) : 1;
                if (InpZoneReactEngine)
                    reactS = MqlMath.MathMax(ZoneReactionScore(S, z, dir, rt),
                                             ZoneReactionScore(S, z, dir, 1));
                else if (InpOBRequireReaction)
                {
                    if (!FVGRetestResponseAt(S, z, dir, rt) && !FVGRetestResponseAt(S, z, dir, 1))
                        return false;
                }

                double obQ = OBQualityScore(S, z, dir, reactS);
                for (int zi = 0; zi < S.zoneCount; zi++)
                    if (S.zones[zi].id == z.id) { S.zones[zi].quality_score = obQ; break; }
                if (obQ < InpOBQualityFloor) return false;

                // v4.20 [P1-6]: reaction threshold (SAME threshold FVG uses).
                if (InpZoneReactEngine && InpOBRequireReaction && reactS < InpZoneReactMin) return false;
                // adaptive penetration window (shared engine, OB quality).
                if (!FVGFillDepthValid(S, z, dir, obQ, reactS)) return false;
                // opposed M1 structure: genuine danger condition.
                if ((int)S.structState == (dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BEAR : (int)ENUM_STRUCT_DIR.STRUCT_BULL)) return false;

                InitCandidate(c, ENUM_ARCHETYPE.ARCH_OB_REJECT, dir);
                double atr = CandATR(S);
                double buf = InpSLBufferATR * atr;

                c.src_zone_id = z.id;
                c.src_zone_high = z.z_high;
                c.src_zone_low = z.z_low;
                c.chain_id = (int)MqlTime.ToUnix(z.created);
                c.zone_q = obQ;
                c.react_score = reactS;
                c.disp_id = z.origin_disp_id;
                // v4.30 [P1-G]: the zone's OWN origin chain is authoritative.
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
                        long dsecB = (long)(S.sbreak[bk].time - z.created).TotalSeconds;
                        if (dsecB >= -3 * (long)ElsConstants.SECONDS_PER_M1 && dsecB <= 8 * (long)ElsConstants.SECONDS_PER_M1)
                        { c.break_id = S.sbreak[bk].break_id; break; }
                    }

                // market entry AFTER the confirmed rejection - never a touch order.
                c.entry_ref = S.m1[1].Close;
                c.trig = ENUM_TRIG.TRIG_MARKET;
                c.trig_level = c.entry_ref;

                // quality-adaptive SL (mirrors the FVG engine).
                if (obQ >= 0.60)
                    c.sl_struct = (dir > 0) ? (0.5 * (z.z_low + z.z_high) - buf)
                                            : (0.5 * (z.z_low + z.z_high) + buf);
                else
                    c.sl_struct = (dir > 0) ? (z.z_low - buf) : (z.z_high + buf);

                if (!SetCommonTargets(S, c, false)) return false;

                // quality- and reaction-adaptive TTL (same formula as FVG).
                int ttlBars = (int)(InpRetestLifeBars * (0.7 + 0.4 * obQ + 0.2 * MqlMath.Clamp(reactS / 100.0, 0.0, 1.0)));
                c.expires = now.AddSeconds(ttlBars * ElsConstants.SECONDS_PER_M1);
                c.note = MqlString.StringFormat("OB[{0},{1}] q={2} react={3} re#{4} confirmed",
                    PriceToStr(S, z.z_low), PriceToStr(S, z.z_high),
                    MqlString.DoubleToString(obQ, 2), MqlString.DoubleToString(reactS, 0),
                    MqlString.IntegerToString(z.retest_count));
                return true;
            }

            // MQL5:23378. 4. BOS breakout continuation (v4.30 [P1-F]:
            // acceptance IS the setup definition). BOS + displacement +
            // liquidity break + ACCEPTANCE (shared breakout-acceptance engine
            // or the structure-break registry's own record). A raid the FSM
            // re-classed as REVERSAL can never produce a breakout candidate.
            private bool DetectBreakout(SymCtx S, int dir, DateTime now, SetupCandidate c)
            {
                MarketEvent bos;
                MarketEvent dp;
                if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_BOS_UP : ENUM_EVENT_TYPE.EV_BOS_DN, dir, now, 10, out bos)) return false;
                if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, dir, now, 10, out dp)) return false;
                int apart = (int)MqlMath.MathAbs((double)(((long)MqlTime.ToUnix(dp.time) - (long)MqlTime.ToUnix(bos.time)) / (long)ElsConstants.SECONDS_PER_M1));
                if (apart > 3) return false;
                if (S.structState != (dir > 0 ? ENUM_STRUCT_DIR.STRUCT_BULL : ENUM_STRUCT_DIR.STRUCT_BEAR)) return false;

                // ---- v4.30 [P1-F]: ACCEPTANCE EVIDENCE (required, not a bonus) ----
                ulong brkId = 0, swId = 0, poolId = 0, dispId = 0;
                int brkCloses = 0;
                bool brkAccepted = false;
                double accP = 0.0;

                // displacement registry edge for the breakout leg.
                {
                    int diBk = DisplacementFindIndex(S, dp.time, dir);
                    if (diBk >= 0) dispId = S.disps[diBk].disp_id;
                }
                // structure-break registry record for this BOS.
                for (int bk = 0; bk < S.sbreakCount; bk++)
                    if (S.sbreak[bk].active && S.sbreak[bk].dir == dir)
                    {
                        long dsec = (long)(S.sbreak[bk].time - bos.time).TotalSeconds;
                        if (dsec >= -3 * (long)ElsConstants.SECONDS_PER_M1 && dsec <= 3 * (long)ElsConstants.SECONDS_PER_M1)
                        {
                            brkId = S.sbreak[bk].break_id;
                            brkCloses = S.sbreak[bk].closes_beyond;
                            brkAccepted = S.sbreak[bk].accepted;
                            break;
                        }
                    }
                // sweep FSM: the raid of the liquidity this break consumed
                // (a bullish break raids BUY-SIDE liquidity above -> track dir = -dir).
                bool accFSM = false;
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
                        // v4.31 [audit-3b]: the verdict consumes the LEVEL-MATCHED
                        // track (bestBk), never the freshest unrelated raid.
                        if (SweepClassify(S, -dir, sclBk, bestBk))
                        {
                            accP = sclBk.accP;
                            if (sclBk.cls == (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT) accFSM = true;
                            if (sclBk.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) return false;
                            if (sclBk.accP >= 100.0 * MqlMath.Clamp(InpBrkAcceptMinP, 0.0, 1.0)) accFSM = true;
                        }
                        // hard facts (authoritative even when AMBIGUOUS).
                        if (S.swTrack[bestBk].consecBeyond >= InpBrkAcceptMinCloses &&
                            S.swTrack[bestBk].maxBeyondATR >= 0.30 &&
                            S.swTrack[bestBk].tReclaim == Unix0)
                            accFSM = true;
                        if (S.swTrack[bestBk].tReclaim > Unix0) accFSM = false;
                    }
                }
                // acceptance verdict: FSM evidence OR the registry break record.
                bool accepted = accFSM || (brkAccepted && brkCloses >= InpBrkAcceptMinCloses);
                if (!accepted) return false;

                InitCandidate(c, ENUM_ARCHETYPE.ARCH_BREAKOUT, dir);
                double atr = CandATR(S);
                double buf = InpSLBufferATR * atr;
                c.entry_ref = dp.level;
                c.chain_id = (int)MqlTime.ToUnix(bos.time);
                c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                c.trig_level = dp.level;

                // v4.30 [P1-G]: the full event graph rides the candidate explicitly.
                c.pool_id = poolId;
                c.sweep_id = swId;
                c.disp_id = dispId;
                c.break_id = brkId;
                c.zone_q = 0.50 + 0.50 * MqlMath.Clamp(accP / 100.0, 0.0, 1.0);
                // an FVG the breakout leg created (explicit origin edge).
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

                double bbase;
                if (dir > 0)
                    bbase = (S.lastSLvalid && S.lastSLprice < dp.level) ? S.lastSLprice : dp.aux;
                else
                    bbase = (S.lastSHvalid && S.lastSHprice > dp.level) ? S.lastSHprice : dp.aux;
                c.sl_struct = bbase - (double)dir * buf;

                if (!SetCommonTargets(S, c, true)) return false;
                c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
                c.note = MqlString.StringFormat("BOS@{0} disp={1}ATR accept={2} closes={3}{4}",
                    PriceToStr(S, bos.level), MqlString.DoubleToString(dp.strength, 1),
                    MqlString.DoubleToString(accP, 0), MqlString.IntegerToString(brkCloses),
                    poolId > 0 ? " +pool" : "");
                return true;
            }

            // MQL5:23498. 5. CHoCH reversal. A strictly CONFIRMED classified
            // CHoCH (when required) + reaction zone; authoritative event-graph
            // edges (break record, preceding raid, confirming displacement).
            private bool DetectChochReversal(SymCtx S, int dir, DateTime now, SetupCandidate c)
            {
                // v4.20 [P0-2]: STRICTLY CONFIRMED classified CHoCH (POTENTIAL
                // never qualifies) when confirmation is required.
                if (InpChochRequireConfirm)
                    if (!ChochConfirmedRecently(S, dir, 10, true)) return false;
                MarketEvent ch;
                if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_CHOCH_UP : ENUM_EVENT_TYPE.EV_CHOCH_DN, dir, now, 10, out ch)) return false;

                ZoneObject z = null;
                bool has_zone = false;
                if (GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, dir, InpFVGExpiryBars, now, out z) && z.created >= ch.time)
                    has_zone = true;
                else if (GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, dir, InpOBExpiryBars, now, out z) && z.created >= ch.time)
                    has_zone = true;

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

                // v4.30 [P1-G]: AUTHORITATIVE event-graph edges.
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

                double cbase;
                if (dir > 0)
                    cbase = S.lastSLvalid ? S.lastSLprice : ch.level - atr;
                else
                    cbase = S.lastSHvalid ? S.lastSHprice : ch.level + atr;
                c.sl_struct = cbase - (double)dir * buf;

                if (!SetCommonTargets(S, c, false)) return false;
                c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
                c.note = MqlString.StringFormat("CHoCH@{0}{1}", PriceToStr(S, ch.level), has_zone ? " +zone" : " market");
                return true;
            }

            // MQL5:23585. 6. Session-open displacement (v4.20 [P1-8]). The ICT
            // composition: pre-session accumulation range, a manipulation raid
            // of a pre-session extreme, compression, directional context
            // (HTF/MTF agreement) and a quality-graded displacement.
            private bool DetectSessionDisplacement(SymCtx S, int dir, DateTime now, SetupCandidate c)
            {
                MarketEvent so;
                MarketEvent dp;
                if (!FindEvent(S, ENUM_EVENT_TYPE.EV_SESS_CORE_OPEN, +1, now, 30, out so)) return false;
                if (!FindEvent(S, dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, dir, now, 10, out dp)) return false;
                if (dp.time < so.time) return false;

                double atr = CandATR(S);
                if (atr <= 0.0) return false;
                int n = S.m1.Count;

                // ---- pre-session range (the accumulation leg before the open) ----
                int soB = IBarShift(S, so.time, false);
                if (soB < 1) return false;
                int preFrom = MqlMath.MathMin(n - 2, soB + MqlMath.MathMax(5, InpSessPreBars));
                double preHigh = 0.0, preLow = 1e18;
                for (int k = soB; k <= preFrom; k++)
                {
                    if (k < 1 || k >= n) continue;
                    if (S.m1[k].High > preHigh) preHigh = S.m1[k].High;
                    if (S.m1[k].Low < preLow) preLow = S.m1[k].Low;
                }
                if (preHigh <= 0.0 || preLow >= 1e17 || preHigh <= preLow) return false;

                // ---- displacement quality (registry composite; fail-open 50) ----
                double dispQ = 50.0;
                int di = DisplacementFindIndex(S, dp.time, dir);
                if (di >= 0) dispQ = S.disps[di].composite_score;
                if (dispQ < InpSessDispQualMin) return false;

                // ---- manipulation leg: the move originated by raiding a pre-session extreme ----
                int dpB = IBarShift(S, dp.time, false);
                if (dpB < 1 || dpB >= n) return false;
                double raidExt = (dir > 0) ? MqlMath.MathMin(preLow, S.m1[dpB].Low)
                                           : MqlMath.MathMax(preHigh, S.m1[dpB].High);
                bool manipulation = (dir > 0) ? (raidExt < preLow - S.point)
                                              : (raidExt > preHigh + S.point);
                if (!manipulation)
                    for (int k = MqlMath.MathMax(1, dpB); k <= MqlMath.MathMin(preFrom, dpB + 3); k++)
                    {
                        if (k < 1 || k >= n) continue;
                        // v4.31 [audit-6]: the raid bar's OWN wick extreme is
                        // folded into raidExt (else the SL sits INSIDE the wick).
                        if (dir > 0 && S.m1[k].Low < preLow - S.point)
                        { manipulation = true; raidExt = MqlMath.MathMin(raidExt, S.m1[k].Low); break; }
                        if (dir < 0 && S.m1[k].High > preHigh + S.point)
                        { manipulation = true; raidExt = MqlMath.MathMax(raidExt, S.m1[k].High); break; }
                    }

                // ---- compression: coiled pre-session range ----
                bool compression = (preHigh - preLow) <= 1.8 * atr;

                // ---- directional context: HTF / MTF agreement ----
                bool ctxAligned = (S.htfBias == dir) ||
                                  (InpMTFEnable && ((dir > 0 && S.mtfAlign >= 25.0) ||
                                                    (dir < 0 && S.mtfAlign <= -25.0)));

                // a bare displacement is noise: require the manipulation leg OR
                // compression WITH directional agreement.
                if (!(manipulation || (compression && ctxAligned))) return false;

                InitCandidate(c, ENUM_ARCHETYPE.ARCH_SESS_DISP, dir);
                double buf = InpSLBufferATR * atr;
                c.entry_ref = dp.level;
                c.chain_id = (int)MqlTime.ToUnix(so.time);
                c.trig = (dir > 0) ? ENUM_TRIG.TRIG_TOUCH_DN : ENUM_TRIG.TRIG_TOUCH_UP;
                c.trig_level = dp.level;
                c.disp_id = (di >= 0) ? S.disps[di].disp_id : 0;
                c.zone_q = MqlMath.Clamp(dispQ / 100.0, 0.0, 1.0);

                // v4.30 [P1-G]: AUTHORITATIVE event-graph edges.
                {
                    int winSd = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);
                    for (int m = S.swTrackCount - 1; m >= 0; m--)
                        if (S.swTrack[m].dir == dir && S.swTrack[m].state != (int)ENUM_SWEEP_STATE.SWST_NONE &&
                            S.swTrack[m].state != (int)ENUM_SWEEP_STATE.SWST_EXPIRED &&
                            AgeBars(S.swTrack[m].tSweep, now) <= winSd)
                        { c.sweep_id = (ulong)S.swTrack[m].id; c.pool_id = S.swTrack[m].pool_id; break; }
                }
                for (int bk = S.sbreakCount - 1; bk >= 0; bk--)
                    if (S.sbreak[bk].active && S.sbreak[bk].dir == dir &&
                        AgeBars(S.sbreak[bk].time, now) <= 10)
                    { c.break_id = S.sbreak[bk].break_id; break; }
                if (InpLiqRegistryOn && manipulation && c.pool_id == 0)
                    for (int pk = 0; pk < S.liqCount; pk++)
                        if (S.liq[pk].active && MqlMath.MathAbs(S.liq[pk].price - raidExt) <= 0.25 * atr)
                        { c.pool_id = S.liq[pk].pool_id; break; }

                // SL beyond the manipulation / pre-session extreme (structure first).
                double sbase;
                if (dir > 0)
                    sbase = manipulation ? raidExt
                        : ((S.lastSLvalid && S.lastSLprice < dp.aux) ? S.lastSLprice : dp.aux);
                else
                    sbase = manipulation ? raidExt
                        : ((S.lastSHvalid && S.lastSHprice > dp.aux) ? S.lastSHprice : dp.aux);
                c.sl_struct = sbase - (double)dir * buf;

                if (!SetCommonTargets(S, c, true)) return false;
                c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
                c.note = MqlString.StringFormat("sess-disp {0}ATR q={1}{2}{3}{4}",
                    MqlString.DoubleToString(dp.strength, 1), MqlString.DoubleToString(dispQ, 0),
                    manipulation ? "+MANIP" : "",
                    compression ? "+COMP" : "",
                    ctxAligned ? "+ALIGN" : "");
                return true;
            }

            // MQL5:23703. SECTION 33: DETECTION ORCHESTRATOR (per symbol).
            // Runs on every M1 close of that symbol: lifecycle (expiry +
            // closed-bar structural invalidation), then per-arch/dir detection
            // -> shadow route -> score -> SMC15 doctrine pass -> threshold/tier
            // -> validate -> chain dedup -> arm. Rejections carry codes.
            private void DetectAllCandidates(SymCtx S)
            {
                DateTime now = TimeCurrent();

                // lifecycle: expire stale ACTIVE candidates + closed-bar
                // structural invalidation (the m1 guard is fail-safe only;
                // SymPass never calls detection without warmed history).
                for (int k = 0; k < S.candCount; k++)
                {
                    if (S.cands[k].state == ENUM_CAND_STATE.CAND_ACTIVE && now > S.cands[k].expires)
                    {
                        S.cands[k].state = ENUM_CAND_STATE.CAND_EXPIRED;
                        g_st.expired++;
                        TelemetryFinal(S, S.cands[k], "EXPIRED", ENUM_REJECT.REJ_EXPIRED);
                    }
                    if (S.cands[k].state == ENUM_CAND_STATE.CAND_ACTIVE && S.m1.Count >= 2)
                    {
                        double px = (S.cands[k].dir > 0) ? S.m1[1].Low : S.m1[1].High;
                        if ((S.cands[k].dir > 0 && px < S.cands[k].invalidation) ||
                            (S.cands[k].dir < 0 && px > S.cands[k].invalidation))
                        {
                            S.cands[k].state = ENUM_CAND_STATE.CAND_INVALID;
                            g_st.invalidated++;
                            TelemetryFinal(S, S.cands[k], "INVALIDATED", ENUM_REJECT.REJ_INVALIDATED);
                        }
                    }
                }

                g_drawDirty |= ElsConstants.DRAW_CANDS;
                int passChainId = 0;
                ENUM_TIER passChainTier = ENUM_TIER.TIER_NONE;
                for (int a = 1; a < ElsConstants.ARCH_COUNT; a++)
                    for (int dd = 0; dd < 2; dd++)
                    {
                        int dir = (dd == 0) ? 1 : -1;
                        ENUM_ARCHETYPE arch = (ENUM_ARCHETYPE)a;
                        if (!ArchEnabled(arch)) continue;
                        if (HasActiveCandidate(S, arch, dir)) continue;
                        if (now < S.coolUntil[a, dd]) continue;

                        SetupCandidate c = new SetupCandidate();
                        ClearCandidate(c);
                        bool ok = false;
                        switch (arch)
                        {
                            case ENUM_ARCHETYPE.ARCH_SWEEP_REV: ok = DetectSweepReversal(S, dir, now, c); break;
                            case ENUM_ARCHETYPE.ARCH_FVG_RETEST: ok = AC_DetectFVG(S, dir, now, c); break;         // v4.44 [AC-D]
                            case ENUM_ARCHETYPE.ARCH_OB_REJECT: ok = DetectOBRejection(S, dir, now, c); break;
                            case ENUM_ARCHETYPE.ARCH_BREAKOUT: ok = AC_DetectBreakout(S, dir, now, c); break;     // v4.44 [AC-D]
                            case ENUM_ARCHETYPE.ARCH_CHOCH_REV: ok = AC_DetectChoch(S, dir, now, c); break;       // v4.44 [AC-D]
                            case ENUM_ARCHETYPE.ARCH_SESS_DISP: ok = DetectSessionDisplacement(S, dir, now, c); break;
                            case ENUM_ARCHETYPE.ARCH_IFVG: ok = false; break;        // D4c: AC_DetectIFVG (v5 engine)
                            case ENUM_ARCHETYPE.ARCH_VA_REV: ok = false; break;      // D4d: DetectVAReversal
                            default: ok = false; break;
                        }
                        if (!ok) continue;

                        g_st.detected++;
                        AC_FnRaw(S.selfIdx, (int)arch);
                        // v4.56 [P2.1]: FVG_RETEST shadow routing (must EARN live back).
                        if (arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST && InpFVGRShadowRoute && !g_fvgrLive)
                        {
                            FVGROnShadow(S, c, dir);
                            continue;
                        }
                        c.stage = (int)ENUM_CAND_STAGE.STAGE_QUALIFYING;
                        S.detToday++;

                        // ---- v4.20 [P0-1]: regime compatibility (NEVER a block) ----
                        double archCompat = RegimeCompatScore(S, arch);
                        if (archCompat < 0.70)
                            DiagLog(ElsConstants.DIAG_INFO, S.sym, ArchetypeToString(arch) +
                                (dir > 0 ? " BUY" : " SELL") +
                                MqlString.StringFormat(" regime-degraded compat={0} (score/threshold/size adjust)",
                                    MqlString.DoubleToString(archCompat, 2)));

                        ScoreCandidate(S, c);

                        // ---- v3.15 hook 5a: SMC doctrine quality pass ----
                        // v4.0 [G]: the doctrine layer receives the ACTUAL
                        // originating zone when the archetype was built from one.
                        double zh15 = MqlMath.MathMax(c.entry_ref, c.sl_struct);
                        double zl15 = MqlMath.MathMin(c.entry_ref, c.sl_struct);
                        if (c.src_zone_id > 0)
                        {
                            ZoneObject sz15 = new ZoneObject();
                            if (GetZoneById(S, c.src_zone_id, out sz15))
                            {
                                zh15 = MqlMath.MathMax(sz15.z_high, sz15.z_low);
                                zl15 = MqlMath.MathMin(sz15.z_high, sz15.z_low);
                            }
                        }
                        SMC15_Gate g15 = SMC15_GateEntry(S.sym,
                            (dir > 0 ? SMC15_DIR.SMC15_LONG : SMC15_DIR.SMC15_SHORT),
                            c.entry_ref, zh15, zl15);
                        if (!g15.allowed)
                        {
                            g_st.rejections[(int)ENUM_REJECT.REJ_SCORE]++;
                            continue;
                        }
                        if (g15.scoreAdjust != 0.0)
                            c.score = MqlMath.Clamp(c.score + g15.scoreAdjust, 0.0, 100.0);
                        // 4.12 liquidity-pool RR: cap TP2 at the doctrine's nearest
                        // opposing pool when CLOSER than the engine target and still
                        // paying the RR floor (mode 1 = fixed engine RR, untouched).
                        if (g15.target > 0.0 && InpSMC15_RRMode != 1)
                        {
                            double risk15 = EffectiveSLDist(S, c.entry_ref, c.sl_struct);
                            if (risk15 > 0.0)
                            {
                                double rr15 = SMC15_RR(c.entry_ref, c.sl_struct, g15.target,
                                    (dir > 0 ? SMC15_DIR.SMC15_LONG : SMC15_DIR.SMC15_SHORT));
                                double floor15 = (InpSMC15_RRMode == 2) ? InpMinRR : 1.0;
                                if (rr15 >= floor15 &&
                                    ((c.dir > 0 && g15.target < c.tp2_target) ||
                                     (c.dir < 0 && g15.target > c.tp2_target)))
                                {
                                    c.tp2_target = g15.target;
                                    c.rr = MqlMath.MathAbs(c.tp2_target - c.entry_ref) / risk15;
                                    if (InpSMC15_Verbose)
                                        _log.Print("ELS3 SMC15: " + S.sym + (c.dir > 0 ? " BUY" : " SELL") +
                                            " TP2 capped to liquidity pool " + MqlString.DoubleToString(g15.target, S.digits) +
                                            "  rr=" + MqlString.DoubleToString(c.rr, 2) +
                                            "  ifc=" + MqlString.DoubleToString(g15.ifcTarget, S.digits));
                                }
                            }
                        }

                        double thr = RequiredThreshold(arch, S);
                        c.tier = TierOf(c.score, thr);

                        if (c.tier == ENUM_TIER.TIER_NONE)
                        { g_st.rejections[(int)ENUM_REJECT.REJ_SCORE]++; AC_RejectCnt(S.selfIdx, (int)arch, ENUM_REJECT.REJ_SCORE); continue; }

                        AC_FnQual(S.selfIdx, (int)arch);
                        ENUM_REJECT rc = ValidateCandidate(S, c);
                        if (rc != ENUM_REJECT.REJ_NONE)
                        { g_st.rejections[(int)rc]++; AC_RejectCnt(S.selfIdx, (int)arch, rc); continue; }

                        // ---- v4.0 [C]: causal-chain dedup ----
                        // One market move = one primary setup per composition pass.
                        if (InpChainDedupEnable && c.chain_id > 0)
                        {
                            if (c.chain_id == passChainId && (int)passChainTier >= (int)c.tier && c.tier != ENUM_TIER.TIER_APLUS)
                            {
                                g_st.rejections[(int)ENUM_REJECT.REJ_DUPLICATE]++;
                                DiagLog(ElsConstants.DIAG_INFO, S.sym, ArchetypeToString(arch) +
                                    (dir > 0 ? " BUY" : " SELL") +
                                    " suppressed - same causal chain as this pass's primary");
                                continue;
                            }
                            passChainId = c.chain_id;
                            passChainTier = c.tier;
                        }

                        c.stage = (int)ENUM_CAND_STAGE.STAGE_ARMED;
                        ReplaceOrAddCandidate(S, c);
                        g_st.validated++;
                        AC_FnArmed(S.selfIdx, (int)arch);
                        TelemetryDetected(S, c, thr);
                        DiagLog(ElsConstants.DIAG_INFO, S.sym, ArchetypeToString(arch) +
                            (dir > 0 ? " BUY" : " SELL") +
                            " tier=" + TierToString(c.tier) +
                            " score=" + MqlString.DoubleToString(c.score, 1) +
                            " thr=" + MqlString.DoubleToString(thr, 1) +
                            " rr=" + MqlString.DoubleToString(c.rr, 2) +
                            " [" + c.note + "]");
                    }
            }
        }

    // ---- Engines/DisplacementEngine.cs ----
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

    // ---- Engines/EventStore.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- D3 globals (MQL5 g_*) ----
            private int g_drawDirty = 0;                     // MQL5:5385 4-bit dirty mask (DRAW_*)
            private string g_lastEventStr = "";              // MQL5:5365 freshest event across symbols
            private string g_lastEventSym = "";              // MQL5:5366
            private DateTime g_lastEventTime;                // MQL5:5367 init Unix0 in ModuleInitD3

            // MQL5:17835.
            private int AgeBars(DateTime t, DateTime now)
            {
                return (int)(((now.Ticks - t.Ticks)) / TimeSpan.TicksPerMinute);
            }

            // MQL5:17840.
            private void JournalEvent(SymCtx S, ENUM_EVENT_TYPE t, int dir, DateTime bar_time,
                int window_bars, double level, double strength, double aux)
            {
                MarketEvent e = new MarketEvent();
                e.type = t;
                e.dir = dir;
                e.time = bar_time;
                e.valid_until = bar_time.AddSeconds((double)window_bars * ElsConstants.SECONDS_PER_M1);
                e.level = level;
                e.strength = strength;
                e.aux = aux;
                e.active = true;

                // C1 fix (v3.10): the ring used to overwrite the head slot
                // unconditionally, so a busy symbol could evict still-active,
                // unexpired events (OB validity spans up to InpOBExpiryBars = 90
                // minutes). Now a dead slot (inactive or expired) is reused first,
                // scanning in ring order; only when EVERY slot holds a live event
                // is the one with the least remaining validity evicted - and every
                // forced eviction is counted for the dashboard.
                int victim = -1;
                for (int k = 0; k < ElsConstants.MAX_EVENTS; k++)
                {
                    int idx = (S.evHead + k) % ElsConstants.MAX_EVENTS;
                    if (!S.events[idx].active || S.events[idx].valid_until <= bar_time)
                    { victim = idx; break; }
                }
                if (victim < 0)
                {
                    victim = 0;
                    DateTime best = S.events[0].valid_until;
                    for (int k = 1; k < ElsConstants.MAX_EVENTS; k++)
                        if (S.events[k].valid_until < best)
                        { best = S.events[k].valid_until; victim = k; }
                    S.evictedEvents++;
                    DiagLog(ElsConstants.DIAG_WARN, S.sym, "event ring full of live events - evicted " +
                        EventToString(S.events[victim].type) + " (forced evictions: " +
                        MqlString.IntegerToString(S.evictedEvents) + ")");
                }
                S.events[victim] = e;
                g_drawDirty |= ElsConstants.DRAW_EVENTS;     // v3.14: viz flag (journal append)
                if (victim == S.evHead)
                    S.evHead = (S.evHead + 1) % ElsConstants.MAX_EVENTS;

                // dashboard feed: freshest journalled event (view layer only)
                S.lastEventStr = EventToString(t);
                S.lastEventTime = bar_time;
                g_lastEventStr = S.lastEventStr;
                g_lastEventSym = S.sym;
                g_lastEventTime = bar_time;
            }

            // MQL5:17895. MQL5 copies the event into &out; the C# port clones it
            // so the caller can never mutate the ring through the reference.
            private bool FindEvent(SymCtx S, ENUM_EVENT_TYPE t, int dir, DateTime now,
                int max_age_bars, out MarketEvent outEv)
            {
                outEv = null;
                bool found = false;
                for (int i = 0; i < ElsConstants.MAX_EVENTS; i++)
                {
                    if (!S.events[i].active) continue;
                    if (S.events[i].type != t || S.events[i].dir != dir) continue;
                    if (now > S.events[i].valid_until)
                    {
                        S.events[i].active = false;          // lazy expiry
                        continue;
                    }
                    if (max_age_bars >= 0 && AgeBars(S.events[i].time, now) > max_age_bars)
                        continue;
                    if (!found || S.events[i].time > outEv.time)
                    {
                        outEv = CloneEvent(S.events[i]);
                        found = true;
                    }
                }
                return found;
            }

            private MarketEvent CloneEvent(MarketEvent src)
            {
                MarketEvent c = new MarketEvent();
                c.type = src.type; c.dir = src.dir;
                c.time = src.time; c.valid_until = src.valid_until;
                c.level = src.level; c.strength = src.strength; c.aux = src.aux;
                c.active = src.active;
                return c;
            }

            // MQL5:17917. Price-based event invalidation (sweep reclaim etc.) -
            // runs every bar.
            private void InvalidateEventsByPrice(SymCtx S, int i)
            {
                DateTime now = S.m1[i].Time;
                for (int k = 0; k < ElsConstants.MAX_EVENTS; k++)
                {
                    if (!S.events[k].active) continue;
                    if (now > S.events[k].valid_until) { S.events[k].active = false; continue; }
                    if (S.events[k].type == ENUM_EVENT_TYPE.EV_SWEEP_BSL && S.m1[i].Close > S.events[k].level)
                        S.events[k].active = false;          // raid level reclaimed
                    if (S.events[k].type == ENUM_EVENT_TYPE.EV_SWEEP_SSL && S.m1[i].Close < S.events[k].level)
                        S.events[k].active = false;
                }
            }

            // MQL5:30901.
            private string EventToString(ENUM_EVENT_TYPE t)
            {
                switch (t)
                {
                    case ENUM_EVENT_TYPE.EV_SWEEP_BSL: return "BSL SWEEP";
                    case ENUM_EVENT_TYPE.EV_SWEEP_SSL: return "SSL SWEEP";
                    case ENUM_EVENT_TYPE.EV_DISP_UP: return "DISP UP";
                    case ENUM_EVENT_TYPE.EV_DISP_DN: return "DISP DOWN";
                    case ENUM_EVENT_TYPE.EV_BOS_UP: return "BOS UP";
                    case ENUM_EVENT_TYPE.EV_BOS_DN: return "BOS DOWN";
                    case ENUM_EVENT_TYPE.EV_CHOCH_UP: return "CHoCH UP";
                    case ENUM_EVENT_TYPE.EV_CHOCH_DN: return "CHoCH DOWN";
                    case ENUM_EVENT_TYPE.EV_FVG_UP_CREATED: return "FVG+ MADE";
                    case ENUM_EVENT_TYPE.EV_FVG_UP_RETEST: return "FVG+ RETEST";
                    case ENUM_EVENT_TYPE.EV_FVG_DN_CREATED: return "FVG- MADE";
                    case ENUM_EVENT_TYPE.EV_FVG_DN_RETEST: return "FVG- RETEST";
                    case ENUM_EVENT_TYPE.EV_OB_UP_CREATED: return "OB+ MADE";
                    case ENUM_EVENT_TYPE.EV_OB_UP_RETEST: return "OB+ RETEST";
                    case ENUM_EVENT_TYPE.EV_OB_DN_CREATED: return "OB- MADE";
                    case ENUM_EVENT_TYPE.EV_OB_DN_RETEST: return "OB- RETEST";
                    case ENUM_EVENT_TYPE.EV_SESS_CORE_OPEN: return "KZ OPEN";
                }
                return "NONE";
            }
        }

    // ---- Engines/FormatUtils.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:5463.
            private string Dtm(DateTime t)
            {
                return MqlTime.TimeToString(t, MqlTimeFmt.TIME_DATE | MqlTimeFmt.TIME_MINUTES | MqlTimeFmt.TIME_SECONDS);
            }

            // MQL5:5468.
            private string PriceToStr(SymCtx S, double p)
            {
                return MqlString.DoubleToString(p, S.digits);
            }
        }

    // ---- Engines/IndicatorEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- D3b globals (MQL5 g_*) ----
            private string g_rsBenchmark = "";   // MQL5:4968 relative-strength leader benchmark (set by InitSymCtx)

            // MQL5:18874. Local ATR over the leased M1 series.
            private double LocalATR(SymCtx S, int i, int per)
            {
                int n = S.m1.Count;
                int p = (int)MqlMath.MathMax(2, per);
                if (i < 1 || i + p >= n) return 0.0;
                double s = 0.0;
                for (int k = i; k < i + p; k++)
                {
                    double pc = S.m1[k + 1].Close;
                    double tr = MqlMath.MathMax(S.m1[k].High - S.m1[k].Low,
                        MqlMath.MathMax(MqlMath.MathAbs(S.m1[k].High - pc), MqlMath.MathAbs(S.m1[k].Low - pc)));
                    s += tr;
                }
                return s / (double)p;
            }

            // TF close helper for the MTF engines (CopyClose(S.sym,tf,start_pos=1,count)).
            private List<double> TfCloses(SymCtx S, ENUM_TIMEFRAMES tf, int start_pos, int count)
            {
                List<MqlRates> src;
                if (tf == ENUM_TIMEFRAMES.PERIOD_M5) src = S.m5;
                else if (tf == ENUM_TIMEFRAMES.PERIOD_M15) src = S.m15;
                else if (tf == ENUM_TIMEFRAMES.PERIOD_H1) src = S.h1;
                else if (tf == ENUM_TIMEFRAMES.PERIOD_H4) src = S.h4;
                else if (tf == ENUM_TIMEFRAMES.PERIOD_D1) src = S.d1;
                else src = S.m1;
                List<double> c = new List<double>();
                int n = src.Count;
                for (int k = start_pos; k < start_pos + count && k < n; k++)
                    c.Add(src[k].Close);
                return c;
            }

            // MQL5:17577. ATR percentile rank over the symbol's own 200-bar history.
            private void UpdateATRPercentile(SymCtx S)
            {
                S.atrPctValid = false;
                int n = S.m1.Count;
                int per = (int)MqlMath.MathMax(2, InpATRPeriod);
                if (n < ElsConstants.PCT_RANK_LOOKBACK + per + 3) return;

                double cur = LocalATR(S, 1, per);        // newest closed bar
                if (cur <= 0.0) return;

                int cnt = 0, below = 0;
                for (int i = 1; i <= ElsConstants.PCT_RANK_LOOKBACK && i + per + 1 < n; i++)
                {
                    double a = LocalATR(S, i, per);
                    if (a <= 0.0) continue;
                    cnt++;
                    if (a < cur) below++;
                }
                if (cnt < ElsConstants.PCT_RANK_LOOKBACK / 2) return;  // insufficient history: fail-safe off

                S.atrPct = (int)MqlMath.MathRound(100.0 * below / (double)cnt);
                S.atrPctValid = true;
            }

            // MQL5:17605. Bollinger Band Width at bar i (20-period, 2-sigma bands):
            // (upper-lower)/middle == 4*sigma/SMA. Scale-free by construction, so a
            // "compressed" XAUUSD and a "compressed" NAS100 are directly comparable
            // in percentile space.
            private double BBWAt(SymCtx S, int i, int per)
            {
                int n = S.m1.Count;
                if (i < 1 || i + per >= n) return 0.0;
                double s = 0.0;
                for (int k = i; k < i + per; k++) s += S.m1[k].Close;
                double mean = s / (double)per;
                if (mean <= 0.0) return 0.0;
                double v = 0.0;
                for (int k = i; k < i + per; k++)
                {
                    double d = S.m1[k].Close - mean;
                    v += d * d;
                }
                double sd = MqlMath.MathSqrt(v / (double)per);
                return 4.0 * sd / mean;
            }

            // MQL5:17623.
            private void UpdateBBWPercentile(SymCtx S)
            {
                S.bbwPctValid = false;
                int n = S.m1.Count;
                int per = 20;
                if (n < ElsConstants.PCT_RANK_LOOKBACK + per + 2) return;

                double cur = BBWAt(S, 1, per);
                if (cur <= 0.0) return;

                int cnt = 0, below = 0;
                for (int i = 1; i <= ElsConstants.PCT_RANK_LOOKBACK && i + per < n; i++)
                {
                    double b = BBWAt(S, i, per);
                    if (b <= 0.0) continue;
                    cnt++;
                    if (b < cur) below++;
                }
                if (cnt < ElsConstants.PCT_RANK_LOOKBACK / 2) return;  // fail-safe off

                S.bbwNow = cur;
                S.bbwPct = (int)MqlMath.MathRound(100.0 * below / (double)cnt);
                S.bbwPctValid = true;
            }

            // MQL5:17646. H4 ATR percentile: the slow-timeframe volatility regime.
            // Below the 20th pctile M1 signals are amplified noise (only reversals
            // run); above the 80th, mean reversion dies (reversals pause).
            private void UpdateH4ATRPercentile(SymCtx S)
            {
                S.h4AtrPctValid = false;
                int n = S.h4.Count;
                int per = (int)MqlMath.MathMax(2, InpATRPeriod);
                if (n < ElsConstants.PCT_RANK_LOOKBACK + per + 2) return;

                double cur = H4AtrAt(S, 1, per);             // newest CLOSED H4 bar
                if (cur <= 0.0) return;
                int below = 0;
                for (int i = 2; i <= ElsConstants.PCT_RANK_LOOKBACK && i + per < n; i++)
                {
                    double a = H4AtrAt(S, i, per);
                    if (a <= 0.0) continue;
                    if (a < cur) below++;
                }
                S.h4AtrPct = (int)MqlMath.MathRound(100.0 * below / (double)(ElsConstants.PCT_RANK_LOOKBACK - 1));
                S.h4AtrPctValid = true;
            }

            // ATR cell on the H4 series (MQL5 iATR(max(2,InpATRPeriod)) semantics
            // applied to the leased H4 series; SR-030).
            private double H4AtrAt(SymCtx S, int i, int per)
            {
                int n = S.h4.Count;
                if (i < 1 || i + per >= n) return 0.0;
                double tr = 0.0;
                for (int k = i; k < i + per; k++)
                {
                    double hi = S.h4[k].High;
                    double lo = S.h4[k].Low;
                    double pc = S.h4[k + 1].Close;
                    tr += MqlMath.MathMax(hi - lo, MqlMath.MathMax(MqlMath.MathAbs(hi - pc), MqlMath.MathAbs(lo - pc)));
                }
                return tr / (double)per;
            }

            // MQL5:17666. Relative strength vs the SPX500 benchmark (index symbols
            // only): ratio of 20-bar returns. > RS_LEAD_UP = this index is leading
            // the complex (boost BUY breakouts); < RS_LEAD_DN = lagging (boost SELL).
            private void UpdateRelativeStrength(SymCtx S)
            {
                S.rsValid = false;
                if (S.cls != ENUM_SYM_CLASS.SYM_INDEX) return;   // FX/metals/energy: not applicable
                if (MqlString.StringLen(g_rsBenchmark) == 0) return;
                if (g_rsBenchmark == S.sym) { S.rsRatio = 1.0; return; }   // benchmark itself

                int n = S.m1.Count;
                if (n < ElsConstants.RS_LOOKBACK_BARS + 2) return;
                double c0 = S.m1[1].Close;
                double c1 = S.m1[ElsConstants.RS_LOOKBACK_BARS + 1].Close;
                if (c0 <= 0.0 || c1 <= 0.0) return;

                SymCtx B = FindCtxBySymbol(g_rsBenchmark);
                if (B == null || B.m1 == null || B.m1.Count < ElsConstants.RS_LOOKBACK_BARS + 2) return;
                double b0 = B.m1[1].Close;
                double b1 = B.m1[ElsConstants.RS_LOOKBACK_BARS + 1].Close;
                if (b0 <= 0.0 || b1 <= 0.0) return;       // benchmark feed not ready: fail-safe

                double r_sym = c0 / c1 - 1.0;
                double r_ben = b0 / b1 - 1.0;
                if (MqlMath.MathAbs(r_ben) < 1e-9) return;        // degenerate benchmark window

                S.rsRatio = r_sym / r_ben;
                S.rsValid = true;
            }

            // MQL5:17695. One dynamic-indicator refresh per closed-M1-bar batch
            // (live or backfill). Percentiles and RS read the S.m1 series
            // directly, H4 reads its own series. Cost is bounded and paid once
            // per minute per symbol.
            partial void UpdateDynamicIndicators(SymCtx S)
            {
                UpdateATRPercentile(S);
                UpdateBBWPercentile(S);
                UpdateH4ATRPercentile(S);
                UpdateRelativeStrength(S);
            }

            // MQL5:17712. RSI value at the bar holding time t (closed bars only).
            // 0.0 = no data.
            private double RsiAtShift(SymCtx S, DateTime t)
            {
                int shift = IBarShift(S, t, false);
                if (shift < 1) return 0.0;
                return RsiOnS1(S, shift);
            }

            // MQL5:17728. RSI divergence between the two newest CONFIRMED swings of
            // a side. This is NOT an oscillator signal: it only fires on structural
            // swings the fractal engine has already confirmed, and only modulates
            // the score of reversal archetypes inside a freshness window. Bullish:
            // price LL + RSI higher low. Bearish: price HH + RSI lower high.
            private void UpdateRsiDivergence(SymCtx S, bool is_high)
            {
                int count = is_high ? S.shCount : S.slCount;
                if (count < 2) return;

                double p_new = is_high ? S.sh[0].price : S.sl2[0].price;
                double p_old = is_high ? S.sh[1].price : S.sl2[1].price;
                DateTime t_new = is_high ? S.sh[0].time : S.sl2[0].time;
                DateTime t_old = is_high ? S.sh[1].time : S.sl2[1].time;

                double r_new = RsiAtShift(S, t_new);
                double r_old = RsiAtShift(S, t_old);
                if (r_new <= 0.0 || r_old <= 0.0) return; // fail-safe: no RSI data

                if (is_high)
                {
                    if (p_new > p_old && r_new < r_old)    // HH price, LH RSI: bearish
                    { S.divBear = true; S.divBearTime = t_new; }
                    else
                        S.divBear = false;                  // newest pair no longer diverges
                }
                else
                {
                    if (p_new < p_old && r_new > r_old)    // LL price, HL RSI: bullish
                    { S.divBull = true; S.divBullTime = t_new; }
                    else
                        S.divBull = false;                  // newest pair no longer diverges
                }
            }

            // MQL5:17760. VWAP 2-sigma counter-direction overextension test
            // (trigger-time veto). A long deeper than 2-sigma BELOW the
            // daily/session VWAP - or a short 2-sigma ABOVE it - is chasing an
            // extended move against the magnet.
            private bool VwapOverextended(SymCtx S, int dir, double price)
            {
                if (S.vwapDayValid && S.vwapDaySigma > 0.0)
                {
                    double z = (price - S.vwapDay) / S.vwapDaySigma;
                    if (dir > 0 && z <= -ElsConstants.VWAP_SIGMA_VETO) return true;
                    if (dir < 0 && z >= ElsConstants.VWAP_SIGMA_VETO) return true;
                }
                if (S.vwapSessValid && S.vwapSessSigma > 0.0)
                {
                    double zs = (price - S.vwapSess) / S.vwapSessSigma;
                    if (dir > 0 && zs <= -ElsConstants.VWAP_SIGMA_VETO) return true;
                    if (dir < 0 && zs >= ElsConstants.VWAP_SIGMA_VETO) return true;
                }
                return false;
            }

            // ---- RSI rolling-cache rows (SR-031: Wilder smoothing seeded from
            // the SMA of the first 14 deltas - identical values to MQL5 iRSI on
            // the same closes. The cache is anchored to m1[1].Time: the M1 series
            // is rebuilt wholesale on every new bar (CopyBarsNewestFirst), so any
            // anchor mismatch invalidates every row.)
            private void RsiCacheSync(SymCtx S)
            {
                int n = S.m1.Count;
                if (S.rsiU == null || S.rsiD == null || S.rsiU.Length != n || S.rsiD.Length != n ||
                    n < 2 || S.m1[1].Time != S.rsiAnchor)
                {
                    S.rsiU = new double[n];
                    S.rsiD = new double[n];
                    for (int k = 0; k < n; k++) { S.rsiU[k] = -1.0; S.rsiD[k] = -1.0; }
                    S.rsiAnchor = (n >= 2) ? S.m1[1].Time : DateTime.MinValue;
                }
            }

            private double RsiAvgGain(SymCtx S, int k)
            {
                RsiCacheSync(S);
                int n = S.m1.Count;
                int per = ElsConstants.RSI_PERIOD;
                if (k < 1 || k + per >= n) return -1.0;
                if (S.rsiU[k] >= 0.0) return S.rsiU[k];
                // fill oldest -> newest (Wilder recursion runs toward the newest
                // bar, i.e. decreasing k); the oldest computable row seeds the SMA
                int seed = n - per - 1;
                double g = 0.0, l = 0.0;
                for (int j = seed; j < seed + per; j++)
                {
                    double d = S.m1[j].Close - S.m1[j + 1].Close;
                    if (d > 0.0) g += d; else l -= d;
                }
                S.rsiU[seed] = g / (double)per;
                S.rsiD[seed] = l / (double)per;
                for (int j = seed - 1; j >= k; j--)
                {
                    if (S.rsiU[j] >= 0.0) continue;   // already filled: same values
                    double d = S.m1[j].Close - S.m1[j + 1].Close;
                    double gg = (d > 0.0) ? d : 0.0;
                    double ll = (d < 0.0) ? -d : 0.0;
                    S.rsiU[j] = (S.rsiU[j + 1] * (per - 1) + gg) / (double)per;
                    S.rsiD[j] = (S.rsiD[j + 1] * (per - 1) + ll) / (double)per;
                }
                return S.rsiU[k];
            }

            private double RsiAvgLoss(SymCtx S, int k)
            {
                if (S.rsiD != null && k >= 0 && k < S.rsiD.Length && S.rsiD[k] >= 0.0) return S.rsiD[k];
                if (RsiAvgGain(S, k) < 0.0) return -1.0;
                return S.rsiD[k];
            }

            private double RsiOnS1(SymCtx S, int k)
            {
                double u = RsiAvgGain(S, k);
                if (u < 0.0) return 0.0;
                double d = S.rsiD[k];
                double tot = u + d;
                if (tot <= 0.0) return 50.0;
                return 100.0 * u / tot;
            }
        }

    // ---- Engines/LiquidityEngine.cs ----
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

    // ---- Engines/NewsEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- D3b globals (MQL5 g_*) ----
            private NewsEvent[] g_news = new NewsEvent[ElsConstants.MAX_NEWS];   // MQL5:5311 blackout events from CSV
            private int g_newsCount = 0;   // MQL5:5312
            private bool g_newsWarned = false;   // MQL5:5313 missing-file warning latched
            private DateTime g_newsLoadedDay = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);   // MQL5:5314 day key of last load

            // MQL5:28015.
            private void AddNewsEvent(string d, string t, string m)
            {
                if (MqlString.StringLen(d) == 0 || MqlString.StringLen(t) == 0) return;
                DateTime ev = MqlString.StringToTime(d + " " + t);
                if (ev <= Unix0) return;
                if (g_newsCount >= ElsConstants.MAX_NEWS) return;
                int mins = (int)MqlString.StringToDouble(m);
                if (g_news[g_newsCount] == null) g_news[g_newsCount] = new NewsEvent();
                g_news[g_newsCount].time = ev;
                g_news[g_newsCount].block_min = (mins > 0) ? mins : 0;
                g_newsCount++;
            }

            // MQL5:28027.
            private void NewsRefresh(bool force)
            {
                if (InpNewsMode == ENUM_NEWS_MODE.NEWS_OFF) return;
                DateTime day = DayKeyOf(TimeCurrent());
                if (!force && day == g_newsLoadedDay) return;
                g_newsLoadedDay = day;
                g_newsCount = 0;

                string path = ResolveNewsPath(InpNewsFile);
                if (!File.Exists(path))
                {
                    if (!g_newsWarned)
                    {
                        g_newsWarned = true;
                        DiagLog(ElsConstants.DIAG_WARN, "-", "news calendar '" + InpNewsFile +
                            "' not found - filter INACTIVE (entries NOT blocked). " +
                            "Place the file at '" + path + "' to activate it.");
                        _log.Print("ELS3 NEWS: calendar file '" + InpNewsFile +
                            "' not found - news filter INACTIVE (entries NOT blocked). " +
                            "Place the file at '" + path + "' to activate it.");
                    }
                    return;
                }

                string[] lines;
                try
                {
                    lines = File.ReadAllLines(path);
                }
                catch (Exception ex)
                {
                    DiagLog(ElsConstants.DIAG_ERR, "-", "news FileOpen failed, error=" + ex.Message);
                    _log.Print("ELS3 NEWS: FileOpen failed, error=" + ex.Message);
                    return;
                }

                // NEW-Q fix: consume the first line's ALL fields explicitly
                int li = 0;
                if (li < lines.Length)
                {
                    string[] f = lines[li].Split(';');
                    string f1 = (f.Length > 0) ? f[0].Trim() : "";
                    bool is_header = (f1.Contains("date") || f1.Contains("DATE") || f1.Contains("Date"));
                    li++;
                    if (!is_header)
                    {
                        string f2 = (f.Length > 1) ? f[1].Trim() : "";
                        string f3 = (f.Length > 2) ? f[2].Trim() : "";
                        AddNewsEvent(f1, f2, f3);
                    }
                }

                while (li < lines.Length && g_newsCount < ElsConstants.MAX_NEWS)
                {
                    string[] f = lines[li].Split(';');
                    li++;
                    string d = (f.Length > 0) ? f[0].Trim() : "";
                    string t = (f.Length > 1) ? f[1].Trim() : "";
                    string m = (f.Length > 2) ? f[2].Trim() : "";
                    if (MqlString.StringLen(d) == 0 && MqlString.StringLen(t) == 0 && MqlString.StringLen(m) == 0) break;
                    AddNewsEvent(d, t, m);
                }
                DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.IntegerToString(g_newsCount) + " news event(s) loaded from " +
                    InpNewsFile);
                _log.Print("ELS3 NEWS: loaded " + g_newsCount + " event(s) from " + InpNewsFile);
            }

            // MQL5:28091.
            private bool NewsBlocked()
            {
                if (InpNewsMode == ENUM_NEWS_MODE.NEWS_OFF || g_newsCount == 0) return false;
                DateTime now = TimeCurrent();
                for (int i = 0; i < g_newsCount; i++)
                {
                    int pre = (g_news[i].block_min > 0) ? g_news[i].block_min : InpNewsBlockBefore;
                    if (now >= g_news[i].time.AddSeconds(-(double)pre * 60.0) &&
                        now <= g_news[i].time.AddSeconds((double)InpNewsBlockAfter * 60.0))
                        return true;
                }
                // explicit strict mode only: spread-spike proxy blackout on the
                // chart symbol (portfolio-wide proxy would over-block)
                if (InpNewsMode == ENUM_NEWS_MODE.NEWS_STRICT && g_chartCtxIdx >= 0 &&
                    g_ctx[g_chartCtxIdx].spreadSpike) return true;
                return false;
            }

            // SR-032: news calendar path resolution (see header).
            private string ResolveNewsPath(string f)
            {
                if (MqlString.StringLen(f) == 0) return f;
                try
                {
                    if (Path.IsPathRooted(f)) return f;
                    string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    if (MqlString.StringLen(docs) > 0) return Path.Combine(docs, f);
                }
                catch (Exception) { }
                return f;
            }
        }

    // ---- Engines/PassEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // Seams: implemented by their owning drops (calls compile away until then).
            partial void V88LazyHourBooks();
            partial void SnapshotAccountState();
            partial void DecayConsecLossStreak();
            partial void FVGRTick();
            partial void CEG_Housekeeping();
            partial void CheckDailyDrawdown();
            partial void ReconcilePositions();
            partial void RefreshPortfolioSnapshot();
            partial void UpdateOperatingMode();
            partial void EE_OnPass(int si, SymCtx S);
            partial void AC_OnPass(int si, SymCtx S);
            partial void FP_OnPass(int si, SymCtx S);
            partial void VP_OnPass(int si, SymCtx S);
            partial void V501_OodFoldBar(int si, SymCtx S);
            partial void DetectAllCandidates(SymCtx S);
            partial void ManagePositions(int si);
            partial void EvaluateCandidateTriggers(int si);
            partial void HandleDailyReset();   // D8: equity-day rollover

            // MQL5:28524. v3.11 flip watch: logs on state CHANGE only.
            private void DiagDataWatch(SymCtx S, bool wasOK)
            {
                if (!InpDiagEnabled) return;
                if (wasOK && !S.dataOK)
                    DiagLog(ElsConstants.DIAG_WARN, S.sym, "data feed failed: " + S.lastDiag);
                else if (!wasOK && S.dataOK && S.lastDiag != "")
                    DiagLog(ElsConstants.DIAG_SYS, S.sym, "data feed recovered (was: " + S.lastDiag + ")");
            }

            // MQL5:15642. Symbols whose feed is not ready yet (backfill not run)
            // stay warmupDone=false and are warmed automatically by the first
            // successful timer pass - self-healing.
            private void WarmupAll()
            {
                for (int i = 0; i < g_symCount; i++)
                {
                    if (!g_ctx[i].enabled) continue;
                    if (!UpdateMarketData(g_ctx[i])) continue;
                    if (g_ctx[i].m1.Count < 30) continue;
                    BackfillHistory(g_ctx[i]);
                    UpdateHTF(g_ctx[i]);
                }
            }

            // MQL5:15813.
            private void PortfolioPass()
            {
                // v4.88 [P4]: lazy hour-book re-derivation - satellite symbols may
                // not be synchronized when OnInit runs; bounded retries (10) at
                // 60 s spacing fill the gaps without re-journaling finished books.
                V88LazyHourBooks();   // seam (D8): g_v88HourRetry/Syms/LastT + V88DeriveHourBooks
                SnapshotAccountState();   // seam (D5): g_equity/g_balance/g_freeMargin

                HandleDailyReset();
                // v4.58 [R2]: consecutive-loss evidence decays with time (see MQL5
                // comment at :15829 - the full rationale rides the D8 owner).
                DecayConsecLossStreak();   // seam (D8)
                UpdateSessionInfo();               // global quality + per-symbol KZ events
                FVGRTick();                        // v4.56 [P2.1]: resolve FVG_RETEST shadow entries
                CEG_Housekeeping();                // v4.90 [CEG]: shadow resolution, decay, state re-evaluation
                CheckDailyDrawdown();
                ReconcilePositions();
                RefreshPortfolioSnapshot();         // v3.16 [F6]: O(1) exposure cache for preflight
                if (InpOpModeEnable) UpdateOperatingMode();   // v4.0: adaptive posture (1 Hz, O(ring))
            }

            // MQL5:15859. One complete engine pass for a single symbol context.
            // allow_entries is false for managed-only contexts (open position on
            // a symbol that is no longer scanned): engines + management continue,
            // entries never do.
            private void SymPass(int si, bool allow_entries)
            {
                if (si < 0 || si >= g_symCount) return;
                if (!g_ctx[si].enabled) return;
                SMC15_Update(g_ctx[si].sym);   // D4a (MQL5:15781 hook 3: doctrine refresh, self-throttled)

                bool wasOK = g_ctx[si].dataOK;                 // v3.11: flip watch
                bool dataOK = UpdateMarketData(g_ctx[si]);
                DiagDataWatch(g_ctx[si], wasOK);                 // logs on state CHANGE only
                bool fresh = (g_ctx[si].staleSec >= 0 && g_ctx[si].staleSec < ElsConstants.STALE_TICK_SEC);

                if (dataOK && fresh)
                {
                    UpdateSpreadState(g_ctx[si]);

                    EE_OnPass(si, g_ctx[si]);   // v4.40 [EE hook 3]: tape push + fired/blocked sweep + shadow step + decay/save
                    AC_OnPass(si, g_ctx[si]);   // v4.44 [AC hook 3]: MAE/MFE tracking + periodic jobs (edge decay/save, readiness)
                    FP_OnPass(si, g_ctx[si]);   // v4.91 [FP hook 3]: footprint tick pull + bar finalize + signal eval (sensor-only)
                    VP_OnPass(si, g_ctx[si]);   // v4.97 [VP hook 4]: session profile fold guard + chart viz signature

                    // closed-bar engine pass (K1 fix: never the forming bar)
                    if (g_ctx[si].newM1)
                    {
                        if (!g_ctx[si].warmupDone)
                            BackfillHistory(g_ctx[si]);
                        else
                            RunM1CloseEngines(g_ctx[si]);
                        // v5.01 [AMS-2]: fold every closed M1 bar into the symbol's own
                        // OOD envelope (measurement only - the verdict is read at entry)
                        if (g_ctx[si].warmupDone)
                            V501_OodFoldBar(si, g_ctx[si]);
                        if (g_ctx[si].m1.Count > 0)
                            g_ctx[si].lastM1Bar = g_ctx[si].m1[0].Time;
                    }

                    // HTF bias refresh on M15 close (correct chronology: K6 fix)
                    if (g_ctx[si].newM15 || !g_ctx[si].htfFresh)
                    {
                        UpdateHTF(g_ctx[si]);
                        if (g_ctx[si].m15.Count > 0)
                            g_ctx[si].lastM15Bar = g_ctx[si].m15[0].Time;
                    }

                    // setup detection on closed bars only (scanned symbols only)
                    if (allow_entries && g_ctx[si].newM1 && g_ctx[si].warmupDone)
                        DetectAllCandidates(g_ctx[si]);
                }

                // trade management ALWAYS runs - exits are never frozen, even
                // during a temporary rates-feed hiccup (section 39)
                ManagePositions(si);

                if (dataOK && fresh && allow_entries)
                    EvaluateCandidateTriggers(si);
            }
        }

    // ---- Engines/QualityEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:19649. v4.30 [P1-D]: UNIFIED multi-timeframe alignment score
            // (0..1). The SAME weighted H4/H1/M15/M5/M1 vote object the MTF engine
            // maintains. 0.5 = neutral; the vote sign resolves vs the direction.
            private double MTFAlignmentScore(SymCtx S, int dir)
            {
                if (!InpMTFEnable)
                    return ((int)S.htfBias == dir) ? 1.0 : (((int)S.htfBias == (int)ENUM_HTF_BIAS.HTF_NEUTRAL) ? 0.5 : 0.0);
                double wsum = 0.0, bsum = 0.0;
                if (S.biasH4Valid) { wsum += InpBiasH4Weight; bsum += InpBiasH4Weight * (double)((int)S.biasH4 * dir); }
                if (S.biasH1Valid) { wsum += InpBiasH1Weight; bsum += InpBiasH1Weight * (double)((int)S.biasH1 * dir); }
                if (S.htfFresh) { wsum += InpBiasM15Weight; bsum += InpBiasM15Weight * (double)((int)S.htfBias * dir); }
                if (S.biasM5Valid) { wsum += InpBiasM5Weight; bsum += InpBiasM5Weight * (double)((int)S.biasM5 * dir); }
                if ((int)S.structState != (int)ENUM_STRUCT_DIR.STRUCT_NEUTRAL)
                { wsum += InpBiasM1Weight; bsum += InpBiasM1Weight * (double)((int)S.structState * dir); }
                if (wsum <= 0.0) return 0.5;
                return MqlMath.Clamp(0.5 + 0.5 * (bsum / wsum), 0.0, 1.0);
            }

            // MQL5:19671. v4.30 [P1-E]: TRUE approach velocity in ATR per bar.
            private double ZoneApproachVelocity(SymCtx S, ZoneObject z, int dir)
            {
                double atr = CandATR(S);
                if (atr <= 0.0) return 0.0;
                int n = S.m1.Count;
                DateTime rtT = ActiveRetestTime(z);
                if (rtT <= Unix0) return 0.0;
                int rb = IBarShift(S, rtT, false);
                if (rb < 1) rb = 1;
                int w = MqlMath.MathMax(3, InpZoneVelWinBars);
                int from = MqlMath.MathMin(n - 1, rb + w);
                if (from <= rb) return 0.0;
                double hi = S.m1[rb].High, lo = S.m1[rb].Low;
                for (int k = rb; k <= from; k++)
                {
                    if (S.m1[k].High > hi) hi = S.m1[k].High;
                    if (S.m1[k].Low < lo) lo = S.m1[k].Low;
                }
                double travel = (dir > 0) ? (hi - S.m1[rb].Low) : (S.m1[rb].High - lo);
                if (travel <= 0.0) return 0.0;
                return travel / ((double)(from - rb + 1) * atr);
            }

            // MQL5:19697. Premium/discount position of the zone inside the ACTIVE
            // swing range (discount demand for BUYs, premium supply for SELLs).
            private double ZonePremiumDiscount(SymCtx S, ZoneObject z, int dir)
            {
                if (!S.lastSHvalid || !S.lastSLvalid) return 0.5;
                double hi = S.lastSHprice, lo = S.lastSLprice;
                if (hi <= lo) return 0.5;
                double mid = 0.5 * (z.z_low + z.z_high);
                double loc = MqlMath.Clamp((mid - lo) / (hi - lo), 0.0, 1.0);
                return (dir > 0) ? MqlMath.Clamp(1.0 - loc, 0.0, 1.0) : MqlMath.Clamp(loc, 0.0, 1.0);
            }

            // MQL5:19709. Originating liquidity pool quality: the zone's OWN causal
            // chain zone -> displacement -> sweep -> pool (explicit registry ids).
            private double ZoneOriginPoolQuality(SymCtx S, ZoneObject z)
            {
                if (z.origin_disp_id == 0 || !InpLiqRegistryOn) return 0.5;
                ulong swId = 0;
                for (int dk = 0; dk < S.dispCount; dk++)
                    if (S.disps[dk].active && S.disps[dk].disp_id == z.origin_disp_id)
                    { swId = S.disps[dk].assoc_sweep_id; break; }
                if (swId == 0) return 0.5;
                ulong pid = 0;
                for (int mk = 0; mk < S.swTrackCount; mk++)
                    if ((ulong)S.swTrack[mk].id == swId) { pid = S.swTrack[mk].pool_id; break; }
                if (pid == 0) return 0.5;
                for (int pk = 0; pk < S.liqCount; pk++)
                    if (S.liq[pk].active && S.liq[pk].pool_id == pid)
                        return MqlMath.Clamp(S.liq[pk].liquidity_score / 100.0, 0.0, 1.0);
                return 0.5;
            }

            // MQL5:19729. Structure-break quality associated with the zone's origin
            // leg, graded on the registry's own classification scale.
            private double ZoneBreakQuality(SymCtx S, ZoneObject z, int dir)
            {
                for (int bk = 0; bk < S.sbreakCount; bk++)
                {
                    if (!S.sbreak[bk].active || S.sbreak[bk].dir != dir) continue;
                    long dsec = (long)(S.sbreak[bk].time - z.created).TotalSeconds;
                    if (dsec < -3 * (long)ElsConstants.SECONDS_PER_M1 || dsec > 8 * (long)ElsConstants.SECONDS_PER_M1) continue;
                    switch (S.sbreak[bk].quality)
                    {
                        case ENUM_BREAK_QUALITY.BREAK_STRONG_BOS: return 0.80;
                        case ENUM_BREAK_QUALITY.BREAK_CONFIRMED_CHOCH: return 0.90;
                        case ENUM_BREAK_QUALITY.BREAK_POTENTIAL_CHOCH: return 0.65;
                        case ENUM_BREAK_QUALITY.BREAK_VALID_BOS: return 0.55;
                        case ENUM_BREAK_QUALITY.BREAK_WEAK_BOS: return 0.25;
                        default: return 0.10;
                    }
                }
                return 0.5;
            }

            // MQL5:19752. Target-liquidity quality: the nearest live registry pool
            // on the zone's trade side beyond the zone (post-raid pools excluded).
            private double ZoneTargetLiqQuality(SymCtx S, ZoneObject z, int dir)
            {
                if (!InpLiqRegistryOn) return 0.5;
                double bestP = 0.0, bestQ = 0.0;
                bool has = false;
                for (int pk = 0; pk < S.liqCount; pk++)
                {
                    if (!S.liq[pk].active) continue;
                    if ((int)S.liq[pk].state >= (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED) continue;
                    double p = S.liq[pk].price;
                    bool ahead = (dir > 0) ? (p > z.z_high) : (p < z.z_low);
                    if (!ahead) continue;
                    if (!has || (dir > 0 ? (p < bestP) : (p > bestP)))
                    {
                        bestP = p;
                        bestQ = MqlMath.Clamp(S.liq[pk].liquidity_score / 100.0, 0.0, 1.0);
                        has = true;
                    }
                }
                return has ? bestQ : 0.4;
            }

            // MQL5:19778. Learned base rate of the archetype (pooled population).
            private double ArchBaseRate(ENUM_ARCHETYPE arch)
            {
                int a = (int)arch;
                if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return 0.5;
                int n = g_arch[a].trades;
                if (n < 24) return 0.5;
                return MqlMath.Clamp((double)g_arch[a].wins / (double)n, 0.0, 1.0);
            }

            // MQL5:19793. v3.18 [A1] + v4.30 [#5]: FVG quality engine, FULLY
            // INTEGRATED. Weights sum 1.00 (see MQL5 header).
            private double FVGQualityScore(SymCtx S, ZoneObject z, int dir, double reactScore = -1.0)
            {
                double atr = CandATR(S);
                if (atr <= 0.0) return 0.5;
                int n = S.m1.Count;
                int sc = IBarShift(S, z.created, false);
                if (sc < 1 || sc + 4 >= n) return 0.5;

                double q = 0.0;

                // 1) ORIGIN DISPLACEMENT EVENT (registry composite via explicit edge)
                bool haveDisp = false;
                if (z.origin_disp_id > 0)
                    for (int dk = 0; dk < S.dispCount; dk++)
                        if (S.disps[dk].active && S.disps[dk].disp_id == z.origin_disp_id)
                        {
                            q += 0.22 * MqlMath.Clamp(S.disps[dk].composite_score / 100.0, 0.0, 1.0);
                            haveDisp = true;
                            break;
                        }
                if (!haveDisp)
                {
                    double maxBody = 0.0;
                    for (int k = sc; k <= sc + 3 && k < n; k++)
                    {
                        double b = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
                        if (b > maxBody) maxBody = b;
                    }
                    double impScore = MqlMath.Clamp((maxBody / atr - InpFVGMinImpulseATR) / (2.0 * InpFVGMinImpulseATR), 0.0, 1.0);
                    q += 0.14 * impScore;
                }

                // 2) freshness
                int age = AgeBars(z.created, TimeCurrent());
                double ageScore = 1.0 - MqlMath.Clamp((double)age / (double)MqlMath.MathMax(1, InpFVGMaxAgeBars), 0.0, 1.0);
                q += 0.13 * ageScore;

                // 3) UNIFIED MTF alignment
                q += 0.15 * MTFAlignmentScore(S, dir);

                // 4) volume at creation vs the running average
                if (S.volAvg > 0.5)
                {
                    double volRatio = (double)S.m1[sc].TickVolume / S.volAvg;
                    q += 0.05 * MqlMath.Clamp(volRatio - 1.0, 0.0, 1.0);
                }

                // 5) OB overlap
                for (int k = 0; k < S.zoneCount; k++)
                {
                    if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_OB || S.zones[k].dir != dir) continue;
                    if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                    double lo = MqlMath.MathMax(z.z_low, S.zones[k].z_low);
                    double hi = MqlMath.MathMin(z.z_high, S.zones[k].z_high);
                    if (hi > lo)
                    {
                        double span = z.z_high - z.z_low;
                        if (span > 0.0 && (hi - lo) / span > 0.30) { q += 0.06; break; }
                    }
                }

                // 6) ATR percentile regime
                if (S.atrPctValid)
                {
                    if (S.atrPct >= 40 && S.atrPct <= 85) q += 0.05;
                    else if (S.atrPct < 20) q -= 0.05;
                }

                // 7) BBW compression = coiled spring
                if (S.bbwPctValid && S.bbwPct < ElsConstants.BBW_PCT_COMPRESS) q += 0.02;

                // 8) originating liquidity pool quality
                q += 0.08 * ZoneOriginPoolQuality(S, z);

                // 9) associated structure-break grade
                q += 0.05 * ZoneBreakQuality(S, z, dir);

                // 10) premium/discount location
                q += 0.06 * ZonePremiumDiscount(S, z, dir);

                // 11) target-liquidity quality
                q += 0.03 * ZoneTargetLiqQuality(S, z, dir);

                // 12) CURRENT reaction quality
                q += (reactScore >= 0.0) ? 0.07 * MqlMath.Clamp(reactScore / 100.0, 0.0, 1.0) : 0.035;

                // 13) learned archetype base rate
                q += 0.03 * ArchBaseRate(ENUM_ARCHETYPE.ARCH_FVG_RETEST);

                return MqlMath.Clamp(q, 0.0, 1.0);
            }

            // MQL5:19905. v4.30 [P0-A]: the ACTIVE retest time (last in-contact bar,
            // else last retest event start, else first retest).
            private DateTime ActiveRetestTime(ZoneObject z)
            {
                if (z.last_contact > Unix0) return z.last_contact;
                return (z.last_retest > Unix0) ? z.last_retest : z.retest_time;
            }

            // MQL5:19922. v4.20 [P1-6]: SHARED zone reaction engine (0..100).
            private double ZoneReactionScore(SymCtx S, ZoneObject z, int dir, int k)
            {
                int n = S.m1.Count;
                if (k < 1 || k + 1 >= n) return 0.0;
                double atr = CandATR(S);
                if (atr <= 0.0) return 50.0;

                double body = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
                double range = S.m1[k].High - S.m1[k].Low;
                if (range <= 0.0) return 0.0;
                double score = 0.0;

                // 1) rejection wick against the zone (30)
                double wick = (dir > 0) ? (MqlMath.MathMin(S.m1[k].Close, S.m1[k].Open) - S.m1[k].Low)
                                        : (S.m1[k].High - MqlMath.MathMax(S.m1[k].Close, S.m1[k].Open));
                double wickAtr = wick / atr;
                double wickBody = (body > 0.0) ? wick / body : (wick > 0.0 ? 3.0 : 0.0);
                score += ElsConstants.ZREACT_WICK_MAX * MqlMath.Clamp(wickAtr / 0.60, 0.0, 1.0) *
                         MqlMath.Clamp(wickBody / 1.50, 0.0, 1.0);

                // 2) engulfing of the prior bar (20)
                if (dir > 0 && S.m1[k].Close > S.m1[k].Open && S.m1[k + 1].Close < S.m1[k + 1].Open &&
                    S.m1[k].Close > S.m1[k + 1].Open && S.m1[k].Open < S.m1[k + 1].Close)
                    score += ElsConstants.ZREACT_ENGULF_MAX * MqlMath.Clamp(body / atr, 0.0, 1.0);
                if (dir < 0 && S.m1[k].Close < S.m1[k].Open && S.m1[k + 1].Close > S.m1[k + 1].Open &&
                    S.m1[k].Close < S.m1[k + 1].Open && S.m1[k].Open > S.m1[k + 1].Close)
                    score += ElsConstants.ZREACT_ENGULF_MAX * MqlMath.Clamp(body / atr, 0.0, 1.0);

                // 3) momentum close location (20)
                double closeFrac = (dir > 0) ? (S.m1[k].Close - S.m1[k].Low) / range
                                             : (S.m1[k].High - S.m1[k].Close) / range;
                score += ElsConstants.ZREACT_MOMENTUM_MAX * MqlMath.Clamp((closeFrac - 0.45) / 0.45, 0.0, 1.0) *
                         MqlMath.Clamp(body / (0.80 * atr), 0.0, 1.0);

                // 4) reaction velocity: close distance beyond the NEAR zone edge (15)
                double edge = (dir > 0) ? z.z_high : z.z_low;
                double away = (dir > 0) ? (S.m1[k].Close - edge) : (edge - S.m1[k].Close);
                score += ElsConstants.ZREACT_VELOCITY_MAX * MqlMath.Clamp(away / (0.50 * atr), 0.0, 1.0);

                // 5) follow-through on the NEXT closed bar (15)
                if (k - 1 >= 1)
                {
                    double fbody = MqlMath.MathAbs(S.m1[k - 1].Close - S.m1[k - 1].Open);
                    bool fDir = (dir > 0) ? (S.m1[k - 1].Close > S.m1[k - 1].Open)
                                          : (S.m1[k - 1].Close < S.m1[k - 1].Open);
                    if (fDir) score += ElsConstants.ZREACT_FOLLOW_MAX * MqlMath.Clamp(fbody / (0.60 * atr), 0.0, 1.0);
                }

                if (z.time_inside_secs > 5 * ElsConstants.SECONDS_PER_M1) score *= 0.85;

                // v4.91 [FP]: footprint reaction proof (0 until the D4c sensor lands)
                if (InpFPZoneReactBoost)
                {
                    double fpZ = FP_ZoneReactBonus(S, z, dir);
                    if (fpZ > 0.0)
                    {
                        score += fpZ;
                        g_fpZoneReactN++;
                    }
                }

                return MqlMath.Clamp(score, 0.0, 100.0);
            }

            // MQL5:19993. v3.18 [A2] legacy boolean shapes - the explicit fallback
            // when the shared engine is switched off.
            private bool FVGRetestResponseAt(SymCtx S, ZoneObject z, int dir, int k)
            {
                int n = S.m1.Count;
                if (k < 1 || k + 1 >= n) return false;
                double atr = CandATR(S);
                if (atr <= 0.0) return true;

                double body = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
                double range = S.m1[k].High - S.m1[k].Low;
                if (range <= 0.0) return false;

                if (dir > 0)
                {
                    double lowerWick = MqlMath.MathMin(S.m1[k].Close, S.m1[k].Open) - S.m1[k].Low;
                    if (lowerWick >= 0.6 * body && lowerWick >= 0.25 * atr && S.m1[k].Close > z.z_low)
                        return true;
                }
                else
                {
                    double upperWick = S.m1[k].High - MqlMath.MathMax(S.m1[k].Close, S.m1[k].Open);
                    if (upperWick >= 0.6 * body && upperWick >= 0.25 * atr && S.m1[k].Close < z.z_high)
                        return true;
                }

                if (dir > 0)
                {
                    if (S.m1[k].Close > S.m1[k].Open && S.m1[k + 1].Close < S.m1[k + 1].Open &&
                        S.m1[k].Close > S.m1[k + 1].Open && S.m1[k].Open < S.m1[k + 1].Close && body > 0.5 * atr)
                        return true;
                }
                else
                {
                    if (S.m1[k].Close < S.m1[k].Open && S.m1[k + 1].Close > S.m1[k + 1].Open &&
                        S.m1[k].Close < S.m1[k + 1].Open && S.m1[k].Open > S.m1[k + 1].Close && body > 0.5 * atr)
                        return true;
                }

                double closeFrac = (dir > 0) ? (S.m1[k].Close - S.m1[k].Low) / range
                                             : (S.m1[k].High - S.m1[k].Close) / range;
                if (closeFrac >= 0.70 && body >= 0.60 * atr) return true;

                return false;
            }

            // MQL5:20062. v4.20 [P1-5]: ADAPTIVE penetration window. Bounded: min in
            // [10,40], max in [50,92], width >= 25.
            private void ZoneAdaptiveDepthWindow(SymCtx S, ZoneObject z, int dir,
                double quality, double reactScore, ref double minPct, ref double maxPct)
            {
                minPct = InpFVGMinDepthPct;
                maxPct = InpFVGMaxDepthPct;
                if (!InpFVGAdaptPen) return;
                double atr = CandATR(S);
                if (atr <= 0.0) return;

                double Q = MqlMath.Clamp(quality, 0.0, 1.0);
                minPct -= 10.0 * Q;
                maxPct -= 25.0 * (1.0 - Q);

                if (z.origin_disp_id > 0)
                {
                    for (int k = 0; k < S.dispCount; k++)
                        if (S.disps[k].active && S.disps[k].disp_id == z.origin_disp_id)
                        {
                            if (S.disps[k].body_atr >= 2.0) maxPct += 5.0;
                            break;
                        }
                }

                {
                    double velATR = ZoneApproachVelocity(S, z, dir);
                    if (velATR > 0.0)
                    {
                        double vn = MqlMath.Clamp(velATR / InpZoneVelRefATR, 0.0, 2.0);
                        if (vn >= 1.25) minPct += 6.0;
                        else if (vn >= 0.75) minPct += 2.0;
                        else if (vn <= 0.30) minPct -= 6.0;
                        else if (vn <= 0.55) minPct -= 2.0;
                    }
                    else if (ActiveRetestTime(z) > Unix0 && z.created > Unix0)
                    {
                        int vel0 = AgeBars(z.created, ActiveRetestTime(z));
                        if (vel0 <= 3) minPct += 5.0;
                        else if (vel0 >= 15) minPct -= 5.0;
                    }
                }

                if (z.retest_count >= 3 || z.event_bars >= 4) maxPct -= 10.0;
                if (reactScore >= 60.0) maxPct += 5.0;

                if (S.regime == (int)ENUM_REGIME.REGIME_RANGING) maxPct += 5.0;
                if (S.regime == (int)ENUM_REGIME.REGIME_EXPANSION) maxPct -= 10.0;
                if (S.atrPctValid)
                {
                    if (S.atrPct > 85) maxPct -= 5.0;
                    if (S.atrPct < 20) maxPct -= 5.0;
                }

                minPct = MqlMath.Clamp(minPct, 10.0, 40.0);
                maxPct = MqlMath.Clamp(maxPct, 50.0, 92.0);
                if (maxPct - minPct < 25.0) maxPct = MqlMath.MathMin(92.0, minPct + 25.0);
            }

            // MQL5:20124. v3.18 [A3] + v4.20 [P1-5]: fill-depth window on the
            // ACTIVE retest bar, ADAPTIVE.
            private bool FVGFillDepthValid(SymCtx S, ZoneObject z, int dir,
                double quality, double reactScore)
            {
                int n = S.m1.Count;
                if (n < 3) return true;
                double span = z.z_high - z.z_low;
                if (span <= 0.0) return false;

                int rt = (ActiveRetestTime(z) > Unix0) ? IBarShift(S, ActiveRetestTime(z), false) : 1;
                if (rt < 1 || rt >= n) rt = 1;

                double depthPct;
                if (dir > 0)
                {
                    double low = S.m1[rt].Low;
                    if (low > z.z_high) depthPct = 0.0;
                    else if (low < z.z_low) depthPct = 100.0;
                    else depthPct = (z.z_high - low) / span * 100.0;
                }
                else
                {
                    double high = S.m1[rt].High;
                    if (high < z.z_low) depthPct = 0.0;
                    else if (high > z.z_high) depthPct = 100.0;
                    else depthPct = (high - z.z_low) / span * 100.0;
                }

                double minPct = 0.0, maxPct = 0.0;
                ZoneAdaptiveDepthWindow(S, z, dir, quality, reactScore, ref minPct, ref maxPct);
                bool windowOk = (depthPct >= minPct && depthPct <= maxPct);
                if (!windowOk) return false;
                if (z.pen_class == ENUM_FVG_PEN_CLASS.FVG_PEN_INVALID) return false;
                if (z.closes_inside >= 3 && z.current_fill_ratio >= 0.60) return false;
                if (z.pen_class == ENUM_FVG_PEN_CLASS.FVG_PEN_ACCEPTANCE &&
                    (!InpFVGAdaptPen || depthPct > maxPct)) return false;
                return true;
            }

            // MQL5:20185. v4.20 [P1-7] + v4.30 [#5]: OB quality engine, FULLY
            // INTEGRATED. Weights sum 1.00 (see MQL5 header).
            private double OBQualityScore(SymCtx S, ZoneObject z, int dir, double reactScore = -1.0)
            {
                double atr = CandATR(S);
                if (atr <= 0.0) return 0.5;
                int n = S.m1.Count;
                int sc = IBarShift(S, z.created, false);
                if (sc < 1 || sc + 1 >= n) return 0.5;

                double q = 0.0;

                // 1) ORIGIN DISPLACEMENT EVENT
                bool haveDispOb = false;
                {
                    int dkOb = DisplacementFindIndex(S, z.created, dir);
                    if (dkOb >= 0)
                    {
                        q += 0.22 * MqlMath.Clamp(S.disps[dkOb].composite_score / 100.0, 0.0, 1.0);
                        haveDispOb = true;
                    }
                }
                if (!haveDispOb)
                {
                    double body = MqlMath.MathAbs(S.m1[sc].Close - S.m1[sc].Open);
                    q += 0.14 * MqlMath.Clamp(body / (2.0 * atr), 0.0, 1.0);
                }

                // 2) freshness x mitigation
                int age = AgeBars(z.created, TimeCurrent());
                double fresh = 1.0 - MqlMath.Clamp((double)age / (double)MqlMath.MathMax(1, InpOBExpiryBars), 0.0, 1.0);
                fresh *= MqlMath.Clamp(1.0 - z.max_pen_pct * 0.6, 0.25, 1.0);
                q += 0.13 * fresh;

                // 3) UNIFIED MTF alignment
                q += 0.15 * MTFAlignmentScore(S, dir);

                // 4) volume at origin vs the running average
                if (S.volAvg > 0.5)
                    q += 0.05 * MqlMath.Clamp((double)S.m1[sc].TickVolume / S.volAvg - 1.0, 0.0, 1.0);

                // 5) liquidity association: the block overlaps a registered pool
                if (InpLiqRegistryOn)
                {
                    for (int k = 0; k < S.liqCount; k++)
                    {
                        if (!S.liq[k].active) continue;
                        double lo = MqlMath.MathMax(z.z_low, S.liq[k].price - 0.15 * atr);
                        double hi = MqlMath.MathMin(z.z_high, S.liq[k].price + 0.15 * atr);
                        if (hi > lo) { q += 0.10; break; }
                    }
                }

                // 6) structure association (graded registry break)
                q += 0.10 * ZoneBreakQuality(S, z, dir);

                // 7) premium/discount location
                q += 0.06 * ZonePremiumDiscount(S, z, dir);

                // 8) target-liquidity quality
                q += 0.03 * ZoneTargetLiqQuality(S, z, dir);

                // 9) ATR regime fit
                if (S.atrPctValid && S.atrPct >= 30 && S.atrPct <= 80) q += 0.04;

                // 10) CURRENT reaction quality
                q += (reactScore >= 0.0) ? 0.07 * MqlMath.Clamp(reactScore / 100.0, 0.0, 1.0) : 0.035;

                // 11) learned archetype base rate
                q += 0.03 * ArchBaseRate(ENUM_ARCHETYPE.ARCH_OB_REJECT);

                // 12) FVG-pair overlap
                for (int k = 0; k < S.zoneCount; k++)
                {
                    if (S.zones[k].ztype != ENUM_ZONE_TYPE.ZONE_FVG || S.zones[k].dir != dir) continue;
                    if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                    double lo = MqlMath.MathMax(z.z_low, S.zones[k].z_low);
                    double hi = MqlMath.MathMin(z.z_high, S.zones[k].z_high);
                    if (hi > lo)
                    {
                        double span = z.z_high - z.z_low;
                        if (span > 0.0 && (hi - lo) / span > 0.30) { q += 0.02; break; }
                    }
                }

                return MqlMath.Clamp(q, 0.0, 1.0);
            }

            // ---- FlowForge sensor reads: NEUTRAL until the D4c engine lands ----
            // (MQL5:8348-8388 return exactly these values with e == NULL.)
            private double FP_FlowComponent(SymCtx S, int dir) { return 0.5; }
            private double FP_ScoreAdj(SymCtx S, int dir) { return 0.0; }
            private double FP_ZoneReactBonus(SymCtx S, ZoneObject z, int dir) { return 0.0; }
            private double FP_OppFlowStrength(SymCtx S, int dir) { return 0.0; }

            // MQL5:8390. Bounded blend of the timing component with the flow
            // component. share in [0, 0.5]; neutral flow (0.5) leaves timing intact.
            private void FP_BlendTiming(ref double timing, double flow)
            {
                if (!InpFPEnable || InpFPTimingShare <= 0.0)
                    return;
                double share = MqlMath.Clamp(InpFPTimingShare, 0.0, 0.5);
                timing = (1.0 - share) * timing + share * flow;
            }
        }

    // ---- Engines/RegimeMtfEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- D3b TF leases (SR-030; leased in CtxCreateHandles, copied in UpdateMarketData) ----
            private Bars[] _cBarsM5;
            private Bars[] _cBarsH1;
            private Bars[] _cBarsD1;

            private void D3bEnsureTfBars()
            {
                if (_cBarsM5 == null) _cBarsM5 = new Bars[ElsConstants.MAX_SYMBOLS];
                if (_cBarsH1 == null) _cBarsH1 = new Bars[ElsConstants.MAX_SYMBOLS];
                if (_cBarsD1 == null) _cBarsD1 = new Bars[ElsConstants.MAX_SYMBOLS];
            }

            // D3b (SR-030): non-fatal per-TF copy mirroring the MQL5 M15 block -
            // short/missing history only degrades consumers to soft-neutral.
            private void RefreshTfSeries(SymCtx S, int si, Bars[] leases, int want, List<MqlRates> dest,
                ref DateTime lastBar, ref bool newFlag, string diag, int minBars)
            {
                Bars b = (si >= 0 && si < ElsConstants.MAX_SYMBOLS && leases != null) ? leases[si] : null;
                if (b != null && b.Count > 0)
                {
                    DateTime t = b.LastBar.OpenTime;
                    if (t != lastBar || dest.Count < minBars)
                    {
                        if (!CopyBarsNewestFirst(b, want, dest) || dest.Count < minBars)
                            S.lastDiag = diag;
                        else
                            newFlag = true;
                    }
                }
                else
                    S.lastDiag = diag;
            }

            // MQL5:20419.
            private void UpdateFastSlowState(SymCtx S, int i, double atr_i)
            {
                if (atr_i <= 0.0) return;
                int n = S.m1.Count;
                if (i < 1 || i >= n) return;
                double r = (S.m1[i].High - S.m1[i].Low) / atr_i;   // scale-free range
                if (S.fastRange <= 0.0)
                {
                    S.fastRange = r;
                    S.slowRange = r;
                    return;                                          // seed on first bar
                }
                S.fastRange += (r - S.fastRange) * (2.0 / 6.0);    // ~5-bar fast layer
                S.slowRange += (r - S.slowRange) * (2.0 / 101.0);  // ~100-bar baseline
            }

            // MQL5:20437. Kaufman-style directional efficiency over the window
            // ENDING at bar i: |net move| / path length. 1.0 = perfectly
            // directional, 0 = churn.
            private double EfficiencyRatio(SymCtx S, int i, int len)
            {
                int n = S.m1.Count;
                if (i < 1 || i + len >= n) return 0.0;
                double net = MqlMath.MathAbs(S.m1[i].Close - S.m1[i + len].Close);
                double path = 0.0;
                for (int k = i; k < i + len; k++)
                    path += MqlMath.MathAbs(S.m1[k].Close - S.m1[k + 1].Close);
                return (path > 0.0) ? MqlMath.Clamp(net / path, 0.0, 1.0) : 0.0;
            }

            // MQL5:20454. --- [R] regime engine with hysteresis (Module 13) ---
            // TRENDING / RANGING / EXPANSION / CONTRACTION / TRANSITION from
            // efficiency ratio, ATR + BBW percentiles and the fast/slow ratio.
            // A candidate regime must persist InpRegimePersistBars closed bars
            // before the switch is accepted; a pending switch (>= ConfStart
            // bars) raises the threshold posture without flipping the label.
            private void UpdateRegimeEngine(SymCtx S, int i)
            {
                if (!InpRegimeEnable) return;
                int n = S.m1.Count;
                if (i < 1 || i + 21 >= n) return;

                // ---- component scores (0..1 each; fail-safe neutral) ----
                double er = EfficiencyRatio(S, i, 20);
                bool structPers = (S.structState != ENUM_STRUCT_DIR.STRUCT_NEUTRAL);
                double sTrend = MqlMath.Clamp(er / 0.35, 0.0, 1.0) * (structPers ? 1.0 : 0.60);
                double sRange = MqlMath.Clamp((0.15 - er) / 0.15, 0.0, 1.0);
                double sExp = 0.0, sCon = 0.0;
                if (S.atrPctValid)
                {
                    if (S.atrPct > 70) sExp += MqlMath.Clamp((S.atrPct - 70) / 25.0, 0.0, 1.0);
                    if (S.atrPct < 30) sCon += MqlMath.Clamp((30 - S.atrPct) / 25.0, 0.0, 1.0);
                }
                if (S.bbwPctValid)
                {
                    if (S.bbwPct > 80) sExp += 0.5 * MqlMath.Clamp((S.bbwPct - 80) / 15.0, 0.0, 1.0);
                    if (S.bbwPct < 20) sCon += 0.5 * MqlMath.Clamp((20 - S.bbwPct) / 15.0, 0.0, 1.0);
                }
                if (S.slowRange > 0.05)
                {
                    double fr = S.fastRange / S.slowRange;
                    if (fr > 1.30) sExp += 0.5 * MqlMath.Clamp((fr - 1.30) / 0.50, 0.0, 1.0);
                    if (fr < 0.80) sCon += 0.5 * MqlMath.Clamp((0.80 - fr) / 0.40, 0.0, 1.0);
                }
                sExp = MqlMath.Clamp(sExp, 0.0, 1.0);
                sCon = MqlMath.Clamp(sCon, 0.0, 1.0);

                // ---- raw classification (argmax, TRENDING wins its ties) ----
                int raw;
                if (sTrend >= sRange && sTrend >= sExp && sTrend >= sCon) raw = (int)ENUM_REGIME.REGIME_TRENDING;
                else if (sExp >= sRange && sExp >= sCon) raw = (int)ENUM_REGIME.REGIME_EXPANSION;
                else if (sCon >= sRange) raw = (int)ENUM_REGIME.REGIME_CONTRACTION;
                else raw = (int)ENUM_REGIME.REGIME_RANGING;
                double mx = MqlMath.MathMax(MqlMath.MathMax(sTrend, sRange), MqlMath.MathMax(sExp, sCon));

                // ---- hysteresis ----
                if (raw == S.regime)
                {
                    S.regimeCand = raw;
                    S.regimeCandBars = 0;
                    S.regimeBars++;
                    S.regimePending = false;
                    S.regimeConf = 100.0 * mx;
                }
                else
                {
                    if (raw == S.regimeCand) S.regimeCandBars++;
                    else { S.regimeCand = raw; S.regimeCandBars = 1; }
                    // v4.56 [P4]: a confirmed switch ALSO needs classification
                    // confidence >= 55% - the v4.55 regime engine flipped TREND<->
                    // CONTRACT with "100% confidence" 30 minutes apart (~45 flips per
                    // symbol per day); persist=12 + this gate cuts the chatter that
                    // fed the environment modifier and regime sizing.
                    if (S.regimeCandBars >= InpRegimePersistBars && (100.0 * mx) >= 55.0)
                    {
                        S.regime = raw;                        // confirmed switch
                        S.regimeBars = 0;
                        S.regimePending = false;
                        S.regimeConf = 100.0 * mx;
                        if (i == 1)                                   // live bar only: no backfill spam
                            DiagLog(ElsConstants.DIAG_SYS, S.sym, "regime -> " + RegimeToString(raw) +
                                " (conf " + MqlString.DoubleToString(S.regimeConf, 0) + "%)");
                    }
                    else
                    {
                        S.regimePending = (S.regimeCandBars >= InpRegimeConfStart);
                        S.regimeConf = 100.0 * S.regimeCandBars / (double)MqlMath.MathMax(1, InpRegimePersistBars);
                    }
                }
            }

            // MQL5:22732.
            private string RegimeToString(int r)
            {
                switch (r)
                {
                    case (int)ENUM_REGIME.REGIME_TRENDING: return "TREND";
                    case (int)ENUM_REGIME.REGIME_RANGING: return "RANGE";
                    case (int)ENUM_REGIME.REGIME_EXPANSION: return "EXPAND";
                    case (int)ENUM_REGIME.REGIME_CONTRACTION: return "CONTRACT";
                    case (int)ENUM_REGIME.REGIME_TRANSITION: return "TRANSITION";
                }
                return "?";
            }

            // MQL5:20537. v4.20 [MTF]: STRUCTURAL bias on a higher timeframe.
            // Fractal swing breaks - price above the newest confirmed swing high =
            // bullish structure, below the newest swing low = bearish, inside the
            // range = neutral (no structural permission) - are now the PRIMARY
            // representation of HTF market structure. The EMA model stays as the
            // AUXILIARY confirmation: agreement strengthens the bias, disagreement
            // dilutes it, and weak structure plus an EMA veto returns neutral.
            // Reads CLOSED TF bars only (start_pos=1) - non-repainting.
            private int BiasOfTFStructural(SymCtx S, ENUM_TIMEFRAMES tf, out double strength)
            {
                strength = 0.0;
                List<double> c = TfCloses(S, tf, 1, ElsConstants.MTF_COPY_BARS);
                int got = c.Count;
                if (got < 12) return 0;                          // fail-safe neutral

                // newest confirmed 3-bar fractal high / low over the closed closes
                double pH = 0.0, pL = 0.0;
                bool hasH = false, hasL = false;
                for (int i = 1; i + 1 < got; i++)
                {
                    if (!hasH && c[i] > c[i - 1] && c[i] > c[i + 1])
                    { pH = c[i]; hasH = true; }
                    if (!hasL && c[i] < c[i - 1] && c[i] < c[i + 1])
                    { pL = c[i]; hasL = true; }
                    if (hasH && hasL) break;
                }
                if (!hasH || !hasL) return 0;                    // no structure: neutral

                // TF noise unit: mean absolute close-to-close move over the window
                double noise = 0.0;
                for (int i = 0; i + 1 < got; i++) noise += MqlMath.MathAbs(c[i] - c[i + 1]);
                noise /= (double)(got - 1);
                if (noise <= 0.0) return 0;

                int bias = 0;
                if (c[0] > pH) bias = +1;                   // upside break in force
                else if (c[0] < pL) bias = -1;                   // downside break in force
                else
                    return 0;                                    // inside the swing range
                double dist = (bias > 0) ? (c[0] - pH) : (pL - c[0]);
                strength = MqlMath.Clamp(dist / (4.0 * noise), 0.0, 1.0);

                // EMA auxiliary: agreement strengthens, disagreement dilutes
                int ema = BiasOfEMA(S, tf);
                if (ema == bias) strength = MqlMath.Clamp(strength + 0.25, 0.0, 1.0);
                else if (ema != 0) strength = MqlMath.Clamp(strength - 0.25, 0.0, 1.0);
                if (strength < 0.15 && ema != 0 && ema != bias)
                    bias = 0;                                    // weak structure + EMA veto
                return bias;
            }

            // MQL5:20588. --- [T] multi-timeframe context engine (Module 11) ---
            // v4.20: H4/H1/M5 bias is STRUCTURAL first (fractal BOS via
            // BiasOfTFStructural) with the EMA(9/21) model as auxiliary /
            // tiebreak; M15 keeps its EMA model with a structural tiebreak;
            // M1 reuses the persistent structure state. Refreshes are throttled
            // per timeframe (adaptive computation frequency): the slow frames are
            // re-read at most every 900/300/60 seconds.
            private int BiasOfEMA(SymCtx S, ENUM_TIMEFRAMES tf)
            {
                List<double> c = TfCloses(S, tf, 1, ElsConstants.MTF_COPY_BARS);
                int got = c.Count;
                if (got < 12) return 0;                            // fail-safe neutral (thin TF history)
                double kF = 2.0 / (InpHTFEMAFast + 1.0);
                double kS = 2.0 / (InpHTFEMASlow + 1.0);
                double ef = c[got - 1], es = ef;                  // oldest of what actually copied
                for (int i = got - 2; i >= 0; i--)                 // oldest -> newest CLOSED
                {
                    ef += (c[i] - ef) * kF;
                    es += (c[i] - es) * kS;
                }
                if (ef > es && c[0] > es) return 1;
                if (ef < es && c[0] < es) return -1;
                return 0;
            }

            // MQL5:20607.
            partial void UpdateMTFContext(SymCtx S)
            {
                if (!InpMTFEnable)
                {
                    S.mtfAlign = 0.0; S.mtfAlignAbs = 0.0; S.mtfConflict = false;
                    return;
                }
                DateTime now = TimeCurrent();
                // v4.20 [MTF]: structure PRIMARY, EMA tiebreak - on every frame
                if ((now - S.mtfH4Stamp).TotalSeconds >= ElsConstants.MTF_H4_THR_SEC)
                {
                    S.mtfH4Stamp = now;
                    if (InpMTFStructBias)
                    {
                        double st4 = 0.0;
                        int b4 = BiasOfTFStructural(S, ENUM_TIMEFRAMES.PERIOD_H4, out st4);
                        if (b4 == 0) b4 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_H4);       // EMA tiebreak
                        S.biasH4 = b4;
                    }
                    else
                        S.biasH4 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_H4);
                    S.biasH4Valid = true;
                }
                if ((now - S.mtfH1Stamp).TotalSeconds >= ElsConstants.MTF_H1_THR_SEC)
                {
                    S.mtfH1Stamp = now;
                    if (InpMTFStructBias)
                    {
                        double st1 = 0.0;
                        int b1 = BiasOfTFStructural(S, ENUM_TIMEFRAMES.PERIOD_H1, out st1);
                        if (b1 == 0) b1 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_H1);
                        S.biasH1 = b1;
                    }
                    else
                        S.biasH1 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_H1);
                    S.biasH1Valid = true;
                }
                if ((now - S.mtfM5Stamp).TotalSeconds >= ElsConstants.MTF_M5_THR_SEC)
                {
                    S.mtfM5Stamp = now;
                    if (InpMTFStructBias)
                    {
                        double st5 = 0.0;
                        int b5 = BiasOfTFStructural(S, ENUM_TIMEFRAMES.PERIOD_M5, out st5);
                        if (b5 == 0) b5 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_M5);
                        S.biasM5 = b5;
                    }
                    else
                        S.biasM5 = BiasOfEMA(S, ENUM_TIMEFRAMES.PERIOD_M5);
                    S.biasM5Valid = true;
                }

                // weighted hierarchy: higher TF = directional permission,
                // lower TF = timing. Neutral frames dilute alignment (no vote).
                double wsum = 0.0, bsum = 0.0;
                if (S.biasH4Valid) { wsum += InpBiasH4Weight; bsum += InpBiasH4Weight * (double)S.biasH4; }
                if (S.biasH1Valid) { wsum += InpBiasH1Weight; bsum += InpBiasH1Weight * (double)S.biasH1; }
                if (S.htfFresh) { wsum += InpBiasM15Weight; bsum += InpBiasM15Weight * (double)(int)S.htfBias; }
                if (S.biasM5Valid) { wsum += InpBiasM5Weight; bsum += InpBiasM5Weight * (double)S.biasM5; }
                if (S.structState != ENUM_STRUCT_DIR.STRUCT_NEUTRAL)
                { wsum += InpBiasM1Weight; bsum += InpBiasM1Weight * (double)(int)S.structState; }

                S.mtfAlign = (wsum > 0.0) ? 100.0 * bsum / wsum : 0.0;
                S.mtfAlignAbs = MqlMath.MathAbs(S.mtfAlign);
                S.mtfConflict = (S.biasH4Valid && S.biasH4 != 0 &&
                    S.structState != ENUM_STRUCT_DIR.STRUCT_NEUTRAL &&
                    S.biasH4 != (int)S.structState);
            }

            // MQL5:18719. SECTION 27: HTF BIAS - M15 EMAs with CORRECT CHRONOLOGY.
            // K6 fix: EMA is accumulated oldest -> newest over CLOSED bars
            // (index n-1 down to 1). #4 fix: bias goes NEUTRAL (soft) when the
            // M15 feed is stale, instead of feeding stale data into decisions.
            private void UpdateHTF(SymCtx S)
            {
                int n = S.m15.Count;
                if (n < InpHTFEMASlow + 5 || n < 10)
                {
                    S.htfFresh = false;
                    S.htfBias = ENUM_HTF_BIAS.HTF_NEUTRAL;
                    return;
                }

                double kF = 2.0 / (InpHTFEMAFast + 1.0);
                double kS = 2.0 / (InpHTFEMASlow + 1.0);
                double ef = 0.0, es = 0.0;
                bool seeded = false;
                for (int i = n - 1; i >= 1; i--)               // oldest -> newest CLOSED bar
                {
                    double c = S.m15[i].Close;
                    if (!seeded) { ef = c; es = c; seeded = true; continue; }
                    ef += (c - ef) * kF;
                    es += (c - es) * kS;
                }
                if (!seeded) { S.htfFresh = false; return; }

                double c1 = S.m15[1].Close;
                ENUM_HTF_BIAS bias = ENUM_HTF_BIAS.HTF_NEUTRAL;
                if (ef > es && c1 > es) bias = ENUM_HTF_BIAS.HTF_BULL;
                else if (ef < es && c1 < es) bias = ENUM_HTF_BIAS.HTF_BEAR;

                // v4.20 [MTF]: M15 setup structure - when the EMA model is neutral,
                // the fractal-structure engine breaks the tie (structure primary,
                // EMA auxiliary - the same contract as H4/H1/M5).
                if (bias == ENUM_HTF_BIAS.HTF_NEUTRAL && InpMTFStructBias)
                {
                    double stM15 = 0.0;
                    int bM15 = BiasOfTFStructural(S, ENUM_TIMEFRAMES.PERIOD_M15, out stM15);
                    if (bM15 > 0) bias = ENUM_HTF_BIAS.HTF_BULL;
                    else if (bM15 < 0) bias = ENUM_HTF_BIAS.HTF_BEAR;
                }

                double denom = (S.atr15 > 0.0) ? S.atr15 : S.point * 10.0;
                S.htfStrength = MqlMath.MathMin(3.0, MqlMath.MathAbs(ef - es) / denom);

                long age = (long)(TimeCurrent() - S.m15[1].Time).TotalSeconds;
                S.htfFresh = (age >= 0 && age < 25 * 60);
                S.htfBias = S.htfFresh ? bias : ENUM_HTF_BIAS.HTF_NEUTRAL;  // stale => neutral, never hard-block
            }

            // MQL5:18767. Nearest unconsumed opposing liquidity level (TP2 candidate anchor).
            private double NearestLiquidityTarget(SymCtx S, int dir, double from_price)
            {
                double best = 0.0;
                if (dir > 0)
                {
                    for (int k = 0; k < S.shCount; k++)
                        if (!S.sh[k].consumed && S.sh[k].price > from_price)
                        {
                            if (best == 0.0 || S.sh[k].price < best) best = S.sh[k].price;
                        }
                }
                else
                {
                    for (int k = 0; k < S.slCount; k++)
                        if (!S.sl2[k].consumed && S.sl2[k].price < from_price)
                        {
                            if (best == 0.0 || S.sl2[k].price > best) best = S.sl2[k].price;
                        }
                }
                return best;
            }
        }

    // ---- Engines/SMC15Engine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- D4a doctrine leases (mirrors the D3b TF-lease pattern) ----
            private Bars[] _cBarsDoc;
            private Bars[] _cBarsHtf;

            private void D4EnsureDocBars()
            {
                if (_cBarsDoc == null) _cBarsDoc = new Bars[ElsConstants.MAX_SYMBOLS];
                if (_cBarsHtf == null) _cBarsHtf = new Bars[ElsConstants.MAX_SYMBOLS];
            }

            // Called from CtxCreateHandles (S.cls is set by then). Same rule as
            // SMC15_TF without the g_symCount dependency (universe still building).
            private void D4LeaseDocBars(SymCtx S)
            {
                D4EnsureDocBars();
                int si = S.selfIdx;
                try
                {
                    TimeFrame effDoc = (InpFXTFEnable && S.cls == ENUM_SYM_CLASS.SYM_FX)
                        ? InpFXDoctrineTF : InpSMC15_DoctrineTF;
                    _cBarsDoc[si] = MarketData.GetBars(effDoc, S.sym);
                    if (_cBarsDoc[si] == null || _cBarsDoc[si].Count < 5)
                        throw new Exception("doctrine bars unavailable");
                }
                catch (Exception ex)
                {
                    _cBarsDoc[si] = null;
                    DiagLog(ElsConstants.DIAG_WARN, S.canon,
                        "(" + S.sym + ") doctrine-TF lease failed - " +
                        "SMC15 gates degrade to fail-safe neutral, err=" + ex.Message);
                }
                try
                {
                    _cBarsHtf[si] = MarketData.GetBars(InpSMC15_HTF, S.sym);
                    if (_cBarsHtf[si] == null || _cBarsHtf[si].Count < 5)
                        throw new Exception("doctrine-HTF bars unavailable");
                }
                catch (Exception ex)
                {
                    _cBarsHtf[si] = null;
                    DiagLog(ElsConstants.DIAG_WARN, S.canon,
                        "(" + S.sym + ") doctrine-HTF lease failed - " +
                        "SMC15 HTF bias degrades to fail-safe neutral, err=" + ex.Message);
                }
            }

            // ---- D4a doctrine globals (MQL5:2200-2212) ----
            private List<SMC15_ZoneVerdict> SMC15_zones = new List<SMC15_ZoneVerdict>();
            private int SMC15_zoneNext = 0;
            private SMC15_Gate SMC15_lastGate = new SMC15_Gate();
            private string SMC15_lastGateSym = "";
            private DateTime SMC15_lastGateTime;
            private int SMC15_blocks = 0;
            private int g_smc15Off = 0;
            private DateTime g_smc15OffT;

            // ---- guarded newest-first series readers (0/Unix0 when missing) ----
            private double DQ(List<MqlRates> s, int k, int field)
            {
                if (s == null || k < 0 || k >= s.Count) return 0.0;
                if (field == 0) return s[k].Open;
                if (field == 1) return s[k].High;
                if (field == 2) return s[k].Low;
                return s[k].Close;
            }

            private DateTime DQTime(List<MqlRates> s, int k)
            {
                if (s == null || k < 0 || k >= s.Count) return Unix0;
                return s[k].Time;
            }

            private int DQCount(List<MqlRates> s) { return (s == null) ? 0 : s.Count; }

            private int DQBarShift(List<MqlRates> s, DateTime t)
            {
                if (s == null) return -1;
                for (int k = 0; k < s.Count; k++)
                    if (s[k].Time == t) return k;
                for (int k = 0; k < s.Count; k++)
                    if (s[k].Time <= t) return k;   // inexact: bar containing t
                return -1;
            }

            private SymCtx SMC15_Ctx(string sym)
            {
                int si = FindCtxBySymbol(sym);
                if (si < 0 || si >= g_symCount) return null;
                return g_ctx[si];
            }

            // Median closed-bar span of the doctrine series (any configured TF).
            private double SMC15_DocSecs(SymCtx S)
            {
                if (S == null || S.mDoc == null || S.mDoc.Count < 6) return 600.0;
                List<double> spans = new List<double>();
                for (int k = 1; k <= 5; k++)
                {
                    double d = (S.mDoc[k].Time - S.mDoc[k + 1].Time).TotalSeconds;
                    if (d > 0) spans.Add(d);
                }
                if (spans.Count == 0) return 600.0;
                spans.Sort();
                return spans[spans.Count / 2];
            }

            // Prior completed Mon-Sun week high/low from the D1 lease (PWH/PWL).
            private void SMC15_PriorWeek(SymCtx S, ref double hi, ref double lo)
            {
                hi = 0.0; lo = 0.0;
                if (S == null || S.d1 == null || S.d1.Count < 6) return;
                DateTime now = TimeCurrent();
                int backToMonday = ((int)now.DayOfWeek + 6) % 7;   // Monday = 0
                DateTime weekStart = now.Date.AddDays(-backToMonday);
                DateTime prevStart = weekStart.AddDays(-7);
                double h = 0.0, l = 0.0;
                for (int k = 1; k < S.d1.Count; k++)
                {
                    DateTime bt = S.d1[k].Time;
                    if (bt < prevStart) break;
                    if (bt >= weekStart) continue;
                    if (h <= 0.0 || S.d1[k].High > h) h = S.d1[k].High;
                    if (l <= 0.0 || S.d1[k].Low < l) l = S.d1[k].Low;
                }
                hi = h; lo = l;
            }

            private string SMC15_Version() { return "SMC Doctrine Engine v3.16 (13 modules, codes 25-36)"; }

            private void SMC15_Log(int code, string sym, string msg)
            {
                if (!InpSMC15_Verbose) return;
                _log.Print("[SMC15|" + code + "|" + sym + "] " + msg);
            }

            private string SMC15_PoolTag(int k)
            {
                switch (k)
                {
                    case (int)SMC15_POOL_KIND.POOL_PDH: return "PDH";
                    case (int)SMC15_POOL_KIND.POOL_PDL: return "PDL";
                    case (int)SMC15_POOL_KIND.POOL_PWH: return "PWH";
                    case (int)SMC15_POOL_KIND.POOL_PWL: return "PWL";
                    case (int)SMC15_POOL_KIND.POOL_ASIA_H: return "ASIA_H";
                    case (int)SMC15_POOL_KIND.POOL_ASIA_L: return "ASIA_L";
                    case (int)SMC15_POOL_KIND.POOL_EQH: return "EQH";
                    case (int)SMC15_POOL_KIND.POOL_EQL: return "EQL";
                }
                return "?";
            }

            // MQL5:2244.
            private int SMC15_GmtOff()
            {
                DateTime now = TimeCurrent();
                if (g_smc15OffT <= Unix0 || (now - g_smc15OffT).TotalSeconds >= 60)
                {
                    g_smc15OffT = now;
                    if (InpSMC15_UTCOffset <= -99)
                    {
                        int autoOff = (int)MqlMath.MathRound((TimeTradeServer() - TimeGMT()).TotalSeconds / 3600.0);
                        if (autoOff >= -14 && autoOff <= 14) g_smc15Off = autoOff;
                        else if (g_smc15Off == 0 && InpSMC15_Verbose)
                            _log.Print("[SMC15] auto UTC offset unresolved yet (" + autoOff + ") - will retry");
                    }
                    else
                        g_smc15Off = InpSMC15_UTCOffset;
                }
                return g_smc15Off;
            }

            // MQL5:2263.
            private bool SMC15_HourInWindow(int h, int a, int b)
            {
                if (a == b) return false;
                if (a < b) return (h >= a && h < b);
                return (h >= a || h < b);
            }

            // MQL5:2270.
            private int SMC15_ServerHour()
            {
                return MqlTime.TimeToStruct(TimeCurrent()).Hour;
            }

            // MQL5:2278. Kill Zone bounds in SERVER hours.
            private void SMC15_KZWindow(bool london, ref int a, ref int b)
            {
                int off = ((SMC15_GmtOff() % 24) + 24) % 24;
                if (london)
                { a = (InpSMC15_LondonKZStart + off + 24) % 24; b = (InpSMC15_LondonKZEnd + off + 24) % 24; }
                else
                { a = (InpSMC15_NYKZStart + off + 24) % 24; b = (InpSMC15_NYKZEnd + off + 24) % 24; }
            }

            private bool SMC15_InLondonKZ()
            {
                int a = 0, b = 0;
                SMC15_KZWindow(true, ref a, ref b);
                return SMC15_HourInWindow(SMC15_ServerHour(), a, b);
            }

            private bool SMC15_InNYKZ()
            {
                int a = 0, b = 0;
                SMC15_KZWindow(false, ref a, ref b);
                return SMC15_HourInWindow(SMC15_ServerHour(), a, b);
            }

            private bool SMC15_InKillZone() { return (SMC15_InLondonKZ() || SMC15_InNYKZ()); }

            // MQL5:2304. Manual true-range ATR (no handle lifecycle).
            private double SMC15_ATR(List<MqlRates> s, int period)
            {
                if (period < 1) return 0.0;
                if (DQCount(s) < period + 3) return 0.0;
                double sum = 0.0; int cnt = 0;
                for (int i = 1; i <= period; i++)
                {
                    double h = DQ(s, i, 1), l = DQ(s, i, 2), pc = DQ(s, i + 1, 3);
                    if (h <= 0.0 || l <= 0.0 || pc <= 0.0) continue;
                    double tr = MqlMath.MathMax(h - l, MqlMath.MathMax(MqlMath.MathAbs(h - pc), MqlMath.MathAbs(l - pc)));
                    sum += tr; cnt++;
                }
                return (cnt > 0 ? sum / cnt : 0.0);
            }

            // MQL5:10512. v4.56 [P2.4]: per-class doctrine TF (leases resolve it).
            private TimeFrame SMC15_TF(int si)
            {
                if (InpFXTFEnable && si >= 0 && si < ElsConstants.MAX_SYMBOLS && si < g_symCount &&
                    g_ctx[si].cls == ENUM_SYM_CLASS.SYM_FX)
                    return InpFXDoctrineTF;
                return InpSMC15_DoctrineTF;
            }

            // MQL5:2349. 4.1 Trading-TF structure: fractal swings on the newest
            // confirmable doctrine bar (reads S.mDoc - the leased doctrine TF).
            private void SMC15_UpdateSwingsTF(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                List<MqlRates> s = S.mDoc;
                int side = MqlMath.MathMax(1, InpSMC15_SwingBars);
                int k = side + 1;
                if (DQCount(s) < k + side + 2) return;
                double hh = DQ(s, k, 1), ll = DQ(s, k, 2);
                DateTime tt = DQTime(s, k);
                if (hh > 0.0)
                {
                    bool isH = true;
                    for (int j = 1; j <= side && isH; j++)
                        if (!(DQ(s, k - j, 1) < hh && DQ(s, k + j, 1) < hh)) isH = false;
                    if (isH && tt > SMC15_states[si].lastSwingHighT)
                    { SMC15_states[si].lastSwingHigh = hh; SMC15_states[si].lastSwingHighT = tt; SMC15_states[si].hasSwingHigh = true; }
                }
                if (ll > 0.0)
                {
                    bool isL = true;
                    for (int j = 1; j <= side && isL; j++)
                        if (!(DQ(s, k - j, 2) > ll && DQ(s, k + j, 2) > ll)) isL = false;
                    if (isL && tt > SMC15_states[si].lastSwingLowT)
                    { SMC15_states[si].lastSwingLow = ll; SMC15_states[si].lastSwingLowT = tt; SMC15_states[si].hasSwingLow = true; }
                }
            }

            // MQL5:2373. 4.1 BOS on the doctrine TF; IDM = pullback extreme of
            // the impulse leg (inducement level for the OB validator).
            private void SMC15_UpdateBOSTF(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                List<MqlRates> d = S.mDoc;
                double c = DQ(d, 1, 3);
                if (c <= 0.0) return;
                if (SMC15_states[si].hasSwingHigh && SMC15_states[si].lastSwingHigh > 0.0 && c > SMC15_states[si].lastSwingHigh)
                {
                    SMC15_states[si].bosDir = 1;
                    SMC15_states[si].hasSwingHigh = false;
                    int sb = DQBarShift(d, SMC15_states[si].lastSwingHighT);
                    if (sb > 1)
                    {
                        double m = double.MaxValue;
                        for (int i = 1; i < sb; i++) { double lv = DQ(d, i, 2); if (lv > 0.0 && lv < m) m = lv; }
                        if (m < double.MaxValue) { SMC15_states[si].idmLevel = m; SMC15_states[si].idmValid = true; }
                    }
                    else SMC15_states[si].idmValid = false;
                }
                if (SMC15_states[si].hasSwingLow && SMC15_states[si].lastSwingLow > 0.0 && c < SMC15_states[si].lastSwingLow)
                {
                    SMC15_states[si].bosDir = -1;
                    SMC15_states[si].hasSwingLow = false;
                    int sb = DQBarShift(d, SMC15_states[si].lastSwingLowT);
                    if (sb > 1)
                    {
                        double m = -double.MaxValue;
                        for (int i = 1; i < sb; i++) { double hv = DQ(d, i, 1); if (hv > 0.0 && hv > m) m = hv; }
                        if (m > -double.MaxValue) { SMC15_states[si].idmLevel = m; SMC15_states[si].idmValid = true; }
                    }
                    else SMC15_states[si].idmValid = false;
                }
            }

            // MQL5:2405. 4.11 + 4.3 HTF structure bias + dealing range /
            // equilibrium (reads S.mHtf - the leased doctrine HTF).
            private void SMC15_UpdateHTF(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                List<MqlRates> ht = S.mHtf;
                DateTime h0 = DQTime(ht, 0);
                if (h0 <= Unix0 || h0 == SMC15_states[si].lastHTFBar) return;
                SMC15_states[si].lastHTFBar = h0;
                int side = MqlMath.MathMax(2, InpSMC15_SwingBars);
                int k = side + 1;
                if (DQCount(ht) < k + side + 2) return;
                double hh = DQ(ht, k, 1), ll = DQ(ht, k, 2);
                DateTime tt = DQTime(ht, k);
                if (hh > 0.0)
                {
                    bool isH = true;
                    for (int j = 1; j <= side && isH; j++)
                        if (!(DQ(ht, k - j, 1) < hh && DQ(ht, k + j, 1) < hh)) isH = false;
                    if (isH && tt > SMC15_states[si].htfSwingHighT)
                    {
                        SMC15_states[si].htfSwingHigh = hh; SMC15_states[si].htfSwingHighT = tt; SMC15_states[si].htfHasSwingHigh = true;
                        SMC15_states[si].rangeHigh = hh;
                    }
                }
                if (ll > 0.0)
                {
                    bool isL = true;
                    for (int j = 1; j <= side && isL; j++)
                        if (!(DQ(ht, k - j, 2) > ll && DQ(ht, k + j, 2) > ll)) isL = false;
                    if (isL && tt > SMC15_states[si].htfSwingLowT)
                    {
                        SMC15_states[si].htfSwingLow = ll; SMC15_states[si].htfSwingLowT = tt; SMC15_states[si].htfHasSwingLow = true;
                        SMC15_states[si].rangeLow = ll;
                    }
                }
                if (SMC15_states[si].rangeHigh > 0.0 && SMC15_states[si].rangeLow > 0.0 &&
                    SMC15_states[si].rangeHigh > SMC15_states[si].rangeLow)
                {
                    SMC15_states[si].rangeEQ = (SMC15_states[si].rangeHigh + SMC15_states[si].rangeLow) / 2.0;
                    SMC15_states[si].rangeValid = true;
                }
                double c = DQ(ht, 1, 3);
                if (c > 0.0)
                {
                    if (SMC15_states[si].htfHasSwingHigh && c > SMC15_states[si].htfSwingHigh)
                    {
                        SMC15_states[si].htfHasSwingHigh = false; SMC15_states[si].htfBosDir = 1;
                        if (SMC15_states[si].htfBias != (int)SMC15_BIAS.SMC15_BIAS_BULL)
                        { SMC15_states[si].htfBias = (int)SMC15_BIAS.SMC15_BIAS_BULL; SMC15_Log(ElsConstants.SMC15_C_HTF_BIAS, sym, "HTF bias -> BULL (BOS up)"); }
                    }
                    if (SMC15_states[si].htfHasSwingLow && c < SMC15_states[si].htfSwingLow)
                    {
                        SMC15_states[si].htfHasSwingLow = false; SMC15_states[si].htfBosDir = -1;
                        if (SMC15_states[si].htfBias != (int)SMC15_BIAS.SMC15_BIAS_BEAR)
                        { SMC15_states[si].htfBias = (int)SMC15_BIAS.SMC15_BIAS_BEAR; SMC15_Log(ElsConstants.SMC15_C_HTF_BIAS, sym, "HTF bias -> BEAR (BOS down)"); }
                    }
                }
            }

            // MQL5:2468. Premium/discount of a price inside the dealing range
            // (2% equilibrium band; fail-safe neutral without a valid range).
            private int SMC15_PDOf(double price, int si)
            {
                if (!SMC15_states[si].rangeValid) return (int)SMC15_PD.SMC15_PD_EQ;
                double hi = SMC15_states[si].rangeHigh, lo = SMC15_states[si].rangeLow, eq = SMC15_states[si].rangeEQ;
                double band = 0.02 * (hi - lo);
                if (band <= 0.0) return (int)SMC15_PD.SMC15_PD_EQ;
                if (price < eq - band) return (int)SMC15_PD.SMC15_PD_DISCOUNT;
                if (price > eq + band) return (int)SMC15_PD.SMC15_PD_PREMIUM;
                return (int)SMC15_PD.SMC15_PD_EQ;
            }

            // MQL5:2478. 4.4 Daily/weekly/Asian pool slots (prices refresh every
            // update; swept flags reset only on a new day). W1 comes from the D1
            // lease via SMC15_PriorWeek (no W1 lease exists).
            private void SMC15_UpdateDailyPools(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                double pwh = 0.0, pwl = 0.0;
                SMC15_PriorWeek(S, ref pwh, ref pwl);
                SMC15_states[si].pools[0].kind = (int)SMC15_POOL_KIND.POOL_PDH; SMC15_states[si].pools[0].price = DQ(S.d1, 1, 1);
                SMC15_states[si].pools[1].kind = (int)SMC15_POOL_KIND.POOL_PDL; SMC15_states[si].pools[1].price = DQ(S.d1, 1, 2);
                SMC15_states[si].pools[2].kind = (int)SMC15_POOL_KIND.POOL_PWH; SMC15_states[si].pools[2].price = pwh;
                SMC15_states[si].pools[3].kind = (int)SMC15_POOL_KIND.POOL_PWL; SMC15_states[si].pools[3].price = pwl;
                SMC15_states[si].pools[4].kind = (int)SMC15_POOL_KIND.POOL_ASIA_H; SMC15_states[si].pools[4].price = (SMC15_states[si].asiaValid ? SMC15_states[si].asiaHigh : 0.0);
                SMC15_states[si].pools[5].kind = (int)SMC15_POOL_KIND.POOL_ASIA_L; SMC15_states[si].pools[5].price = (SMC15_states[si].asiaValid ? SMC15_states[si].asiaLow : 0.0);
            }

            // Live bid for the cluster scan (0.0 when the symbol is unreachable).
            private double SMC15_Bid(string sym)
            {
                try
                {
                    Symbol sy = SafeGetSymbol(sym);
                    if (sy != null) return sy.Bid;
                }
                catch { }
                return 0.0;
            }

            // MQL5:2488. 4.5 Equal-high/low clusters: local extremes (2 bars
            // each side) with >= 1 ATR-tolerance touch; nearest EQH above /
            // EQL below the bid win slots 6/7.
            private void SMC15_UpdateClusters(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                List<MqlRates> s = S.mDoc;
                int L = InpSMC15_ClusterLookback;
                if (L < 10 || DQCount(s) < L + 4) return;
                double atr = SMC15_ATR(s, 14);
                if (atr <= 0.0) return;
                double tol = atr * InpSMC15_EqTolATR;
                double bid = SMC15_Bid(sym);
                if (bid <= 0.0) bid = DQ(s, 1, 3);
                if (bid <= 0.0) return;
                double bestH = 0.0, bestL = 0.0;
                for (int i = 2; i < L - 1; i++)
                {
                    double h = DQ(s, i, 1);
                    if (h > 0.0 && h > DQ(s, i - 1, 1) && h > DQ(s, i - 2, 1) &&
                        h >= DQ(s, i + 1, 1) && h >= DQ(s, i + 2, 1))
                    {
                        int cnt = 0;
                        for (int j = 2; j < L - 1; j++)
                        { if (j == i) continue; double h2 = DQ(s, j, 1); if (h2 > 0.0 && MqlMath.MathAbs(h2 - h) <= tol) cnt++; }
                        if (cnt >= 1 && h > bid && (bestH == 0.0 || h < bestH)) bestH = h;
                    }
                    double l = DQ(s, i, 2);
                    if (l > 0.0 && l < DQ(s, i - 1, 2) && l < DQ(s, i - 2, 2) &&
                        l <= DQ(s, i + 1, 2) && l <= DQ(s, i + 2, 2))
                    {
                        int cnt = 0;
                        for (int j = 2; j < L - 1; j++)
                        { if (j == i) continue; double l2 = DQ(s, j, 2); if (l2 > 0.0 && MqlMath.MathAbs(l2 - l) <= tol) cnt++; }
                        if (cnt >= 1 && l < bid && (bestL == 0.0 || l > bestL)) bestL = l;
                    }
                }
                SMC15_states[si].pools[6].kind = (int)SMC15_POOL_KIND.POOL_EQH; SMC15_states[si].pools[6].price = bestH;
                SMC15_states[si].pools[7].kind = (int)SMC15_POOL_KIND.POOL_EQL; SMC15_states[si].pools[7].price = bestL;
            }

            // MQL5:2524. 4.4 + 4.5 Sessions: day rollover resets the Asian range
            // and all swept flags; each new H1 bar rebuilds the Asian range
            // from today's H1 bars inside the Asian window (H1 lease).
            private void SMC15_UpdateSessions(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                DateTime now = TimeCurrent();
                int day = now.Year * 1000 + now.DayOfYear;
                bool newDay = (day != SMC15_states[si].dayStamp);
                if (newDay)
                {
                    SMC15_states[si].dayStamp = day;
                    SMC15_states[si].asiaHigh = 0.0; SMC15_states[si].asiaLow = 0.0; SMC15_states[si].asiaValid = false;
                    SMC15_states[si].manipExtreme = 0.0; SMC15_states[si].manipValid = false;
                    for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++)
                    { SMC15_states[si].pools[k].swept = false; SMC15_states[si].pools[k].sweepTime = Unix0; }
                }
                DateTime h1 = DQTime(S.h1, 0);
                if (h1 > Unix0 && h1 != SMC15_states[si].lastH1Bar)
                {
                    SMC15_states[si].lastH1Bar = h1;
                    double ah = 0.0, al = 0.0;
                    for (int i = 1; i <= 24; i++)
                    {
                        DateTime bt = DQTime(S.h1, i);
                        if (bt <= Unix0) break;
                        if (bt.Year * 1000 + bt.DayOfYear != day) break;
                        if (SMC15_HourInWindow(bt.Hour, InpSMC15_AsiaStartH, InpSMC15_AsiaEndH))
                        {
                            double hhp = DQ(S.h1, i, 1), llp = DQ(S.h1, i, 2);
                            if (hhp > 0.0 && (ah == 0.0 || hhp > ah)) ah = hhp;
                            if (llp > 0.0 && (al == 0.0 || llp < al)) al = llp;
                        }
                    }
                    if (ah > 0.0 && al > 0.0)
                    {
                        SMC15_states[si].asiaHigh = ah; SMC15_states[si].asiaLow = al; SMC15_states[si].asiaValid = true;
                        SMC15_Log(ElsConstants.SMC15_C_ASIA_RANGE, sym, MqlString.StringFormat("Asian range {0} / {1}",
                            MqlString.DoubleToString(al, S.digits), MqlString.DoubleToString(ah, S.digits)));
                    }
                    if (newDay) SMC15_UpdateClusters(sym, si);
                }
                SMC15_UpdateDailyPools(sym, si);
            }

            // MQL5:2572. 4.5 + 4.8 Pool sweep detection on the last closed
            // doctrine bar + Power-of-3: an Asian-pool sweep during London
            // marks manipulation done.
            private void SMC15_CheckPoolSweeps(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                double bh = DQ(S.mDoc, 1, 1), bl = DQ(S.mDoc, 1, 2);
                if (bh <= 0.0 || bl <= 0.0) return;
                for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++)
                {
                    double price = SMC15_states[si].pools[k].price;
                    if (price <= 0.0 || SMC15_states[si].pools[k].swept) continue;
                    bool hit;
                    if (k == (int)SMC15_POOL_KIND.POOL_PDH || k == (int)SMC15_POOL_KIND.POOL_PWH ||
                        k == (int)SMC15_POOL_KIND.POOL_ASIA_H || k == (int)SMC15_POOL_KIND.POOL_EQH) hit = (bh >= price);
                    else hit = (bl <= price);
                    if (hit)
                    {
                        SMC15_states[si].pools[k].swept = true;
                        SMC15_states[si].pools[k].sweepTime = DQTime(S.mDoc, 1);
                        SMC15_Log(ElsConstants.SMC15_C_POOL_SWEPT, sym, MqlString.StringFormat("{0} swept @ {1}",
                            SMC15_PoolTag(k), MqlString.DoubleToString(price, S.digits)));
                        if ((k == (int)SMC15_POOL_KIND.POOL_ASIA_L || k == (int)SMC15_POOL_KIND.POOL_ASIA_H) && SMC15_InLondonKZ())
                        { SMC15_states[si].manipExtreme = price; SMC15_states[si].manipValid = true; }
                    }
                }
            }

            // MQL5:2603. 4.x Doctrine-TF FVG tracker (no repaint): 3-candle gaps
            // on CLOSED bars (A=3, C=1); a zone dies on a CLOSING trade-through
            // of its far edge or by TF-bar age. Oldest evicted past the cap.
            private void SMC15_UpdateFVGs(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                List<MqlRates> s = S.mDoc;
                if (DQCount(s) < 5) return;
                double aH = DQ(s, 3, 1), aL = DQ(s, 3, 2);
                double cH = DQ(s, 1, 1), cL = DQ(s, 1, 2);
                DateTime ct = DQTime(s, 1);
                if (aH <= 0.0 || aL <= 0.0 || cH <= 0.0 || cL <= 0.0 || ct <= Unix0) return;
                double nLo = 0.0, nHi = 0.0;
                int nDir = 0;
                if (aH < cL) { nLo = aH; nHi = cL; nDir = +1; }
                else if (aL > cH) { nLo = cH; nHi = aL; nDir = -1; }
                if (nDir != 0 && nHi > nLo)
                {
                    bool dup = false;
                    for (int k = 0; k < SMC15_states[si].fvgCount && !dup; k++)
                        if (SMC15_states[si].fvgT[k] == ct) dup = true;
                    if (!dup)
                    {
                        if (SMC15_states[si].fvgCount >= ElsConstants.SMC15_FVG_MAX)
                        {
                            for (int k = 0; k < ElsConstants.SMC15_FVG_MAX - 1; k++)
                            {
                                SMC15_states[si].fvgLo[k] = SMC15_states[si].fvgLo[k + 1];
                                SMC15_states[si].fvgHi[k] = SMC15_states[si].fvgHi[k + 1];
                                SMC15_states[si].fvgDir[k] = SMC15_states[si].fvgDir[k + 1];
                                SMC15_states[si].fvgT[k] = SMC15_states[si].fvgT[k + 1];
                            }
                            SMC15_states[si].fvgCount = ElsConstants.SMC15_FVG_MAX - 1;
                        }
                        int q = SMC15_states[si].fvgCount;
                        SMC15_states[si].fvgLo[q] = nLo; SMC15_states[si].fvgHi[q] = nHi;
                        SMC15_states[si].fvgDir[q] = nDir; SMC15_states[si].fvgT[q] = ct;
                        SMC15_states[si].fvgCount++;
                    }
                }
                // lifecycle: TF-bar expiry + close-through invalidation (compact).
                double c1 = DQ(s, 1, 3);
                double maxAgeSec = (double)InpIFVGHTFFVGMaxAge * SMC15_DocSecs(S);
                int keep = 0;
                for (int k = 0; k < SMC15_states[si].fvgCount; k++)
                {
                    bool live = true;
                    if ((ct - SMC15_states[si].fvgT[k]).TotalSeconds > maxAgeSec) live = false;
                    else if (c1 > 0.0)
                    {
                        if (SMC15_states[si].fvgDir[k] > 0 && c1 < SMC15_states[si].fvgLo[k]) live = false;
                        if (SMC15_states[si].fvgDir[k] < 0 && c1 > SMC15_states[si].fvgHi[k]) live = false;
                    }
                    if (live)
                    {
                        if (keep != k)
                        {
                            SMC15_states[si].fvgLo[keep] = SMC15_states[si].fvgLo[k];
                            SMC15_states[si].fvgHi[keep] = SMC15_states[si].fvgHi[k];
                            SMC15_states[si].fvgDir[keep] = SMC15_states[si].fvgDir[k];
                            SMC15_states[si].fvgT[keep] = SMC15_states[si].fvgT[k];
                        }
                        keep++;
                    }
                }
                SMC15_states[si].fvgCount = keep;
            }

            // MQL5:2646. 4.1 IDM sweep tracking on registered zones (a swept
            // IDM validates the OB; zones older than 3 days are consumed).
            private void SMC15_UpdateZoneSweeps(string sym, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                int n = SMC15_zones.Count;
                if (n == 0) return;
                double bh = DQ(S.mDoc, 1, 1), bl = DQ(S.mDoc, 1, 2);
                DateTime bt = DQTime(S.mDoc, 0);
                if (bh <= 0.0 || bl <= 0.0 || bt <= Unix0) return;
                double slack = SMC15_states[si].atrTF * InpSMC15_IDMSlackATR;
                for (int z = 0; z < n; z++)
                {
                    if (SMC15_zones[z].consumed || SMC15_zones[z].symbol != sym) continue;
                    if ((bt - SMC15_zones[z].created).TotalSeconds > 3 * 86400) { SMC15_zones[z].consumed = true; continue; }
                    if (SMC15_zones[z].idmLevel > 0.0 && !SMC15_zones[z].idmSwept)
                    {
                        if (SMC15_zones[z].dir == (int)SMC15_DIR.SMC15_LONG && bl <= SMC15_zones[z].idmLevel - slack)
                        {
                            SMC15_zones[z].idmSwept = true;
                            SMC15_Log(ElsConstants.SMC15_C_IDM_SWEPT, sym, MqlString.StringFormat("IDM {0} swept -> OB validated",
                                MqlString.DoubleToString(SMC15_zones[z].idmLevel, S.digits)));
                        }
                        if (SMC15_zones[z].dir == (int)SMC15_DIR.SMC15_SHORT && bh >= SMC15_zones[z].idmLevel + slack)
                        {
                            SMC15_zones[z].idmSwept = true;
                            SMC15_Log(ElsConstants.SMC15_C_IDM_SWEPT, sym, MqlString.StringFormat("IDM {0} swept -> OB validated",
                                MqlString.DoubleToString(SMC15_zones[z].idmLevel, S.digits)));
                        }
                    }
                }
            }

            // MQL5:2692. 4.10 Imbalance footprint check for a zone (an
            // overlapping doctrine-TF FVG or a 1.5-ATR displacement leg).
            private bool SMC15_ZoneHasImbalance(string sym, SMC15_DIR dir, double zh, double zl, double atr)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return false;
                List<MqlRates> s = S.mDoc;
                if (DQCount(s) < 16) return false;
                for (int i = 1; i <= 10; i++)
                {
                    if (dir == SMC15_DIR.SMC15_LONG)
                    {
                        double bottom = DQ(s, i + 2, 1), top = DQ(s, i, 2);
                        if (top > bottom && bottom <= zh && zl <= top) return true;
                        double o = DQ(s, i, 0), c = DQ(s, i, 3), h = DQ(s, i, 1), l = DQ(s, i, 2);
                        if (atr > 0.0 && (h - l) >= 1.5 * atr && c > o && l <= zh && h >= zl) return true;
                    }
                    else
                    {
                        double bottom = DQ(s, i, 2), top = DQ(s, i + 2, 1);
                        if (top > bottom && bottom <= zh && zl <= top) return true;
                        double o = DQ(s, i, 0), c = DQ(s, i, 3), h = DQ(s, i, 1), l = DQ(s, i, 2);
                        if (atr > 0.0 && (h - l) >= 1.5 * atr && c < o && l <= zh && h >= zl) return true;
                    }
                }
                return false;
            }

            // MQL5:2719. Zone registry lookup (symbol + dir + bounds, 3-point tol).
            private int SMC15_FindZone(string sym, SMC15_DIR dir, double zoneHigh, double zoneLow)
            {
                SymCtx S = SMC15_Ctx(sym);
                double tol = 3.0 * ((S != null && S.point > 0.0) ? S.point : 0.0);
                if (tol <= 0.0) tol = 0.00001;
                int n = SMC15_zones.Count;
                for (int i = n - 1; i >= 0; i--)
                {
                    if (SMC15_zones[i].consumed) continue;
                    if (SMC15_zones[i].symbol != sym || SMC15_zones[i].dir != (int)dir) continue;
                    if (MqlMath.MathAbs(SMC15_zones[i].high - zoneHigh) <= tol && MqlMath.MathAbs(SMC15_zones[i].low - zoneLow) <= tol)
                        return i;
                }
                return -1;
            }

            // MQL5:2738. 4.2 Zone classification at creation (FRESH push):
            // IDM / imbalance / tier / P-D. Ring-capped registry.
            private void SMC15_OnZoneCreated(string sym, SMC15_DIR dir, double zoneHigh, double zoneLow)
            {
                if (!InpSMC15_Enable) return;
                if (zoneHigh <= zoneLow) return;
                if (SMC15_FindZone(sym, dir, zoneHigh, zoneLow) >= 0) return;
                int si = SMC15_StateIndex(sym);
                SymCtx S = SMC15_Ctx(sym);
                SMC15_ZoneVerdict v = new SMC15_ZoneVerdict();
                v.symbol = sym; v.dir = (int)dir; v.high = zoneHigh; v.low = zoneLow;
                v.created = (S != null) ? DQTime(S.mDoc, 0) : TimeCurrent();
                v.consumed = false;
                v.hasImbalance = SMC15_ZoneHasImbalance(sym, dir, zoneHigh, zoneLow, SMC15_states[si].atrTF);
                v.idmLevel = 0.0; v.idmSwept = false;
                if (SMC15_states[si].idmValid && SMC15_states[si].idmLevel > 0.0)
                {
                    double idm = SMC15_states[si].idmLevel;
                    double span = zoneHigh - zoneLow;
                    if (dir == SMC15_DIR.SMC15_LONG && idm <= zoneLow + 0.25 * span) v.idmLevel = idm;
                    if (dir == SMC15_DIR.SMC15_SHORT && idm >= zoneHigh - 0.25 * span) v.idmLevel = idm;
                }
                if (v.idmLevel > 0.0) v.tier = (int)SMC15_TIER.SMC15_TIER_1;
                else if (v.hasImbalance) v.tier = (int)SMC15_TIER.SMC15_TIER_2;
                else v.tier = (int)SMC15_TIER.SMC15_TIER_3;
                v.pdSide = SMC15_PDOf((zoneHigh + zoneLow) / 2.0, si);
                int n = SMC15_zones.Count;
                if (n < ElsConstants.SMC15_ZONE_CAP) SMC15_zones.Add(v);
                else { SMC15_zones[SMC15_zoneNext] = v; SMC15_zoneNext = (SMC15_zoneNext + 1) % ElsConstants.SMC15_ZONE_CAP; }
                SMC15_Log(ElsConstants.SMC15_C_TIER, sym, MqlString.StringFormat("zone {0} [{1}-{2}] -> T{3}  idm={4}  imb={5}",
                    (dir == SMC15_DIR.SMC15_LONG ? "LONG" : "SHORT"),
                    MqlString.DoubleToString(zoneLow, (S != null) ? S.digits : 5),
                    MqlString.DoubleToString(zoneHigh, (S != null) ? S.digits : 5),
                    MqlString.IntegerToString(v.tier),
                    MqlString.DoubleToString(v.idmLevel, (S != null) ? S.digits : 5),
                    (v.hasImbalance ? "Y" : "N")));
            }

            // MQL5:2770. 4.12 Nearest opposing liquidity pool (primary target
            // magnet): nearest UNSWEPT pool wins, else nearest pool of any state.
            private double SMC15_NearestOpposingPool(string sym, SMC15_DIR dir, double entry, int si)
            {
                SymCtx S = SMC15_Ctx(sym);
                double pt = (S != null && S.point > 0.0) ? S.point : 0.0;
                if (pt <= 0.0) pt = 0.00001;
                double bestUnswept = 0.0, bestAny = 0.0;
                for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++)
                {
                    double p = SMC15_states[si].pools[k].price;
                    if (p <= 0.0) continue;
                    if (dir == SMC15_DIR.SMC15_LONG && p > entry + pt)
                    {
                        if (!SMC15_states[si].pools[k].swept && (bestUnswept == 0.0 || p < bestUnswept)) bestUnswept = p;
                        if (bestAny == 0.0 || p < bestAny) bestAny = p;
                    }
                    if (dir == SMC15_DIR.SMC15_SHORT && p < entry - pt)
                    {
                        if (!SMC15_states[si].pools[k].swept && (bestUnswept == 0.0 || p > bestUnswept)) bestUnswept = p;
                        if (bestAny == 0.0 || p > bestAny) bestAny = p;
                    }
                }
                if (bestUnswept > 0.0) return bestUnswept;
                return bestAny;
            }

            // MQL5:2797. 4.9 Nearest UNFILLED IFC (doctrine FVG) on the
            // entry->target path (intermediate magnet; 0 = none).
            private double SMC15_PathIFC(string sym, SMC15_DIR dir, double entry, double liqTarget)
            {
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return 0.0;
                List<MqlRates> s = S.mDoc;
                int look = 40;
                if (DQCount(s) < look + 4) return 0.0;
                if (dir == SMC15_DIR.SMC15_LONG)
                {
                    double best = 0.0;
                    for (int i = 1; i <= look; i++)
                    {
                        double bottom = DQ(s, i + 2, 1), top = DQ(s, i, 2);
                        if (bottom <= 0.0 || top <= bottom) continue;
                        double mn = double.MaxValue;
                        for (int j = 1; j < i; j++) { double l = DQ(s, j, 2); if (l > 0.0 && l < mn) mn = l; }
                        if (mn <= bottom) continue;
                        if (bottom > entry && bottom < liqTarget && (best == 0.0 || bottom < best)) best = bottom;
                    }
                    return best;
                }
                double bestS = 0.0;
                for (int i = 1; i <= look; i++)
                {
                    double top = DQ(s, i + 2, 2), bottom = DQ(s, i, 1);
                    if (top <= 0.0 || top <= bottom) continue;
                    double mx = -double.MaxValue;
                    for (int j = 1; j < i; j++) { double h = DQ(s, j, 1); if (h > 0.0 && h > mx) mx = h; }
                    if (mx >= top) continue;
                    if (top < entry && top > liqTarget && (bestS == 0.0 || top > bestS)) bestS = top;
                }
                return bestS;
            }

            // MQL5:2832. 4.6 SMT-lite divergence: my fresh extreme unconfirmed
            // by the partner. Partner resolves through the scanned universe;
            // fail-safe false when absent (the documented neutral).
            private bool SMC15_SMTDivergence(string sym, string partner, SMC15_DIR dir)
            {
                if (MqlString.StringLen(partner) == 0) return false;
                SymCtx S = SMC15_Ctx(sym);
                SymCtx P = SMC15_Ctx(partner);
                if (S == null || P == null) return false;
                int N = InpSMC15_SMTBars, W = InpSMC15_SMTWindow;
                if (N < 5 || W < 1) return false;
                if (DQCount(S.mDoc) < N + 2 || DQCount(P.mDoc) < N + 2) return false;
                int myIdx = 0, parIdx = 0;
                if (dir == SMC15_DIR.SMC15_LONG)
                {
                    double myV = double.MaxValue, parV = double.MaxValue;
                    for (int i = 1; i <= N; i++)
                    {
                        double a = DQ(S.mDoc, i, 2); if (a > 0.0 && a < myV) { myV = a; myIdx = i; }
                        double b = DQ(P.mDoc, i, 2); if (b > 0.0 && b < parV) { parV = b; parIdx = i; }
                    }
                    if (myIdx < 1 || myIdx > W) return false;
                    return (parIdx - myIdx) > W;
                }
                double myV2 = -double.MaxValue, parV2 = -double.MaxValue;
                for (int i = 1; i <= N; i++)
                {
                    double a = DQ(S.mDoc, i, 1); if (a > 0.0 && a > myV2) { myV2 = a; myIdx = i; }
                    double b = DQ(P.mDoc, i, 1); if (b > 0.0 && b > parV2) { parV2 = b; parIdx = i; }
                }
                if (myIdx < 1 || myIdx > W) return false;
                return (parIdx - myIdx) > W;
            }

            // MQL5:2864. 4.8 AMD distribution phase: manipulation done (Asian
            // sweep in London) on the right side of entry, inside a kill zone.
            private bool SMC15_IsDistribution(SMC15_DIR dir, double entry, int si)
            {
                if (!SMC15_states[si].manipValid) return false;
                double mx = SMC15_states[si].manipExtreme;
                if (mx <= 0.0) return false;
                if (dir == SMC15_DIR.SMC15_LONG && !(mx < entry)) return false;
                if (dir == SMC15_DIR.SMC15_SHORT && !(mx > entry)) return false;
                return SMC15_InKillZone();
            }

            // MQL5:2877. 4.12 RR helper (computed & reported, not fixed).
            private double SMC15_RR(double entry, double sl, double target, SMC15_DIR dir)
            {
                if (entry <= 0.0 || sl <= 0.0 || target <= 0.0) return 0.0;
                if (dir == SMC15_DIR.SMC15_LONG)
                { if (sl >= entry || target <= entry) return 0.0; return (target - entry) / (entry - sl); }
                if (sl <= entry || target >= entry) return 0.0;
                return (entry - target) / (sl - entry);
            }

            // MQL5:2891. Gate reset (passthrough defaults; tier 3 = unproven).
            private void SMC15_ResetGate(SMC15_Gate g)
            {
                g.allowed = true; g.blockCode = 0; g.reason = "OK"; g.scoreAdjust = 0.0;
                g.tier = (int)SMC15_TIER.SMC15_TIER_3; g.idmSwept = false; g.pdSide = (int)SMC15_PD.SMC15_PD_EQ;
                g.htfBias = (int)SMC15_BIAS.SMC15_BIAS_NONE; g.inKillZone = false; g.smtDivergence = false;
                g.target = 0.0; g.ifcTarget = 0.0;
            }

            // MQL5:2899. THE GATE - call where a candidate signal is finalized
            // (before scoring/order send). v3.16: the doctrine DEGRADES the
            // score, it never vetoes - every former hard block is a bounded
            // penalty inside the MaxScoreAdj budget. Returns the gate verdict
            // (always allowed=true in v3.16) + score adjust + pool target + IFC.
            private SMC15_Gate SMC15_GateEntry(string sym, SMC15_DIR dir, double entry, double zHigh, double zLow)
            {
                SMC15_Gate g = new SMC15_Gate();
                SMC15_ResetGate(g);
                if (!InpSMC15_Enable) return g;
                int si = SMC15_StateIndex(sym);
                int zi = SMC15_FindZone(sym, dir, zHigh, zLow);
                if (zi < 0) { SMC15_OnZoneCreated(sym, dir, zHigh, zLow); zi = SMC15_FindZone(sym, dir, zHigh, zLow); }
                int tier = (int)SMC15_TIER.SMC15_TIER_3;
                double idmL = 0.0;
                bool idmSwept = false, hasImb = false;
                if (zi >= 0)
                {
                    tier = SMC15_zones[zi].tier; idmL = SMC15_zones[zi].idmLevel;
                    idmSwept = SMC15_zones[zi].idmSwept; hasImb = SMC15_zones[zi].hasImbalance;
                }
                g.tier = tier; g.idmSwept = idmSwept;
                //--- context
                g.pdSide = SMC15_PDOf(entry, si);
                bool pdAligned = (dir == SMC15_DIR.SMC15_LONG ? (g.pdSide == (int)SMC15_PD.SMC15_PD_DISCOUNT || g.pdSide == (int)SMC15_PD.SMC15_PD_EQ)
                                                              : (g.pdSide == (int)SMC15_PD.SMC15_PD_PREMIUM || g.pdSide == (int)SMC15_PD.SMC15_PD_EQ));
                g.htfBias = SMC15_states[si].htfBias;
                bool biasAligned = (g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_NONE) ? true
                    : (dir == SMC15_DIR.SMC15_LONG ? g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_BULL : g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_BEAR);
                g.inKillZone = SMC15_InKillZone();
                g.smtDivergence = (InpSMC15_UseSMT ? SMC15_SMTDivergence(sym, InpSMC15_SMTPartner, dir) : false);
                bool amdOK = (InpSMC15_UsePo3 ? SMC15_IsDistribution(dir, entry, si) : false);
                int confl = 0;
                if (pdAligned && SMC15_states[si].rangeValid) confl++;
                if (g.inKillZone) confl++;
                if (biasAligned && g.htfBias != (int)SMC15_BIAS.SMC15_BIAS_NONE) confl++;
                if (g.smtDivergence) confl++;
                if (amdOK) confl++;
                //--- quality gates (soft penalties inside the budget)
                if (InpSMC15_StrictImbalance && !hasImb)
                { g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_IMB; g.reason = "no imbalance footprint (soft)"; }
                if (InpSMC15_UseIDM && idmL > 0.0 && !idmSwept)
                { g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_IDM; g.reason = "IDM not swept yet (soft)"; }
                if (InpSMC15_UseTiers && tier == (int)SMC15_TIER.SMC15_TIER_3 && confl < InpSMC15_Tier3Confluences)
                {
                    g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_T3;
                    g.reason = MqlString.StringFormat("T3 confluences {0}/{1} (soft)",
                        MqlString.IntegerToString(confl), MqlString.IntegerToString(InpSMC15_Tier3Confluences));
                }
                if (InpSMC15_UsePD && SMC15_states[si].rangeValid && !pdAligned)
                {
                    g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_PD; g.reason = "wrong side of equilibrium (soft)";
                    SMC15_Log(ElsConstants.SMC15_C_PD_STATE, sym, "penalized: " + g.reason);
                }
                if (InpSMC15_StructBias && g.htfBias != (int)SMC15_BIAS.SMC15_BIAS_NONE && !biasAligned)
                { g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_BIAS; g.reason = "counter HTF structure (soft)"; }
                if (InpSMC15_UseSessions && !g.inKillZone)
                { g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_KZ; g.reason = "outside kill zones (soft)"; }
                //--- bonuses (bounded, in-budget)
                if (InpSMC15_UsePD && SMC15_states[si].rangeValid && pdAligned)
                {
                    double half = (SMC15_states[si].rangeHigh - SMC15_states[si].rangeLow) / 2.0;
                    if (half > 0.0)
                    {
                        double depth = (dir == SMC15_DIR.SMC15_LONG ? (SMC15_states[si].rangeEQ - entry) / half
                                                                   : (entry - SMC15_states[si].rangeEQ) / half);
                        depth = MqlMath.MathMax(0.0, MqlMath.MathMin(1.0, depth));
                        g.scoreAdjust += 5.0 * depth;
                    }
                }
                if (InpSMC15_UseTiers)
                { if (tier == (int)SMC15_TIER.SMC15_TIER_1) g.scoreAdjust += 5.0; else if (tier == (int)SMC15_TIER.SMC15_TIER_3) g.scoreAdjust -= 5.0; }
                if (g.smtDivergence) { g.scoreAdjust += 5.0; SMC15_Log(ElsConstants.SMC15_C_SMT, sym, "SMT divergence confirmed"); }
                if (amdOK) { g.scoreAdjust += 5.0; SMC15_Log(ElsConstants.SMC15_C_AMD, sym, "AMD distribution alignment"); }
                double cap = (double)InpSMC15_MaxScoreAdj;
                g.scoreAdjust = MqlMath.MathMax(-cap, MqlMath.MathMin(cap, g.scoreAdjust));
                //--- targets
                if (InpSMC15_UsePools) g.target = SMC15_NearestOpposingPool(sym, dir, entry, si);
                if (InpSMC15_UseIFCTargets && g.target > 0.0)
                {
                    g.ifcTarget = SMC15_PathIFC(sym, dir, entry, g.target);
                    if (g.ifcTarget > 0.0)
                        SMC15_Log(ElsConstants.SMC15_C_IFC_TARGET, sym, MqlString.StringFormat("IFC magnet {0} before target {1}",
                            MqlString.DoubleToString(g.ifcTarget, 5), MqlString.DoubleToString(g.target, 5)));
                }
                if (InpSMC15_Verbose)
                    SMC15_Log(ElsConstants.SMC15_C_TIER, sym, MqlString.StringFormat("gate OK T{0} score{1} pd={2} kz={3} bias={4} tgt={5}",
                        MqlString.IntegerToString(tier),
                        (g.scoreAdjust >= 0.0 ? "+" : "") + MqlString.DoubleToString(g.scoreAdjust, 1),
                        (g.pdSide == (int)SMC15_PD.SMC15_PD_DISCOUNT ? "D" : (g.pdSide == (int)SMC15_PD.SMC15_PD_PREMIUM ? "P" : "EQ")),
                        (g.inKillZone ? "Y" : "N"),
                        (g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_BULL ? "BULL" : (g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_BEAR ? "BEAR" : "-")),
                        MqlString.DoubleToString(g.target, 5)));
                SMC15_lastGate = g; SMC15_lastGateSym = sym; SMC15_lastGateTime = TimeCurrent();
                return g;
            }

            // MQL5:2990. Per-bar doctrine engine update (self-throttling):
            // no-ops unless a new doctrine-TF bar has formed.
            private void SMC15_Update(string sym)
            {
                if (!InpSMC15_Enable) return;
                if (MqlString.StringLen(sym) == 0) return;
                int si = SMC15_StateIndex(sym);
                SymCtx S = SMC15_Ctx(sym);
                if (S == null) return;
                DateTime t0 = DQTime(S.mDoc, 0);
                if (t0 <= Unix0) return;
                if (SMC15_states[si].lastTFBar == t0) return;
                SMC15_states[si].lastTFBar = t0;
                SMC15_states[si].atrTF = SMC15_ATR(S.mDoc, 14);
                SMC15_UpdateSwingsTF(sym, si);
                SMC15_UpdateBOSTF(sym, si);
                SMC15_UpdateFVGs(sym, si);
                SMC15_UpdateZoneSweeps(sym, si);
                SMC15_CheckPoolSweeps(sym, si);
                SMC15_UpdateSessions(sym, si);
                SMC15_UpdateHTF(sym, si);
            }

            // MQL5:3013. Preflight (codes 25-36): bad doctrine inputs refuse to
            // start the bot instead of failing per-candidate. The MQL5 _Symbol
            // log context becomes the first scanned symbol (diagnostic only).
            private bool SMC15_Preflight()
            {
                string ctxSym = (g_symCount > 0) ? g_ctx[0].sym : "-";
                bool ok = true;
                if (InpSMC15_AsiaStartH < 0 || InpSMC15_AsiaStartH > 23 ||
                    InpSMC15_AsiaEndH < 1 || InpSMC15_AsiaEndH > 24 ||
                    InpSMC15_AsiaStartH >= InpSMC15_AsiaEndH)
                { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "bad Asian window inputs"); }
                if (InpSMC15_LondonKZStart >= InpSMC15_LondonKZEnd || InpSMC15_NYKZStart >= InpSMC15_NYKZEnd)
                { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "bad Kill Zone inputs"); }
                if (InpSMC15_UTCOffset != -99 && (InpSMC15_UTCOffset < -14 || InpSMC15_UTCOffset > 14))
                { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "UTC offset out of range"); }
                if (InpSMC15_SwingBars < 1 || InpSMC15_SwingBars > 10)
                { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "swing bars out of range"); }
                if (InpSMC15_MaxScoreAdj < 0 || InpSMC15_MaxScoreAdj > 50)
                { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "score adjustment cap out of range"); }
                if (InpSMC15_UseSMT && MqlString.StringLen(InpSMC15_SMTPartner) > 0)
                {
                    if (SafeGetSymbol(InpSMC15_SMTPartner) == null)
                    { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "SMT partner unavailable: " + InpSMC15_SMTPartner); }
                }
                SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, (ok ? "preflight OK" : "preflight FAILED"));
                return ok;
            }

            // MQL5:3037. Doctrine init (called from ModuleInitD4).
            private bool SMC15_Init()
            {
                if (!InpSMC15_Enable)
                { _log.Print("[SMC15] master switch OFF - reproducing v3.14 behavior exactly"); return true; }
                if (!SMC15_Preflight()) return false;
                int off = SMC15_GmtOff();
                _log.Print("[SMC15] " + SMC15_Version() + " active (modules 4.1-4.12, gates fail-safe)  UTC-off " +
                    (InpSMC15_UTCOffset <= -99 ? "auto" : "fixed") + "=" + MqlString.IntegerToString(off));
                return true;
            }
        }

    // ---- Engines/ScoreEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:22194. Causal-chain composition: anchor on the freshest live
            // sweep track, then displacement (explicit edge, else temporal
            // coherence), structure break, zone. Returns the chain length 0..5.
            private int BuildEventChain(SymCtx S, int dir, DateTime now, ref int chainId,
                out ulong outPool, out ulong outSweep, out ulong outDisp, out ulong outBreak,
                out int outZone)
            {
                chainId = 0; outPool = 0; outSweep = 0; outDisp = 0; outBreak = 0; outZone = 0;
                if (!InpChainDedupEnable) return 0;

                int window = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);
                int best = -1;
                for (int m = 0; m < S.swTrackCount; m++)
                {
                    if (S.swTrack[m].dir != dir) continue;
                    if (S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_NONE || S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_EXPIRED) continue;
                    if (AgeBars(S.swTrack[m].tSweep, now) > window) continue;
                    if (best < 0 || S.swTrack[m].tSweep > S.swTrack[best].tSweep) best = m;
                }
                DateTime t0 = Unix0;
                if (best >= 0)
                {
                    outSweep = (ulong)S.swTrack[best].id;
                    outPool = S.swTrack[best].pool_id;
                    t0 = S.swTrack[best].tSweep;
                    chainId = (int)MqlTime.ToUnix(t0);
                }

                int dIdx = -1;
                for (int k = S.dispCount - 1; k >= 0; k--)
                {
                    if (!S.disps[k].active || S.disps[k].dir != dir) continue;
                    if (InpEventGraphOn && outSweep > 0 && S.disps[k].assoc_sweep_id == outSweep)
                    { dIdx = k; break; }
                    if (t0 > Unix0 && S.disps[k].time >= t0 && AgeBars(t0, S.disps[k].time) <= ElsConstants.CHAIN_MAX_SPREAD)
                    { dIdx = k; break; }
                    if (t0 <= Unix0 && AgeBars(S.disps[k].time, now) <= 8)
                    { dIdx = k; break; }
                }
                if (dIdx >= 0)
                {
                    outDisp = S.disps[dIdx].disp_id;
                    if (chainId == 0) { t0 = S.disps[dIdx].time; chainId = (int)MqlTime.ToUnix(t0); }
                }

                for (int k = S.sbreakCount - 1; k >= 0; k--)
                {
                    if (!S.sbreak[k].active || S.sbreak[k].dir != dir) continue;
                    if (InpEventGraphOn && outSweep > 0 && S.sbreak[k].assoc_sweep_id == outSweep)
                    { outBreak = S.sbreak[k].break_id; break; }
                    if (t0 > Unix0 && S.sbreak[k].time >= t0 &&
                        AgeBars(t0, S.sbreak[k].time) <= ElsConstants.CHAIN_MAX_SPREAD)
                    { outBreak = S.sbreak[k].break_id; break; }
                }

                if (InpEventGraphOn && outDisp > 0)
                    for (int k = 0; k < S.zoneCount; k++)
                    {
                        if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                        if (S.zones[k].dir != dir) continue;
                        if (S.zones[k].origin_disp_id == outDisp)
                        { outZone = S.zones[k].id; break; }
                    }
                if (outZone == 0 && t0 > Unix0)
                    for (int k = 0; k < S.zoneCount; k++)
                    {
                        if (S.zones[k].state == ENUM_ZONE_STATE.ZONE_FILLED || S.zones[k].state == ENUM_ZONE_STATE.ZONE_EXPIRED) continue;
                        if (S.zones[k].dir != dir) continue;
                        if (S.zones[k].created >= t0 && AgeBars(t0, S.zones[k].created) <= ElsConstants.CHAIN_MAX_SPREAD)
                        { outZone = S.zones[k].id; break; }
                    }

                int len = 0;
                if (outPool > 0) len++;
                if (outSweep > 0) len++;
                if (outDisp > 0) len++;
                if (outBreak > 0) len++;
                if (outZone > 0) len++;
                return len;
            }

            // MQL5:22282. Causal discount: the SAME market move must not earn
            // independent full budgets in five factor buckets. The strongest
            // chained factor keeps full weight; followers scale 75/60/50/50%.
            private void ApplyChainDiscount(ConfluenceFactors f, int chainLen)
            {
                if (chainLen < 2) return;
                double[] v = new double[5];
                v[0] = f.sweep; v[1] = f.displacement; v[2] = f.structure; v[3] = f.fvg; v[4] = f.ob;
                int[] idx = new int[5];
                idx[0] = 0; idx[1] = 1; idx[2] = 2; idx[3] = 3; idx[4] = 4;
                for (int a = 0; a < 4; a++)
                    for (int b = a + 1; b < 5; b++)
                        if (v[idx[b]] > v[idx[a]]) { int tmp = idx[a]; idx[a] = idx[b]; idx[b] = tmp; }
                double[] disc = new double[5] { 1.00, 0.75, 0.60, 0.50, 0.50 };
                double[] nf = new double[5];
                for (int q = 0; q < 5; q++) nf[idx[q]] = v[idx[q]] * disc[q];
                f.sweep = nf[0]; f.displacement = nf[1]; f.structure = nf[2]; f.fvg = nf[3]; f.ob = nf[4];
            }

            // MQL5:22303. Environment modifier (Layer B): bounded [0.75..1.25]
            // multiplier from regime compatibility, session quality, volume regime,
            // spread percentile and the fast/slow guard.
            private double EnvironmentModifier(SymCtx S, ENUM_ARCHETYPE arch)
            {
                if (!InpEnvModifierEnable) return 1.0;
                double m = 1.0;
                if (InpRegimeEnable)
                {
                    bool cont = (arch == ENUM_ARCHETYPE.ARCH_BREAKOUT || arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST || arch == ENUM_ARCHETYPE.ARCH_SESS_DISP);
                    bool rev = (arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV || arch == ENUM_ARCHETYPE.ARCH_OB_REJECT ||
                                arch == ENUM_ARCHETYPE.ARCH_IFVG ||
                                arch == ENUM_ARCHETYPE.ARCH_VA_REV);
                    switch ((ENUM_REGIME)S.regime)
                    {
                        case ENUM_REGIME.REGIME_TRENDING: if (cont) m += 0.08; if (rev) m -= 0.06; break;
                        case ENUM_REGIME.REGIME_RANGING: if (rev) m += 0.08; if (cont) m -= 0.06; break;
                        case ENUM_REGIME.REGIME_EXPANSION: if (cont) m += 0.06; if (rev) m -= 0.10; break;
                        case ENUM_REGIME.REGIME_CONTRACTION: if (cont) m -= 0.08; if (rev) m -= 0.02; break;
                        case ENUM_REGIME.REGIME_TRANSITION: m -= 0.04; break;
                        default: break;
                    }
                    if (S.regimePending) m -= 0.04;
                }
                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) m += 0.05;
                else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_LOW) m -= 0.05;
                if (S.volRegime == ENUM_VOLUME_REGIME.VOL_ELEVATED) m += 0.03;
                else if (S.volRegime == ENUM_VOLUME_REGIME.VOL_THIN) m -= 0.03;
                else if (S.volRegime == ENUM_VOLUME_REGIME.VOL_EXTREME) m -= 0.02;
                if (S.spreadRingCount >= ElsConstants.SPREAD_RANK_MIN)
                {
                    if (S.spreadPctile >= 90) m -= 0.05;
                    else if (S.spreadPctile >= 75) m -= 0.02;
                    else if (S.spreadPctile <= 40) m += 0.03;
                }
                if (S.slowRange > 0.05)
                {
                    double fr = S.fastRange / S.slowRange;
                    if (fr > 1.5 && (arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV)) m -= 0.03;
                    if (fr < 0.7 && arch == ENUM_ARCHETYPE.ARCH_BREAKOUT) m -= 0.03;
                }
                if (InpRegimeSoftGate)
                {
                    double compatEnv = RegimeCompatScore(S, arch);
                    if (compatEnv < 0.75)
                        m -= 0.10 * (1.0 - MqlMath.Clamp((compatEnv - 0.05) / 0.70, 0.0, 1.0));
                }
                return MqlMath.Clamp(m, ElsConstants.ENV_MOD_MIN_DFLT, ElsConstants.ENV_MOD_MAX_DFLT);
            }

            // MQL5:18939. SECTION 29: UNIFIED SCORE. Ten structural factors +
            // D2/D3/D4/D6 indicator confluence, causal-chain composition, VWAP,
            // FlowForge participation, archetype quality bonuses, M2/M3 sweep
            // cross-links, environment modifier, contextual expectancy.
            private void ScoreCandidate(SymCtx S, SetupCandidate c)
            {
                ConfluenceFactors f = new ConfluenceFactors();
                DateTime now = TimeCurrent();
                MarketEvent ev;

                // factor 1: aligned liquidity sweep, freshness- and magnitude-weighted
                if (FindEvent(S, c.dir > 0 ? ENUM_EVENT_TYPE.EV_SWEEP_SSL : ENUM_EVENT_TYPE.EV_SWEEP_BSL, c.dir, now, InpSweepValidBars, out ev))
                {
                    double age_ratio = (double)AgeBars(ev.time, now) / (double)MqlMath.MathMax(1, InpSweepValidBars);
                    double fresh = 1.0 - MqlMath.Clamp(age_ratio, 0.0, 1.0);
                    double mag = MqlMath.Clamp(ev.strength / 3.0, 0.0, 1.0);
                    f.sweep = 15.0 * (0.45 + 0.35 * fresh + 0.20 * mag);
                }

                // factor 2: aligned displacement (quality-weighted blend)
                if (FindEvent(S, c.dir > 0 ? ENUM_EVENT_TYPE.EV_DISP_UP : ENUM_EVENT_TYPE.EV_DISP_DN, c.dir, now, 8, out ev))
                {
                    double fresh = 1.0 - MqlMath.Clamp((double)AgeBars(ev.time, now) / 8.0, 0.0, 1.0);
                    double mag = MqlMath.Clamp(ev.strength / 2.5, 0.0, 1.0);
                    int di = DisplacementFindIndex(S, ev.time, c.dir);
                    double dq = (di >= 0) ? S.disps[di].composite_score : 50.0;
                    f.displacement = 15.0 * (0.35 + 0.25 * fresh + 0.15 * mag + 0.25 * (dq / 100.0));
                }

                // factor 3: structure (persistent aligned bias + fresh-break bonus)
                if ((int)S.structState == (c.dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BULL : (int)ENUM_STRUCT_DIR.STRUCT_BEAR))
                {
                    f.structure = 8.0;
                    if (S.freshEvtDir == c.dir && AgeBars(S.freshEvtTime, now) <= 15)
                        f.structure += S.freshIsChoch ? 7.0 : 5.0;
                }
                else if (S.structState == ENUM_STRUCT_DIR.STRUCT_NEUTRAL)
                    f.structure = 3.0;

                // factor 4: aligned FVG zone (fresh preferred)
                ZoneObject z;
                if (GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, c.dir, InpFVGExpiryBars, now, out z))
                {
                    double age_ratio = (double)AgeBars(z.created, now) / (double)MqlMath.MathMax(1, InpFVGExpiryBars);
                    double fresh = 1.0 - MqlMath.Clamp(age_ratio, 0.0, 1.0);
                    f.fvg = (z.state == ENUM_ZONE_STATE.ZONE_RETESTED ? 8.0 : 10.0) * (0.70 + 0.30 * fresh);
                }

                // factor 5: aligned OB zone
                if (GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, c.dir, InpOBExpiryBars, now, out z))
                    f.ob = (z.state == ENUM_ZONE_STATE.ZONE_RETESTED) ? 10.0 : 6.0;

                // factor 6: HTF bias (soft: neutral still earns 4)
                if ((int)S.htfBias == c.dir) f.htf = 10.0 * (0.70 + 0.10 * MqlMath.Clamp(S.htfStrength, 0.0, 3.0));
                else if ((int)S.htfBias == (int)ENUM_HTF_BIAS.HTF_NEUTRAL) f.htf = 4.0;
                f.htf = MqlMath.MathMin(f.htf, 10.0);

                // factor 7: session quality (clock-scoped, shared)
                if (S.isSyn) f.session = 5.0;
                else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) f.session = 10.0;
                else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_EXTENDED) f.session = 7.0;
                else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_LOW) f.session = 3.0;
                else f.session = 0.0;

                // factor 8: volume regime
                if (S.volRegime == ENUM_VOLUME_REGIME.VOL_ELEVATED) f.volume = 8.0;
                else if (S.volRegime == ENUM_VOLUME_REGIME.VOL_NORMAL) f.volume = 5.0;
                else if (S.volRegime == ENUM_VOLUME_REGIME.VOL_EXTREME) f.volume = 4.0;
                else f.volume = 2.0;

                // factor 9: spread condition
                double rel = (S.spreadBase > 0.0) ? (S.spreadPts / S.spreadBase) : 1.0;
                if (rel <= 1.3) f.spread = 7.0;
                else if (rel <= MqlMath.MathMax(1.5, InpSpreadSpikeMult)) f.spread = 4.0;
                else f.spread = 1.0;

                // factor 10: dynamic-indicator confluence (v3.16 D1-D6)
                if (S.atrPctValid)
                {
                    if (S.atrPct >= 30 && S.atrPct <= 80) f.volume += 2.0;
                    else if (S.atrPct < 20 || S.atrPct > 90) f.volume -= 2.0;
                    f.volume = MqlMath.Clamp(f.volume, 0.0, 8.0);
                }

                if (S.bbwPctValid)
                {
                    if (S.bbwPct < ElsConstants.BBW_PCT_COMPRESS &&
                        (c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT || c.arch == ENUM_ARCHETYPE.ARCH_SESS_DISP))
                        f.structure += ElsConstants.BBW_BOOST_COMPRESS;
                    if (S.bbwPct > ElsConstants.BBW_PCT_EXPAND && c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT)
                        f.structure -= ElsConstants.BBW_PENALTY_EXPAND;
                }

                if (S.divBull && c.dir > 0 && AgeBars(S.divBullTime, now) <= ElsConstants.RSI_DIV_FRESH_BARS)
                {
                    if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV) f.sweep += ElsConstants.RSI_DIV_BOOST_SWP;
                    else if (c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV) f.structure += ElsConstants.RSI_DIV_BOOST_REV;
                }
                if (S.divBear && c.dir < 0 && AgeBars(S.divBearTime, now) <= ElsConstants.RSI_DIV_FRESH_BARS)
                {
                    if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV) f.sweep += ElsConstants.RSI_DIV_BOOST_SWP;
                    else if (c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV) f.structure += ElsConstants.RSI_DIV_BOOST_REV;
                }

                if (S.rsValid && c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT)
                {
                    if (c.dir > 0 && S.rsRatio >= ElsConstants.RS_LEAD_UP) f.structure += ElsConstants.RS_LEAD_BOOST;
                    else if (c.dir < 0 && S.rsRatio <= ElsConstants.RS_LEAD_DN) f.structure += ElsConstants.RS_LEAD_BOOST;
                }

                // v4.0 [C]: causal-chain composition
                int chainId = 0;
                ulong gPool, gSweep, gDisp, gBreak;
                int gZone;
                int chainLen = BuildEventChain(S, c.dir, now, ref chainId, out gPool, out gSweep, out gDisp, out gBreak, out gZone);
                ApplyChainDiscount(f, chainLen);

                f.total = f.sweep + f.displacement + f.structure + f.fvg + f.ob
                        + f.htf + f.session + f.volume + f.spread;
                if (chainLen >= 2)
                    f.total += ElsConstants.CHAIN_BONUS * MqlMath.MathMin(chainLen, 5);

                // [D1] VWAP position vs the daily magnet
                if (S.vwapDayValid && S.vwapDaySigma > 0.0 && S.m1.Count > 1)
                {
                    double vz = (S.m1[1].Close - S.vwapDay) / S.vwapDaySigma;
                    if ((c.dir > 0 && vz > 0.0) || (c.dir < 0 && vz < 0.0))
                        f.total += ElsConstants.VWAP_SCORE_ADJ;
                    else if ((c.dir > 0 && vz < -ElsConstants.VWAP_SIGMA_NEUTRAL) ||
                             (c.dir < 0 && vz > ElsConstants.VWAP_SIGMA_NEUTRAL))
                        f.total -= ElsConstants.VWAP_SCORE_ADJ;
                }

                // v4.91 [FP]: FlowForge order-flow participation (neutral until D4c)
                double fpAdj = FP_ScoreAdj(S, c.dir);
                if (fpAdj != 0.0)
                {
                    f.total += fpAdj;
                    if (fpAdj > 0.0)
                        g_fpScoreAligned++;
                    else
                        g_fpScoreOpposed++;
                }
                else
                    g_fpScoreNeutral++;

                // v3.18: archetype-specific quality bonus (symmetric, zero at Q=0.5)
                if (c.arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST)
                {
                    ZoneObject zq;
                    bool haveQ = (c.src_zone_id > 0 && GetZoneById(S, c.src_zone_id, out zq));
                    if (!haveQ) haveQ = GetZone(S, ENUM_ZONE_TYPE.ZONE_FVG, c.dir, InpFVGMaxAgeBars, now, out zq);
                    if (haveQ)
                    {
                        double q = (c.zone_q > 0.0) ? c.zone_q : FVGQualityScore(S, zq, c.dir);
                        f.total += InpFVGQualityBoost * (2.0 * q - 1.0);
                    }
                }
                else if (c.arch == ENUM_ARCHETYPE.ARCH_OB_REJECT)
                {
                    ZoneObject zo;
                    bool haveO = (c.src_zone_id > 0 && GetZoneById(S, c.src_zone_id, out zo));
                    if (!haveO) haveO = GetZone(S, ENUM_ZONE_TYPE.ZONE_OB, c.dir, InpOBExpiryBars, now, out zo);
                    if (haveO)
                    {
                        double q = (c.zone_q > 0.0) ? c.zone_q : OBQualityScore(S, zo, c.dir);
                        f.total += InpOBQualityBoost * (2.0 * q - 1.0);
                    }
                }
                else if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV)
                {
                    double q = c.zone_q;
                    if (q <= 0.0 && c.sweep_id > 0)
                    {
                        for (int mk = 0; mk < S.swTrackCount; mk++)
                            if ((ulong)S.swTrack[mk].id == c.sweep_id)
                            { q = SweepTrackQuality(S, S.swTrack[mk]); break; }
                    }
                    if (q <= 0.0)
                    {
                        MarketEvent swq;
                        if (FindEvent(S, c.dir > 0 ? ENUM_EVENT_TYPE.EV_SWEEP_SSL : ENUM_EVENT_TYPE.EV_SWEEP_BSL, c.dir, now,
                                      InpSweepValidBars, out swq))
                            q = SweepQualityScore(S, swq);
                    }
                    if (q > 0.0)
                        f.total += InpSweepQualityBoost * (2.0 * q - 1.0);
                }
                else if (c.arch == ENUM_ARCHETYPE.ARCH_IFVG)
                {
                    double q = c.zone_q;
                    if (q > 0.0)
                        f.total += InpFVGQualityBoost * (2.0 * q - 1.0);
                }
                else if (c.arch == ENUM_ARCHETYPE.ARCH_VA_REV)
                {
                    double q = c.zone_q;
                    if (q > 0.0)
                        f.total += InpVPQualityBoostV97 * (2.0 * q - 1.0);
                }

                // v4.0 [M2/M3 cross-links]: shared sweep classification
                if (InpSweepFSMEnable)
                {
                    SweepClassOut sclx = new SweepClassOut();
                    if (SweepClassify(S, c.dir, sclx))
                    {
                        if (c.arch == ENUM_ARCHETYPE.ARCH_BREAKOUT && sclx.cls == (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT) f.structure += 5.0;
                        if (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV && sclx.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) f.sweep += 4.0;
                        if (c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV && sclx.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) f.sweep += 4.0;
                        if (c.arch == ENUM_ARCHETYPE.ARCH_IFVG && sclx.cls == (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL) f.sweep += 4.0;
                        if (c.sw_class == (int)ENUM_SWEEP_CLASS.SWCLS_NONE) c.sw_class = sclx.cls;
                    }
                }

                // v4.0 [E]: two-layer unified score
                double env = EnvironmentModifier(S, c.arch);
                f.total = MqlMath.Clamp(f.total * env, 0.0, 100.0);

                // v4.0 [P] + v4.20 [P2-10/11]: contextual expectancy, shrunk
                c.pre_adj_score = f.total;
                f.total += ContextualScoreAdj(S, c, f.total);
                f.total = MqlMath.Clamp(f.total, 0.0, 100.0);

                CopyFactors(c.factors, f);
                c.score = f.total;
                c.env_mod = env;
                if (chainLen >= 2)
                {
                    c.chain_len = chainLen;
                    if (chainId > 0) c.chain_id = chainId;
                }
                // v4.30 [P1-G]: AUTHORITATIVE graph attribution - detector-stamped
                // edges WIN; the graph walk fills only the gaps.
                if (c.pool_id == 0) c.pool_id = gPool;
                if (c.sweep_id == 0) c.sweep_id = gSweep;
                if (c.disp_id == 0) c.disp_id = gDisp;
                if (c.break_id == 0) c.break_id = gBreak;
                // --- POOL / HTF-liquidity intelligence (v4.92 [PoolTargets]) ---
                SetupLiqClass(S, c);
            }

            // MQL5:19248. REQUIRED THRESHOLD - the layered admission bar a
            // candidate's score must clear. Static session/regime/MTF/posture
            // layers plus the learned tuners (session expectancy, temporal
            // governor, probation), compatibility soft-gate, hard min/max clamp.
            private double RequiredThreshold(ENUM_ARCHETYPE arch, SymCtx S)
            {
                double t = (InpThresholdMode == ENUM_THR_MODE.THR_FIXED) ? InpBaseScore : g_thresholdNow;
                t += g_arch[(int)arch].thr_adj;   // bounded per-archetype adjustment
                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) t -= 3.0;
                else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_LOW && InpSessionMode != ENUM_SESS_MODE.SESS_ANYTIME)
                    t += 7.0;
                // v3.16 [D2]: ATR-percentile regime modulates the bar.
                if (S.atrPctValid)
                {
                    if (S.atrPct > 70) t -= ElsConstants.ATR_THR_ADJ;
                    else if (S.atrPct < 30) t += ElsConstants.ATR_THR_ADJ;
                }
                // v4.0 [R]: regime-aware threshold (selectivity, never prohibition).
                if (InpRegimeEnable)
                {
                    bool cont = (arch == ENUM_ARCHETYPE.ARCH_BREAKOUT || arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST || arch == ENUM_ARCHETYPE.ARCH_SESS_DISP);
                    bool rev = (arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV || arch == ENUM_ARCHETYPE.ARCH_OB_REJECT ||
                                arch == ENUM_ARCHETYPE.ARCH_IFVG || arch == ENUM_ARCHETYPE.ARCH_VA_REV);
                    if (S.regime == (int)ENUM_REGIME.REGIME_TRENDING && cont) t -= 2.0;
                    else if (S.regime == (int)ENUM_REGIME.REGIME_RANGING && rev) t -= 2.0;
                    else if (S.regime == (int)ENUM_REGIME.REGIME_EXPANSION && rev) t += 2.0;
                    else if (S.regime == (int)ENUM_REGIME.REGIME_CONTRACTION) t += 4.0;
                    if (S.regimePending) t += 3.0;
                }
                // v4.0 [T]: multi-TF conflict raises the bar softly (never blocks).
                if (InpMTFEnable && S.mtfConflict && S.mtfAlignAbs < 40.0) t += 3.0;
                // v4.0 [P]: operating posture (aggressive / balanced / defensive).
                if (InpOpModeEnable)
                {
                    if (g_opMode == (int)ENUM_OP_MODE.OPMODE_AGGRESSIVE) t += ElsConstants.OPMODE_THR_AGG;
                    else if (g_opMode == (int)ENUM_OP_MODE.OPMODE_DEFENSIVE) t += ElsConstants.OPMODE_THR_DEF;
                }
                // A5 fix (v3.10): session realized expectancy nudges the bar
                // by at most +/- 2 once >= 12 closes exist. Always executed.
                int sq = (int)g_sessQuality;
                if (sq >= 0 && sq < 4 && g_sessTrades[sq] >= 12)
                {
                    double expR = g_sessSumR[sq] / (double)g_sessTrades[sq];
                    t -= MqlMath.Clamp(expR * 4.0, -2.0, 2.0);
                }
                // v4.42 [FIX-3]: learned temporal offset.
                t += TemporalGovOffset(S);
                // v4.42 [FIX-5]: post-pause probation.
                if (InpConsecProbation > 0 && g_probationLeft > 0)
                    t += InpConsecProbThrAdj;
                if (InpSymConsecMax > 0 && S.selfIdx >= 0 && S.selfIdx < ElsConstants.MAX_SYMBOLS &&
                    g_symProbation[S.selfIdx] > 0)
                    t += InpConsecProbThrAdj;
                // A3 fix (v3.10): explicit London/NY overlap reward.
                if (InpOverlapThrBonus > 0.0 && SessOverlapActive())
                    t -= InpOverlapThrBonus;
                // v4.20 [P0-1]: percentile compatibility raises the bar (bounded).
                if (InpRegimeSoftGate)
                {
                    double compatThr = RegimeCompatScore(S, arch);
                    if (compatThr < 0.75)
                        t += 6.0 * (1.0 - MqlMath.Clamp((compatThr - 0.05) / 0.70, 0.0, 1.0));
                }
                return MqlMath.Clamp(t, InpThresholdMin, InpThresholdMax);
            }

            // MQL5:19332 (TierOf). Score -> tier against the live threshold.
            private ENUM_TIER TierOf(double score, double thr)
            {
                if (score >= InpTierAPlusScore) return ENUM_TIER.TIER_APLUS;
                if (score >= thr) return ENUM_TIER.TIER_A;
                if (score >= thr - InpTierBOffset) return ENUM_TIER.TIER_B;
                if (score >= thr - InpTierWatchOffset) return ENUM_TIER.TIER_WATCH;
                return ENUM_TIER.TIER_NONE;
            }

            // MQL5:19542. VALIDATE - the execution-floor honesty gate. Floored
            // risk, absurdly-tight-stop veto, the ONE RR floor (Relief / late-fire /
            // sweep-band / hi-band admissions), target-room veto, geometry sanity.
            private ENUM_REJECT ValidateCandidate(SymCtx S, SetupCandidate c)
            {
                double risk = EffectiveSLDist(S, c.entry_ref, c.sl_struct);
                if (risk <= 0.0 || c.tp2_target <= 0.0) return ENUM_REJECT.REJ_STRUCTURE;
                double atr = CandATR(S);
                double spread_price = S.spreadPts * S.point;
                if (risk < MqlMath.MathMax(3.0 * spread_price, 0.25 * atr)) return ENUM_REJECT.REJ_SPREAD;
                // v4.43 [FIX-1]: the hard RR gate is the EXECUTION tolerance -
                // the SAME number preflight check 7 and the trade-plan gate enforce.
                double flCh7V68 = RRFloorFor(S);
                if (c.rr < flCh7V68 - 0.001)
                {
                    // v4.56 [P1] relief + v4.62 [L1] late-fire + v4.64/v4.66 bands.
                    if (!(InpRRReliefEnable && c.score >= InpRRReliefScore &&
                          c.rr >= InpRRReliefBand * flCh7V68) &&
                        !(c.lateFired && c.rr >= InpRRReliefBand * flCh7V68) &&
                        !SweepBandAdmit(c, c.rr, flCh7V68) &&
                        !HiScoreBandAdmit(c, c.rr, flCh7V68))
                        return ENUM_REJECT.REJ_RR;
                    if (SweepBandAdmit(c, c.rr)) g_awSweepBandArm++;
                    if (HiScoreBandAdmit(c, c.rr)) g_awHiBandArm++;
                    g_awRRReliefArm++;
                }
                // v4.0 [X]: target-liquidity room (realistic RR).
                {
                    string whyRoom = "";
                    if (!TargetRoomOK(S, c, ref whyRoom))
                    {
                        if (whyRoom != "")
                            DiagLog(ElsConstants.DIAG_INFO, S.sym, ArchetypeToString(c.arch) +
                                (c.dir > 0 ? " BUY" : " SELL") + " target-room veto: " + whyRoom);
                        return ENUM_REJECT.REJ_RR;
                    }
                }
                if (c.dir > 0 && (c.sl_struct >= c.entry_ref || c.tp2_target <= c.entry_ref)) return ENUM_REJECT.REJ_STRUCTURE;
                if (c.dir < 0 && (c.sl_struct <= c.entry_ref || c.tp2_target >= c.entry_ref)) return ENUM_REJECT.REJ_STRUCTURE;
                return ENUM_REJECT.REJ_NONE;
            }

            // MQL5:10016. v4.64 [V64-3]: sweep-band admission - a scored sweep
            // whose RR lands in [InpSweepBandV64 x floor, floor) still admits.
            private bool SweepBandAdmit(SetupCandidate c, double rr, double floorV68)
            {
                double flSb = (floorV68 > 0.0) ? floorV68 : InpMinRRFloor;
                return (InpSweepBandV64 > 0.0 &&
                        c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV &&
                        c.score >= InpRRReliefScore &&
                        rr > 0.0 && rr < flSb &&
                        rr >= InpSweepBandV64 * flSb);
            }

            private bool SweepBandAdmit(SetupCandidate c, double rr)
            {
                return SweepBandAdmit(c, rr, 0.0);
            }

            // MQL5:10036. v4.66 [V66-3]: high-score band - STRICTLY incremental
            // to the v4.56 relief band (geometry BELOW it only, sweeps excluded).
            private bool HiScoreBandAdmit(SetupCandidate c, double rr, double floorV68)
            {
                double flHb = (floorV68 > 0.0) ? floorV68 : InpMinRRFloor;
                return (InpHiBandEnableV66 &&
                        InpHiBandRRV66 > 0.0 && InpHiBandRRV66 < 1.0 &&
                        c.arch != ENUM_ARCHETYPE.ARCH_SWEEP_REV &&
                        c.score >= InpHiBandScoreV66 &&
                        rr > 0.0 && rr < InpRRReliefBand * flHb &&
                        rr >= InpHiBandRRV66 * flHb);
            }

            private bool HiScoreBandAdmit(SetupCandidate c, double rr)
            {
                return HiScoreBandAdmit(c, rr, 0.0);
            }

            // v4.66 [V66-5/6/7] + v4.67 day-cap state. Clustered here (admission
            // gate) rather than D4State - same partial class, zero difference.
            private int g_dayKeyV66 = 0;         // MQL5: day key of the running daily book
            private double g_daySumRV66 = 0.0;   // MQL5: running daily realized R
            private bool g_dayCappedV66 = false; // MQL5: day cap tripped (entries halt)
            private int g_v67DayCapResets = 0;   // MQL5:10108 midnight resets (ex-init)

            // MQL5:10087. Day key YYYYMMDD in server time.
            private int DayKeyV66(DateTime t)
            {
                return t.Year * 10000 + t.Month * 100 + t.Day;
            }

            // MQL5:10094. v4.67 [V67-1]: day-cap midnight refresh. Runs at the
            // admission gate (and the close path in D7) so a capped day can
            // NEVER outlive its own midnight (the v4.66 deadlock died here).
            private void V67DayCapRefresh(DateTime nowT)
            {
                if (InpDayLossCapRV66 >= 0.0)
                    return;
                int dkV67 = DayKeyV66(nowT);
                if (dkV67 != g_dayKeyV66)
                {
                    bool wasCapped = g_dayCappedV66;
                    double prevR = g_daySumRV66;
                    int prevKey = g_dayKeyV66;
                    g_dayKeyV66 = dkV67;
                    g_daySumRV66 = 0.0;
                    g_dayCappedV66 = false;
                    if (prevKey != 0)
                        g_v67DayCapResets++;
                    if (prevKey != 0 && wasCapped)
                        DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.StringFormat(
                            "v4.67 DAY CAP RESET: day {0} closed at {1}R (capped) - day {2} begins clean, new entries re-enabled (the v4.66 deadlock died here)",
                            MqlString.IntegerToString(prevKey), MqlString.DoubleToString(prevR, 2), MqlString.IntegerToString(dkV67)));
                }
            }

            // MQL5:22647. TARGET ROOM - meaningful opposing liquidity inside
            // the TP leg below the room floor vetoes the setup, unless
            // trend-aligned regime or real displacement argues through it.
            private bool TargetRoomOK(SymCtx S, SetupCandidate c, ref string why)
            {
                why = "";
                if (!InpTargetRoomEnable) return true;
                double risk = MqlMath.MathAbs(c.entry_ref - c.sl_struct);
                if (risk <= 0.0 || c.tp2_target <= 0.0) return true;
                double atr = CandATR(S);
                double opp = 0.0;
                double oppQ = 0.0;
                int oppKind = -1;
                // v4.20 [P0-3]: ONE liquidity universe (registry + SMC15 pools).
                if (InpLiqRegistryOn && atr > 0.0)
                {
                    for (int k = 0; k < S.liqCount; k++)
                    {
                        if (!S.liq[k].active) continue;
                        if (S.liq[k].liquidity_score < InpLiqMinScoreTrade) continue;
                        if ((int)S.liq[k].state >= (int)ENUM_LIQ_LIFECYCLE.LIQ_LC_RAIDED) continue;
                        bool between = (c.dir > 0)
                            ? (S.liq[k].price > c.entry_ref && S.liq[k].price < c.tp2_target)
                            : (S.liq[k].price < c.entry_ref && S.liq[k].price > c.tp2_target);
                        if (!between) continue;
                        if (opp == 0.0 || MqlMath.MathAbs(S.liq[k].price - c.entry_ref) < MqlMath.MathAbs(opp - c.entry_ref))
                        {
                            opp = S.liq[k].price;
                            oppQ = S.liq[k].liquidity_score;
                            oppKind = (int)S.liq[k].kind;
                        }
                    }
                }
                else
                {
                    // fail-safe: legacy swing-hierarchy aggregates.
                    if (c.dir > 0 && S.liqAboveBest > c.entry_ref && S.liqAboveBest < c.tp2_target &&
                        S.liqAboveQ >= ElsConstants.LIQ_QUAL_FLOOR + 15)
                    { opp = S.liqAboveBest; oppQ = S.liqAboveQ; }
                    if (c.dir < 0 && S.liqBelowBest > 0.0 && S.liqBelowBest < c.entry_ref &&
                        S.liqBelowBest > c.tp2_target && S.liqBelowQ >= ElsConstants.LIQ_QUAL_FLOOR + 15)
                    { opp = S.liqBelowBest; oppQ = S.liqBelowQ; }
                }
                if (opp <= 0.0) return true;
                double roomR = MqlMath.MathAbs(opp - c.entry_ref) / risk;
                double needR = InpTargetMinRoomR * InpMinRR;
                if (roomR >= needR) return true;
                // continuation evidence: aligned trending regime OR real displacement.
                bool evTrend = (InpRegimeEnable && S.regime == ENUM_REGIME.REGIME_TRENDING &&
                                S.structState == (c.dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BULL : (int)ENUM_STRUCT_DIR.STRUCT_BEAR));
                bool evDisp = (c.factors.displacement >= 10.0);
                if (evTrend || evDisp) return true;
                why = MqlString.StringFormat("opposing pool {0}(q={1}) {2} at {3}R < {4}R needed",
                    (oppKind >= 0 ? LiqKindTag((ENUM_LIQ_KIND)oppKind) : "liq"),
                    MqlString.DoubleToString(oppQ, 0), PriceToStr(S, opp),
                    MqlString.DoubleToString(roomR, 2), MqlString.DoubleToString(needR, 2));
                return false;
            }

            // MQL5:22705. Zone identity lookup (doctrine receives the REAL zone).
            private bool GetZoneById(SymCtx S, int id, out ZoneObject z)
            {
                z = new ZoneObject();
                if (id <= 0) return false;
                for (int k = 0; k < S.zoneCount; k++)
                    if (S.zones[k].id == id)
                    { z = S.zones[k]; return true; }
                return false;
            }

            // MQL5:19434. COMMON TARGET MODEL. TP1 = 1R by construction; the RR
            // gate is evaluated against TP2. Quality-weighted ranker over the
            // pool registry, classic swing fail-safe, raw-anchor discovery
            // guard, volatility clamp, counter-VWAP cap. Success = a structural
            // target exists; tradability is decided downstream by Validate.
            private bool SetCommonTargets(SymCtx S, SetupCandidate c, bool allow_fallback)
            {
                // v4.43 [FIX-1]: ONE risk definition everywhere (floored stop).
                double risk_raw = MqlMath.MathAbs(c.entry_ref - c.sl_struct);
                double risk = EffectiveSLDist(S, c.entry_ref, c.sl_struct);
                if (risk <= 0.0) return false;
                double min_t = c.entry_ref + (double)c.dir * risk * InpMinRR;
                // v4.1 PATCH 1: quality-weighted target ranker.
                double atr = CandATR(S);
                double liq = 0.0;
                ulong tgtPoolId = 0;
                double tgtQual = 0.0;
                int tgtTier = 0;
                if (InpTargetRankerOn)
                {
                    // v4.20 [P0-3]: strict first, then the relaxed registry pass.
                    liq = LiquidityRankTarget(S, c.dir, c.entry_ref, (atr > 0.0 ? atr : 1.0),
                        risk * InpMinRR, 0.0, out tgtPoolId, out tgtQual, out tgtTier);
                    if (liq <= 0.0)
                        liq = LiquidityRankTarget(S, c.dir, c.entry_ref, (atr > 0.0 ? atr : 1.0),
                            risk * InpMinRR, InpLiqMinScoreTrade, out tgtPoolId, out tgtQual, out tgtTier);
                }
                if (liq <= 0.0)
                    liq = NearestLiquidityTarget(S, c.dir, min_t);
                // v4.43 discovery guard: retry the classic search at the raw
                // anchor before giving up (the honest RR below decides tradability).
                if (liq <= 0.0 && risk > risk_raw * 1.0000001)
                    liq = NearestLiquidityTarget(S, c.dir, c.entry_ref + (double)c.dir * risk_raw * InpMinRR);
                S.liqLastTgtId = (int)tgtPoolId;
                S.liqLastTgtQual = tgtQual;
                c.target_pool_id = tgtPoolId;   // v4.30 [P1-G]: target edge on the graph
                if (liq <= 0.0)
                {
                    if (!allow_fallback) return false;
                    c.tp2_target = c.entry_ref + (double)c.dir * risk * 2.5;
                }
                else
                    c.tp2_target = liq;
                // v3 dynamic target clamp: volatility-scaled ceiling.
                if (atr > 0.0)
                {
                    double tp_max = c.entry_ref + (double)c.dir * InpMaxTPATR * atr;
                    if (c.dir > 0 && c.tp2_target > tp_max) c.tp2_target = tp_max;
                    if (c.dir < 0 && c.tp2_target < tp_max) c.tp2_target = tp_max;
                }
                // v3.16 [D1]: TP2 capped at the daily VWAP magnet for
                // counter-VWAP trades (only when the RR floor still holds).
                if (S.vwapDayValid)
                {
                    bool counter_vwap = (c.dir > 0 && c.entry_ref < S.vwapDay && c.tp2_target > S.vwapDay) ||
                                        (c.dir < 0 && c.entry_ref > S.vwapDay && c.tp2_target < S.vwapDay);
                    if (counter_vwap)
                    {
                        double rr_cap = MqlMath.MathAbs(S.vwapDay - c.entry_ref) / risk;
                        if (rr_cap >= InpMinRR - 0.001)
                            c.tp2_target = S.vwapDay;
                    }
                }
                c.rr = MqlMath.MathAbs(c.tp2_target - c.entry_ref) / risk;
                c.invalidation = c.sl_struct;
                return (c.tp2_target > 0.0);
            }

            // MQL5:19589. Fresh candidate: cleared shell + identity + birth stamp.
            private void InitCandidate(SetupCandidate c, ENUM_ARCHETYPE arch, int dir)
            {
                ClearCandidate(c);
                c.arch = arch;
                c.dir = dir;
                c.created = TimeCurrent();
            }

            // MQL5:19377. An ACTIVE same-key candidate already covers this slot.
            private bool HasActiveCandidate(SymCtx S, ENUM_ARCHETYPE arch, int dir)
            {
                for (int k = 0; k < S.candCount; k++)
                    if (S.cands[k].arch == arch && S.cands[k].dir == dir &&
                        S.cands[k].state == ENUM_CAND_STATE.CAND_ACTIVE)
                        return true;
                return false;
            }

            // MQL5:19387. Admission into the per-symbol book: reuse a terminal
            // same-key slot, else any terminal slot, else append, else evict
            // the lowest-scored ACTIVE candidate (never silently dropped).
            private void ReplaceOrAddCandidate(SymCtx S, SetupCandidate c)
            {
                g_drawDirty |= ElsConstants.DRAW_CANDS;
                for (int k = 0; k < S.candCount; k++)
                    if (S.cands[k].arch == c.arch && S.cands[k].dir == c.dir &&
                        S.cands[k].state != ENUM_CAND_STATE.CAND_ACTIVE)
                    { S.cands[k] = c; return; }
                for (int k = 0; k < S.candCount; k++)
                    if (S.cands[k].state != ENUM_CAND_STATE.CAND_ACTIVE)
                    { S.cands[k] = c; return; }
                if (S.candCount < ElsConstants.MAX_CANDIDATES)
                { S.cands[S.candCount++] = c; return; }
                int worst = 0;
                for (int k = 1; k < S.candCount; k++)
                    if (S.cands[k].score < S.cands[worst].score) worst = k;
                S.cands[worst] = c;
            }

            // MQL5:19409. Per-archetype master switch (inputs; VA_REV needs VP).
            private bool ArchEnabled(ENUM_ARCHETYPE arch)
            {
                switch (arch)
                {
                    case ENUM_ARCHETYPE.ARCH_SWEEP_REV: return InpEnableSweepRev;
                    case ENUM_ARCHETYPE.ARCH_FVG_RETEST: return InpEnableFVGRetest;
                    case ENUM_ARCHETYPE.ARCH_OB_REJECT: return InpEnableOBReject;
                    case ENUM_ARCHETYPE.ARCH_BREAKOUT: return InpEnableBreakout;
                    case ENUM_ARCHETYPE.ARCH_CHOCH_REV: return InpEnableChochRev;
                    case ENUM_ARCHETYPE.ARCH_SESS_DISP: return InpEnableSessDisp;
                    case ENUM_ARCHETYPE.ARCH_IFVG: return InpEnableIFVG;
                    case ENUM_ARCHETYPE.ARCH_VA_REV: return (InpVPEnableV97 && InpVPArchEnableV97);
                    default: return false;
                }
            }

            // View-layer helpers (pure, no trading effect). RegimeToString lives
            // in RegimeMtfEngine.cs (D3b port of MQL5:22711) - not duplicated here.
            private string OpModeToString(int m)
            {
                if (m == (int)ENUM_OP_MODE.OPMODE_AGGRESSIVE) return "AGGRESSIVE";
                if (m == (int)ENUM_OP_MODE.OPMODE_DEFENSIVE) return "DEFENSIVE";
                return "BALANCED";
            }

            private string SweepClassToString(ENUM_SWEEP_CLASS c)
            {
                if (c == ENUM_SWEEP_CLASS.SWCLS_REVERSAL) return "REVERSAL";
                if (c == ENUM_SWEEP_CLASS.SWCLS_BREAKOUT) return "BREAKOUT";
                if (c == ENUM_SWEEP_CLASS.SWCLS_AMBIGUOUS) return "AMBIGUOUS";
                return "NONE";
            }

            // MQL5:30822.
            private string TierToString(ENUM_TIER t)
            {
                switch (t)
                {
                    case ENUM_TIER.TIER_NONE: return "NONE";
                    case ENUM_TIER.TIER_WATCH: return "WATCH";
                    case ENUM_TIER.TIER_B: return "B";
                    case ENUM_TIER.TIER_A: return "A";
                    case ENUM_TIER.TIER_APLUS: return "A+";
                }
                return "?";
            }

            // MQL5:30835.
            private string ArchetypeToString(ENUM_ARCHETYPE a)
            {
                switch (a)
                {
                    case ENUM_ARCHETYPE.ARCH_NONE: return "NONE";
                    case ENUM_ARCHETYPE.ARCH_SWEEP_REV: return "SWEEP_REV";
                    case ENUM_ARCHETYPE.ARCH_FVG_RETEST: return "FVG_RETEST";
                    case ENUM_ARCHETYPE.ARCH_OB_REJECT: return "OB_REJECT";
                    case ENUM_ARCHETYPE.ARCH_BREAKOUT: return "BREAKOUT";
                    case ENUM_ARCHETYPE.ARCH_CHOCH_REV: return "CHOCH_REV";
                    case ENUM_ARCHETYPE.ARCH_SESS_DISP: return "SESS_DISP";
                    case ENUM_ARCHETYPE.ARCH_IFVG: return "IFVG";
                    case ENUM_ARCHETYPE.ARCH_VA_REV: return "VA_REV";
                }
                return "?";
            }

            // MQL5:30852.
            private string RejectToString(ENUM_REJECT c)
            {
                switch (c)
                {
                    case ENUM_REJECT.REJ_NONE: return "NONE";
                    case ENUM_REJECT.REJ_SESSION: return "SESSION";
                    case ENUM_REJECT.REJ_SPREAD: return "SPREAD";
                    case ENUM_REJECT.REJ_VOLUME: return "VOLUME";
                    case ENUM_REJECT.REJ_NEWS: return "NEWS";
                    case ENUM_REJECT.REJ_SCORE: return "SCORE";
                    case ENUM_REJECT.REJ_RR: return "RR";
                    case ENUM_REJECT.REJ_HTF: return "HTF";
                    case ENUM_REJECT.REJ_STRUCTURE: return "STRUCTURE";
                    case ENUM_REJECT.REJ_LIQUIDITY: return "LIQUIDITY";
                    case ENUM_REJECT.REJ_STATE: return "STATE";
                    case ENUM_REJECT.REJ_DD: return "DD";
                    case ENUM_REJECT.REJ_CONSEC: return "CONSEC";
                    case ENUM_REJECT.REJ_MARGIN: return "MARGIN";
                    case ENUM_REJECT.REJ_EXPOSURE: return "EXPOSURE";
                    case ENUM_REJECT.REJ_DUPLICATE: return "DUPLICATE";
                    case ENUM_REJECT.REJ_DAILY_LIMIT: return "DAILY_LIMIT";
                    case ENUM_REJECT.REJ_CAMPAIGN: return "CAMPAIGN";
                    case ENUM_REJECT.REJ_BROKER: return "BROKER";
                    case ENUM_REJECT.REJ_EXECUTION: return "EXECUTION";
                    case ENUM_REJECT.REJ_MARKET_CLOSED: return "MARKET_CLOSED";
                    case ENUM_REJECT.REJ_EXPIRED: return "EXPIRED";
                    case ENUM_REJECT.REJ_INVALIDATED: return "INVALIDATED";
                    case ENUM_REJECT.REJ_AT_BAN: return "AT_BAN";
                    case ENUM_REJECT.REJ_KILL: return "KILL";
                }
                return "?";
            }

            // MQL5:30880. Short fixed-width archetype tags for dashboard rows.
            private string ArchetypeShort(ENUM_ARCHETYPE a)
            {
                switch (a)
                {
                    case ENUM_ARCHETYPE.ARCH_SWEEP_REV: return "SWP-REV";
                    case ENUM_ARCHETYPE.ARCH_FVG_RETEST: return "FVG-RST";
                    case ENUM_ARCHETYPE.ARCH_OB_REJECT: return "OB-REJ";
                    case ENUM_ARCHETYPE.ARCH_BREAKOUT: return "BREAK";
                    case ENUM_ARCHETYPE.ARCH_CHOCH_REV: return "CHOCH";
                    case ENUM_ARCHETYPE.ARCH_SESS_DISP: return "SESS-D";
                }
                return "-";
            }

            // MQL5 assigns the factors struct by value; C# ConfluenceFactors is
            // a class, so the score breakdown is copied field-by-field into the
            // candidate's pre-created object (never aliased to the scratch one).
            private void CopyFactors(ConfluenceFactors dst, ConfluenceFactors src)
            {
                dst.sweep = src.sweep;
                dst.displacement = src.displacement;
                dst.structure = src.structure;
                dst.fvg = src.fvg;
                dst.ob = src.ob;
                dst.htf = src.htf;
                dst.session = src.session;
                dst.volume = src.volume;
                dst.spread = src.spread;
                dst.total = src.total;
            }
        }

    // ---- Engines/SessionEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- D3 globals (MQL5 g_*) ----
            private ENUM_SESSION_QUALITY g_sessQuality = ENUM_SESSION_QUALITY.SESSION_CLOSED; // MQL5:4832
            private string g_sessName = "CLOSED";            // MQL5:4833
            private int g_gmtOffset = 0;                     // MQL5:4834 server - GMT seconds (live-derived)
            private bool g_gmtAuto = true;                   // MQL5:4835
            private DateTime g_vwapSessEpoch;                // MQL5:4971 init Unix0 in ModuleInitD3

            // MQL5:17258.
            private DateTime GmtNow()
            {
                if (g_gmtAuto) return TimeGMT();
                return TimeTradeServer().AddSeconds(-(double)g_gmtOffset);
            }

            // MQL5:17269. A3 fix (v3.10): dedicated London/NY overlap window. The
            // core kill-zone inputs (7-10 and 12-15 GMT by default) intentionally
            // do NOT intersect, so without this explicit window a genuine overlap
            // reward was unreachable - exactly the config trap the verification
            // pass flagged under finding #9.
            private bool SessOverlapActive()
            {
                MqlDateTimeParts dt = MqlTime.TimeToStruct(GmtNow());
                return (dt.Hour >= InpOverlapStart && dt.Hour < InpOverlapEnd);
            }

            // MQL5:17283. SECTION 17: SESSION ENGINE (fixes #9, NEW-G; section 11).
            // Clock-scoped: ONE quality model shared by every symbol (FX and
            // index CFDs share the London/NY liquidity cycle). The CORE-open
            // edge event is journalled into EVERY enabled context so the
            // SESS_DISP archetype works per symbol (v3 change).
            private void UpdateSessionInfo()
            {
                MqlDateTimeParts dt = MqlTime.TimeToStruct(GmtNow());
                int h = dt.Hour;

                bool closed = false;
                if (InpWeekendGuard)
                {
                    if (dt.DayOfWeek == 6) closed = true;                       // Saturday
                    else if (dt.DayOfWeek == 5 && h >= InpFridayCutoffGMT) closed = true; // Friday late
                    else if (dt.DayOfWeek == 0 && h < 22) closed = true;        // Sunday early
                }

                // v4.92 [SYN-3]: synthetics trade 24/7 - the real-market weekend
                // closed-state never applies while a synthetic context is enabled.
                if (closed && SYN_AnyLive())
                    closed = false;

                ENUM_SESSION_QUALITY q = ENUM_SESSION_QUALITY.SESSION_LOW;
                if (closed)
                    q = ENUM_SESSION_QUALITY.SESSION_CLOSED;
                else
                {
                    bool core = (h >= InpCoreLondonStart && h < InpCoreLondonEnd) ||
                                (h >= InpCoreNYStart && h < InpCoreNYEnd);
                    if (core) q = ENUM_SESSION_QUALITY.SESSION_CORE;
                    else if (h >= InpCoreLondonStart && h < InpExtEndHour) q = ENUM_SESSION_QUALITY.SESSION_EXTENDED;
                }

                // Session-open EDGE event (audit #6 class fix: edge-triggered, fires
                // exactly once per transition into a core session, journalled into
                // every symbol's own event store).
                if (q == ENUM_SESSION_QUALITY.SESSION_CORE && g_sessQuality != ENUM_SESSION_QUALITY.SESSION_CORE)
                {
                    // v3.16: kill-zone-session VWAP anchor - every symbol's session
                    // VWAP resets at the London and NY kill-zone opens (2/day)
                    g_vwapSessEpoch = TimeCurrent();
                    for (int c = 0; c < g_symCount; c++)
                        if (g_ctx[c].enabled)
                            JournalEvent(g_ctx[c], ENUM_EVENT_TYPE.EV_SESS_CORE_OPEN, +1, TimeCurrent(), 30, 0.0, 1.0, 0.0);
                }

                if (q != g_sessQuality)
                {
                    g_sessQuality = q;
                    DiagLog(ElsConstants.DIAG_SYS, "-", "session " + g_sessName + " -> " + SessionToString(q));
                }
                g_sessName = SessionToString(g_sessQuality);
            }

            // MQL5:30784.
            private string SessionToString(ENUM_SESSION_QUALITY q)
            {
                switch (q)
                {
                    case ENUM_SESSION_QUALITY.SESSION_CLOSED: return "CLOSED";
                    case ENUM_SESSION_QUALITY.SESSION_LOW: return "LOW";
                    case ENUM_SESSION_QUALITY.SESSION_EXTENDED: return "EXTENDED";
                    case ENUM_SESSION_QUALITY.SESSION_CORE: return "CORE";
                }
                return "?";
            }

            // MQL5:5776.
            private bool SYN_AnyLive()
            {
                if (!InpSynEnable) return false;
                for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
                    if (g_ctx[i].enabled && g_ctx[i].isSyn) return true;
                return false;
            }
        }

    // ---- Engines/SpreadEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:17341. SECTION 18: SPREAD ENGINE (fixes K4; section 13) - per
            // symbol. Everything is measured in the SYMBOL'S OWN POINTS
            // ((ask-bid)/S.point). An index spread of 300 points and a EURUSD
            // spread of 8 points are both "30 points" in their own scale, so
            // every comparison (vs baseline, vs SL, vs cap) is scale-free.
            private void UpdateSpreadState(SymCtx S)
            {
                if (S.point <= 0.0) return;
                S.spreadPts = (S.tick.Ask - S.tick.Bid) / S.point;

                if (S.spreadTicks < InpSpreadWarmupTicks)
                {
                    // warm-up: fast convergence toward the live spread level
                    if (S.spreadBase <= 0.0) S.spreadBase = MqlMath.MathMax(S.spreadPts, 1.0);
                    else S.spreadBase += (S.spreadPts - S.spreadBase) * 0.20;
                    S.spreadTicks++;
                }
                else
                    S.spreadBase += (S.spreadPts - S.spreadBase) * 0.01;   // slow EMA baseline

                S.spreadSpike = (S.spreadBase > 0.0 &&
                    S.spreadPts > S.spreadBase * MqlMath.MathMax(1.5, InpSpreadSpikeMult));

                // v3.16 + v4.31 [audit-5]: percentile ring. Ring WRITES are gated to
                // ~1 Hz WALL-CLOCK (GetTickCount) regardless of the caller's cadence:
                // the v4.30 code wrote one sample per SymPass, so fast-scan mode
                // (250 ms timer) and busy per-tick passes sampled the ring 4x+ faster
                // than documented and silently shortened its effective history. The
                // live spread measurement itself (spreadPts above) still refreshes
                // every pass so entry-time spread checks are never stale.
                uint ringNowMs = GetTickCount();
                if (S.spreadLastSampleMs == 0 || ringNowMs - S.spreadLastSampleMs >= 900)
                {
                    S.spreadRing[S.spreadRingIdx] = S.spreadPts;
                    S.spreadRingIdx = (S.spreadRingIdx + 1) % ElsConstants.SPREAD_RING_SIZE;
                    if (S.spreadRingCount < ElsConstants.SPREAD_RING_SIZE) S.spreadRingCount++;
                    S.spreadLastSampleMs = ringNowMs;
                }
                if ((TimeCurrent() - S.spreadSortStamp).TotalSeconds >= ElsConstants.SPREAD_SORT_SEC)
                    RefreshSpreadPercentile(S);
            }

            // MQL5:17388. v3.16: percentile rank of the current spread against the
            // symbol's own ring history (ties count half). 500 elements,
            // insertion-free: sort a copy, binary-scan the rank. Neutral (50th)
            // while the ring warms up.
            private void RefreshSpreadPercentile(SymCtx S)
            {
                S.spreadSortStamp = TimeCurrent();
                if (S.spreadRingCount < ElsConstants.SPREAD_RANK_MIN)
                {
                    S.spreadPctile = 50.0;
                    return;
                }
                double[] tmp = new double[S.spreadRingCount];
                for (int i = 0; i < S.spreadRingCount; i++) tmp[i] = S.spreadRing[i];
                Array.Sort(tmp);

                double cur = S.spreadPts;
                int lo = 0, hi = S.spreadRingCount;
                while (lo < hi)                         // first index with tmp[idx] >= cur
                {
                    int mid = (lo + hi) / 2;
                    if (tmp[mid] < cur) lo = mid + 1; else hi = mid;
                }
                int below = lo;
                int ties = 0;
                while (lo + ties < S.spreadRingCount && MqlMath.MathAbs(tmp[lo + ties] - cur) < 1e-9) ties++;

                double rank = below + 0.5 * ties;
                S.spreadPctile = 100.0 * rank / (double)S.spreadRingCount;
            }

            // MQL5:17425. Hard spread block (v3.16 percentile + v4.51 always-on
            // cost veto). The absolute cap and the 97th-percentile rank are genuine
            // kill gates (broker stress); a spread in the 85th-97th percentile is
            // only blocked OUTSIDE core hours. v4.51 [G9]: the %-of-SL cost test is
            // no longer a warmup-only legacy guard - it ALWAYS runs, against the
            // FLOORED sl distance preflight passes in. bt6 forensics: 33 entries
            // died <2min at 0% WR (-18.43, 47% of the total loss) on 2.6-5.5 pip
            // stops vs 1.3-2.2 spreads (33-45% of risk one way) because the warmed
            // percentile yardstick let tight-SL geometries through. With the 5x
            // spread floor ([D9]) the veto is mathematically redundant when the
            // floor binds (spread/SL <= 20%) - it fires on plan->fill spikes and
            // floor-off configurations, not on healthy setups.
            private bool SpreadHardBlocked(SymCtx S, double sl_distance_price, ref string why)
            {
                if (S.spreadBase <= 0.0) return false;       // not warmed up yet

                // kill gate 1: absolute cap (auto-scales per symbol: 4x baseline or 20 pts)
                double cap_pts = (InpMaxSpreadAbsPts > 0)
                    ? (double)InpMaxSpreadAbsPts
                    : MqlMath.MathMax(S.spreadBase * 4.0, 20.0);
                if (S.spreadPts > cap_pts)
                {
                    why = "spread " + MqlString.DoubleToString(S.spreadPts, 0) +
                        " pts > cap " + MqlString.DoubleToString(cap_pts, 0) + " pts";
                    return true;
                }

                if (S.spreadRingCount >= ElsConstants.SPREAD_RANK_MIN)
                {
                    int pct = (int)MqlMath.MathRound(S.spreadPctile);
                    // kill gate 2: extreme percentile of the symbol's own history
                    if (pct >= ElsConstants.SPREAD_PCT_HARD)
                    {
                        why = "spread " + MqlString.IntegerToString(pct) + "th pctile (broker stress)";
                        return true;
                    }
                    // kill gate 3: elevated percentile outside the liquid hours
                    if (pct >= ElsConstants.SPREAD_PCT_OFFHRS && g_sessQuality != ENUM_SESSION_QUALITY.SESSION_CORE)
                    {
                        why = "spread " + MqlString.IntegerToString(pct) + "th pctile (off-hours)";
                        return true;
                    }
                    // normal for THIS symbol: v4.51 [G9] falls through to the
                    // always-on cost gate below (no early pass).
                }

                // v4.51 [G9]: share-of-SL cost veto - ALWAYS active (was warmup-only).
                // The preflight passes the FLOORED sl distance, so a healthy floor
                // makes this a spike-catcher, not a funnel starver.
                if (sl_distance_price > 0.0)
                {
                    double spread_price = S.spreadPts * S.point;
                    double pct = spread_price / sl_distance_price * 100.0;
                    if (pct > InpMaxSpreadPctOfSL)
                    {
                        why = "spread " + MqlString.DoubleToString(pct, 1) +
                            "% of SL > " + MqlString.DoubleToString(InpMaxSpreadPctOfSL, 1) + "%";
                        return true;
                    }
                }
                return false;
            }
        }

    // ---- Engines/StrategyDoorEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:17782. v4.20 [P0-1]: regime COMPATIBILITY, not prohibition.
            // The percentile conditions that v3.16 hard-blocked (contradicting
            // the v4.0 "never a hard archetype block" contract) now degrade the
            // archetype through THREE bounded channels: the environment modifier
            // (score), RequiredThreshold (selectivity) and RegimeSizeMult
            // (executed size). Compatibility is 1.0 = fully favoured down to a
            // 0.05 floor = maximally degraded but NEVER blocked - genuine
            // market-safety kills stay in preflight where they belong (spread
            // extremes, margin, daily DD, market closed). Fail-safe 1.0 without
            // percentile data.
            private double RegimeCompatScore(SymCtx S, ENUM_ARCHETYPE arch)
            {
                if (!InpRegimeEnable || !InpRegimeSoftGate) return 1.0;
                double compat = 1.0;
                bool cont = (arch == ENUM_ARCHETYPE.ARCH_BREAKOUT || arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST || arch == ENUM_ARCHETYPE.ARCH_SESS_DISP);
                bool rev = (arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV || arch == ENUM_ARCHETYPE.ARCH_OB_REJECT ||
                            arch == ENUM_ARCHETYPE.ARCH_IFVG ||                // v4.47 [IFVG]: inversion = reversal hypothesis
                            arch == ENUM_ARCHETYPE.ARCH_VA_REV);               // v4.97 [VP-4]: fade at a profile level = reversal family
                // M1 ATR percentile: dead volatility hurts momentum/chase setups,
                // expansion volatility hurts mean reversion - proportionally.
                if (S.atrPctValid)
                {
                    if (S.atrPct < ElsConstants.ATR_PCT_LOW && cont)
                        compat -= 0.30 * (1.0 - (double)S.atrPct / (double)ElsConstants.ATR_PCT_LOW);
                    if (S.atrPct > ElsConstants.ATR_PCT_HIGH && rev)
                        compat -= 0.30 * MqlMath.Clamp((double)(S.atrPct - ElsConstants.ATR_PCT_HIGH) / (double)(100 - ElsConstants.ATR_PCT_HIGH), 0.0, 1.0);
                }
                // BBW percentile: a fully-expanded band degrades breakout chasing.
                if (S.bbwPctValid && arch == ENUM_ARCHETYPE.ARCH_BREAKOUT && S.bbwPct >= ElsConstants.BBW_PCT_BREAK_MAX)
                    compat -= 0.25 * MqlMath.Clamp((double)(S.bbwPct - ElsConstants.BBW_PCT_BREAK_MAX) / (double)(100 - ElsConstants.BBW_PCT_BREAK_MAX), 0.0, 1.0);
                // H4 ATR percentile: the slow regime weights the fast engine.
                if (S.h4AtrPctValid)
                {
                    if (S.h4AtrPct < ElsConstants.H4_ATR_LOW_PCT && !rev)
                        compat -= 0.30 * (1.0 - (double)S.h4AtrPct / (double)ElsConstants.H4_ATR_LOW_PCT);
                    if (S.h4AtrPct > ElsConstants.H4_ATR_HIGH_PCT && rev)
                        compat -= 0.30 * MqlMath.Clamp((double)(S.h4AtrPct - ElsConstants.H4_ATR_HIGH_PCT) / (double)(100 - ElsConstants.H4_ATR_HIGH_PCT), 0.0, 1.0);
                }
                return MqlMath.Clamp(compat, 0.05, 1.0);
            }

            // v4.20 [P0-1]: bounded size degradation for low compatibility
            // (floor 0.70x at the worst compatibility - never zero, never a block).
            private double RegimeSizeMult(SymCtx S, SetupCandidate c)
            {
                if (!InpRegimeSoftGate) return 1.0;
                double compat = RegimeCompatScore(S, c.arch);
                if (compat >= 0.75) return 1.0;
                return 0.70 + 0.30 * MqlMath.Clamp((compat - 0.05) / 0.70, 0.0, 1.0);
            }

            // SR-033 (D4a): the zone-anchored BuildEventChain stub that lived here
            // did not match MQL5:22194 (sweep-anchored chain builder returning the
            // chain length) and had no callers. The TRUE port owns ScoreEngine.cs.
        }

    // ---- Engines/StructureEngine.cs ----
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

    // ---- Engines/SweepIntelEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:19602. The candidate ATR: live engine value, LocalATR fallback.
            private double CandATR(SymCtx S)
            {
                return (S.atr > 0.0) ? S.atr : LocalATR(S, 1, InpATRPeriod);
            }

            // MQL5:21907. Terminal classification of the freshest aligned sweep
            // track: REVERSAL / BREAKOUT / AMBIGUOUS with 0..100 component scores.
            // Returns false when no live track exists (fail-open: the caller falls
            // back to the legacy event-window composition).
            private bool SweepClassify(SymCtx S, int dir, SweepClassOut outp, int trackIdx = -1)
            {
                outp.cls = (int)ENUM_SWEEP_CLASS.SWCLS_NONE; outp.revP = 0.0; outp.accP = 0.0;
                DateTime now = TimeCurrent();
                int window = MqlMath.MathMax(InpSweepValidBars, InpSweepTrackBars);
                int best = trackIdx;   // v4.31 [audit-3b]: the CALLER'S authoritative
                                       // track (level-matched) wins when supplied.
                if (best < 0 || best >= S.swTrackCount)
                {
                    best = -1;
                    for (int m = 0; m < S.swTrackCount; m++)
                    {
                        if (S.swTrack[m].dir != dir) continue;
                        if (S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_NONE || S.swTrack[m].state == (int)ENUM_SWEEP_STATE.SWST_EXPIRED) continue;
                        if (AgeBars(S.swTrack[m].tSweep, now) > window) continue;
                        if (best < 0 || S.swTrack[m].tSweep > S.swTrack[best].tSweep) best = m;
                    }
                }
                else
                {
                    if (S.swTrack[best].dir != dir ||
                        S.swTrack[best].state == (int)ENUM_SWEEP_STATE.SWST_NONE ||
                        S.swTrack[best].state == (int)ENUM_SWEEP_STATE.SWST_EXPIRED ||
                        AgeBars(S.swTrack[best].tSweep, now) > window)
                        return false;                       // stale caller link: no verdict
                }
                if (best < 0) return false;
                SweepTrack tk = S.swTrack[best];   // read-only below; no write-back needed

                double revP;
                switch ((ENUM_SWEEP_STATE)tk.state)
                {
                    case ENUM_SWEEP_STATE.SWST_RAIDED: revP = 25.0; break;
                    case ENUM_SWEEP_STATE.SWST_RECLAIM_PENDING: revP = 45.0; break;
                    case ENUM_SWEEP_STATE.SWST_RECLAIM_CONFIRMED: revP = 70.0; break;
                    case ENUM_SWEEP_STATE.SWST_REACTION_CONFIRMED: revP = 90.0; break;
                    case ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED: revP = 5.0; break;
                    case ENUM_SWEEP_STATE.SWST_FAILED: revP = 10.0; break;
                    default: revP = 20.0; break;
                }
                int barsToReclaim = (tk.tReclaim > Unix0) ? AgeBars(tk.tSweep, tk.tReclaim) : 99;
                revP += 15.0 * tk.liqClassW + 20.0 * tk.sweepQ;
                if (tk.dispOpp) revP += 10.0;
                if (tk.microBOS) revP += 10.0;
                if (barsToReclaim <= 2) revP += 10.0;      // fast reclaim is informative
                else if (barsToReclaim <= 5) revP += 5.0;
                revP = MqlMath.Clamp(revP, 0.0, 100.0);

                double accP = 40.0 * MqlMath.Clamp(tk.closesBeyond / 4.0, 0.0, 1.0)
                            + 30.0 * MqlMath.Clamp(tk.maxBeyondATR / 1.0, 0.0, 1.0)
                            + 20.0 * MqlMath.Clamp(tk.consecBeyond / 3.0, 0.0, 1.0);
                if (tk.tReclaim <= Unix0) accP += 10.0;              // never even tried to reclaim
                accP = MqlMath.Clamp(accP, 0.0, 100.0);

                // v4.20 [P2-12]: learned context blend - the deterministic rule
                // scores are nudged by the rich contextual statistics (shrunk,
                // bounded +/- 12, fail-open below 60 combined samples).
                if (InpSweepLearnBlend && InpStatsRichOn)
                {
                    int samples = 0;
                    // v4.30 [P0-C]: SWEPT-side class. A dir>0 raid took SELL-SIDE
                    // (below) liquidity - the statistics key is the class of the
                    // liquidity actually raided, not the target side.
                    int liqRev = -1;
                    if (tk.pool_id > 0)
                        for (int pk = 0; pk < S.liqCount && liqRev < 0; pk++)
                            if (S.liq[pk].active && S.liq[pk].pool_id == tk.pool_id)
                                liqRev = PoolLiqClass(S.liq[pk]);
                    if (liqRev < 0) liqRev = (dir > 0) ? S.liqBelowClass : S.liqAboveClass;
                    int liqBo = (dir > 0) ? S.liqAboveClass : S.liqBelowClass;
                    double eRev = RichCtxExpectancy(ENUM_ARCHETYPE.ARCH_SWEEP_REV, S.regime, (int)g_sessQuality, dir,
                                                    liqRev, -1, -1, -1, ref samples);
                    if (samples >= 60)
                    {
                        revP += 12.0 * MqlMath.Clamp(eRev, -1.0, 1.0);
                        revP = MqlMath.Clamp(revP, 0.0, 100.0);
                    }
                    double eBo = RichCtxExpectancy(ENUM_ARCHETYPE.ARCH_BREAKOUT, S.regime, (int)g_sessQuality, dir,
                                                   liqBo, -1, -1, -1, ref samples);
                    if (samples >= 60)
                    {
                        accP += 12.0 * MqlMath.Clamp(eBo, -1.0, 1.0);
                        accP = MqlMath.Clamp(accP, 0.0, 100.0);
                    }
                }

                outp.revP = revP;
                outp.accP = accP;
                if (tk.state == (int)ENUM_SWEEP_STATE.SWST_BREAKOUT_ACCEPTED || accP >= InpBOAcceptanceVeto)
                    outp.cls = (int)ENUM_SWEEP_CLASS.SWCLS_BREAKOUT;
                else if (revP >= 50.0 && accP <= InpBOAcceptanceVeto - 10.0)
                    outp.cls = (int)ENUM_SWEEP_CLASS.SWCLS_REVERSAL;
                else
                    outp.cls = (int)ENUM_SWEEP_CLASS.SWCLS_AMBIGUOUS;

                // journal classification CHANGES only (dedup, diagnostics channel)
                if (outp.cls != tk.lastCls)
                {
                    S.swTrack[best].lastCls = outp.cls;
                    DiagLog(ElsConstants.DIAG_INFO, S.sym, "sweep@" + PriceToStr(S, tk.level) +
                        " class=" + SweepClassToString(outp.cls) +
                        " rev=" + MqlString.DoubleToString(revP, 0) +
                        " acc=" + MqlString.DoubleToString(accP, 0));
                }
                return true;
            }

            // MQL5:20286. v4.30 [P0-B]: AUTHORITATIVE sweep quality from the FSM
            // track. Composition (sum 1.00): pierce 0.20, significance 0.20,
            // creation quality 0.15, reclaim evidence 0.20, consequence 0.15,
            // pool 0.10, with a -0.10 penalty for raids still unresolved.
            private double SweepTrackQuality(SymCtx S, SweepTrack tk)
            {
                double q = 0.0;
                q += 0.20 * MqlMath.Clamp(tk.depthATR / 2.0, 0.0, 1.0);
                q += 0.20 * tk.liqClassW;
                q += 0.15 * tk.sweepQ;
                if (tk.tReclaim > Unix0)
                {
                    int barsToReclaim = AgeBars(tk.tSweep, tk.tReclaim);
                    double speed = (barsToReclaim > 0)
                                 ? MqlMath.Clamp(1.0 - (double)(barsToReclaim - 1) / 6.0, 0.0, 1.0)
                                 : 1.0;
                    double depth = MqlMath.Clamp(tk.reclaimATR / 0.50, 0.0, 1.0);
                    q += 0.20 * MqlMath.Clamp(speed * (0.40 + 0.60 * depth), 0.0, 1.0);
                }
                if (tk.dispOpp) q += 0.09;
                if (tk.microBOS) q += 0.06;
                if (InpLiqRegistryOn && tk.pool_id > 0)
                {
                    bool foundPool = false;
                    for (int pk = 0; pk < S.liqCount; pk++)
                        if (S.liq[pk].active && S.liq[pk].pool_id == tk.pool_id)
                        {
                            q += 0.10 * MqlMath.Clamp(S.liq[pk].liquidity_score / 100.0, 0.0, 1.0);
                            foundPool = true;
                            break;
                        }
                    if (!foundPool) q += 0.05;
                }
                else
                    q += 0.05;
                if (tk.tReclaim <= Unix0 && tk.closesBeyond >= 2) q -= 0.10;
                return MqlMath.Clamp(q, 0.0, 1.0);
            }

            // MQL5:20332. v3.18 [B1]: sweep quality engine (no-track fail-safe).
            // 0..1 score: pierce 0.25, close-back 0.25, significance 0.25,
            // kill-zone timing 0.15, structure reclaim 0.10.
            private double SweepQualityScore(SymCtx S, MarketEvent sw)
            {
                if (sw.strength <= 0.0) return 0.5;
                double atr = CandATR(S);
                if (atr <= 0.0) return 0.5;

                double q = 0.0;
                q += 0.25 * MqlMath.Clamp(sw.strength / 2.0, 0.0, 1.0);

                double curClose = (S.m1.Count > 1) ? S.m1[1].Close : 0.0;
                double pierce = MqlMath.MathAbs(sw.aux - sw.level);
                if (curClose > 0.0 && pierce > 0.0)
                {
                    double reclaim = (sw.dir > 0) ? (curClose - sw.aux) / pierce
                                                  : (sw.aux - curClose) / pierce;
                    q += 0.25 * MqlMath.Clamp(reclaim, 0.0, 1.0);
                }

                if (SweepIsSignificant(S, sw, atr)) q += 0.25;

                if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_CORE) q += 0.15;
                else if (g_sessQuality == ENUM_SESSION_QUALITY.SESSION_EXTENDED) q += 0.07;

                if (sw.dir > 0 && S.lastSLvalid && sw.level < S.lastSLprice) q += 0.10;
                if (sw.dir < 0 && S.lastSHvalid && sw.level > S.lastSHprice) q += 0.10;

                return MqlMath.Clamp(q, 0.0, 1.0);
            }

            // MQL5:19625. v3.18 [B4]: is the swept level structurally significant?
            // Significant = within 0.15 ATR of any SMC15 liquidity pool or any M1
            // swing with 2+ touches (equal highs / lows).
            private bool SweepIsSignificant(SymCtx S, MarketEvent sw, double atr)
            {
                if (atr <= 0.0) return true;
                double tol = 0.15 * atr;
                int si = SMC15_StateIndex(S.sym);
                if (si >= 0 && si < SMC15_states.Count)
                    for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++)
                    {
                        double p = SMC15_states[si].pools[k].price;
                        if (p > 0.0 && MqlMath.MathAbs(p - sw.level) <= tol) return true;
                    }
                for (int k = 0; k < S.shCount; k++)
                    if (S.sh[k].touches >= 2 && MqlMath.MathAbs(S.sh[k].price - sw.level) <= tol) return true;
                for (int k = 0; k < S.slCount; k++)
                    if (S.sl2[k].touches >= 2 && MqlMath.MathAbs(S.sl2[k].price - sw.level) <= tol) return true;
                return false;
            }

            // MQL5:20371. v3.18 [B3]: post-sweep displacement confirmation.
            // Within InpSweepConfirmBars bars after the sweep: a body >=
            // InpDispBodyATR x ATR in the trade direction closing beyond the
            // swept level by >= 0.10 ATR. Kills poke-through-and-drift-back.
            private bool SweepDisplacementConfirmed(SymCtx S, MarketEvent sw, int dir)
            {
                double atr = CandATR(S);
                if (atr <= 0.0) return false;

                int n = S.m1.Count;
                int swB = IBarShift(S, sw.time, false);
                if (swB < 1) return false;

                int back = MqlMath.MathMax(1, swB - InpSweepConfirmBars);
                for (int k = swB - 1; k >= back; k--)
                {
                    if (k < 1 || k >= n) continue;
                    bool dirOk = (dir > 0) ? (S.m1[k].Close > S.m1[k].Open)
                                           : (S.m1[k].Close < S.m1[k].Open);
                    if (!dirOk) continue;
                    double body = MqlMath.MathAbs(S.m1[k].Close - S.m1[k].Open);
                    if (body < InpDispBodyATR * atr) continue;
                    if (dir > 0 && S.m1[k].Close > sw.level + 0.10 * atr) return true;
                    if (dir < 0 && S.m1[k].Close < sw.level - 0.10 * atr) return true;
                }
                return false;
            }

            // MQL5:24262. Broker minimum-stop floor (ATR term + robust-spread term).
            private double SLFloorDist(SymCtx S)
            {
                if (!InpUseSLFloor) return 0.0;
                double floor_dist = 0.0;
                double atr = CandATR(S);
                if (InpSLFloorATRMult > 0.0 && atr > 0.0)
                    floor_dist = MqlMath.MathMax(floor_dist, InpSLFloorATRMult * atr);
                // v4.79 [V79-1]: the spread term uses the ROBUST spread -
                // max(live, EMA base).
                if (InpSLFloorSpreadXV79 > 0.0)
                {
                    double spread = S.tick.Ask - S.tick.Bid;
                    if (S.spreadBase > 0.0) spread = MqlMath.MathMax(spread, S.spreadBase * S.point);
                    if (spread > 0.0) floor_dist = MqlMath.MathMax(floor_dist, InpSLFloorSpreadXV79 * spread);
                }
                return floor_dist;
            }

            // MQL5:24282. v4.43 [FIX-1]: ONE risk definition everywhere.
            private double EffectiveSLDist(SymCtx S, double entry_est, double sl_struct)
            {
                double dist = MqlMath.MathAbs(entry_est - sl_struct);
                double fl = SLFloorDist(S);
                return (fl > dist) ? fl : dist;
            }
        }

    // ---- Engines/VolumeEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // MQL5:17476. SECTION 19: VOLUME ENGINE (fixes K2 / NEW-K; section 12).
            // Regime is derived from the LAST CLOSED BAR's actual tick volume
            // against the rolling mean of prior closed bars, PER SYMBOL. No
            // in-progress tick counters exist anywhere in this EA.
            private void UpdateVolumeWindow(SymCtx S, int shift)
            {
                if (shift < 0 || shift >= S.m1.Count) return;
                double v = (double)S.m1[shift].TickVolume;

                S.volWindow[S.volWinIdx] = v;
                S.volWinIdx = (S.volWinIdx + 1) % ElsConstants.VOL_WINDOW;
                if (S.volWinCount < ElsConstants.VOL_WINDOW) S.volWinCount++;

                double s = 0.0;
                for (int i = 0; i < S.volWinCount; i++) s += S.volWindow[i];
                S.volAvg = (S.volWinCount > 0) ? s / S.volWinCount : 0.0;
                S.volRatio = (S.volAvg > 0.5) ? (v / S.volAvg) : 1.0;
                S.volRegime = VolumeRegimeOf(S.volRatio);
            }

            // MQL5:17492.
            private ENUM_VOLUME_REGIME VolumeRegimeOf(double r)
            {
                if (r > InpVolExtremeRatio) return ENUM_VOLUME_REGIME.VOL_EXTREME;
                if (r >= InpVolElevatedRatio) return ENUM_VOLUME_REGIME.VOL_ELEVATED;
                if (r < InpVolThinRatio) return ENUM_VOLUME_REGIME.VOL_THIN;
                return ENUM_VOLUME_REGIME.VOL_NORMAL;
            }

            // MQL5:30796.
            private string VolumeRegimeToString(ENUM_VOLUME_REGIME r)
            {
                switch (r)
                {
                    case ENUM_VOLUME_REGIME.VOL_THIN: return "THIN";
                    case ENUM_VOLUME_REGIME.VOL_NORMAL: return "NORMAL";
                    case ENUM_VOLUME_REGIME.VOL_ELEVATED: return "ELEVATED";
                    case ENUM_VOLUME_REGIME.VOL_EXTREME: return "EXTREME";
                }
                return "?";
            }

            // MQL5:17577. VWAP accumulation on one closed bar. Typical price x tick
            // volume; the daily anchor resets at the bar's server midnight, the
            // session anchor at each kill-zone open (g_vwapSessEpoch). Sigma is the
            // volume-weighted standard deviation around the VWAP itself.
            private void UpdateVWAP(SymCtx S, int i)
            {
                int n = S.m1.Count;
                if (i < 1 || i >= n) return;

                double tp = (S.m1[i].High + S.m1[i].Low + S.m1[i].Close) / 3.0;
                double v = (double)S.m1[i].TickVolume;
                if (v <= 0.0) v = 1.0;
                DateTime bt = S.m1[i].Time;

                // daily anchor reset (server midnight of the closed bar)
                DateTime dkey = DayKeyOf(bt);
                if (dkey != S.vwapDayAnchor)
                {
                    S.vwapDayAnchor = dkey;
                    S.vwapPV = 0.0; S.vwapVV = 0.0; S.vwapPV2 = 0.0;
                }

                // session anchor reset at each kill-zone open
                if (g_vwapSessEpoch > Unix0)
                {
                    if (bt >= g_vwapSessEpoch && S.vwapSessAnchor != g_vwapSessEpoch)
                    {
                        S.vwapSessAnchor = g_vwapSessEpoch;
                        S.vwapSessPV = 0.0; S.vwapSessVV = 0.0; S.vwapSessPV2 = 0.0;
                    }
                }
                else if (S.vwapSessAnchor != Unix0)
                {
                    S.vwapSessAnchor = Unix0;            // no epoch observed yet: clear stale
                    S.vwapSessPV = 0.0; S.vwapSessVV = 0.0; S.vwapSessPV2 = 0.0;
                }

                // daily sums (always)
                S.vwapPV += tp * v;
                S.vwapVV += v;
                S.vwapPV2 += tp * tp * v;
                if (S.vwapVV > 0.0)
                {
                    S.vwapDay = S.vwapPV / S.vwapVV;
                    double var2 = S.vwapPV2 / S.vwapVV - S.vwapDay * S.vwapDay;
                    S.vwapDaySigma = (var2 > 0.0) ? MqlMath.MathSqrt(var2) : 0.0;
                    S.vwapDayValid = true;
                }

                // session sums (bars at/after the current kill-zone epoch only)
                if (S.vwapSessAnchor > Unix0 && bt >= S.vwapSessAnchor)
                {
                    S.vwapSessPV += tp * v;
                    S.vwapSessVV += v;
                    S.vwapSessPV2 += tp * tp * v;
                    if (S.vwapSessVV > 0.0)
                    {
                        S.vwapSess = S.vwapSessPV / S.vwapSessVV;
                        double vs2 = S.vwapSessPV2 / S.vwapSessVV - S.vwapSess * S.vwapSess;
                        S.vwapSessSigma = (vs2 > 0.0) ? MqlMath.MathSqrt(vs2) : 0.0;
                        S.vwapSessValid = true;
                    }
                }
            }
        }

    // ---- Engines/ZoneEngine.cs ----
        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // Seams: implemented by their owning drops (calls compile away until then).
            partial void SMC15_OnZoneCreated(string sym, int dir, double zoneHigh, double zoneLow);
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
                SMC15_OnZoneCreated(S.sym, (dir > 0 ? (int)SMC15_DIR.SMC15_LONG : (int)SMC15_DIR.SMC15_SHORT), zh, zl);   // v3.15 hook 4: doctrine classification (T1/T2/T3, IDM, P/D)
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

    // ---- MarketData.cs ----
        public static class MqlDefs
        {
            public const int INVALID_HANDLE = -1;
        }

        public partial class EliteLiquidityScalperProV3 : Robot
        {
            // ---- D2 globals (MQL5 g_*) ----
            private SymCtx[] g_ctx;
            private int g_symCount;
            private int g_chartCtxIdx = -1;
            private string g_brokerName = "";
            private string g_symSuffix = "";
            private string g_symPrefix = "";
            // ---- D2.2 resolver catalog cache (SR-026) ----
            // cTrader logs a platform error for EVERY Symbols.GetSymbol /
            // MarketData.GetBars call naming a symbol the broker does not
            // carry (MQL5's SymbolSelect/SymbolInfoInteger probes are quiet).
            // D2.1 probed ~200 alias x suffix candidates per request, which
            // flooded the log and hit the 300KB cap. D2.2 enumerates the
            // broker catalog ONCE, then resolves every candidate against the
            // cache: names absent from the catalog return false WITHOUT
            // touching the API, so the platform never logs a miss.
            private List<string> _catalog = null;                    // actual-case broker names, session-cached
            private HashSet<string> _catalogExact = null;            // exact-case membership
            private Dictionary<string, string> _catalogUpper = null; // UPPER -> actual (first wins)
            private Dictionary<string, bool> _tradeableCache = null; // actual name -> M1-history verdict
            private bool _catalogFailed = false;                     // enumeration unsupported: direct-probe fallback
            private int g_acAliasN;
            private static readonly DateTime Unix0 = MqlTime.FromUnix(0);

            // ---- cTrader handles (side tables; SymCtx stays 1:1 with MQL5) ----
            private Symbol[] _cSym;
            private Bars[] _cBarsM1;
            private Bars[] _cBarsM15;
            private Bars[] _cBarsH4;
            private DateTime[] _lastQuoteT;

            // ================= LIFECYCLE DISPATCH =================
            // ModuleInit/ModuleDeinit are implemented ONCE here; per-drop partials
            // (implemented by later drops) vanish until then. Pass partials
            // (PortfolioPass/SymbolPassLoop/...) are implemented by the D11
            // integration drop when every stage exists.
            partial void ModuleInit()
            {
                ModuleInitD2();
                ModuleInitD3(); ModuleInitD4(); ModuleInitD5(); ModuleInitD6();
                ModuleInitD7(); ModuleInitD8(); ModuleInitD9(); ModuleInitD10();
                ModuleInitD11();
            }

            partial void ModuleDeinit()
            {
                ModuleDeinitD11(); ModuleDeinitD10(); ModuleDeinitD9();
                ModuleDeinitD8(); ModuleDeinitD7(); ModuleDeinitD6();
                ModuleDeinitD5(); ModuleDeinitD4(); ModuleDeinitD3();
                ModuleDeinitD2();
            }

            partial void ModuleInitD3(); partial void ModuleInitD4();
            partial void ModuleInitD5(); partial void ModuleInitD6();
            partial void ModuleInitD7(); partial void ModuleInitD8();
            partial void ModuleInitD9(); partial void ModuleInitD10();
            partial void ModuleInitD11();
            partial void ModuleDeinitD2(); partial void ModuleDeinitD3();
            partial void ModuleDeinitD4(); partial void ModuleDeinitD5();
            partial void ModuleDeinitD6(); partial void ModuleDeinitD7();
            partial void ModuleDeinitD8(); partial void ModuleDeinitD9();
            partial void ModuleDeinitD10(); partial void ModuleDeinitD11();

            // Engine-stage seams (implemented by their owning drops).
            partial void ProcessClosedBar(SymCtx S, int shift);
            partial void UpdateDynamicIndicators(SymCtx S);
            partial void UpdateMTFContext(SymCtx S);

            private void ModuleInitD2()
            {
                g_ctx = new SymCtx[ElsConstants.MAX_SYMBOLS];
                for (int i = 0; i < g_ctx.Length; i++) g_ctx[i] = new SymCtx();
                _cSym = new Symbol[ElsConstants.MAX_SYMBOLS];
                _cBarsM1 = new Bars[ElsConstants.MAX_SYMBOLS];
                _cBarsM15 = new Bars[ElsConstants.MAX_SYMBOLS];
                _cBarsH4 = new Bars[ElsConstants.MAX_SYMBOLS];
                _lastQuoteT = new DateTime[ElsConstants.MAX_SYMBOLS];
                for (int qi = 0; qi < _lastQuoteT.Length; qi++) _lastQuoteT[qi] = Unix0;
                g_symCount = 0;
                g_chartCtxIdx = -1;
                DetectBroker();
                BuildUniverse();
                PrintUniverseTable();
            }

            // ================= CLOCK =================
            // MQL5: TimeCurrent/TimeTradeServer -> cTrader Server.Time (correct in
            // live AND backtest). GmtNow/GMT-offset logic lands with D3 sessions.
            private DateTime TimeCurrent() { return Server.Time; }
            private DateTime TimeTradeServer() { return Server.Time; }

            // ================= DIAGLOG (minimal; full ring/file in D10) =================
            private void DiagLog(int sev, string sym, string msg)
            {
                if (!InpDiagEnabled && sev != ElsConstants.DIAG_ERR) return;
                if (sev == ElsConstants.DIAG_INFO && !InpVerboseLogs) return;
                string tag = sev == ElsConstants.DIAG_WARN ? "WARN"
                    : sev == ElsConstants.DIAG_ERR ? "ERR"
                    : sev == ElsConstants.DIAG_TRADE ? "TRADE"
                    : sev == ElsConstants.DIAG_SYS ? "SYS" : "INFO";
                _log.Print("ELS3 [" + tag + "] " + sym + ": " + msg);
            }

            // ================= SYMBOL CLASSIFICATION (MQL5:5851) =================
            private ENUM_SYM_CLASS SymClassOf(string canonical)
            {
                string u = MqlString.StringToUpper(canonical);
                if (MqlString.StringFind(u, "XAU") >= 0 || MqlString.StringFind(u, "XAG") >= 0 ||
                    MqlString.StringFind(u, "XPT") >= 0 || MqlString.StringFind(u, "XPD") >= 0 ||
                    u == "GOLD" || u == "SILVER" || u == "PLATINUM" || u == "PALLADIUM")
                    return ENUM_SYM_CLASS.SYM_METAL;
                if (MqlString.StringFind(u, "OIL") >= 0 || MqlString.StringFind(u, "WTI") >= 0 ||
                    MqlString.StringFind(u, "BRENT") >= 0 || MqlString.StringFind(u, "CRUDE") >= 0 ||
                    MqlString.StringFind(u, "NGAS") >= 0 || MqlString.StringFind(u, "NATGAS") >= 0 ||
                    MqlString.StringFind(u, "GAS") >= 0)
                    return ENUM_SYM_CLASS.SYM_ENERGY;
                bool allAlpha = (MqlString.StringLen(u) == 6);
                if (allAlpha)
                    for (int i = 0; i < 6; i++)
                    {
                        int c = MqlString.StringGetCharacter(u, i);
                        if (c < 'A' || c > 'Z') { allAlpha = false; break; }
                    }
                if (allAlpha) return ENUM_SYM_CLASS.SYM_FX;
                if (InpSynEnable && SynFamilyOfName(u) != ENUM_SYN_FAMILY.SYNFAM_NONE)
                    return ENUM_SYM_CLASS.SYM_SYNTHETIC;
                bool hasDigit = false;
                for (int i = 0; i < MqlString.StringLen(u); i++)
                {
                    int c = MqlString.StringGetCharacter(u, i);
                    if (c >= '0' && c <= '9') { hasDigit = true; break; }
                }
                if (hasDigit) return ENUM_SYM_CLASS.SYM_INDEX;
                return ENUM_SYM_CLASS.SYM_OTHER;
            }

            private string CorrGroupOf(string canonical, ENUM_SYM_CLASS cls)
            {
                if (cls == ENUM_SYM_CLASS.SYM_SYNTHETIC)
                {
                    ENUM_SYN_FAMILY f = SynFamilyOfName(canonical);
                    if (f == ENUM_SYN_FAMILY.SYNFAM_BOOM) return "SYNBOOM";
                    if (f == ENUM_SYN_FAMILY.SYNFAM_CRASH) return "SYNCRASH";
                    if (f == ENUM_SYN_FAMILY.SYNFAM_VOL) return "SYNVOL";
                    if (f == ENUM_SYN_FAMILY.SYNFAM_STEP) return "SYNSTEP";
                    return "SYNOTHER";
                }
                if (cls == ENUM_SYM_CLASS.SYM_INDEX) return "INDEX";
                if (cls == ENUM_SYM_CLASS.SYM_METAL) return "METAL";
                if (cls == ENUM_SYM_CLASS.SYM_ENERGY) return "ENERGY";
                string u = MqlString.StringToUpper(canonical);
                if (MqlString.StringLen(u) == 6)
                {
                    string b = MqlString.StringSubstr(u, 0, 3);
                    string q = MqlString.StringSubstr(u, 3, 3);
                    if (b != "USD") return b;
                    return q;
                }
                return "OTHER";
            }

            private double EffectiveRiskPct(SymCtx S)
            {
                if (S.riskOverride > 0.0) return S.riskOverride;
                double mult = 1.0;
                if (S.cls == ENUM_SYM_CLASS.SYM_SYNTHETIC) mult = InpSynRiskScale;
                if (S.cls == ENUM_SYM_CLASS.SYM_INDEX) mult = InpIndexRiskScale;
                else if (S.cls == ENUM_SYM_CLASS.SYM_METAL) mult = InpMetalRiskScale;
                else if (S.cls == ENUM_SYM_CLASS.SYM_ENERGY) mult = InpEnergyRiskScale;
                return InpRiskPercent * mult;
            }

            // ================= SYNTHETIC NAME HELPERS (MQL5:3795+) =================
            private string SynCompact(string name)
            {
                string s = MqlString.StringToUpper(name ?? "");
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < MqlString.StringLen(s); i++)
                {
                    int c = MqlString.StringGetCharacter(s, i);
                    if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z'))
                        sb.Append((char)c);
                }
                return sb.ToString();
            }

            private ENUM_SYN_FAMILY SynFamilyOfName(string name)
            {
                string c = SynCompact(name);
                int len = MqlString.StringLen(c);
                if (len == 0) return ENUM_SYN_FAMILY.SYNFAM_NONE;
                if (MqlString.StringFind(c, "BOOM") == 0) return ENUM_SYN_FAMILY.SYNFAM_BOOM;
                if (MqlString.StringFind(c, "CRASH") == 0) return ENUM_SYN_FAMILY.SYNFAM_CRASH;
                if (MqlString.StringFind(c, "STEP") == 0) return ENUM_SYN_FAMILY.SYNFAM_STEP;
                if (MqlString.StringFind(c, "JUMP") == 0) return ENUM_SYN_FAMILY.SYNFAM_JUMP;
                if (MqlString.StringFind(c, "RANGEBREAK") == 0 || MqlString.StringFind(c, "RANGEBRK") == 0)
                    return ENUM_SYN_FAMILY.SYNFAM_RANGE;
                if (MqlString.StringFind(c, "VOLATILITY") == 0) return ENUM_SYN_FAMILY.SYNFAM_VOL;
                if (len > 3 && MqlString.StringFind(c, "VOL") == 0) return ENUM_SYN_FAMILY.SYNFAM_VOL;
                if (MqlString.StringFind(c, "VIX") == 0) return ENUM_SYN_FAMILY.SYNFAM_VOL;
                if (MqlString.StringGetCharacter(c, 0) == 'V' && len > 1)
                {
                    bool restDigits = true;
                    for (int i = 1; i < len; i++)
                    {
                        int ch = MqlString.StringGetCharacter(c, i);
                        if (ch < '0' || ch > '9') { restDigits = false; break; }
                    }
                    if (restDigits) return ENUM_SYN_FAMILY.SYNFAM_VOL;
                }
                return ENUM_SYN_FAMILY.SYNFAM_NONE;
            }

            private int SynSpacedAliases(string name, List<string> output)
            {
                output.Clear();
                ENUM_SYN_FAMILY f = SynFamilyOfName(name);
                string fam = "";
                if (f == ENUM_SYN_FAMILY.SYNFAM_BOOM) fam = "Boom";
                else if (f == ENUM_SYN_FAMILY.SYNFAM_CRASH) fam = "Crash";
                else if (f == ENUM_SYN_FAMILY.SYNFAM_STEP) fam = "Step";
                else if (f == ENUM_SYN_FAMILY.SYNFAM_JUMP) fam = "Jump";
                else if (f == ENUM_SYN_FAMILY.SYNFAM_RANGE) fam = "Range Break";
                else if (f == ENUM_SYN_FAMILY.SYNFAM_VOL) fam = "Volatility";
                else return 0;
                string c = SynCompact(name);
                int len = MqlString.StringLen(c);
                int ds = -1, de = len;
                for (int i = 0; i < len; i++)
                {
                    int ch = MqlString.StringGetCharacter(c, i);
                    bool isD = (ch >= '0' && ch <= '9');
                    if (isD && ds < 0) ds = i;
                    if (!isD && ds >= 0) { de = i; break; }
                }
                string num = (ds >= 0) ? MqlString.StringSubstr(c, ds, de - ds) : "";
                if (f == ENUM_SYN_FAMILY.SYNFAM_STEP || num == "")
                {
                    output.Add((f == ENUM_SYN_FAMILY.SYNFAM_STEP) ? "Step Index" : fam + " Index");
                    return 1;
                }
                output.Add(fam + " " + num + " Index");
                output.Add(fam + " " + num);
                return 2;
            }

            private bool SynIsSynthetic(string name)
            {
                return (InpSynEnable && SynFamilyOfName(name) != ENUM_SYN_FAMILY.SYNFAM_NONE);
            }

            // ================= BROKER DETECT + RESOLVER (MQL5:5489+) =================
            private bool SymTradeable(string s)
            {
                if (MqlString.StringLen(s) == 0) return false;
                // D2.2 (SR-026): catalog-gated probe. Names absent from the
                // broker catalog return false WITHOUT touching the API, so
                // cTrader never logs "Failed to get symbol" for a miss.
                // Verdict (SR-012) is unchanged: resolvable symbol with
                // available M1 history, now memoized per actual name.
                string actual = CatalogResolve(s);
                if (actual == "")
                {
                    if (!_catalogFailed) return false;
                    return DirectTradeable(s);   // enumeration unsupported: legacy direct probe
                }
                if (_tradeableCache.TryGetValue(actual, out bool cached)) return cached;
                bool ok = DirectTradeable(actual);
                _tradeableCache[actual] = ok;
                return ok;
            }

            // Single direct API probe; called ONLY for catalog members
            // (plus the _catalogFailed fallback path).
            private bool DirectTradeable(string s)
            {
                try
                {
                    Symbol sym = Symbols.GetSymbol(s);
                    if (sym == null) return false;
                    Bars b = MarketData.GetBars(TimeFrame.Minute, s);
                    return b != null && b.Count > 0;
                }
                catch { return false; }
            }

            // Enumerate the broker catalog ONCE per session (bounded), then
            // serve every membership test from memory. Enumeration itself is
            // quiet; only GetSymbol/GetBars-on-a-missing-name log errors.
            private void EnsureCatalog()
            {
                if (_catalog != null || _catalogFailed) return;
                _catalog = new List<string>();
                _catalogExact = new HashSet<string>();
                _catalogUpper = new Dictionary<string, string>();
                _tradeableCache = new Dictionary<string, bool>();
                try
                {
                    // cTrader API: int indexer yields broker symbol-NAME strings
                    // (official Symbols Sample pattern, used verbatim: for+i+Count).
                    // Enumeration is quiet - it downloads nothing (SR-027).
                    for (int si = 0; si < Symbols.Count; si++)
                    {
                        string name = Symbols[si];
                        if (_catalog.Count >= 5000) break;   // safety bound, catalogued once
                        if (string.IsNullOrEmpty(name)) continue;
                        _catalog.Add(name);
                        _catalogExact.Add(name);
                        string up = MqlString.StringToUpper(name);
                        if (!_catalogUpper.ContainsKey(up)) _catalogUpper[up] = name;
                    }
                }
                catch { _catalogFailed = true; /* fuzzy passes degrade gracefully */ }
            }

            // Resolve a candidate to its actual-case broker name, or "":
            // exact-case first, then case-insensitive. Pure memory lookup.
            private string CatalogResolve(string cand)
            {
                EnsureCatalog();
                if (_catalogFailed || _catalog == null) return "";
                if (_catalogExact.Contains(cand)) return cand;
                string up = MqlString.StringToUpper(cand);
                if (_catalogUpper.TryGetValue(up, out string actual)) return actual;
                return "";
            }

            private List<string> BrokerSymbolNames(int maxProbe)
            {
                EnsureCatalog();
                var names = new List<string>();
                if (_catalogFailed || _catalog == null) return names;
                int n = Math.Min(_catalog.Count, Math.Max(0, maxProbe));
                for (int i = 0; i < n; i++) names.Add(_catalog[i]);
                return names;
            }

            private void DetectBroker()
            {
                g_brokerName = Account.BrokerName ?? "";
                string c = MqlString.StringToLower(g_brokerName);
                if (MqlString.StringFind(c, "icmarket") >= 0) g_symSuffix = ".m";
                else if (MqlString.StringFind(c, "pepperstone") >= 0) g_symSuffix = ".m";
                else if (MqlString.StringFind(c, "ftmo") >= 0) g_symSuffix = ".m";
                else if (MqlString.StringFind(c, "fxtm") >= 0) g_symSuffix = ".m";
                else if (MqlString.StringFind(c, "alpari") >= 0) g_symSuffix = ".m";
                else if (MqlString.StringFind(c, "octa") >= 0) g_symSuffix = ".m";
                else if (MqlString.StringFind(c, " tick ") >= 0 || MqlString.StringFind(c, "tickmill") >= 0) g_symSuffix = ".tm";
                else if (MqlString.StringFind(c, "exness") >= 0) g_symSuffix = "";
                else if (MqlString.StringFind(c, "deriv") >= 0 || MqlString.StringFind(c, "binary") >= 0) g_symSuffix = "";
                else g_symSuffix = "";
                List<string> all = BrokerSymbolNames(400);
                int probe = Math.Min(all.Count, 400);
                // D2.3 (SR-027): a bare EURUSD in the catalog is POSITIVE
                // evidence of a no-suffix broker (cTrader Pepperstone) and
                // must clear a wrong broker-name default (e.g. ".m"). A
                // suffixed EURUSD anywhere still wins (MT5 behavior kept).
                bool sawBare = false;
                string preScan = g_symSuffix;
                for (int i = 0; i < probe; i++)
                {
                    string un = MqlString.StringToUpper(all[i]);
                    int p = MqlString.StringFind(un, "EURUSD");
                    if (p < 0) continue;
                    string tail = MqlString.StringSubstr(un, p + 6);
                    if (MqlString.StringLen(tail) > 4) continue;
                    if (MqlString.StringLen(tail) == 0) { sawBare = true; continue; }
                    int c1 = MqlString.StringGetCharacter(tail, 0);
                    if (c1 >= '0' && c1 <= '9') continue;
                    if (tail == ".M") { g_symSuffix = ".m"; break; }
                    if (tail == "M") { g_symSuffix = "m"; break; }
                    if (tail == "#") { g_symSuffix = "#"; break; }
                    if (tail == "_") { g_symSuffix = "_"; break; }
                    if (tail == "C") { g_symSuffix = "c"; break; }
                    if (tail == ".") { g_symSuffix = "."; break; }
                    if (tail == ".PRO") { g_symSuffix = ".pro"; break; }
                    if (tail == ".ECN") { g_symSuffix = ".ecn"; break; }
                    if (tail == ".R") { g_symSuffix = ".r"; break; }
                    if (tail == "!") { g_symSuffix = "!"; break; }
                }
                if (g_symSuffix == preScan && sawBare) g_symSuffix = "";
                g_symPrefix = "";
            }

            private int AliasList(string req, List<string> output)
            {
                output.Clear();
                string r = MqlString.StringToUpper(req);
                output.Add(r);
                var add = new List<string>();
                var synAl = new List<string>();
                SynSpacedAliases(r, synAl);
                foreach (string a2 in synAl)
                {
                    if (add.Count >= ElsConstants.MAX_ALIASES) break;
                    add.Add(a2);
                }
                string[] extra = null;
                if (r == "US30") extra = new[] { "DJ30", "DOW30", "DJI", "WS30", "US30CASH" };
                else if (r == "NAS100") extra = new[] { "USTEC", "NDX100", "US100", "NAS100CASH", "TECH100" };
                else if (r == "SPX500") extra = new[] { "US500", "SP500", "SPX", "US500CASH" };
                else if (r == "GER40") extra = new[] { "DAX40", "DE40", "GER30", "DAX", "DAX30", "DE30" };
                else if (r == "UK100") extra = new[] { "FTSE100", "UK100CASH" };
                else if (r == "FRA40") extra = new[] { "CAC40", "FR40" };
                else if (r == "EU50") extra = new[] { "STOXX50", "EUSTX50" };
                else if (r == "JPN225") extra = new[] { "NIKKEI225", "JP225" };
                else if (r == "AUS200") extra = new[] { "ASX200", "AU200" };
                else if (r == "HK50") extra = new[] { "HSI", "HK50CASH" };
                else if (r == "US2000") extra = new[] { "RUSSELL2000", "US2000CASH" };
                else if (r == "XAUUSD") extra = new[] { "GOLD", "GOLDUSD" };
                else if (r == "XAGUSD") extra = new[] { "SILVER", "SILVERUSD" };
                else if (r == "XPTUSD") extra = new[] { "PLATINUM" };
                else if (r == "XPDUSD") extra = new[] { "PALLADIUM" };
                else if (r == "USOIL") extra = new[] { "WTI", "CRUDOIL", "CL", "USOIL.SPOT" };
                else if (r == "UKOIL") extra = new[] { "BRENT", "UKOIL.SPOT" };
                else if (r == "NGAS") extra = new[] { "NATGAS", "NATURALGAS" };
                if (extra != null)
                    foreach (string e in extra)
                    {
                        if (add.Count >= ElsConstants.MAX_ALIASES + 8) break;
                        add.Add(e);
                    }
                output.AddRange(add);
                return output.Count;
            }

            private int BuildSuffixList(List<string> output)
            {
                output.Clear();
                string[] list = { "", g_symSuffix, ".m", "m", ".cash", "cash", ".", "#", "_", "c", ".pro", ".ecn" };
                foreach (string s in list)
                {
                    bool dup = false;
                    foreach (string k in output) if (k == s) { dup = true; break; }
                    if (!dup) output.Add(s);
                }
                return output.Count;
            }

            private string ResolveSymbol(string requested, out string whyNot)
            {
                whyNot = "";
                if (MqlString.StringLen(requested) == 0) { whyNot = "empty name"; return ""; }
                if (SymTradeable(requested)) return requested;
                var aliases = new List<string>();
                var sufs = new List<string>();
                AliasList(requested, aliases);
                BuildSuffixList(sufs);
                foreach (string a in aliases)
                    foreach (string s in sufs)
                    {
                        if (s == "") continue;
                        string cand = a + s;
                        // aliases are UPPERCASE; broker names may be mixed-case:
                        // probe exact, then case-insensitive scan for the candidate.
                        if (SymTradeable(cand)) return cand;
                        string ci = ResolveCaseInsensitive(cand);
                        if (ci != "") return ci;
                    }
                foreach (string a in aliases)
                {
                    if (SymTradeable(a)) return a;
                    string ci = ResolveCaseInsensitive(a);
                    if (ci != "") return ci;
                }
                if (MqlString.StringLen(g_symPrefix) > 0)
                    foreach (string a in aliases)
                    {
                        string cand = g_symPrefix + a;
                        if (SymTradeable(cand)) return cand;
                    }
                List<string> all = BrokerSymbolNames(int.MaxValue);
                foreach (string a in aliases)
                {
                    // D2.3 (SR-027): NAME-ONLY pre-filter (no API calls, no
                    // downloads). MQL5 keeps the SHORTEST tradeable prefix
                    // match, so probing the matches shortest-first and
                    // returning the first tradeable hit reproduces MQL5
                    // exactly with ~1 probe instead of ~2000.
                    var matches = new List<string>();
                    foreach (string nm in all)
                    {
                        string un = MqlString.StringToUpper(nm);
                        if (MqlString.StringFind(un, a) != 0) continue;
                        matches.Add(nm);
                    }
                    // Stable shortest-first extraction (strict < keeps the
                    // earliest catalog entry on ties, exactly like MQL5).
                    while (matches.Count > 0)
                    {
                        int bi = 0;
                        for (int k = 1; k < matches.Count; k++)
                            if (MqlString.StringLen(matches[k]) < MqlString.StringLen(matches[bi])) bi = k;
                        string m = matches[bi];
                        matches.RemoveAt(bi);
                        if (SymTradeable(m)) return m;
                    }
                }
                string reqComp = SynCompact(requested);
                if (MqlString.StringLen(reqComp) > 0)
                    foreach (string nm2 in all)
                    {
                        // D2.3 (SR-027): name-only compact comparison FIRST;
                        // the API probe runs solely for compact-matches
                        // (MQL5 returns the first tradeable one in catalog
                        // order - preserved exactly, ~0-2 probes total).
                        if (SynCompact(nm2) != reqComp) continue;
                        if (SymTradeable(nm2)) return nm2;
                    }
                whyNot = "no tradeable variant at this broker";
                return "";
            }

            // cTrader symbol lookup is case-sensitive; the MQL5 alias matrix is
            // uppercase. This preserves "case-insensitive matching" exactly.
            private string ResolveCaseInsensitive(string upperCand)
            {
                // D2.2 (SR-026): pure catalog-dictionary lookup. The old body
                // re-enumerated the whole broker catalog per candidate (called
                // ~200x per ResolveSymbol) - the log-flood amplifier.
                string actual = CatalogResolve(upperCand);
                if (actual != "" && SymTradeable(actual)) return actual;
                return "";
            }

            // ================= CONTEXT LIFECYCLE (MQL5:5945+) =================
            private int FindCtxBySymbol(string sym)
            {
                if (MqlString.StringLen(sym) == 0) return -1;
                for (int i = 0; i < g_symCount; i++)
                    if (g_ctx[i].sym == sym) return i;
                return -1;
            }

            private void ReNew<T>(T[] arr) where T : new()
            {
                for (int i = 0; i < arr.Length; i++) arr[i] = new T();
            }

            private void InitSymCtx(SymCtx S, string canonical, string resolved,
                ENUM_SYM_CLASS cls, bool scanEnabled, bool managedOnly, double riskOverride)
            {
                S.canon = canonical;
                S.sym = resolved;
                S.cls = cls;
                S.corrGroup = CorrGroupOf(canonical, cls);
                S.isSyn = (cls == ENUM_SYM_CLASS.SYM_SYNTHETIC);
                S.synFam = S.isSyn ? SynFamilyOfName(canonical) : ENUM_SYN_FAMILY.SYNFAM_NONE;
                S.scanEnabled = scanEnabled;
                S.managedOnly = managedOnly;
                S.enabled = (MqlString.StringLen(resolved) > 0);
                S.status = S.enabled ? "OK" : "N/A";
                S.riskOverride = riskOverride;
                S.listOrder = g_symCount;

                Symbol cs = S.enabled ? SafeGetSymbol(resolved) : null;
                if (cs != null)
                {
                    S.point = cs.TickSize;   // SR-013: cTrader TickSize ~= MT5 point
                    S.digits = cs.Digits;
                    S.tickSize = cs.TickSize;
                    S.contract = cs.LotSize;
                    double lot = cs.LotSize > 0 ? cs.LotSize : 100000.0;
                    S.volMin = cs.VolumeInUnitsMin / lot;
                    S.volMax = cs.VolumeInUnitsMax / lot;
                    S.volStep = cs.VolumeInUnitsStep / lot;
                    S.stopsLevel = 0;        // SR-014: cTrader exposes no stops/freeze
                    S.freezeLevel = 0;       // level; FinalizeStops uses spread/ATR floors
                }
                else
                {
                    S.point = 0; S.digits = 0; S.tickSize = 0; S.contract = 0;
                    S.volMin = 0; S.volMax = 0; S.volStep = 0;
                    S.stopsLevel = 0; S.freezeLevel = 0;
                }

                S.m1.Clear();
                S.m15.Clear();
                S.m5.Clear(); S.h1.Clear(); S.h4.Clear(); S.d1.Clear();   // D3b (SR-030)
                S.tick = new MqlTick();
                S.atrH = MqlDefs.INVALID_HANDLE;
                S.atr15H = MqlDefs.INVALID_HANDLE;
                S.atr = 0.0; S.atr15 = 0.0;
                S.atrFresh = false;
                S.lastM1Bar = Unix0; S.lastM15Bar = Unix0; S.lastEngBar = Unix0;
                S.lastM5Bar = Unix0; S.lastH1Bar = Unix0; S.lastH4Bar = Unix0; S.lastD1Bar = Unix0;   // D3b
                S.lastDocBar = Unix0; S.lastHtfBar = Unix0;   // D4a
                S.caughtUpBars = 0; S.skippedBars = 0;
                S.evictedEvents = 0; S.evictedSwings = 0;
                S.newM1 = false; S.newM15 = false;
                S.newM5 = false; S.newH1 = false; S.newH4 = false; S.newD1 = false;   // D3b
                S.newDoc = false; S.newHtf = false;   // D4a
                S.rsiU = new double[0]; S.rsiD = new double[0]; S.rsiAnchor = DateTime.MinValue;   // D3b (SR-031)
                S.warmupDone = false; S.dataOK = false;
                S.staleSec = 0; S.lastDiag = "";

                S.spreadPts = 0.0; S.spreadBase = 0.0;
                S.spreadTicks = 0; S.spreadSpike = false;

                Array.Clear(S.volWindow, 0, S.volWindow.Length);
                S.volWinIdx = 0; S.volWinCount = 0;
                S.volAvg = 0.0; S.volRatio = 1.0;
                S.volRegime = ENUM_VOLUME_REGIME.VOL_NORMAL;

                ReNew(S.sh); ReNew(S.sl2);
                S.shCount = 0; S.slCount = 0;
                S.structState = ENUM_STRUCT_DIR.STRUCT_NEUTRAL;
                S.lastSHprice = 0.0; S.lastSHtime = Unix0; S.lastSHvalid = false;
                S.lastSLprice = 0.0; S.lastSLtime = Unix0; S.lastSLvalid = false;
                S.freshEvtDir = 0; S.freshEvtTime = Unix0; S.freshIsChoch = false;

                S.htfBias = ENUM_HTF_BIAS.HTF_NEUTRAL;
                S.htfStrength = 0.0; S.htfFresh = false;

                ReNew(S.zones); S.zoneCount = 0;
                ReNew(S.events); S.evHead = 0;

                for (int k = 0; k < ElsConstants.MAX_CANDIDATES; k++) ClearCandidate(S.cands[k]);
                S.candCount = 0;
                for (int a = 0; a < (int)ENUM_ARCHETYPE.ARCH_COUNT; a++)
                    for (int d = 0; d < 2; d++)
                        S.coolUntil[a, d] = Unix0;

                S.regime = (int)ENUM_REGIME.REGIME_RANGING;
                S.regimeCand = (int)ENUM_REGIME.REGIME_RANGING;
                S.regimeCandBars = 0; S.regimeBars = 0;
                S.regimePending = false; S.regimeConf = 0.0;
                S.biasH4 = 0; S.biasH1 = 0; S.biasM5 = 0;
                S.biasH4Valid = false; S.biasH1Valid = false; S.biasM5Valid = false;
                S.mtfH4Stamp = Unix0; S.mtfH1Stamp = Unix0; S.mtfM5Stamp = Unix0;
                S.mtfAlign = 0.0; S.mtfAlignAbs = 0.0; S.mtfConflict = false;
                S.selfIdx = -1;
                S.fastRange = 0.0; S.slowRange = 0.0;
                S.liqAboveBest = 0.0; S.liqBelowBest = 0.0;
                S.liqAboveClass = (int)ENUM_LIQ_CLASS.LIQ_INTERNAL;
                S.liqBelowClass = (int)ENUM_LIQ_CLASS.LIQ_INTERNAL;
                S.liqAboveQ = 0.0; S.liqBelowQ = 0.0;
                ReNew(S.swTrack); S.swTrackCount = 0; S.swNextId = 0;

                ReNew(S.liq);
                Array.Clear(S.liqPoolPx, 0, S.liqPoolPx.Length);
                S.liqCount = 0; S.liqNextId = 1;
                S.liqTotalCreated = 0; S.liqTotalExpired = 0;
                S.liqLastRegBar = Unix0; S.liqLastTgtId = 0; S.liqLastTgtQual = 0.0;

                ReNew(S.sbreak);
                S.sbreakCount = 0; S.sbreakNextId = 1; S.sbreakTotal = 0;
                S.chochConfirmedTotal = 0;

                ReNew(S.disps);
                S.dispCount = 0; S.dispNextId = 1; S.dispTotal = 0;
                S.zoneIdNext = 0; S.ifvgCount = 0; S.ifvgIdNext = 0;

                for (int i = 0; i < 2; i++)
                {
                    S.campPnl[i] = 0.0; S.campAdds[i] = 0;
                    S.campLastEntry[i] = Unix0;
                }

                S.detToday = 0; S.execToday = 0;
                S.lastReject = ENUM_REJECT.REJ_NONE;
                S.lastRejectTime = Unix0;
                S.lastEventStr = ""; S.lastEventTime = Unix0;

                Array.Clear(S.spreadRing, 0, S.spreadRing.Length);
                S.spreadRingIdx = 0; S.spreadRingCount = 0;
                S.spreadLastSampleMs = 0;
                S.spreadPctile = 50.0;
                S.spreadSortStamp = Unix0;

                S.rsiH = MqlDefs.INVALID_HANDLE;
                S.atrH4H = MqlDefs.INVALID_HANDLE;
                S.vwapDay = 0.0; S.vwapDaySigma = 0.0; S.vwapDayValid = false;
                S.vwapDayAnchor = Unix0;
                S.vwapPV = 0.0; S.vwapVV = 0.0; S.vwapPV2 = 0.0;
                S.vwapSess = 0.0; S.vwapSessSigma = 0.0; S.vwapSessValid = false;
                S.vwapSessAnchor = Unix0;
                S.vwapSessPV = 0.0; S.vwapSessVV = 0.0; S.vwapSessPV2 = 0.0;
                S.atrPct = 50; S.atrPctValid = false;
                S.bbwPct = 50; S.bbwNow = 0.0; S.bbwPctValid = false;
                S.h4AtrPct = 50; S.h4AtrPctValid = false;
                S.divBull = false; S.divBullTime = Unix0;
                S.divBear = false; S.divBearTime = Unix0;
                S.rsRatio = 1.0; S.rsValid = false;
            }

            private Symbol SafeGetSymbol(string name)
            {
                try { return Symbols.GetSymbol(name); }
                catch { return null; }
            }

            private void ClearCandidate(SetupCandidate c)
            {
                c.arch = ENUM_ARCHETYPE.ARCH_NONE; c.dir = 0;
                c.state = ENUM_CAND_STATE.CAND_ACTIVE;
                c.created = Unix0; c.expires = Unix0;
                c.trig = ENUM_TRIG.TRIG_MARKET; c.trig_level = 0.0;
                c.entry_ref = 0.0; c.sl_struct = 0.0; c.invalidation = 0.0;
                c.tp2_target = 0.0; c.rr = 0.0;
                c.score = 0.0; c.tier = ENUM_TIER.TIER_NONE;
                c.pre_adj_score = 0.0;
                c.factors = new ConfluenceFactors();
                c.note = "";
                c.tele_logged = false; c.attempts = 0;
                c.reject_code = ENUM_REJECT.REJ_NONE;
                c.src_zone_id = 0; c.src_zone_high = 0.0; c.src_zone_low = 0.0;
                c.chain_id = 0; c.chain_len = 0; c.env_mod = 1.0;
                c.regime = (int)ENUM_REGIME.REGIME_RANGING;
                c.stage = (int)ENUM_CAND_STAGE.STAGE_DETECTED;
                c.sw_class = (int)ENUM_SWEEP_CLASS.SWCLS_NONE;
                c.pool_id = 0; c.sweep_id = 0; c.disp_id = 0; c.break_id = 0;
                c.react_score = 0.0; c.zone_q = 0.0;
                c.target_pool_id = 0;
                c.route = 0;
                c.aware_sizeX = 1.0;
                c.lateFired = false;
                c.latency = 0.0; c.ee_chase = 0.0;
            }

            private void CtxCreateHandles(SymCtx S)
            {
                if (!S.enabled) return;
                int si = S.selfIdx;
                try
                {
                    _cSym[si] = SafeGetSymbol(S.sym);
                    _cBarsM1[si] = MarketData.GetBars(TimeFrame.Minute, S.sym);
                    _cBarsM15[si] = MarketData.GetBars(TimeFrame.Minute15, S.sym);
                    if (_cSym[si] == null || _cBarsM1[si] == null || _cBarsM15[si] == null ||
                        _cBarsM1[si].Count < 30 || _cBarsM15[si].Count < 5)
                        throw new Exception("bars unavailable");
                    // ATR/RSI are computed manually (exact Wilder parity with iATR/
                    // iRSI); the int fields keep their MQL5 valid/invalid semantics.
                    S.atrH = 1; S.atr15H = 1;
                }
                catch (Exception ex)
                {
                    S.enabled = false;
                    S.status = "NO ATR";
                    DiagLog(ElsConstants.DIAG_WARN, S.canon,
                        "(" + S.sym + ") disabled - ATR handle failed, err=" + ex.Message);
                    return;
                }
                try
                {
                    _cBarsH4[si] = MarketData.GetBars(TimeFrame.Hour4, S.sym);
                    if (_cBarsH4[si] == null || _cBarsH4[si].Count < 30)
                        throw new Exception("H4 bars unavailable");
                    S.atrH4H = 1;
                    S.rsiH = 1;
                }
                catch (Exception ex)
                {
                    DiagLog(ElsConstants.DIAG_WARN, S.canon,
                        "(" + S.sym + ") RSI/H4-ATR handle failed - " +
                        "divergence and H4 regime checks degraded to fail-safe, err=" + ex.Message);
                }
                D3bEnsureTfBars();   // D3b (SR-030): M5/H1/D1 leases for the MTF engines
                try
                {
                    _cBarsM5[si] = MarketData.GetBars(TimeFrame.Minute5, S.sym);
                    _cBarsH1[si] = MarketData.GetBars(TimeFrame.Hour, S.sym);
                    _cBarsD1[si] = MarketData.GetBars(TimeFrame.Daily, S.sym);
                    if (_cBarsM5[si] == null || _cBarsH1[si] == null || _cBarsD1[si] == null)
                        throw new Exception("M5/H1/D1 bars unavailable");
                }
                catch (Exception ex)
                {
                    DiagLog(ElsConstants.DIAG_WARN, S.canon,
                        "(" + S.sym + ") M5/H1/D1 lease failed - " +
                        "MTF bias degrades to fail-safe neutral, err=" + ex.Message);
                }
                D4LeaseDocBars(S);   // D4a: doctrine-TF + doctrine-HTF leases for SMC15
            }

            // Exact Wilder ATR over a newest-first bar list, evaluated at the last
            // CLOSED bar ([1]) - matches MQL5 CopyBuffer(atrH,0,1,2)[0] bit-for-bit
            // given identical bars (seeded SMA over the oldest `period` TRs, then
            // Wilder smoothing forward). Returns 0 when history is insufficient.
            private double AtrWilder(List<MqlRates> bars, int period)
            {
                if (bars == null || period < 1) return 0.0;
                int closed = bars.Count - 1;   // exclude forming bar [0]
                if (closed < period + 2) return 0.0;
                int last = closed - 1;
                int first = last - period + 1;
                if (first < 2) return 0.0;
                double sum = 0.0;
                for (int i = first; i <= last; i++)
                    sum += TrueRange(bars[i].High, bars[i].Low, bars[i + 1].Close);
                double atr = sum / period;
                for (int i = first - 1; i >= 1; i--)
                    atr = (atr * (period - 1) + TrueRange(bars[i].High, bars[i].Low, bars[i + 1].Close)) / period;
                return atr;
            }

            private double TrueRange(double h, double l, double pc)
            {
                return Math.Max(h - l, Math.Max(Math.Abs(h - pc), Math.Abs(l - pc)));
            }

            // ================= UNIVERSE BUILD (MQL5:13637+) =================
            private int ParseRiskOverrides(List<string> names, List<double> pcts)
            {
                names.Clear(); pcts.Clear();
                string s = InpSymbolRiskOverrides;
                if (MqlString.StringLen(s) == 0) return 0;
                var parts = new List<string>();
                MqlString.StringSplit(s, (ushort)';', parts);
                foreach (string raw in parts)
                {
                    if (MqlString.StringLen(raw) == 0) continue;
                    string t = MqlString.StringTrimLeft(MqlString.StringTrimRight(raw));
                    var kv = new List<string>();
                    if (MqlString.StringSplit(t, (ushort)'=', kv) != 2) continue;
                    string key = MqlString.StringTrimRight(kv[0]);
                    double p = MqlString.StringToDouble(kv[1]);
                    if (p <= 0.0 || p > 5.0) continue;
                    names.Add(key); pcts.Add(p);
                }
                return names.Count;
            }

            private void ParseSymbolList(string list, List<string> output)
            {
                output.Clear();
                string s = list;
                if (MqlString.StringLen(s) == 0) return;
                MqlString.StringReplace(ref s, ";", ",");
                var tmp = new List<string>();
                MqlString.StringSplit(s, (ushort)',', tmp);
                foreach (string raw in tmp)
                {
                    string t = MqlString.StringTrimLeft(MqlString.StringTrimRight(raw));
                    if (MqlString.StringLen(t) > 0) output.Add(t);
                }
            }

            private bool AddUniverseEntry(string canonical, double riskOverride)
            {
                if (g_symCount >= ElsConstants.MAX_SYMBOLS) return false;
                for (int i = 0; i < g_symCount; i++)
                    if (g_ctx[i].canon == canonical) return false;
                string why;
                string resolved = ResolveSymbol(canonical, out why);
                if (AC_DedupeResolved(canonical, resolved, riskOverride) >= 0) return false;
                ENUM_SYM_CLASS cls = SymClassOf(canonical);
                InitSymCtx(g_ctx[g_symCount], canonical, resolved, cls, true, false, riskOverride);
                g_ctx[g_symCount].selfIdx = g_symCount;
                if (resolved == "")
                    DiagLog(ElsConstants.DIAG_WARN, canonical, "DISABLED - " + why);
                else
                    CtxCreateHandles(g_ctx[g_symCount]);
                g_symCount++;
                return true;
            }

            private void BuildUniverse()
            {
                g_symCount = 0;
                g_chartCtxIdx = -1;
                var ovrNames = new List<string>();
                var ovrPcts = new List<double>();
                int nOvr = ParseRiskOverrides(ovrNames, ovrPcts);
                var names = new List<string>();
                var fx = new List<string>();
                ParseSymbolList(InpFXPairsCoreV68, fx);
                foreach (string x in fx)
                    if (MqlString.StringLen(x) > 0 && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(x);
                var idx = new List<string>();
                ParseSymbolList(InpIdxCoreV65, idx);
                foreach (string x in idx)
                    if (MqlString.StringLen(x) > 0 && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(x);
                var cust = new List<string>();
                ParseSymbolList(InpCustomSymbolList, cust);
                foreach (string x in cust)
                    if (MqlString.StringLen(x) > 0 && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(x);
                var syn = new List<string>();
                ParseSymbolList(InpSynList, syn);
                foreach (string x in syn)
                    if (MqlString.StringLen(x) > 0 && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(x);
                if (InpIncludeChartSymbol || !InpMultiSymbol)
                {
                    string cs = Symbol.Name;
                    bool present = false;
                    foreach (string x in names) if (x == cs) { present = true; break; }
                    if (!present && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(cs);
                    for (int i = names.Count - 1; i > 0; i--)
                        if (names[i] == cs)
                        {
                            for (int j = i; j > 0; j--) names[j] = names[j - 1];
                            names[0] = cs;
                            break;
                        }
                }
                for (int i = 0; i < names.Count && g_symCount < ElsConstants.MAX_SYMBOLS; i++)
                {
                    double rov = 0.0;
                    for (int k = 0; k < nOvr; k++)
                        if (ovrNames[k] == names[i]) { rov = ovrPcts[k]; break; }
                    AddUniverseEntry(names[i], rov);
                    if (g_chartCtxIdx < 0 && g_symCount > 0 && g_ctx[g_symCount - 1].sym == Symbol.Name)
                        g_chartCtxIdx = g_symCount - 1;
                }
                AC_ApplyActiveCap();
                if (!InpMultiSymbol)
                    for (int i = 0; i < g_symCount; i++)
                        if (i != g_chartCtxIdx) g_ctx[i].scanEnabled = false;
            }

            private int EnsureCtxForSymbol(string sym)
            {
                int i = FindCtxBySymbol(sym);
                if (i >= 0) return i;
                if (g_symCount >= ElsConstants.MAX_SYMBOLS) return -1;
                ENUM_SYM_CLASS cls = SymClassOf(sym);
                InitSymCtx(g_ctx[g_symCount], sym, sym, cls, false, true, 0.0);
                g_ctx[g_symCount].selfIdx = g_symCount;
                CtxCreateHandles(g_ctx[g_symCount]);
                int idx2 = g_symCount;
                g_symCount++;
                _log.Print("ELS3 RECOVERY: managed-only context created for unlisted symbol " + sym);
                return idx2;
            }

            private void PrintUniverseTable()
            {
                _log.Print("ELS3 UNIVERSE: broker='" + g_brokerName + "'  suffix='" + g_symSuffix +
                    "'  prefix='" + g_symPrefix + "'");
                string scanList = "", capList = "", disList = "", priList = "";
                int nScan = 0, nCap = 0, nDis = 0;
                for (int i = 0; i < g_symCount; i++)
                {
                    string row = MqlString.StringFormat("[%d]%s/%s/%.2f%%",
                        i, g_ctx[i].canon, g_ctx[i].sym, EffectiveRiskPct(g_ctx[i]));
                    if (!g_ctx[i].enabled)
                    {
                        if (nDis > 0) disList += " ";
                        disList += row; nDis++;
                        continue;
                    }
                    if (g_ctx[i].scanEnabled)
                    {
                        if (nScan > 0) scanList += " ";
                        scanList += row; nScan++;
                        continue;
                    }
                    if (nCap > 0) capList += " ";
                    capList += row; nCap++;
                }
                for (int i = 0; i < g_symCount; i++)
                {
                    if (!g_ctx[i].enabled) continue;
                    if (!AC_IsPriority(i)) continue;
                    if (MqlString.StringLen(priList) > 0) priList += " ";
                    priList += g_ctx[i].canon;
                }
                _log.Print("ELS3 UNIVERSE SCANNING (order = cap rank, " + nScan + "): " + scanList);
                _log.Print("ELS3 UNIVERSE CAPPED (not scanned - raise InpMaxSymbolsScan or add to InpACPriorityList, " + nCap + "): " + capList);
                _log.Print("ELS3 UNIVERSE DISABLED (unresolved at this broker, " + nDis + "): " + disList);
                _log.Print("ELS3 UNIVERSE PRIORITY (chart/metals/list - ranked ahead of the cap): " + priList);
                _log.Print("ELS3 UNIVERSE: " + nScan + " symbol(s) actively scanning across " +
                    g_symCount + " contexts");
            }

            // ================= AC REGISTRY SUBMODULE (MQL5:8732+) =================
            private int AC_FindCtxByResolved(string resolved)
            {
                if (MqlString.StringLen(resolved) == 0) return -1;
                for (int i = 0; i < g_symCount; i++)
                    if (g_ctx[i].sym == resolved) return i;
                return -1;
            }

            private bool AC_NameInList(string name, string list)
            {
                if (MqlString.StringLen(list) == 0 || MqlString.StringLen(name) == 0) return false;
                string u = MqlString.StringToUpper(name);
                string l = list;
                MqlString.StringReplace(ref l, ";", ",");
                MqlString.StringReplace(ref l, " ", "");
                var parts = new List<string>();
                MqlString.StringSplit(l, (ushort)',', parts);
                foreach (string raw in parts)
                {
                    string p = MqlString.StringToUpper(raw);
                    if (MqlString.StringLen(p) == 0) continue;
                    if (u == p) return true;
                    if (MqlString.StringFind(u, p) == 0 && MqlString.StringLen(u) <= MqlString.StringLen(p) + 4) return true;
                }
                return false;
            }

            private bool AC_IsPriority(int i)
            {
                if (i < 0 || i >= g_symCount) return false;
                if (i == g_chartCtxIdx) return true;
                if (AC_NameInList(g_ctx[i].canon, InpACPriorityList)) return true;
                if (AC_NameInList(g_ctx[i].sym, InpACPriorityList)) return true;
                if (InpACPriorityMetals && g_ctx[i].cls == ENUM_SYM_CLASS.SYM_METAL) return true;
                return false;
            }

            private int AC_DedupeResolved(string canonical, string resolved, double riskOverride)
            {
                if (!InpACEnable) return -1;
                int idx = AC_FindCtxByResolved(resolved);
                if (idx < 0) return -1;
                if (riskOverride > 0.0 && g_ctx[idx].riskOverride <= 0.0)
                    g_ctx[idx].riskOverride = riskOverride;
                g_acAliasN++;
                DiagLog(ElsConstants.DIAG_SYS, resolved, "REGISTRY alias '" + canonical +
                    "' resolves to existing context [" + idx + "] '" + g_ctx[idx].canon +
                    "' - no duplicate context created");
                return idx;
            }

            private void AC_ApplyActiveCap()
            {
                int cap = Math.Max(1, InpMaxSymbolsScan);
                if (!InpACEnable)
                {
                    int act = 0;
                    for (int i = 0; i < g_symCount; i++)
                    {
                        if (!g_ctx[i].enabled || !g_ctx[i].scanEnabled) continue;
                        act++;
                        if (act > cap)
                        {
                            g_ctx[i].scanEnabled = false;
                            g_ctx[i].status = "CAP";
                        }
                    }
                    if (g_chartCtxIdx >= 0 && g_chartCtxIdx < g_symCount && g_ctx[g_chartCtxIdx].enabled)
                    {
                        g_ctx[g_chartCtxIdx].scanEnabled = true;
                        if (g_ctx[g_chartCtxIdx].status == "CAP") g_ctx[g_chartCtxIdx].status = "OK";
                    }
                    return;
                }
                var order = new List<int>();
                for (int pass = 0; pass < 2; pass++)
                    for (int i = 0; i < g_symCount && order.Count < ElsConstants.MAX_SYMBOLS; i++)
                    {
                        if (!g_ctx[i].enabled || !g_ctx[i].scanEnabled) continue;
                        bool pri = AC_IsPriority(i);
                        if ((pass == 0) == pri) order.Add(i);
                    }
                for (int k = 0; k < order.Count; k++)
                {
                    int i = order[k];
                    if (k >= cap)
                    {
                        g_ctx[i].scanEnabled = false;
                        g_ctx[i].status = "CAP";
                        DiagLog(ElsConstants.DIAG_SYS, g_ctx[i].sym,
                            "REGISTRY active-symbol cap " + cap +
                            " reached: scanning disabled (raise InpMaxSymbolsScan or list it in InpACPriorityList)");
                    }
                }
                if (g_chartCtxIdx >= 0 && g_chartCtxIdx < g_symCount && g_ctx[g_chartCtxIdx].enabled)
                {
                    g_ctx[g_chartCtxIdx].scanEnabled = true;
                    if (g_ctx[g_chartCtxIdx].status == "CAP") g_ctx[g_chartCtxIdx].status = "OK";
                }
                string rank = "";
                for (int k = 0; k < order.Count && k < 12; k++)
                {
                    if (k > 0) rank += " ";
                    rank += g_ctx[order[k]].canon;
                }
                DiagLog(ElsConstants.DIAG_SYS, "-", "REGISTRY cap rank (priority first, configured order behind): " + rank);
            }

            // ================= DATA FEED (MQL5:17181+) =================
            private bool UpdateMarketData(SymCtx S)
            {
                S.newM1 = false;
                S.newM15 = false;
                int si = S.selfIdx;
                Symbol cs = (si >= 0 && si < ElsConstants.MAX_SYMBOLS) ? _cSym[si] : null;
                if (cs == null) cs = SafeGetSymbol(S.sym);
                if (cs == null)
                {
                    S.dataOK = false;
                    S.lastDiag = "no_tick";
                    return false;
                }
                DateTime now = TimeCurrent();
                double prevBid = S.tick.Bid;
                double prevAsk = S.tick.Ask;
                var tk = new MqlTick();
                tk.Time = now;
                tk.Bid = cs.Bid;
                tk.Ask = cs.Ask;
                tk.Last = 0;
                tk.Volume = 0;
                tk.TimeMsc = MqlTime.ToUnixMs(now);
                tk.Flags = 0;
                S.tick = tk;
                if (S.tick.Bid <= 0.0 || S.tick.Ask <= 0.0)
                {
                    S.dataOK = false;
                    S.lastDiag = "bad_tick";
                    return false;
                }
                // SR-015: cTrader exposes no per-tick timestamp for satellite symbols;
                // staleness = no QUOTE CHANGE within the window (fail-closed).
                if (si >= 0 && si < ElsConstants.MAX_SYMBOLS)
                {
                    if (_lastQuoteT[si] == Unix0 || tk.Bid != prevBid || tk.Ask != prevAsk)
                        _lastQuoteT[si] = now;
                    S.staleSec = MqlTime.ToUnix(now) - MqlTime.ToUnix(_lastQuoteT[si]);
                    if (S.staleSec < 0) S.staleSec = 0;
                }
                else
                    S.staleSec = 0;

                Bars b1 = (si >= 0 && si < ElsConstants.MAX_SYMBOLS) ? _cBarsM1[si] : null;
                if (b1 != null && b1.Count > 0)
                {
                    DateTime t1 = b1.LastBar.OpenTime;
                    if (t1 != S.lastM1Bar || S.m1.Count < 30)
                    {
                        if (!CopyBarsNewestFirst(b1, ElsConstants.M1_HISTORY, S.m1) || S.m1.Count < 30)
                        {
                            S.dataOK = false;
                            S.lastDiag = "m1_copy";
                            return false;
                        }
                        S.newM1 = true;
                    }
                }
                else
                {
                    S.dataOK = false;
                    S.lastDiag = "m1_copy";
                    return false;
                }

                Bars b15 = (si >= 0 && si < ElsConstants.MAX_SYMBOLS) ? _cBarsM15[si] : null;
                if (b15 != null && b15.Count > 0)
                {
                    DateTime t15 = b15.LastBar.OpenTime;
                    if (t15 != S.lastM15Bar || S.m15.Count < 5)
                    {
                        if (!CopyBarsNewestFirst(b15, ElsConstants.M15_HISTORY, S.m15) || S.m15.Count < 5)
                            S.lastDiag = "m15_copy";   // NON-FATAL: HTF goes soft-neutral
                        else
                            S.newM15 = true;
                    }
                }
                else
                    S.lastDiag = "m15_copy";

                RefreshTfSeries(S, si, _cBarsM5, ElsConstants.M5_HISTORY, S.m5,   // D3b (SR-030)
                    ref S.lastM5Bar, ref S.newM5, "m5_copy", 12);
                RefreshTfSeries(S, si, _cBarsH1, ElsConstants.H1_HISTORY, S.h1,
                    ref S.lastH1Bar, ref S.newH1, "h1_copy", 12);
                RefreshTfSeries(S, si, _cBarsH4, ElsConstants.H4_HISTORY, S.h4,
                    ref S.lastH4Bar, ref S.newH4, "h4_copy", 12);
                RefreshTfSeries(S, si, _cBarsD1, ElsConstants.D1_HISTORY, S.d1,
                    ref S.lastD1Bar, ref S.newD1, "d1_copy", 2);
                RefreshTfSeries(S, si, _cBarsDoc, ElsConstants.M15_HISTORY, S.mDoc,   // D4a
                    ref S.lastDocBar, ref S.newDoc, "doc_copy", 12);
                RefreshTfSeries(S, si, _cBarsHtf, ElsConstants.H1_HISTORY, S.mHtf,
                    ref S.lastHtfBar, ref S.newHtf, "htf_copy", 12);

                int atrPeriod = Math.Max(2, InpATRPeriod);
                if (S.newM1 && S.atrH != MqlDefs.INVALID_HANDLE)
                {
                    double v = AtrWilder(S.m1, atrPeriod);
                    if (v > 0.0)
                    {
                        S.atr = v;
                        S.atrFresh = true;
                    }
                    else
                        S.atrFresh = false;
                }
                if (S.newM15 && S.atr15H != MqlDefs.INVALID_HANDLE)
                {
                    double v15 = AtrWilder(S.m15, atrPeriod);
                    if (v15 > 0.0) S.atr15 = v15;
                }

                S.dataOK = true;
                return true;
            }

            // cTrader Bars are oldest-first; the engine reads newest-first ([0]=forming).
            private bool CopyBarsNewestFirst(Bars bars, int want, List<MqlRates> dest)
            {
                dest.Clear();
                if (bars == null || bars.Count == 0) return false;
                int n = Math.Min(want, bars.Count);
                for (int k = 0; k < n; k++)
                {
                    Bar b = bars[bars.Count - 1 - k];
                    var r = new MqlRates();
                    r.Time = b.OpenTime;
                    r.Open = b.Open; r.High = b.High; r.Low = b.Low; r.Close = b.Close;
                    r.TickVolume = b.TickVolume;
                    r.Spread = 0;         // cTrader Bar exposes no per-bar spread
                    r.RealVolume = 0;
                    dest.Add(r);
                }
                return true;
            }

            private void BackfillHistory(SymCtx S)
            {
                S.warmupDone = true;
                int n = S.m1.Count;
                int maxBf = (int)Math.Min(ElsConstants.BACKFILL_BARS, n - 4);
                if (maxBf < 2) return;
                for (int i = maxBf; i >= 1; i--)
                    ProcessClosedBar(S, i);
                if (S.m1.Count >= 2)
                    S.lastEngBar = S.m1[1].Time;
                UpdateDynamicIndicators(S);
                UpdateMTFContext(S);
                DiagLog(ElsConstants.DIAG_SYS, S.sym, "warm-up backfill complete - " + maxBf +
                    " M1 bars replayed, swings " + S.shCount + "H/" +
                    S.slCount + "L, zones " + S.zoneCount +
                    ", struct=" + StructDirToString(S.structState) +
                    ", htf=" + BiasToString(S.htfBias));
            }

            private string BiasToString(ENUM_HTF_BIAS b)
            {
                if ((int)b > 0) return "BULL";
                if ((int)b < 0) return "BEAR";
                return "NEUTRAL";
            }

            private string StructDirToString(ENUM_STRUCT_DIR s)
            {
                if ((int)s > 0) return "BULL";
                if ((int)s < 0) return "BEAR";
                return "NEUTRAL";
            }
        }

    // ---- Structs.Generated.cs ----
        // MQL5:2129
        public class SMC15_Pool
        {
            public int kind; // SMC15_POOL_KIND
            public double price; // 0.0 = slot unused
            public bool swept;
            public DateTime sweepTime;

            public SMC15_Pool()
            {
                // no heap fields
            }
        }

        // MQL5:2137
        public class SMC15_ZoneVerdict
        {
            public string symbol = "";
            public int dir; // SMC15_DIR
            public double high;
            public double low;
            public int tier; // SMC15_TIER
            public double idmLevel; // 0.0 = none associated
            public bool idmSwept;
            public bool hasImbalance;
            public int pdSide; // SMC15_PD of zone midpoint
            public DateTime created;
            public bool consumed; // expired (3 days)

            public SMC15_ZoneVerdict()
            {
                // no heap fields
            }
        }

        // MQL5:2152
        public class SMC15_Gate
        {
            public bool allowed;
            public int blockCode; // 0 = OK, else journal code
            public string reason = "";
            public double scoreAdjust;
            public int tier;
            public bool idmSwept;
            public int pdSide; // P/D of the ENTRY price
            public int htfBias;
            public bool inKillZone;
            public bool smtDivergence;
            public double target; // nearest opposing liquidity pool (0 = none)
            public double ifcTarget; // intermediate IFC magnet on path (0 = none)

            public SMC15_Gate()
            {
                // no heap fields
            }
        }

        // MQL5:2168
        public class SMC15_Sym
        {
            public string symbol = "";
            public DateTime lastTFBar;
            public DateTime lastHTFBar;
            public DateTime lastH1Bar;
            public int dayStamp;
            public double lastSwingHigh;
            public DateTime lastSwingHighT;
            public bool hasSwingHigh;
            public double lastSwingLow;
            public DateTime lastSwingLowT;
            public bool hasSwingLow;
            public int bosDir; // +1/-1/0
            public double idmLevel;
            public bool idmValid;
            public int htfBias;
            public int htfBosDir;
            public double htfSwingHigh;
            public DateTime htfSwingHighT;
            public bool htfHasSwingHigh;
            public double htfSwingLow;
            public DateTime htfSwingLowT;
            public bool htfHasSwingLow;
            public double rangeHigh;
            public double rangeLow;
            public double rangeEQ;
            public bool rangeValid;
            public double asiaHigh;
            public double asiaLow;
            public bool asiaValid;
            public double manipExtreme;
            public bool manipValid;
            public SMC15_Pool[] pools;
            public double atrTF;
            public double[] fvgLo;
            public double[] fvgHi;
            public int[] fvgDir; // +1 bullish support / -1 bearish resistance
            public DateTime[] fvgT; // creation time (the closing TF bar)
            public int fvgCount; // live zones (bounded, oldest evicted)

            public SMC15_Sym()
            {
                pools = new SMC15_Pool[ElsConstants.SMC15_POOL_SLOTS];
                for (int _i = 0; _i < pools.Length; _i++) pools[_i] = new SMC15_Pool();
                fvgLo = new double[ElsConstants.SMC15_FVG_MAX];
                fvgHi = new double[ElsConstants.SMC15_FVG_MAX];
                fvgDir = new int[ElsConstants.SMC15_FVG_MAX];
                fvgT = new DateTime[ElsConstants.SMC15_FVG_MAX];
            }
        }

        // MQL5:3315
        public class RegimeBox
        {
            public double invEff; // 0..1 inverse efficiency (1 = one-way tape, 0 = chop)
            public double er20; // Kaufman efficiency ratio over 20 bars, 0..1
            public double trendScoreM15; // 0..1 doctrine-TF trend score from the host engine
            public int htfBias; // -1 / 0 / +1 : higher-timeframe order-flow bias
            public double atr; // ATR used by the engine this bar
            public double atrPct; // 0..100 ATR percentile inside the symbol's own history
            public double rangeATR; // recent dealing range, x ATR
            public double spreadATR; // live spread, x ATR (the most under-rated edge killer)
            public double spreadPct; // 0..100 spread percentile of the session
            public bool econStress; // cost > stress ceiling this bar
            public ENUM_IFVG_FEED feed; // feed classification
            public double wickBias; // mean upper/lower wick asymmetry over 30 bars
            public int session; // 0 Asia, 1 London, 2 overlap, 3 NY
            public bool inKZ; // inside a killzone window
            public bool portBleed; // portfolio is bleeding: shrink everything
            public double portHeat; // 0..1 how close the book is to a risk circuit-breaker
            public DateTime stamp; // bar time this box was computed on

            public RegimeBox()
            {
                // no heap fields
            }
        }

        // MQL5:4100
        public class MarketEvent
        {
            public ENUM_EVENT_TYPE type; // what happened
            public int dir; // +1 bullish implication, -1 bearish
            public DateTime time; // open time of the closed bar that created it
            public DateTime valid_until; // expiry timestamp
            public double level; // reference price (sweep level, zone edge...)
            public double strength; // normalized magnitude (body/ATR, wick/ATR...)
            public double aux; // secondary price (sweep wick extreme, zone far edge)
            public bool active; // still eligible for composition

            public MarketEvent()
            {
                // no heap fields
            }
        }

        // MQL5:4112
        public class SwingPoint
        {
            public DateTime time; // bar time of the swing bar
            public double price; // swing extreme
            public bool consumed; // liquidity already taken / level broken
            public int touches; // number of approaches since formation (NEW-P fix)

            public SwingPoint()
            {
                // no heap fields
            }
        }

        // MQL5:4120
        public class ZoneObject
        {
            public ENUM_ZONE_TYPE ztype; // FVG or OB
            public int dir; // +1 bullish zone (demand), -1 bearish (supply)
            public DateTime created; // creation bar time
            public DateTime expiry; // hard expiry timestamp
            public double z_low; // zone lower bound
            public double z_high; // zone upper bound
            public ENUM_ZONE_STATE state; // FRESH / RETESTED / FILLED / EXPIRED
            public DateTime retest_time; // first retest time
            public bool retest_emitted; // retest event already journalled
            public int id; // unique zone id (S.zoneIdNext)
            public ulong origin_disp_id; // v4.20: displacement that created it (event graph)
            public bool in_contact; // v4.20: retest-event segmentation flag
            public int retest_count; // v4.20: completed retest EVENTS (the sequence)
            public DateTime last_retest; // v4.20: most recent retest event START time
            public DateTime last_contact; // v4.31 [audit-3a]: most recent bar IN contact (any bar, not just the event start - dwell-then-reject stays inside the retest window)
            public int event_bars; // v4.31 [audit-3a]: bars inside the CURRENT retest event (per-event dwell)
            public int touches; // contacting bars since creation
            public double max_pen_pct; // deepest penetration of the span (0..1)
            public int closes_inside; // closes that finished inside the zone
            public ENUM_FVG_LIFECYCLE lifecycle;
            public ENUM_FVG_PEN_CLASS pen_class;
            public double quality_score; // cached at detection (0..1)
            public double freshness_score; // 1.0 fresh, decays with touches/age
            public double current_fill_ratio;
            public double max_fill_ratio;
            public int time_inside_secs;
            public int fvg_kind; // 0 = continuation-kind, 1 = reversal-kind (counter-trend displacement after a raid)

            public ZoneObject()
            {
                // no heap fields
            }
        }

        // MQL5:4168
        public class IFVGRecord
        {
            public int id; // unique per symbol (S.ifvgIdNext)
            public int parent_zone_id; // the filled FVG this inversion came from
            public int dir; // FLIPPED trade direction (+1 bullish IFVG support)
            public double z_low; // parent zone bounds (flipped significance)
            public double z_high;
            public DateTime t_inversion; // bar time of the far-edge close
            public DateTime expiry; // record lifetime
            public int state; // IFVG_ST_*
            public double closeATR; // close-through distance beyond the far edge, x ATR
            public double invATR; // inversion candle body, x ATR
            public double impulse; // v4.50: impulsiveness of the disrespect move, 0..1
            public double inv_low; // inversion candle extremes (structural stop base)
            public double inv_high;
            public double parentQ; // parent zone quality at invalidation (0..1)
            public int parent_kind; // parent fvg_kind (0 continuation / 1 reversal)
            public double retestPen; // current retest penetration, 0..1 of the span
            public int retestBars; // bars inside the current retest event
            public int holdBars; // retest bars closing beyond the near edge (holds)
            public DateTime t_retest; // first bar of the current retest event
            public double retestExtreme; // retest event swing extreme (stop base; 0 = none)
            public double reactScore; // 0..100 reaction quality while retesting
            public double conf; // cached route confidence at arming
            public int route_done; // route of the candidate currently armed (0 = free)
            public bool traded; // confirmed fill consumed this inversion
            public ulong disp_id; // displacement event at the inversion close
            public ulong sweep_id; // sweep track linked to the parent chain
            public ulong pool_id; // liquidity pool linked to the parent chain
            public double qInversion; // 0..1 quality of the close-through itself
            public double qLocation; // 0..1 quality of WHERE it happened
            public double qReaction; // 0..1 quality of the retest reaction
            public double qComposite; // 0..1 blended reversal quality at the event
            public int trap; // ENUM_IFVG_TRAP observed at the inversion bar
            public double trapScore; // 0..1 confidence that it IS that trap
            public int subtype; // ENUM_IFVG_SUBTYPE resolved by the router
            public double rMax; // 0..3 realized MFE in R while this record lived
            public double volZ; // volume (tick-volume) z-score at the inversion bar
            public double preDriftATR; // net travel over the pre-move window, x ATR
            public double gapATR; // parent gap height, x ATR
            public double dispRatio; // displacement body / gap height
            public DateTime tTrapBar; // last bar that printed a trap signature near this zone
            public int trapCount; // trap signatures printed since the inversion
            public int failedBreakouts; // liquidity grabs beyond the near edge that closed back inside
            public int reclaimBars; // failed pokes / reclaims printed inside the record
            public int affirmBars; // bars where the open position paid >= affirmation
            public int stabilityBars; // closed bars survived since the inversion
            public int barsLive; // closed bars since the host opened the position
            public DateTime barsLiveStamp; // bar time last counted into barsLive (M1 gate)
            public int flips; // RETEST -> ARMED re-touches of this record
            public double sizeX; // composed size multiplier actually applied
            public int exitMode; // ENUM_IFVG_EXITMODE locked at arming
            public double entryRef; // planned entry when armed (flight recorder)
            public double slRef; // planned stop when armed
            public double tpRef; // planned first target when armed

            public IFVGRecord()
            {
                // no heap fields
            }
        }

        // MQL5:4232
        public class ConfluenceFactors
        {
            public double sweep;
            public double displacement;
            public double structure;
            public double fvg;
            public double ob;
            public double htf;
            public double session;
            public double volume;
            public double spread;
            public double total;

            public ConfluenceFactors()
            {
                // no heap fields
            }
        }

        // MQL5:4246
        public class SetupCandidate
        {
            public ENUM_ARCHETYPE arch; // archetype
            public int dir; // +1 buy, -1 sell
            public ENUM_CAND_STATE state; // lifecycle state
            public DateTime created; // detection time
            public DateTime expires; // expiry time
            public ENUM_TRIG trig; // trigger model
            public double trig_level; // level awaited by TOUCH triggers
            public double entry_ref; // reference entry (zone edge) at detection
            public double sl_struct; // structural stop (pre-broker-floor)
            public double invalidation; // price beyond which setup is dead
            public double tp2_target; // primary target (liquidity/structure)
            public double rr; // reward:risk to tp2 at entry_ref
            public double score; // confluence score 0..100
            public double pre_adj_score; // v4.31 [audit-P2H]: score BEFORE the contextual adjustment (the statistics key must match the entry record)
            public ENUM_TIER tier; // quality tier
            public ConfluenceFactors factors; // full factor breakdown
            public string note = ""; // human-readable composition
            public bool tele_logged; // DETECTED row already written
            public int attempts; // preflight/execution attempts so far
            public ENUM_REJECT reject_code; // last rejection reason (typed: v3.11 [W])
            public int src_zone_id; // originating zone (0 = market pattern)
            public double src_zone_high; // actual zone bounds for the doctrine layer
            public double src_zone_low;
            public int chain_id; // causal chain key (event bar time)
            public int chain_len; // links in the causal chain (0..5)
            public double env_mod; // environment modifier applied (x score)
            public int regime; // regime at detection (ENUM_REGIME)
            public int stage; // ENUM_CAND_STAGE (detection lifecycle)
            public int sw_class; // ENUM_SWEEP_CLASS (sweep-linked setups)
            public ulong pool_id; // chain root: registered liquidity pool (0 = none)
            public ulong sweep_id; // sweep track edge (0 = none)
            public ulong disp_id; // displacement event edge (0 = none)
            public ulong break_id; // structure break edge (0 = none)
            public double react_score; // shared reaction-engine score at detection (0..100)
            public double zone_q; // source-pattern quality at detection (0..1)
            public ulong target_pool_id; // v4.30 [P1-G]: ranked target pool edge (0 = structural target)
            public int route; // v4.44 [AC-D]: entry route (AC_RT_*; 0 = legacy)
            public double aware_sizeX; // v4.56 [AWARE]: detection-time size multiplier (IFVG soft gates / archetype context; 1.0 = untouched)
            public bool lateFired; // v4.62 [L1]: EE LATE-FIRE marked this candidate (band-floor RR + chase-priced size; see ClearCandidate)
            public double latency; // v4.88 [P2/P3]: EE touch->fire latency at accept, seconds (0 = PASS path / unset)
            public double ee_chase; // v4.88 [P2]: EE chase at fire time, ATR units

            public SetupCandidate()
            {
                factors = new ConfluenceFactors();
            }
        }

        // MQL5:4293
        public class PosTrack
        {
            public ulong ticket; // position ticket
            public int dir; // +1 buy, -1 sell
            public int symIdx; // owning symbol context index (v3)
            public double entry; // actual fill price
            public double sl_init; // initial stop
            public double tp1; // partial target (1R)
            public double tp2; // primary target
            public double risk_money; // dollar risk at entry
            public double banked_money; // v4.31 [audit-4]: realized $ banked by partial closes + entry costs (accumulated; final R uses the TOTAL)
            public double lots; // volume
            public ENUM_ARCHETYPE arch; // originating archetype
            public ENUM_TIER tier; // originating tier
            public bool tp1_done; // partial already taken
            public bool is_addon; // campaign add-on flag
            public DateTime entry_time; // fill time
            public int sessQ; // session quality at entry (A5 learning)
            public double tp1_price; // planned dynamic TP1 (0 = not yet planned)
            public double mfe_R; // max favourable excursion, in R
            public double mfe_price; // best price seen since entry
            public bool be_activated; // BE stage-1 already executed (v4.65: capped noise-safe lock)
            public bool be2_activated; // v4.65 [W1]: BE stage-2 (full legacy lock) already executed
            public bool trail_active; // trail stage armed (MFE reached start)
            public double trail_anchor; // ratcheted peak price used by the trail
            public bool small_pos; // too small to split -> single runner
            public bool runner_logged; // one-shot latch: runner-mode note journaled
            public DateTime last_mgmt; // last management pass (reserved throttle)
            public double[] meta_f; // features captured at fill time
            public bool meta_valid; // true when captured from the executing candidate
            public int ctx_regime; // regime at entry (rich statistics key, -1 unknown)
            public int ctx_liq_class; // opposing liquidity class at entry (-1 unknown)
            public int ctx_q_band; // quality band at entry (0..3, -1 unknown)
            public int ctx_rr_band; // RR band at entry (0..3, -1 unknown)
            public DateTime meta_label_time; // v4.20: MFE first crossed the label barrier (0 = never)
            public double entry_atr; // ATR at fill (MFE/MAE in non-circular ATR units)
            public double mae_dist; // max adverse excursion, price distance (ratcheted)
            public int ctx_hour; // GMT hour at entry (temporal governor key, -1 unknown)
            public int ctx_dow; // GMT day-of-week index at entry 0..4 = Mon..Fri (-1 unknown)
            public double plan_gross_rr; // planned gross RR at execution (0 = unknown/recovered)
            public double plan_net_rr; // planned net RR after estimated costs (0 = unknown)
            public double plan_cost_R; // estimated round-turn execution cost in R
            public double sl_struct_orig; // raw structural invalidation level (telemetry)
            public bool sl_fallback; // true = envelope-capped fallback stop used (diagnosed)
            public bool r_unknown; // true = risk basis reconstructed (file/history/ATR)
            public double entry_score; // confluence score of the executing candidate (0 = unknown)
            public double entry_zone_q; // source-pattern quality at detection (0 = unknown)
            public bool v71_fp_done; // fast partial banked (one-shot latch)
            public double v71_fp_price; // planned fast-partial price (0 = not yet planned)
            public int v74_vtag; // v4.74 [V74-5]: volley slice tag (0=V0 scalp bullet, 1..5=runners, 9=add-on; 0 with fleet_n=1 = solo runner)
            public int v74_fleet_n; // v4.74 [V74-5]: live fleet size at burst time (1 = solo)
            public int v74_esc_stage; // v4.74 [V74-5]: escrow ladder rungs latched (0..4)
            public bool v71_fp_banked; // v4.75 [V75-2]: a fast partial ACTUALLY BANKED (the v4.71 unsplittable latch must never arm the early BE - 20261031: min-lot runners got the 0.15R lock at MFE 0.55R with nothing banked)
            public double v74_risk_w; // v4.75 [V75-4]: fleet risk weight = lots/lots0 (1.0 solo) - loss/day-R bookkeeping counts TRUE fleet dollars, never phantom slice streaks
            public DateTime close_req_time; // v4.93 [X1]: in-flight close guard - time of the outstanding close request (0 = none). While set, every close/partial path skips this ticket; cleared at full-close processing or after InpCloseGuardTOUTV93 s
            public bool close_guard_latched; // v4.93 [X1]: one-shot journal latch so a guarded skip logs ONCE per ticket, not per pass (log spam discipline)
            public int ifvg_parent_zone; // v5.00 [IFVG-R3]: parent FVG id of the consumed inversion (supervisor + close-time subtype attribution)

            public PosTrack()
            {
                meta_f = new double[ElsConstants.META_FEATURE_N];
            }
        }

        // MQL5:4366
        public class TradePlan
        {
            public bool valid; // plan built and viable
            public double entry; // planned entry (live quote at plan time)
            public double sl_plan; // FINAL planned stop (structural, floored, broker-checked)
            public double tp_plan; // FINAL planned TP2
            public double sl_struct; // raw structural invalidation level
            public bool sl_fallback; // true = envelope-capped fallback stop (explicit + diagnosed)
            public bool oversize; // true = structural stop wider than the ATR envelope
            public double risk_dist; // |entry - sl_plan|
            public double gross_rr; // |tp_plan - entry| / risk_dist
            public double cost_R; // estimated round-turn execution cost in R
            public double net_rr; // gross_rr - cost_R (net expected R at full target)
            public double risk_money; // monetary risk budget consumed by this plan
            public double lots; // cost-aware sized volume (OrderCalcProfit basis)

            public TradePlan()
            {
                // no heap fields
            }
        }

        // MQL5:4383
        public class ArchStat
        {
            public int trades;
            public int wins;
            public double sum_R; // sum of R multiples
            public double thr_adj; // bounded threshold adjustment
            public int last_adj_trades;
            public double prev_exp; // expectancy before last adjustment (rollback)

            public ArchStat()
            {
                // no heap fields
            }
        }

        // MQL5:4393
        public class NewsEvent
        {
            public DateTime time; // event time
            public int block_min; // custom blackout minutes (0 => use inputs)

            public NewsEvent()
            {
                // no heap fields
            }
        }

        // MQL5:4399
        public class StatsCounters
        {
            public int detected; // CANDIDATES_DETECTED
            public int validated; // CANDIDATES_VALIDATED
            public int executed; // SIGNALS_EXECUTED
            public int expired; // expired untraded
            public int invalidated; // invalidated untraded
            public int blocked; // valid but permission-blocked
            public int[] rejections;

            public StatsCounters()
            {
                rejections = new int[(int)ENUM_REJECT.REJ_COUNT];
            }
        }

        // MQL5:4416
        public class SweepTrack
        {
            public int id; // unique per symbol (S.swNextId)
            public ulong pool_id; // v4.20: registry pool this raid took (0 = none)
            public int state; // ENUM_SWEEP_STATE
            public int dir; // trade direction implied (+1 SSL raid, -1 BSL raid)
            public double level; // swept liquidity level
            public double wick; // pierce extreme
            public double depthATR; // pierce depth / ATR at event time
            public double sweepQ; // deterministic quality at creation (0..1)
            public double liqClassW; // significance weight of the level (0..1)
            public DateTime tSweep; // event bar time
            public int closesBeyond; // closes beyond the level since the raid
            public int consecBeyond; // consecutive closes beyond (follow-through)
            public double maxBeyondATR; // furthest maintained distance beyond, x ATR
            public DateTime tReclaim; // first reclaim bar time (0 = none)
            public double reclaimATR; // reclaim distance beyond level, x ATR
            public bool dispOpp; // opposite displacement event after raid
            public bool microBOS; // opposing structure break after raid
            public int lastCls; // last journalled classification (log dedup)

            public SweepTrack()
            {
                // no heap fields
            }
        }

        // MQL5:4439
        public class SweepClassOut
        {
            public int cls; // ENUM_SWEEP_CLASS
            public double revP; // reversal probability score 0..100
            public double accP; // breakout acceptance score 0..100

            public SweepClassOut()
            {
                // no heap fields
            }
        }

        // MQL5:4449
        public class CtxStatNode
        {
            public int arch; // ENUM_ARCHETYPE
            public int regime; // ENUM_REGIME (5 values)
            public int sessQ; // 0..3 session quality
            public int dir; // +1 / -1
            public int trades;
            public int wins;
            public double sumR;

            public CtxStatNode()
            {
                // no heap fields
            }
        }

        // MQL5:4465
        public class RichCtxStatNode
        {
            public int arch; // ENUM_ARCHETYPE
            public int regime; // ENUM_REGIME
            public int sessQ; // 0..3 session quality
            public int dir; // +1 / -1
            public int liqClass; // ENUM_LIQ_CLASS or -1 (unknown)
            public int qBand; // 0..3 quality band or -1
            public int rrBand; // 0..3 RR band or -1
            public int symIdx; // owning context, -1 = pooled
            public int trades;
            public int wins;
            public double sumR;
            public DateTime last_used;

            public RichCtxStatNode()
            {
                // no heap fields
            }
        }

        // MQL5:4484
        public class LiquidityPool
        {
            public ulong pool_id;
            public ENUM_LIQ_KIND kind;
            public ENUM_LIQ_TIER tier;
            public int dir; // +1 buy-side above price, -1 sell-side below
            public double price;
            public DateTime formed_time;
            public int timeframe_sec; // origin TF, seconds
            public int touches; // approaches / cluster sources at this level
            public int attacks; // pierce attempts
            public double cluster_size; // swing sources in cluster (>=1)
            public double liquidity_score; // 0..100
            public ENUM_LIQ_LIFECYCLE state;
            public DateTime last_touch_time;
            public DateTime last_attack_time;
            public double sweep_depth_atr; // last raid depth, x ATR
            public int closes_beyond; // v4.20: closes beyond the level since the raid
            public DateTime raid_time; // v4.20: RAIDED transition time
            public DateTime reclaim_time; // v4.20: RECLAIM_PENDING transition time
            public int reclaim_bars; // v4.20: persistent reclaim closes
            public bool external;
            public int session_origin; // 0=none 1=Asia 2=London 3=NY
            public bool active;

            public LiquidityPool()
            {
                // no heap fields
            }
        }

        // MQL5:4511
        public class TargetCandidate
        {
            public ulong pool_id;
            public double price;
            public double quality;
            public double distance_atr;
            public double reachability;
            public int tier;
            public bool valid;

            public TargetCandidate()
            {
                // no heap fields
            }
        }

        // MQL5:4523
        public class StructureBreak
        {
            public ulong break_id;
            public int dir; // +1 bullish break, -1 bearish
            public ENUM_STRUCT_LEVEL level;
            public ENUM_BREAK_QUALITY quality;
            public DateTime time;
            public double level_broken;
            public double break_distance_atr;
            public double break_body_atr;
            public ulong assoc_sweep_id;
            public bool accepted;
            public int closes_beyond;
            public bool active;

            public StructureBreak()
            {
                // no heap fields
            }
        }

        // MQL5:4540
        public class DisplacementEvent
        {
            public ulong disp_id;
            public int dir;
            public DateTime time;
            public double body_atr;
            public double range_atr;
            public double body_range_ratio;
            public double close_location;
            public double momentum_score; // 0..100 (DisplacementQualityAt grade)
            public double structural_score; // 0..100 (causal consequence grade)
            public double composite_score; // 0..100 (55% momentum + 45% structural)
            public ulong assoc_sweep_id;
            public bool active;

            public DisplacementEvent()
            {
                // no heap fields
            }
        }

        // MQL5:4560
        public class MetaWeights
        {
            public double[] w;
            public double bias;
            public int samples_trained;
            public DateTime trained_at;
            public bool loaded;
            public double cal_a; // v4.20: Platt calibration slope (>= 0.1)
            public double cal_b; // v4.20: Platt calibration intercept
            public int[] acc_hist; // v4.20: ONLINE (in-sample) tracking ring - diagnostics only
            public int acc_idx;
            public int acc_cnt;
            public double[,] hold_f; // held-out outcome features
            public int[] hold_lbl; // held-out barrier labels
            public int hold_cnt; // outcomes currently held out (never trained on)
            public int hold_idx; // ring write position
            public int[] oos_hist; // TRUE out-of-sample accuracy ring (diagnostics)
            public int oos_idx;
            public int oos_cnt;
            public int hold_evals; // completed holdout evaluations
            public double[] oos_p; // calibrated OOS probability
            public int[] oos_lbl; // OOS barrier label
            public int[] oos_pred; // OOS predicted class (p >= 0.5)

            public MetaWeights()
            {
                w = new double[ElsConstants.META_FEATURE_N];
                acc_hist = new int[ElsConstants.META_ACC_RING];
                hold_f = new double[ElsConstants.META_HOLDOUT_CAP, ElsConstants.META_FEATURE_N];
                hold_lbl = new int[ElsConstants.META_HOLDOUT_CAP];
                oos_hist = new int[ElsConstants.META_OOS_RING];
                oos_p = new double[ElsConstants.META_OOS_RING];
                oos_lbl = new int[ElsConstants.META_OOS_RING];
                oos_pred = new int[ElsConstants.META_OOS_RING];
            }
        }

        // MQL5:4600
        public class SymCtx
        {
            public string canon = ""; // canonical requested name (e.g. "NAS100")
            public string sym = ""; // resolved broker symbol name
            public string corrGroup = ""; // correlation group id ("EUR", "INDEX", ...)
            public ENUM_SYM_CLASS cls; // asset class
            public bool isSyn; // v4.92: synthetic index (24/7 clock + side policy)
            public ENUM_SYN_FAMILY synFam; // v4.92: synthetic family (VOL/BOOM/CRASH/STEP...)
            public bool scanEnabled; // part of the scanned universe
            public bool managedOnly; // exists solely to manage an unlisted position
            public bool enabled; // resolved, tradeable, handles valid
            public string status = ""; // grid status text when disabled ("N/A", "NO HIST")
            public double riskOverride; // >0 => absolute risk % for this symbol
            public int listOrder; // stable grid ordering
            public double point;
            public int digits;
            public double tickSize;
            public double contract;
            public double volMin;
            public double volMax;
            public double volStep;
            public long stopsLevel;
            public long freezeLevel;
            public List<MqlRates> m1; // M1 rates, series [0]=forming
            public List<MqlRates> m15; // M15 rates, series
            public MqlTick tick; // last tick snapshot
            public int atrH; // M1 ATR handle
            public int atr15H; // M15 ATR handle
            public double atr; // M1 ATR (closed bar)
            public double atr15; // M15 ATR
            public bool atrFresh;
            public DateTime lastM1Bar; // last processed M1 bar time
            public DateTime lastM15Bar; // last processed M15 bar time
            public bool newM1; // new closed M1 bar this pass
            public bool newM15; // new M15 bar this pass
            public List<MqlRates> m5; // D3b: M5 rates, series [0]=forming
            public List<MqlRates> h1; // D3b: H1 rates, series [0]=forming
            public List<MqlRates> h4; // D3b: H4 rates, series [0]=forming
            public List<MqlRates> d1; // D3b: D1 rates, series [0]=forming
            public List<MqlRates> mDoc; // D4a: doctrine-TF rates, series [0]=forming
            public List<MqlRates> mHtf; // D4a: doctrine-HTF rates, series [0]=forming
            public DateTime lastM5Bar; // D3b: last processed M5 bar time
            public DateTime lastH1Bar; // D3b: last processed H1 bar time
            public DateTime lastH4Bar; // D3b: last processed H4 bar time
            public DateTime lastD1Bar; // D3b: last processed D1 bar time
            public DateTime lastDocBar; // D4a: last processed doctrine-TF bar time
            public DateTime lastHtfBar; // D4a: last processed doctrine-HTF bar time
            public bool newM5; // D3b: new M5 bar this pass
            public bool newH1; // D3b: new H1 bar this pass
            public bool newH4; // D3b: new H4 bar this pass
            public bool newD1; // D3b: new D1 bar this pass
            public bool newDoc; // D4a: new doctrine-TF bar this pass
            public bool newHtf; // D4a: new doctrine-HTF bar this pass
            public double[] rsiU; // D3b (SR-031): Wilder avg-gain rows, -1 = empty
            public double[] rsiD; // D3b (SR-031): Wilder avg-loss rows, -1 = empty
            public DateTime rsiAnchor; // D3b (SR-031): m1[1].Time the cache was built on
            public bool warmupDone; // history backfill completed
            public bool dataOK; // last data refresh succeeded
            public long staleSec; // seconds since last tick
            public string lastDiag = ""; // last data-layer diagnostic
            public double spreadPts; // current spread, points
            public double spreadBase; // EMA baseline, points
            public int spreadTicks; // samples seen (warm-up counter)
            public bool spreadSpike; // current spike state
            public double[] volWindow;
            public int volWinIdx;
            public int volWinCount;
            public double volAvg;
            public double volRatio;
            public ENUM_VOLUME_REGIME volRegime;
            public SwingPoint[] sh; // swing highs
            public int shCount;
            public SwingPoint[] sl2; // swing lows
            public int slCount;
            public ENUM_STRUCT_DIR structState;
            public double lastSHprice;
            public DateTime lastSHtime;
            public bool lastSHvalid;
            public double lastSLprice;
            public DateTime lastSLtime;
            public bool lastSLvalid;
            public int freshEvtDir; // +1/-1 latest BOS/CHoCH direction
            public DateTime freshEvtTime; // its bar time
            public bool freshIsChoch; // was it a CHoCH (vs BOS)
            public ENUM_HTF_BIAS htfBias;
            public double htfStrength;
            public bool htfFresh;
            public ZoneObject[] zones;
            public int zoneCount;
            public IFVGRecord[] ifvgs;
            public int ifvgCount;
            public int ifvgIdNext;
            public MarketEvent[] events;
            public int evHead;
            public SetupCandidate[] cands;
            public int candCount;
            public DateTime[,] coolUntil; // per archetype x direction
            public double[] campPnl; // realized+floating per direction (today)
            public int[] campAdds; // add-ons today per direction
            public DateTime[] campLastEntry; // last entry time per direction
            public int detToday; // candidates detected today
            public int execToday; // executed today
            public ENUM_REJECT lastReject; // last preflight rejection code
            public DateTime lastRejectTime;
            public string lastEventStr = ""; // freshest journalled event (view)
            public DateTime lastEventTime;
            public DateTime lastEngBar; // newest CLOSED bar fed to engines (C3)
            public int caughtUpBars; // bars replayed after a pass gap (C3)
            public int skippedBars; // bars dropped by the catch-up cap (C3)
            public int evictedEvents; // live events force-evicted from ring (C1)
            public int evictedSwings; // live swings force-dropped (C2)
            public double[] spreadRing; // rolling spread samples, points
            public int spreadRingIdx; // ring write cursor
            public int spreadRingCount; // samples buffered (<= ring size)
            public uint spreadLastSampleMs; // v431 [audit-5]: ring samples are 1 Hz WALL-CLOCK gated (fast-scan 250 ms must not shorten ring history)
            public double spreadPctile; // percentile rank of current spread, 0..100
            public DateTime spreadSortStamp; // last re-rank time
            public int rsiH; // M1 RSI(14) handle (divergence only)
            public int atrH4H; // H4 ATR handle (regime percentile)
            public double vwapDay; // daily VWAP
            public double vwapDaySigma; // daily VWAP volume-weighted sigma
            public bool vwapDayValid;
            public DateTime vwapDayAnchor; // server-day key of the running sums
            public double vwapPV; // running sums (day)
            public double vwapVV; // running sums (day)
            public double vwapPV2; // running sums (day)
            public double vwapSess; // kill-zone-session VWAP
            public double vwapSessSigma;
            public bool vwapSessValid;
            public DateTime vwapSessAnchor; // epoch of the current CORE session
            public double vwapSessPV; // running sums (session)
            public double vwapSessVV; // running sums (session)
            public double vwapSessPV2; // running sums (session)
            public int atrPct; // M1 ATR percentile rank
            public bool atrPctValid;
            public int bbwPct; // Bollinger Band Width percentile rank
            public double bbwNow; // current BBW (4*sigma/SMA20)
            public bool bbwPctValid;
            public int h4AtrPct; // H4 ATR percentile rank
            public bool h4AtrPctValid;
            public bool divBull; // bullish divergence active (lows)
            public DateTime divBullTime; // swing time that confirmed it
            public bool divBear; // bearish divergence active (highs)
            public DateTime divBearTime;
            public double rsRatio; // 20-bar return ratio vs benchmark
            public bool rsValid;
            public int regime; // ENUM_REGIME, hysteresis-confirmed
            public int regimeCand; // candidate regime (raw argmax)
            public int regimeCandBars; // consecutive closed bars supporting candidate
            public int regimeBars; // closed bars in the current regime
            public bool regimePending; // candidate >= ConfStart bars: TRANSITION posture
            public double regimeConf; // 0..100 confidence in the current regime
            public int biasH4; // -1/0/+1 (own EMA model, throttled)
            public int biasH1; // -1/0/+1
            public int biasM5; // -1/0/+1 (M15 = htfBias, M1 = structState)
            public bool biasH4Valid;
            public bool biasH1Valid;
            public bool biasM5Valid;
            public DateTime mtfH4Stamp; // refresh throttles (adaptive frequency)
            public DateTime mtfH1Stamp;
            public DateTime mtfM5Stamp;
            public double mtfAlign; // signed alignment -100..+100
            public double mtfAlignAbs; // 0..100 alignment strength
            public bool mtfConflict; // H4 and M1 structure disagree
            public int selfIdx; // v4.30 [P2-H]: owning index in g_ctx (-1 unknown)
            public double fastRange; // fast EWMA of bar range / ATR (~5 bars)
            public double slowRange; // slow EWMA of bar range / ATR (~100 bars)
            public double liqAboveBest; // nearest classified liquidity above price
            public double liqBelowBest; // nearest classified liquidity below price
            public int liqAboveClass; // ENUM_LIQ_CLASS of liqAboveBest
            public int liqBelowClass; // ENUM_LIQ_CLASS of liqBelowBest
            public double liqAboveQ; // 0..100 quality of liqAboveBest
            public double liqBelowQ; // 0..100 quality of liqBelowBest
            public SweepTrack[] swTrack;
            public int swTrackCount;
            public int swNextId;
            public LiquidityPool[] liq;
            public int liqCount;
            public ulong liqNextId;
            public int liqTotalCreated;
            public int liqTotalExpired;
            public double[] liqPoolPx; // last-seen doctrine pool prices (idempotency)
            public DateTime liqLastRegBar; // registry rescan anchor
            public int liqLastTgtId; // telemetry: last ranker selection
            public double liqLastTgtQual; // telemetry: its quality score
            public StructureBreak[] sbreak;
            public int sbreakCount;
            public ulong sbreakNextId;
            public int sbreakTotal;
            public int chochConfirmedTotal;
            public DisplacementEvent[] disps;
            public int dispCount;
            public ulong dispNextId;
            public int dispTotal;
            public int zoneIdNext;

            public SymCtx()
            {
                m1 = new List<MqlRates>();
                m15 = new List<MqlRates>();
                m5 = new List<MqlRates>();   // D3b
                h1 = new List<MqlRates>();   // D3b
                h4 = new List<MqlRates>();   // D3b
                d1 = new List<MqlRates>();   // D3b
                mDoc = new List<MqlRates>();   // D4a
                mHtf = new List<MqlRates>();   // D4a
                rsiU = new double[0];        // D3b (SR-031): sized by RsiCacheSync
                rsiD = new double[0];        // D3b (SR-031)
                rsiAnchor = DateTime.MinValue;   // D3b (SR-031)
                volWindow = new double[ElsConstants.VOL_WINDOW];
                sh = new SwingPoint[ElsConstants.MAX_SWINGS];
                for (int _i = 0; _i < sh.Length; _i++) sh[_i] = new SwingPoint();
                sl2 = new SwingPoint[ElsConstants.MAX_SWINGS];
                for (int _i = 0; _i < sl2.Length; _i++) sl2[_i] = new SwingPoint();
                zones = new ZoneObject[ElsConstants.MAX_ZONES];
                for (int _i = 0; _i < zones.Length; _i++) zones[_i] = new ZoneObject();
                ifvgs = new IFVGRecord[ElsConstants.IFVG_MAX];
                for (int _i = 0; _i < ifvgs.Length; _i++) ifvgs[_i] = new IFVGRecord();
                events = new MarketEvent[ElsConstants.MAX_EVENTS];
                for (int _i = 0; _i < events.Length; _i++) events[_i] = new MarketEvent();
                cands = new SetupCandidate[ElsConstants.MAX_CANDIDATES];
                for (int _i = 0; _i < cands.Length; _i++) cands[_i] = new SetupCandidate();
                coolUntil = new DateTime[(int)ENUM_ARCHETYPE.ARCH_COUNT, 2];
                campPnl = new double[2];
                campAdds = new int[2];
                campLastEntry = new DateTime[2];
                spreadRing = new double[ElsConstants.SPREAD_RING_SIZE];
                swTrack = new SweepTrack[ElsConstants.MAX_SWEEP_TRACK];
                for (int _i = 0; _i < swTrack.Length; _i++) swTrack[_i] = new SweepTrack();
                liq = new LiquidityPool[ElsConstants.LIQ_POOL_CAP];
                for (int _i = 0; _i < liq.Length; _i++) liq[_i] = new LiquidityPool();
                liqPoolPx = new double[ElsConstants.SMC15_POOL_SLOTS];
                sbreak = new StructureBreak[ElsConstants.STRUCT_BREAK_CAP];
                for (int _i = 0; _i < sbreak.Length; _i++) sbreak[_i] = new StructureBreak();
                disps = new DisplacementEvent[ElsConstants.DISP_EVENT_CAP];
                for (int _i = 0; _i < disps.Length; _i++) disps[_i] = new DisplacementEvent();
            }
        }

        // MQL5:4945
        public class PortfolioSnapshot
        {
            public int posCount; // tracked positions
            public int[] openByDir; // buy / sell counts
            public double openLots; // total lots
            public double openRisk; // total open risk, money
            public int symbolsWithPos; // symbols holding positions
            public double riskInPlayPct; // open risk, % of base
            public int[] symOpen; // open positions per symbol context
            public int[,] symOpenDir; // per symbol x direction
            public int[] grpOpen; // per correlation group
            public int unitPos; // distinct signal units open
            public int[] unitByDir; // units per direction
            public int[] symUnits; // units per symbol context
            public int[] grpUnits; // units per correlation group
            public DateTime stamp; // build time

            public PortfolioSnapshot()
            {
                openByDir = new int[2];
                symOpen = new int[ElsConstants.MAX_SYMBOLS];
                symOpenDir = new int[ElsConstants.MAX_SYMBOLS, 2];
                grpOpen = new int[ElsConstants.CORR_GROUP_COUNT];
                unitByDir = new int[2];
                symUnits = new int[ElsConstants.MAX_SYMBOLS];
                grpUnits = new int[ElsConstants.CORR_GROUP_COUNT];
            }
        }

        // MQL5:4978
        public class PendingFill
        {
            public string sym = "";
            public int dir;
            public ENUM_ARCHETYPE arch;
            public ENUM_TIER tier;
            public bool is_addon;
            public double sl;
            public double tp;
            public double lots;
            public DateTime sent;
            public long seq; // v4.80 [V80-2]: ring sequence - slice-0 pushed FIRST consumes first
            public double p_gross_rr;
            public double p_net_rr;
            public double p_cost_R;
            public double p_sl_struct;
            public bool p_sl_fb;
            public int v74_vtag;
            public int v74_fleet_n;
            public double v74_risk_w; // v4.75 [V75-4]: fleet risk weight for the async fill (lots/lots0)

            public PendingFill()
            {
                // no heap fields
            }
        }

        // MQL5:5010
        public class PosStateRec
        {
            public ulong ticket;
            public int dir;
            public double entry;
            public double sl_init;
            public double tp2;
            public double risk_money;
            public double lots;
            public double banked_money;
            public int arch;
            public int tier;
            public bool tp1_done;
            public bool is_addon;
            public long entry_time;
            public int sessQ;
            public double tp1_price;
            public double mfe_R;
            public double mfe_price;
            public bool be_activated;
            public bool be2_activated; // v4.65 [W1]
            public bool trail_active;
            public double trail_anchor;
            public bool small_pos;
            public double entry_atr;
            public double mae_dist;
            public int ctx_regime;
            public int ctx_liq_class;
            public int ctx_q_band;
            public int ctx_rr_band;
            public int ctx_hour;
            public int ctx_dow;
            public double plan_gross_rr;
            public double plan_net_rr;
            public double plan_cost_R;
            public double sl_struct_orig;
            public bool sl_fallback;
            public bool meta_valid;
            public bool v71_fp_done; // v4.71 [V71-1]: fast partial banked
            public double v71_fp_price; // v4.71 [V71-1]: planned fast-partial price
            public int v74_vtag; // v4.74 [V74-5]: volley slice tag
            public int v74_fleet_n; // v4.74 [V74-5]: fleet size at burst
            public int v74_esc_stage; // v4.74 [V74-5]: escrow ladder rungs latched
            public bool v71_fp_banked; // v4.75 [V75-2]: fast partial actually banked
            public double v74_risk_w; // v4.75 [V75-4]: fleet risk weight (lots/lots0)

            public PosStateRec()
            {
                // no heap fields
            }
        }

        // MQL5:6658
        public class VPLevel
        {
            public double price; // level price (row centre)
            public int kind; // 0 POC, 1 VAH, 2 VAL, 3 HVN, 4 LVN
            public double vol; // row volume (evidence weight)

            public VPLevel()
            {
                // no heap fields
            }
        }

        // MQL5:6997
        public class FPBar
        {
            public DateTime time;
            public double open;
            public double high;
            public double low;
            public double close;
            public double vol;
            public double delta;
            public double cvd;
            public double poc;
            public int buyRun; // longest stacked imbalance runs
            public int sellRun; // longest stacked imbalance runs
            public double buyRunLow; // price bounds of those runs
            public double sellRunHigh; // price bounds of those runs
            public bool absL; // v4.91: absorption flags (bar-local)
            public bool absS; // v4.91: absorption flags (bar-local)

            public FPBar()
            {
                // no heap fields
            }
        }

        // MQL5:8468
        public class ACNode
        {
            public double n; // decayed sample count
            public double t1; // decayed TP1 reaches
            public double w; // decayed wins
            public double sr; // decayed sum of realized R

            public ACNode()
            {
                // no heap fields
            }
        }

        // MQL5:8476
        public class ACEst
        {
            public double p; // posterior TP1-reach probability
            public double pLcb; // one-sigma lower bound
            public double evr; // posterior expectancy (R)
            public double evrUcb; // one-sigma upper bound
            public double neff; // effective evidence at the specific level

            public ACEst()
            {
                // no heap fields
            }
        }

        // MQL5:8489
        public class ACPosX
        {
            public bool used;
            public ulong ticket;
            public string sym = "";
            public int dir;
            public bool riskValid;
            public int src;
            public double slOrig;
            public double tpOrig;
            public double riskMoney;
            public double lotsOrig;
            public DateTime entryTime;
            public int arch;
            public int route;
            public int regime;
            public int sess;
            public int tier;
            public int slMode;
            public double reqPrice;
            public double fillPrice;
            public double slipSpr; // adverse slippage, spread units
            public double spreadSub;
            public double spreadFill;
            public double rrGross;
            public double rrNet;
            public double slDistATR;
            public double slDistSpr;
            public double chaseATR;
            public double atrEntry;
            public long subMs; // server time of the submitting tick
            public long latFillMs; // submit -> fill, server ms
            public double decMicros; // decision -> submit processing time
            public double maeR;
            public double mfeR;

            public ACPosX()
            {
                // no heap fields
            }
        }

        // MQL5:9601
        public class ACEvidence
        {
            public double structural; // fresh break / range boundary / sweep / valid reversal context
            public double displacement; // candle movement vs the symbol's own volatility
            public double setupQ; // how meaningful and fresh the level / gap is
            public double timing; // early continuation / retest / confirmed reaction maturity
            public double extension; // distance already travelled vs ATR and target space
            public double economics; // spread vs the symbol's own base, cost stress
            public double learned; // route-conditioned edge evidence (0.5 = neutral)
            public double total; // weighted 0..1

            public ACEvidence()
            {
                // no heap fields
            }
        }

        // MQL5:11456
        public class FVGRShadowRec
        {
            public int symIdx; // owning context
            public int dir; // +1 buy, -1 sell
            public int route; // v4.57 [F]: entry route (FAST first-touch vs retest)
            public double entry; // would-be entry (ask/bid at detection)
            public double sl; // structural stop
            public double tp; // primary target
            public DateTime t; // open time
            public int state; // 0 open, 1 resolved
            public double R; // resolved R multiple

            public FVGRShadowRec()
            {
                // no heap fields
            }
        }

        // MQL5:11584
        public class IFVGProfile
        {
            public ENUM_IFVG_CLASS cls;
            public double sprCeilX; // x InpIFVGMaxSpreadATR : this class's own cost ceiling
            public double sizeX; // x composed size
            public double armZX; // x BE arm strictness
            public double minQX; // x InpIFVGQFloor
            public double slBufX; // x SL buffer (noise padding)
            public double trapMult; // x trap thresholds: synthetics print phantom raids
            public double expiryX; // x record lifetime: some tapes need longer to retest
            public double tpR; // typical realistic R for this class (booking geometry)

            public IFVGProfile()
            {
                // no heap fields
            }
        }

        // MQL5:12025
        public class IfvgMove
        {
            public double bodyR; // body / range 0..1
            public double closeAt; // close progress toward the extreme
            public double rangeATR;
            public double bodyATR;
            public double preDriftATR; // net travel over the pre window, x ATR
            public double util; // use of the bar: how much of the range the close kept
            public double volZ; // volume z-score (falls back to range z)
            public double absorb; // 0..1 absorption index
            public double needleFrac; // wick beyond the far edge, zone-span fractions
            public double wickATR; // the offending wick, x ATR
            public int driftBars; // bars the move took to complete (1 = single print)

            public IfvgMove()
            {
                // no heap fields
            }
        }

        // MQL5:13902
        public class CEGFleet
        {
            public bool used;
            public int cell;
            public int dir;
            public long t0;
            public int n;
            public int closed;
            public double sumR;
            public DateTime last;

            public CEGFleet()
            {
                // no heap fields
            }
        }

        // MQL5:13914
        public class CEGShadow
        {
            public bool used;
            public int si;
            public int arch;
            public int dir;
            public long key;
            public double entry;
            public double sl;
            public double tp;
            public double risk;
            public double winR;
            public DateTime t0;

            public CEGShadow()
            {
                // no heap fields
            }
        }

        // MQL5:26854
        public class Bev5Slot
        {
            public ulong ticket;
            public double peakR;
            public DateTime lastNewHigh;
            public bool bankFlag;
            public bool used;

            public Bev5Slot()
            {
                // no heap fields
            }
        }

        // MQL5:31163
        public class EETape
        {
            public long[] tms;
            public double[] mid;
            public int head;
            public int count;

            public EETape()
            {
                tms = new long[ElsConstants.EE_TAPE_CAP];
                mid = new double[ElsConstants.EE_TAPE_CAP];
            }
        }

        // MQL5:31171
        public class EEWin
        {
            public bool ok;
            public int n;
            public double net; // signed net move over the window, ATR units
            public double path; // path length, ATR units
            public double eff; // |net| / path
            public double upShare; // share of up moves, 0..1 (0.5 neutral)

            public EEWin()
            {
                // no heap fields
            }
        }

        // MQL5:31181
        public class EERead
        {
            public bool ok;
            public double adv5; // adverse net move over 5 s  (>0 = against the trade), ATR units
            public double adv20;
            public double adv60;
            public double eff5;
            public double eff20;
            public double up10; // share of moves in the TRADE direction over 10 s
            public double energy; // projected forming-bar tick volume / running average
            public double spreadRel; // spread / baseline
            public bool knife; // adverse burst in progress

            public EERead()
            {
                // no heap fields
            }
        }

        // MQL5:31195
        public class EECache
        {
            public long ms;
            public int cnt;
            public int head;
            public bool o5;
            public bool o10;
            public bool o20;
            public bool o60;
            public EEWin w5;
            public EEWin w10;
            public EEWin w20;
            public EEWin w60;
            public bool fresh;
            public double energy;

            public EECache()
            {
                w5 = new EEWin();
                w10 = new EEWin();
                w20 = new EEWin();
                w60 = new EEWin();
            }
        }

        // MQL5:31212
        public class EECand
        {
            public DateTime created;
            public int arch;
            public int dir;
            public int state;
            public int path;
            public int abortCode;
            public int holdWhy; // 1 chase, 2 RR, 3 spread stress
            public bool firedSeen;
            public bool deferred;
            public int rgConf;
            public int ssConf;
            public long tTouchMs;
            public DateTime tTouchBar;
            public DateTime tTouchSec;
            public double pxTouch;
            public double extPx;
            public long tExtMs;
            public double peakAdv20;
            public DateTime lastBarEval;
            public int barsProbed;
            public int closesAgainst;
            public double score;
            public double penATR;
            public double pendScore;
            public long pendMs;
            public long tConfMs;
            public double confPx;
            public long tVetoMs;
            public long tLateLogMs; // v4.62 [L2]: last LATE-FIRE journal time (30s rate limit)
            public int shadowIdx;
            public double atrTouch;

            public EECand()
            {
                // no heap fields
            }
        }

        // MQL5:31247
        public class EEStat
        {
            public int probes;
            public int fired;
            public int firedBar;
            public int firedFast;
            public int firedPass;
            public int vetoed;
            public int abKnife;
            public int abTimeout;
            public int abAccept;
            public int abLate;
            public int abHold;
            public int abInvalid;
            public int abNews;
            public int budgetDefers;
            public int shFW; // shadows of FIRED candidates: win / loss / timeout
            public int shFL;
            public int shFT;
            public int shVW; // shadows of VETOED candidates
            public int shVL;
            public int shVT;
            public int closes;
            public int deaths;
            public int win1R;
            public double sumR;
            public double dC; // closes
            public double dD; // instant deaths
            public double dFW; // fired shadows win / loss
            public double dFL;
            public double dVW; // vetoed shadows win / loss
            public double dVL;
            public double sMF; // early-mark sums / counts (fired, vetoed)
            public double nMF;
            public double sMV;
            public double nMV;
            public double barN; // per-path close / death evidence
            public double barD;
            public double fastN;
            public double fastD;
            public double flowEnd; // probes that ended with an EE-attributable outcome
            public double flowFired; // ... of which fired
            public double strict; // controller output, -1 (loose) .. +1 (strict)

            public EEStat()
            {
                // no heap fields
            }
        }

        // MQL5:31294
        public class EEBucket
        {
            public double dC;
            public double dD;

            public EEBucket()
            {
                // no heap fields
            }
        }

        // MQL5:31300
        public class EESnap
        {
            public bool used;
            public int si;
            public int dir;
            public DateTime t;
            public int path;
            public int rg;
            public int ss;
            public double score;
            public double latSec;

            public EESnap()
            {
                // no heap fields
            }
        }

        // MQL5:31313
        public class EEShadow
        {
            public bool active;
            public int si;
            public int slot;
            public int arch;
            public int dir;
            public int decision; // 0 pending, 1 fired, 2 vetoed, 3 excluded
            public int outcome; // 0 open, 1 win(+1R), 2 loss(-1R), 3 timeout
            public bool markDone;
            public bool markApplied;
            public double mark; // bounded-R mark in [-1.5, +1.5]
            public DateTime t0;
            public DateTime tBar;
            public double entry;
            public double risk;
            public double mfeR;
            public double maeR;

            public EEShadow()
            {
                // no heap fields
            }
        }

        // MQL5:31340
        public class EEPStat
        {
            public double dC; // time-decayed closes (symbol level, pooled archetypes)
            public double dD; // time-decayed instant deaths
            public double dR; // time-decayed sum of realized R (mean-R pressure)
            public double flowEnd; // EE-attributable probe outcomes (symbol level)
            public double flowFired; // ... of which fired
            public double strict; // overlay controller output, -1 (loose) .. +1 (strict)
            public int closes; // lifetime totals (reporting only)
            public int deaths;
            public int win1R;
            public double sumR;

            public EEPStat()
            {
                // no heap fields
            }
        }

        // MQL5:31962
        public class EENews
        {
            public DateTime t;
            public bool active;

            public EENews()
            {
                // no heap fields
            }
        }

        // MQL5:33197
        public class TP1GovStat
        {
            public double att; // time-decayed attempts (closed positions with a planned TP1)
            public double hit; // time-decayed reaches (partial filled OR price tagged the level)
            public double mult; // controller output, multiplier on TP1 distance
            public int attLife; // lifetime totals (reporting only)
            public int hitLife;

            public TP1GovStat()
            {
                // no heap fields
            }
        }

        // MQL5:33436
        public class TGNode
        {
            public double n; // decayed closes in this bucket
            public double sumR; // decayed sum of R
            public int nLife; // lifetime closes (reporting only)

            public TGNode()
            {
                // no heap fields
            }
        }

        // MQL5:33660
        public class KSStat
        {
            public double n; // decayed closes
            public double sumR; // decayed net R
            public double nWin; // decayed winners
            public int state; // KS_CLEAN / KS_KILLED / KS_PAROLE
            public DateTime until; // cooldown deadline (KILLED)
            public double probeN; // probe entries taken (PAROLE)
            public double probeC; // probe closes recorded (PAROLE)
            public double probeR; // probe net R (PAROLE)
            public int kills; // lifetime kill verdicts (escalation driver)

            public KSStat()
            {
                // no heap fields
            }
        }

        // MQL5:34025
        public class RRCNode
        {
            public double n; // decayed closes
            public double sumR; // decayed sum of total R
            public double sumWinR; // decayed winners' R
            public double nWin; // decayed winners
            public double sumMfeA; // worked trades: MFE in entry-ATR units
            public double nMfe; // decayed worked trades (MFE evidence)
            public double sumMaeA; // worked trades: MAE in entry-ATR units
            public double nMae; // decayed worked trades (MAE evidence)
            public double dthMin; // EMA of near-full-death duration, minutes
            public double dthN; // decayed death observations
            public int nLife; // lifetime counters (reporting only)
            public int nWinLife;
            public int nMfeLife;
            public int nMaeLife;
            public int dthNLife;

            public RRCNode()
            {
                // no heap fields
            }
        }

}
