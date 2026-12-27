// ROBOT SHELL — lifecycle mapping MQL5 -> cTrader Automate.
//
//  OnInit     -> OnStart        (profile audit, universe build, files, timer)
//  OnDeinit   -> OnStop         (telemetry close, state save, fingerprint)
//  OnTick     -> OnTick         (chart-symbol fast path)
//  OnTimer    -> OnTimer        (adaptive 1 Hz / 250 ms portfolio pass)
//  OnTradeTransaction -> Positions.Closed + History bridge (TradeLedger)
//  OnChartEvent       -> (UI module; chart-object controls)
//
// Account model: hedging fully supported (basket/fleet). Netting is DETECTED
// (Account.AccountType) and hedging-only layers self-disable with a loud journal,
// exactly like the EA's v4.70 [V70-4] guard.

using System;
using cAlgo.API;

namespace EliteLiquidityScalper
{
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

        // ---- scan cadence (twins g_scanPeriodMs/g_scanLastFlip, MQL5:5356-5357) ----
        // v4.20 adaptive-scan state, flipped by UpdateScanPeriod (below).
        // AUDIT (SR-046): the stale "removed when D3 lands" suppression is
        // retired - the fields are now consumed; scan telemetry added.
        private int _scanPeriodMs = 1000;
        private long _scanLastFlipUnix;
        private ulong _scanUsSum = 0;   // MQL5:5395 OnTimer scan-pass microsecond sum
        private int _scanPasses = 0;    // MQL5:5396 scan passes measured

        protected override void OnStart()
        {
            _log = new MqlLog(this);

            // MQL5:15052 OnInit — version guard banner first (v4.61 deployment guard).
            _log.Print("ELS3 v5.03-cT: EliteLiquidityScalper Pro v3 MultiSymbol (cTrader port) starting.");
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

            // v5.03 [CG] GATE SELF-TEST: proves within the first seconds of the log
            // that this build carries the Connection-Governor fix. v5.01 shipped a
            // dead _connected writer: conn=0 forever -> REJ_BROKER on every valid
            // setup -> 0 orders sent. If this line prints CLOSED on a live session,
            // the fixed build is NOT the one running - redeploy.
            _log.Print(MqlString.StringFormat(
                "ELS3 v5.03 GATE SELF-TEST: broker gate conn=%s acct=%s -> %s (expect OPEN on a live session)",
                _connected ? "1" : "0", _accountReady ? "1" : "0",
                (_connected && _accountReady) ? "OPEN" : "CLOSED"));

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
            // MQL5:15701. Single-symbol mode (InpMultiSymbol=false) runs the
            // full portfolio context every tick (v2 behaviour); multi-symbol
            // stays cheap: account refresh + chart-symbol fast path + panel.
            // AUDIT (SR-046): the single-symbol branch was missing.
            if (!InpMultiSymbol)
            {
                PortfolioPass();
                ChartSymbolFastPass();
                PanelUpdate(false);
                return;
            }
            RefreshAccountSnapshot();
            ChartSymbolFastPass();
            PanelFastUpdate();
        }

