# STATIC REVIEW NOTES (cTrader API compatibility)

Living document. Every item is verified at user compile-time; none is assumed.
Status values: OPEN / CONFIRMED-BY-BUILD / FIXED.

## Build-loop contract (per master directive §8)

- I cannot compile C# in this Linux sandbox (no cTrader, no Spotfire/Spotware
  assemblies, outbound network limited to github/npm/pypi).
- User compiles in cTrader Automate (Windows) and returns build output.
- I diagnose + deliver complete corrected FILES (never fragments).

## OPEN items

### SR-001 — TimeFrame parameter DefaultValue string form
Generated `Parameters.Generated.cs` uses
`[Parameter("InpSMC15_DoctrineTF", DefaultValue = "Minute10")]`.
cTrader accepts TimeFrame defaults as strings ("Minute","Minute10","Hour4",
"Daily"...). VERIFY at first build that "Minute10"/"Minute5"/"Hour4"/"Minute"
resolve. Fallback: change to chart-TimeFrame + mapping table.
Status: OPEN

### SR-002 — 852 parameters in one robot
cTrader has no documented parameter-count cap, but the settings UI will be very
long. Grouping preserves the 86 MQL5 groups. If cTrader truncates/rejects,
fallback: move rarely-touched tuning consts to a bundled .json preset file
(read with FullAccess) — requires user authorization (changes config surface).
Status: OPEN

### SR-003 — InpMagicNumber as string parameter
cTrader has no `long` Parameter type, so the MQL5 `long` magic maps to a string
parameter parsed to `long` in OnStart (full 64-bit fidelity, default "860103").
Position ownership in cTrader uses Label matching; the magic value is embedded
in labels. VERIFY: none — pure C#, safe.
Status: OPEN (verify label scheme at TradeLedger drop)

### SR-004 — Sub-second timer (250 ms fast scan)
The EA re-arms its millisecond timer between 1000 ms and 250 ms. cTrader's
built-in `Timer` historically supports whole seconds only
(`Timer.Start(int seconds)`); newer cAlgo versions document
`Timer.Start(TimeSpan)`. The port's `UpdateScanPeriod` module will use
`Timer.Start(TimeSpan)` FIRST and fall back to a `System.Timers.Timer`-driven
scan pump (marshalled, locked) if the overload is unavailable in the user's
cTrader version. USER ACTION: report cTrader version + whether TimeSpan overload
compiles.
Status: OPEN

### SR-005 — File I/O locations
MQL5 `Files/*.csv` maps to `Environment.GetFolderPath(SpecialFolder... )`? No:
cTrader sandbox = the cBot's data folder via `Application.UserDataDirectory`
(or Documents/cAlgo). All CSV state files move there; news CSV path becomes
`InpNewsFile` resolved against that folder. Requires AccessRights.FullAccess
(already set on the Robot attribute).
Status: OPEN (implemented at Persistence drop)

### SR-006 — MQL5 economic calendar (CalendarValueHistory)
cTrader has NO broker-calendar API. The EE news reader's MQL-calendar branch is
BLOCKED-by-platform; the CSV branch (`els3_news.csv`) is the supported path.
Marked BLOCKED (partial) in the traceability matrix; CSV path fully ported.
Status: OPEN (by design — needs user acknowledgement, not a fix)

### SR-007 — OrderCalcProfit parity
cTrader has no OrderCalcProfit equivalent. Loss-per-lot is computed from
tick value/size (`Symbol.TickValue/TickSize`) with the same fallback the EA
itself uses (TickValuePerPoint). Dollar-parity must be verified per symbol
class in backtest (F-130).
Status: OPEN

### SR-008 — Netting + hedging dual path
`Account.IsNetting` gates basket/fleet layers (same guard as EA v4.70 [V70-4]).
Hedging accounts: full port. Netting accounts: layers self-disable loudly.
Both paths must be backtested (user environment).
Status: OPEN

### SR-009 — Chart objects / panel
MQL5 OBJ_* primitives map to cTrader `Chart.Draw*` + text blocks. The full
250 ms-hot dashboard is the last UI drop; core engine does not depend on it.
Status: OPEN

### SR-010 — `System.Drawing.Color` availability
`Constants.Generated.cs` dashboard colors use `System.Drawing.Color`. cTrader
cBots reference System.Drawing by default in most versions; if the reference
is missing, add it via the editor's References/Manage Assemblies.
Status: OPEN

### SR-011 — MQL5 struct (value) -> C# class (reference)
All 56 MQL5 structs port as C# classes. Ported code preserves MQL5 copy
semantics explicitly at each copy site (verified per function during porting);
`&S` pass-by-ref maps to reference passing. ZeroMemory(x) maps to re-new.
Status: OPEN (audited per module drop)

### SR-012 — No cTrader TRADE_MODE flag
SymTradeable = symbol resolves + M1 history exists. Weekend/halted symbols
still resolve; the stale-quote gate (SR-015) + session gates cover halts.
Status: OPEN

### SR-013 — MT5 point vs cTrader TickSize
S.point/S.tickSize both map to Symbol.TickSize; S.contract maps to
Symbol.LotSize; volumes convert units->lots via LotSize. Verify on XAUUSD/
US30/NAS100 at first backtest (F-130 parity).
Status: OPEN

### SR-014 — No stops/freeze level API
S.stopsLevel/S.freezeLevel = 0. FinalizeStops relies on ATR/spread floors
(D5); verify broker min-stop behavior on first live/demo test.
Status: OPEN

### SR-015 — No per-tick timestamp for satellite symbols
tick.time = Server.Time at observation; staleSec = seconds since last QUOTE
CHANGE (fail-closed). MT5 compares against last tick time incl. same-price
ticks; in dead-flat markets cTrader may read stale earlier. Same safe
direction; backtest-verify (F-020).
Status: OPEN

### SR-016 — Clock/GMT in backtest
TimeCurrent/TimeTradeServer = Server.Time (correct live + backtest).
GmtNow/GMT-offset auto-detect lands with D3 sessions; Robot TimeZone=UTC.
Status: OPEN

### SR-017 — Symbol enumeration
BrokerSymbolNames uses foreach over Symbols + GetSymbol. If the user's
cTrader version lacks enumeration, fuzzy/compact fallbacks degrade
gracefully (exact+alias+suffix passes unaffected). Report at first build.
Status: OPEN

### SR-018 — RSI via manual Wilder (D3), not cTrader Rsi
Avoids MovingAverageType/smoothing mismatches; S.rsiH = bars-available flag.
Status: OPEN

### SR-019 — ATR via manual Wilder (exact iATR parity by construction)
Seeded SMA + forward Wilder smoothing on identical bars. Verify numerically
in backtest (F-022).
Status: OPEN
