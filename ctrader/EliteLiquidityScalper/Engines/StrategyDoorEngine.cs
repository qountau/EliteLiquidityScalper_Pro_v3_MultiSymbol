// D3b — STRATEGY-DOOR ENGINES (F-060 infra; §28 run-up facts).
// Ports: RegimeCompatScore (MQL5:17782), RegimeSizeMult (MQL5:17835+).
// (BuildEventChain moved to ScoreEngine.cs as the TRUE MQL5:22194 port, SR-033.)
//
// cTrader mappings: none (pure logic). Clamp lacks MQL5's `lo>hi -> v`
// noop so inverted bounds (0,0 when InpBoMult=0/invalid handles) take the
// MqlMath.MathMin/Max path instead (SR-029); verified identical outcomes.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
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
}