        protected override void OnTimer()
        {
            // MQL5:15767 OnTimer — full portfolio pass. Re-armed adaptively by
            // UpdateScanPeriod (250 ms fast mode near triggers). Order mirrors
            // the EA exactly (GMT/news refresh precede the portfolio pass).
            // AUDIT (SR-046): GMT/news head added; HousekeepingTick (the V74
            // sweep vehicle) intentionally stays LAST - the Friday-late entry
            // veto (UpdateSessionInfo, both trees) makes the sweep order
            // harmless, and the sweep latch is once-per-Friday either way.
            if (g_gmtAuto)
                g_gmtOffset = (int)(TimeTradeServer() - TimeGMT()).TotalSeconds;
            NewsRefresh(false);
            RefreshAccountSnapshot();   // AUDIT Cycle 2: MQL5 refreshes live in
            // BOTH OnTick and PortfolioPass; SnapshotAccountState copies these
            // shell fields into g_equity/g_balance, so timer passes must renew
            // them (no chart tick may arrive between passes).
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
        // v5.02 [CG]: single writer for the check-1 gate flags. cTrader runs a
        // cBot only on a live session and suspends it on connection loss (no
        // MQL5 TERMINAL_CONNECTED twin exists - SR-045 parity note), so a usable
        // account snapshot IS the "terminal connected" truth. A positive
        // balance/equity/freeMargin means the snapshot is real, not a cold boot.
        private void RefreshAccountSnapshot()
        {
            _equity = Account.Equity;
            _balance = Account.Balance;
            _freeMargin = Account.FreeMargin;
            _connected = true;                                   // account truth: session is live
            _accountReady = (_balance > 0.0 || _equity > 0.0 || _freeMargin > 0.0);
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

        // MQL5:15777-15793 (OnTimer symbol loop, structural twin). The GMT
        // refresh + NewsRefresh ride the OnTimer head above (MQL5:15769-74);
        // PortfolioPass / DrawSchedulerTick / DiagHeartbeatTick / PanelUpdate
        // / UpdateScanPeriod / HousekeepingTick are sequenced by the shell,
        // so this twin covers ONLY the per-symbol scan loop + telemetry.
        // SMC15_Update (MQL5:15781 hook 3) is NOT repeated here: C# SymPass
        // owns it. Governor housekeepings + PosStateHousekeeping
        // (MQL5:15805-15810) are D8-owned and will sequence their own shell
        // calls when they land. AUDIT (SR-046): this seam was open since D1
        // (SymPass had zero callers) - no symbol was ever scanned.
        partial void SymbolPassLoop()
        {
            ulong scanUs0 = MqlPerf.GetMicrosecondCount();
            for (int i = 0; i < g_symCount; i++)
            {
                if (!g_ctx[i].enabled) continue;
                // (MQL5:15781 hook 3 lives inside C# SymPass.)
                if (i == g_chartCtxIdx)
                    g_drawDirty |= ElsConstants.DRAW_SMC15;
                if (g_ctx[i].scanEnabled)
                    SymPass(i, true);
                else
                    SymPass(i, false);   // managed-only: engines + management, no entries
            }
            _scanUsSum += (MqlPerf.GetMicrosecondCount() - scanUs0);
            _scanPasses++;
        }

        // MQL5:15701/15724 (OnTick chart leg, structural twin). Per-tick
        // precision for the chart symbol. SymPass self-guards disabled
        // contexts, so the single-symbol branch (idx-only guard in MQL5)
        // and the multi branch (idx+enabled) behave identically here; the
        // Length guard is hardening with no behaviour change on valid idx.
        // AUDIT (SR-046): open seam - OnTick was account-refresh-only.
        partial void ChartSymbolFastPass()
        {
            if (g_chartCtxIdx >= 0 && g_chartCtxIdx < g_ctx.Length && g_ctx[g_chartCtxIdx].enabled)
                SymPass(g_chartCtxIdx, true);
        }

        // MQL5:15729. v4.20 adaptive computation frequency: 1 Hz idle, 250 ms
        // when any armed candidate nears its trigger. TRUE port; the re-arm
        // uses Timer.Start(TimeSpan) per SR-004 (NOT verified against a real
        // cTrader build - one-line fallback documented in SR-004). Flip
        // journals are audit additions (hysteresis-bounded, so the cadence
        // is observable in the log). AUDIT (SR-046): open seam - pinned 1 Hz.
        partial void UpdateScanPeriod()
        {
            if (!InpAdaptiveScanOn) return;
            bool approach = false;
            for (int i = 0; i < g_symCount && !approach; i++)
            {
                if (!g_ctx[i].enabled || !g_ctx[i].scanEnabled) continue;
                double atr = g_ctx[i].atr;
                if (atr <= 0.0) continue;
                for (int k = 0; k < g_ctx[i].candCount; k++)
                {
                    if (g_ctx[i].cands[k].state != ENUM_CAND_STATE.CAND_ACTIVE) continue;
                    if (EE_IsProbing(i, k)) { approach = true; break; }
                    if (g_ctx[i].cands[k].trig == ENUM_TRIG.TRIG_MARKET) { approach = true; break; }
                    double px = (g_ctx[i].cands[k].dir > 0) ? g_ctx[i].tick.Ask : g_ctx[i].tick.Bid;
                    if (px <= 0.0) continue;
                    if (MqlMath.MathAbs(px - g_ctx[i].cands[k].trig_level) <= ElsConstants.SCAN_APPROACH_ATR * atr)
                    { approach = true; break; }
                }
            }
            int want = approach ? ElsConstants.SCAN_FAST_MS : ElsConstants.SCAN_SLOW_MS;
            long now = MqlTime.ToUnix(TimeCurrent());
            if (want == ElsConstants.SCAN_FAST_MS && _scanPeriodMs != ElsConstants.SCAN_FAST_MS)
            {
                _scanPeriodMs = ElsConstants.SCAN_FAST_MS;
                _scanLastFlipUnix = now;
                Timer.Start(TimeSpan.FromMilliseconds(ElsConstants.SCAN_FAST_MS));
                _log.Print("ELS3 SCAN: fast mode 250 ms (candidate within " +
                    MqlString.DoubleToString(ElsConstants.SCAN_APPROACH_ATR, 2) + "xATR of trigger)");
            }
            else if (want == ElsConstants.SCAN_SLOW_MS && _scanPeriodMs != ElsConstants.SCAN_SLOW_MS &&
                     now - _scanLastFlipUnix >= ElsConstants.SCAN_SLOW_AFTER_SEC)
            {
                _scanPeriodMs = ElsConstants.SCAN_SLOW_MS;
                _scanLastFlipUnix = now;
                Timer.Start(TimeSpan.FromMilliseconds(ElsConstants.SCAN_SLOW_MS));
                _log.Print("ELS3 SCAN: idle mode 1 Hz (clear runway)");
            }
        }
    }
}
