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
RESOLVED by user build D2 + SR-022: enumeration exists and yields strings.
Status: RESOLVED

### SR-018 — RSI via manual Wilder (D3), not cTrader Rsi
Avoids MovingAverageType/smoothing mismatches; S.rsiH = bars-available flag.
Status: OPEN

### SR-019 — ATR via manual Wilder (exact iATR parity by construction)
Seeded SMA + forward Wilder smoothing on identical bars. Verify numerically
in backtest (F-022).
Status: OPEN

### SR-020 — C# requires qualified enum defaults (user build D2: CS0103/CS0246)
MQL5 bare enum members in input defaults do not transfer to C#.
gen_params now emits EnumType.Member for all 12 enum-typed defaults, and the
MQL5 built-in ENUM_BASE_CORNER is ported 1:1 to BuiltinEnums.cs (member names
+ values). STANDING RULE: every MQL5 built-in enum referenced anywhere in
the port must resolve in BuiltinEnums.cs (checked per drop).
Status: FIXED (user-build verification pending)

### SR-021 — Enum sentinels are not #defines (user build D2: CS0117)
REJ_COUNT / ARCH_COUNT are members of ENUM_REJECT / ENUM_ARCHETYPE, not
#define constants. gen_structs now classifies every struct array-size token
against the #define list + full enum-member map, emits
(int)ENUM_X.SENTINEL for enum sizes, and aborts fail-closed (SystemExit) on
any unresolvable token instead of guessing ElsConstants.
Status: FIXED (user-build verification pending)

### SR-022 — cTrader Symbols enumerates NAME strings (user build D2: CS0030)
Verified against Spotware's official Symbols Sample (string indexer +
GetSymbol(name)): foreach over Symbols yields strings, not Symbol objects.
BrokerSymbolNames now uses foreach (string name in Symbols). The try/catch
graceful-degradation is retained for older API versions. Resolves SR-017's
open version question: enumeration exists in the user's cTrader version.
Status: FIXED (user-build verification pending)

### SR-023 — Account/volume API corrections (user build D2: CS1061/CS0618)
Account model: Account.AccountType == AccountType.Netted (verified against
the EarnForex PositionSizer production cBot; Account.IsNetting does not
exist). Volumes: obsolete Symbol.VolumeMin/Max/Step -> VolumeInUnitsMin/
Max/Step (verified against Spotware's official TradeType Sample); lots =
units / LotSize is preserved, S.volMin/volMax/volStep stay in lots 1:1 with
MQL5. The two scan-cadence fields (_scanPeriodMs/_scanLastFlipUnix) are a D3
UpdateScanPeriod seam and carry a documented temporary #pragma (169,414)
that is removed when D3 lands.
Status: FIXED (user-build verification pending)

### SR-024 — int fields holding enums need explicit casts (user build D2: CS0266)
MQL5 assigns enum members to int struct fields implicitly; C# needs (int).
7 sites cast at assignment, storage stays int 1:1 with MQL5 (S.regime,
S.regimeCand, S.liqAboveClass, S.liqBelowClass, c.regime, c.stage,
c.sw_class). STANDING RULE for future drops: assigning any ENUM_X.Y to an
int-typed field/variable/parameter requires an explicit (int) cast.
Status: FIXED (user-build verification pending)

### SR-025 — PROCESS: one edit per file per message + grep-verify
Batched same-file edits were observed to be lossy (last-write-wins): the D2
_lastQuoteT declaration, AtrWilder/TrueRange definitions, CtxCreateHandles
rewrite and liqPoolPx fix were reported successful but did not persist,
producing orphan usages (user build D2: CS0103). All were re-applied singly
and grep-verified in the fix build. Going forward: never batch edits to the
same file; verify every edit with grep before proceeding.
Status: PROCESS ADOPTED

### SR-026 — cTrader logs a platform error per GetSymbol/GetBars miss (D2.1 runtime flood)
MQL5's SymbolSelect/SymbolInfoInteger probes are quiet, so the MQL5 resolver
can probe hundreds of alias x suffix candidates freely. cTrader is not quiet:
every Symbols.GetSymbol / MarketData.GetBars call naming a symbol the broker
does not carry emits a platform "Failed to get symbol 'X'" error. D2.1 called
ResolveCaseInsensitive (full catalog re-enumeration + probes) inside the
alias x suffix loops (~200x per ResolveSymbol), flooding the log to the 300KB
cap and disabling US30/NAS100. D2.2 fix, pass order unchanged (MQL5:5633+):
enumerate the broker catalog ONCE per session into exact-case + UPPER-case
lookup tables; resolve every candidate against the cache; names absent from
the catalog return false WITHOUT touching the API; tradeable verdicts
(SR-012) memoized per actual name. _catalogFailed fallback preserves the
legacy direct probe if enumeration is unsupported. STANDING RULE for future
drops: never call Symbols.GetSymbol / MarketData.GetBars with a name not
first confirmed present in the session catalog.
Status: SUPERSEDED by SR-027 (catalog-wide probing removed entirely)

### SR-027 — never probe the broker catalog; listed candidates + winners only (D2.2 runtime)
The official Symbols Sample proves Symbols[i] yields valid GetSymbol keys,
yet the D2.2 user run showed the first ~7 probes succeeding and ALL ~2000
subsequent catalog probes failing "Symbol not found" - consistent with
server/client flood-protection under 2000 rapid-fire probes (memoized to one
per name, still 2000). Enumeration itself is quiet and downloads nothing, so
D2.3 keeps the one quiet enumeration (now using the sample's verbatim
for+i+Count pattern) but the fuzzy-prefix and compact passes became NAME-ONLY
matching over the cached list: fuzzy collects prefix-matches and probes them
shortest-first (stable ties), returning the first tradeable hit - exactly
MQL5's "shortest tradeable" semantics; compact compares SynCompact first and
probes only compact-matches in catalog order - exactly MQL5's first-match
semantics. Total API probes per run drop from ~2000 to dozens, all aimed at
listed-universe candidates or their single prospective winners; no bars are
ever requested for non-listed symbols (user-directed). Same drop: suffix
detection now treats a bare EURUSD in the catalog as positive no-suffix
evidence clearing a wrong broker-name default (cTrader Pepperstone has no
".m"); a suffixed EURUSD anywhere still wins, so MT5 behavior is unchanged.
Status: FIXED (user-runtime verification pending)

### SR-028 — clock built-ins have no cTrader equivalent; Server.Time + TickCount (D3a)
MQL5 TimeCurrent/TimeTradeServer/TimeGMT/GetTickCount map to cTrader as: server
reads -> Server.Time (one server clock; simulated bar time in backtests, so
session/gating logic stays deterministic - DateTime.UtcNow/Now are forbidden in
engine code); TimeGMT -> Server.Time (cTrader exposes no GMT clock; servers run
UTC, so the MQL5 auto formula g_gmtOffset = server-GMT yields 0 by the same code
path; manual InpGMTOffsetHours still honored via GmtNow); GetTickCount ->
(uint)Environment.TickCount (interval-only 1 Hz ring gate, never absolute, so
backtests are unaffected). MQL5 TimeCurrent/TimeTradeServer were already ported
in MarketData.cs (D2) - Clock.cs adds only TimeGMT/GetTickCount/DayKeyOf; a
duplicate-definition collision on the first D3a build pass confirmed the rule:
new drops must grep for existing ports before adding MQL5 built-ins.
Status: FIXED (user-compile verification pending)
