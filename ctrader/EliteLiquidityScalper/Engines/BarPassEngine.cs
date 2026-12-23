// D3b — BAR-PASS DRIVER (F-060; SECTION 28 engine pass).
// Ports: ProcessClosedBar (MQL5:18795), RunM1CloseEngines (MQL5:18848).
// (BackfillHistory MQL5:18885 was already ported by D2 in MarketData.cs;
// D3b fills the ProcessClosedBar seam it calls.)
// Seams (owned by D9): IFVG_Update, IFVG_UpdateRegime - both void, faithful
// call sites. g_ifvgVizSig declared here (first use; MQL5:5426).
//
// cTrader mappings: MQL5 `S.lastEngBar > 0` (datetime-as-int "is set"
// test) becomes `S.lastEngBar > Unix0`; iBarShift exact -> IBarShift(S, t).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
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
                // SR-055 (OnTick OverflowException, user runtime 2026-12-23):
                // cTrader compiles cBots with CHECKED arithmetic - this
                // signature multiply overflows ulong once ifvgCount reaches
                // ~13 (33^12 > 2^64/33), aborting every pass mid-backfill
                // (detection lines printed, then crash; warmup never
                // completed, so no candidate ever fired). MQL5 ulong wraps
                // silently; unchecked {} restores the exact MQL5 wrap
                // semantics - the value is only a change signature.
                unchecked
                {
                    for (int q = 0; q < S.ifvgCount; q++)
                        isig = isig * 33 + (ulong)S.ifvgs[q].id * 7
                             + (ulong)(S.ifvgs[q].state + 1) * 3
                             + (ulong)(int)(S.ifvgs[q].retestPen * 100.0);
                }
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
}
