// D3b — PASS WIRING (F-060; portfolio + symbol pass, engine slice).
// Ports: PortfolioPass (MQL5:15813), SymPass (MQL5:15859),
// WarmupAll (MQL5:15642).
// The OnTimer cadence + symbol loop that CALL these stays D11 (RobotShell
// stub); D3b provides the pass bodies so the engines run. Every callee
// owned by a later drop is a `partial void` seam with its owner marked -
// the engine slice (spread state, closed-bar pass, HTF refresh, data
// watch) is live code.
// Seams: V88LazyHourBooks (D8), SnapshotAccountState (D5),
// DecayConsecLossStreak (D8), FVGRTick (D7), CEG_Housekeeping (D8),
// CheckDailyDrawdown (D8), ReconcilePositions (D5),
// RefreshPortfolioSnapshot (D5), UpdateOperatingMode (D8),
// EE_OnPass/AC_OnPass/FP_OnPass/VP_OnPass (D9), V501_OodFoldBar (D8),
// DetectAllCandidates (D4), ManagePositions (D7),
// EvaluateCandidateTriggers (D4).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // Seams: implemented by their owning drops (calls compile away until then).
        partial void V88LazyHourBooks();
        partial void SnapshotAccountState();
        partial void DecayConsecLossStreak();
        private int g_awConsecDecay = 0;   // MQL5:11325 time-based streak-level decays applied

        // MQL5:15840 (PortfolioPass inline block, structural twin). v4.58
        // [R2]: one streak level decays per InpConsecDecayMin minutes
        // without a new loss - without this the post-loss x0.25 budget lock
        // has no time exit (the 3.7-day paralysis). AUDIT (SR-046): this
        // D8-labelled seam is in-run safety logic - implemented now.
        partial void DecayConsecLossStreak()
        {
            if (InpConsecDecayEnable && g_consecLosses > 0 && MqlTime.ToUnix(g_lastLossTime) > 0 &&
                (long)(TimeCurrent() - g_lastLossTime).TotalSeconds >= (long)InpConsecDecayMin * 60)
            {
                g_consecLosses--;
                g_awConsecDecay++;
                g_lastLossTime = TimeCurrent();
            }
        }
        partial void FVGRTick();
        partial void CEG_Housekeeping();
        partial void CheckDailyDrawdown();
        partial void ReconcilePositions();
        partial void RefreshPortfolioSnapshot();
        partial void UpdateOperatingMode();
        partial void EE_OnPass(int si, SymCtx S);
        partial void AC_OnPass(int si, SymCtx S);
        partial void FP_OnPass(int si, SymCtx S);
                partial void V501_OodFoldBar(int si, SymCtx S);
        partial void DetectAllCandidates(SymCtx S);
        partial void ManagePositions(int si);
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
        // D6 repair (SR-044): was `private void` - a same-signature
        // non-partial twin of RobotShell's `partial void PortfolioPass();`
        // (CS0111: the tree could not compile). The implementing
        // declaration must itself carry `partial`; the body is untouched.
        partial void PortfolioPass()
        {
            // v4.88 [P4]: lazy hour-book re-derivation - satellite symbols may
            // not be synchronized when OnInit runs; bounded retries (10) at
            // 60 s spacing fill the gaps without re-journaling finished books.
            V88LazyHourBooks();   // seam (D8): g_v88HourRetry/Syms/LastT + V88DeriveHourBooks
            SnapshotAccountState();   // seam (D5): g_equity/g_balance/g_freeMargin

            HandleDailyReset();
            // v4.58 [R2]: consecutive-loss evidence decays with time (see MQL5
            // comment at :15829 - the full rationale rides the D8 owner).
            DecayConsecLossStreak();   // AUDIT SR-046: implemented (was D8-labelled seam)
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
}
