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
}
