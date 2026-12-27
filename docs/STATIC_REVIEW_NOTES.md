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
`Timer.Start(TimeSpan)`. The port's `UpdateScanPeriod` module uses
`Timer.Start(TimeSpan)` FIRST (implemented by the audit, SR-046).
USER ACTION (still open): report cTrader version + whether the TimeSpan
overload compiles; if it does not, replace the two re-arm lines with
`Timer.Start(1);` (1 Hz pinned - the approach detection still runs, the
250 ms cadence is lost).
Status: IMPLEMENTED BUT NOT VERIFIED (real-build check pending)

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

### SR-029 — MQL5 built-in / language mappings for the D3b engines
TIME_DATE/TIME_MINUTES/TIME_SECONDS mode flags for TimeToString live in
BuiltinEnums.cs (MqlTimeFmt) with the other MQL5 built-in defines - engine
files reference them, never redeclare. MqlMath.Clamp(a,lo,hi) does NOT
reproduce MQL5's `lo>hi -> return v` no-op, so every D3b call site with
potentially inverted bounds (zero/invalid denominators) takes an explicit
MathMin/MathMax path with identical outcomes instead of relying on the
guard. `base` is a reserved word in C# (MQL5's LiquidityRegistryRefresh
accumulator is `bs`). MQL5 `S.lastEngBar > 0` (datetime-as-int "is set"
test) ports as `S.lastEngBar > Unix0`. MQL5 struct value-copy stores
(SwingPoint/ZoneObject/SweepTrack arrays) port as C# reference arrays;
every shift/remove path was audited to preserve distinct-slot semantics
(right-shift rotates references + fresh insert; left-remove leaves the
stale duplicate beyond count, unreachable until overwritten), so no Clone
is needed on those paths - except GetZone, whose MQL5 `ZoneObject &out`
value-copy becomes an explicit CloneZone so callers can never mutate the
zone store through the returned reference.
Status: FIXED (user-compile verification pending)

### SR-030 — higher-TF series are leased, not read on demand (D3b)
MQL5 reads M5/H1/H4/D1 on demand (CopyClose/iHigh/iLow against the
terminal). cTrader has no synchronous cross-TF read, so D3b extends the
D2 lease pattern: _cBarsM5/_cBarsH1/_cBarsD1 join _cBarsH4 (the arrays
live in RegimeMtfEngine.cs, lazily allocated by D3bEnsureTfBars),
leased per resolved universe member in CtxCreateHandles inside a
soft-fail block (MTF bias degrades to fail-safe neutral, never fatal),
copied per pass into S.m5/S.h1/S.h4/S.d1 by the same CopyBarsNewestFirst
helper ([0]=forming). Depths: M5=48/H1=64 (bias needs 34 closes from
pos 1), H4=264 (200-cell percentile + 60 ATR headroom + guards),
D1=16 (prior-day extremes + SMC15 doctrine). Standing rule SR-027
still holds: leases are created only for resolved universe members.
Status: FIXED (user-compile verification pending)

### SR-031 — RSI is Wilder-smoothed with an anchored rolling cache (D3b)
MQL5 iRSI is Wilder smoothing, not a simple mean of deltas - a naive
per-row average diverges by 5-15 RSI points in trends. The port seeds
the oldest computable row from the SMA of the first 14 deltas and
smooths forward (newest direction), the same seed-and-smooth contract
as D2's AtrWilder. Rows live in S.rsiU/S.rsiD (-1 = empty) and are
anchored to S.rsiAnchor = m1[1].Time at fill: the M1 series is rebuilt
wholesale on every new bar, so any anchor mismatch (or length change)
invalidates every row before use. RSI reads closed bars only (rows >=
1); RsiAtShift resolves swing times through the same IBarShift the
engines use, so divergence stays backfill-deterministic.
Status: FIXED (user-compile verification pending)

### SR-032 — news CSV resolves beside Documents, behavior verbatim (D3b)
MQL5 reads InpNewsFile from MQL5/Files. ResolveNewsPath honors a
rooted/absolute InpNewsFile as-given and otherwise looks beside the
user's Documents folder (visible and writable; the cTrader process
directory is neither); the missing-file warning names the exact path
tried. Everything else is verbatim: day-keyed reload, NEW-Q header
skip ("date"/"DATE"/"Date" first field), ';' delimiter, per-event
block_min override, warn-once then filter INACTIVE (entries NOT
blocked), and the NEWS_STRICT chart-symbol spread-spike proxy.
(Earlier in the D3b pass a calendar-schedule news engine was drafted
from memory against input names that do not exist in v501; it was
deleted unread and replaced by this faithful port of MQL5:28015+.)
Status: FIXED (user-compile verification pending)

### SR-033 — TRUE-port method collided with an earlier stub (D4a)
ScoreEngine.cs ports the real MQL5:22194 BuildEventChain (sweep-anchored,
returns chain length), but StrategyDoorEngine.cs already held a
zone-anchored stub of the same name with no callers. Same-signature
duplicates compile-fail the amalgam, so the stub was deleted and the
StrategyDoor header now points at the TRUE port.
Status: FIXED

### SR-034 — one `new T()` aliased across every array slot (D4a)
LiquidityEngine StateIndex assigned a single `new SMC15_Pool()` to all 8
pool slots. MQL5 structs copy on assignment; C# classes alias, so all 8
slots shared one object and a sweep flag on PDH would light every pool.
Init loops now allocate per slot. Audit rule: every `slots[i] = new`
must construct INSIDE the loop.
Status: FIXED

### SR-035 — oversized writes truncate mid-file without error (D4a)
Three engine files (Score/Detect/SMC15) landed truncated mid-method with
a `...[truncated N chars]` marker and the write still reported success.
Truncated files fail the amalgam namespace-unwrap and nest everything
downstream (390 cascade issues from 3 files). Rule: keep each file write
small, verify line count + tail + marker-grep after every write, and
treat any `...[truncated` marker on disk as a full stop-and-rebuild.
Status: FIXED (process guard; all three files rebuilt verbatim and verified)

### SR-036 — MQL5 datetime-0 and (ulong) casts need explicit C# twins (D4b)
MQL5 globals start at datetime 0 (1970-01-01); C# DateTime fields start
at 0001-01-01, which PREDATES Unix0. First-call arms of the form
`if (stamp == 0)` therefore port as `if (stamp <= Unix0)` (AC_EdgeTick):
identical behaviour, no init edit needed. Expiry comparisons
(`now < g_brkSuspendUntil[si]`) and event-time dedup (`g_rvolLastT[si] ==
evtT`) are already correct under the year-1 default. Separately, MQL5
`(ulong)` of a possibly-negative long wraps; C# needs
`unchecked((ulong)(...))` (AC_FailedBreakInvalidate event key) to pin the
same wrap semantics regardless of compiler checked/unchecked settings.
Status: FIXED (pattern; applied in ACDetectEngine.cs)

### SR-037 — MQL5-printf strings port verbatim; struct-copy needs CopyRec (D4c)
MqlString.StringFormat implements the MQL5 printf subset (%d %s %.2f, flags,
width, precision) and passes {0}-style placeholders through LITERALLY. D4c
ports every MQL5 format string verbatim (IFVG note/shadow/deinit lines stay
diffable against MT5 logs). Pre-D4c code used {0} in 29 MqlString sites
(D4a: CtxStats 3, D4State 3, DetectEngine 7, SMC15Engine 8, ScoreEngine 2;
D4b: ACDetectEngine 6) — note/DiagLog text only, no logic impact. All 29
converted to % specs in a D4c-branch follow-up commit (pre-stringified args
-> %s, raw ints -> %d, literal % -> %%). Rule: never {N} with MqlString;
never string.Format with % specs.
Separately, MQL5 struct assignment copies by value but the C# twins are
classes: registry shift/insert (IFVG_Add) needs an explicit field-by-field
CopyRec, else slots alias and a reused scratch record corrupts the book.
Partial-seam implementations carry NO access modifier (decl has none either).
Dup-scan regexes must anchor on full method names: a greedy scan counted
IFVG_UpdateRegime while missing IFVG_Update (substring swallow) — always
re-verify flagged/cleared names with a targeted count.
Status: FIXED (pattern; applied in IFVGEngine.cs)

### SR-038 — Nested engine classes take live inputs as parameters; MqlRates is PascalCase (D4d)
C# nested classes have no outer `this`, so MQL5 `input` globals read inside
CVolProfile/CFPEngine methods ride as explicit parameters (Setup/DeriveLevels/
NearestLevel/FoldFormingPreview/CFPEngine ctor), passed live from Inp* at every
call site — same values MQL5 reads, zero staleness. MQL5 `base` field -> @base.
Rate/tick struct fields are PascalCase (MqlRates.Time/Open/High/Low/Close/
TickVolume, MqlTick.Bid/Ask) while codegen'd twins keep MQL5 snake_case — the
18-issue D4d gate catch was entirely this casing split. static_check runs on the
AMALGAM (per-file runs false-positive on cross-file members).
Status: FIXED (pattern; applied in VPEngine.cs)

### SR-039 — TickValue semantics + OCP twin (D5a)
cTrader Symbol.TickValue = account-currency value of one tick for a 1-lot
position — identical to MT5 SYMBOL_TRADE_TICK_VALUE. TickValuePerPoint keeps
the MQL5 formula (tv x point/tickSize) off the cached SafeGetSymbol handle and
never throws (0.0 = unknown; every money formula fails safe). cTrader exposes
no hypothetical-profit call, so OrderCalcProfitLoss applies the terminal's own
formula (|entry-sl|/point x tvpp); 0.0 fails into the MQL5 tick-value fallback
exactly as a failed OCP call does. Check-1 broker gate = _connected &&
_accountReady (no per-symbol trade-mode in cTrader); stops/freeze levels stay
SR-014 zeros.
Status: FIXED (pattern; applied in TradingCoreEngine.cs)

### SR-040 — Bool-returning cross-drop seams use partial void + box (D5a)
A partial method without implementation must return void (C# spec — partial
bool without impl is CS8795; out params are illegal on vanishing calls). So a
bool-returning seam owned by a later drop is declared `partial void Seam(...,
Box box)` with a tiny mutable reference-type box defaulting to the honest
pre-drop value; the call vanishes until the owning drop implements the seam.
D5a: ExecuteMarketOrderSeam (+ExecFireBox.fired=false) — TryFire's fired/fail
branches stay verbatim MQL5; until D5b every attempt records EXEC_FAIL/BLOCKED
with g_lastExecRej=REJ_EXECUTION (zero fills, zero fake logic). D5b implements
the TRUE §38 ExecuteMarketOrder, deletes the seam, rewires TryFire.
Status: FIXED (pattern; applied in TradingCoreEngine.cs/TryFire)

### SR-041 — cTrader close-path platform adaptations (D5b)
MT5 deals and cTrader history rows are not 1:1. LedgerEngine.cs bridges the
gap; every deviation below is conservative (fails toward safety, never toward
phantom fills) and journaled at the call site: (1) magic filter = Label match
on live positions, Comment match on history rows (HistoricalTrade exposes no
position Label; §38 must stamp BOTH). (2) No per-deal push for partials — the
Positions.Closed/Modified events trigger ScanHistoryBridge, and ReconcilePositions
re-polls at 1 Hz; the g_seenDeals ring (keyed by ClosingDealId) keeps the union
idempotent, backtest included. (3) No entry-deal cost leg — banked_money starts
0.0 (final-deal NetProfit already includes swap+commission, so close totals
stay exact; entry commission is invisible to R, same as v4.30). (4) No
opening-order SL in history — recovery ladder rung 2 (RecoverSLFromHistory) is
absent; file-less restarts answer via the CURRENT-SL heuristic + AC onSide rule
(R stats off, exits unaffected). (5) §14 dayRealized sums HistoricalTrade.NetProfit
per closed position (whole-position net incl. entry leg) instead of OUT-deal-only
profit — slightly more negative = the DD limiter trips earlier (safe direction).
(6) §14 newest-first walk is order-agnostic (latest ClosingTime selection) —
cTrader documents no History enumeration order. (7) Close sends map TradeResult
to the MQL5 retcode space (DONE/ERROR + POSITION_CLOSED-by-absence) so the V93
X1/X2 guard funnel is byte-identical logic. (8) Filling mode is account-level
(no SetTypeFillingBySymbol); slippage args do not exist on ClosePosition (the
V93_SweepClose Clamp(4x,10,500) has no target — dropped, documented).
Status: FIXED (pattern; applied in LedgerEngine.cs/bridge)

### SR-042 — D5b deferrals: AC forensics + §38 send path stay seams (D5b)
D5b owns the ledger core (registry, rings, §13/§14/§15, PosState, V66/V68/V93,
AC side TABLE + AC_MgmtRiskDist). Three neighbours stay `partial void` seams by
dependency weight, not by oversight: (a) AC_OnFill/AC_OnClose (MQL5:9357/:9430)
drag the submit/funnel/edge/loss-class/file subsystem (AC_OnSubmitV, AC_Funnel,
AC_AK, AC_EdgeUpdate, BrkOnCloseUpdate, g_acH) — forensics-only, zero ledger
impact, D8's with AC_OnPass/AC_Periodic. (b) RegisterNewPosition (MQL5:25142,
single caller :26365) is the SYNC send-path registration (MetaBuildFeatures,
SetupLiqClass, CandATR, IFVG consume, V74_StampFleet follow-up) — D6's with the
TRUE §38 ExecuteMarketOrder. (c) V66ParseInit (InpIdxHalfV66/news-window parse)
is admission-side — D8's; D5b inits only the burst rings. CORRECTS SR-040's
"D5b implements §38" line: TryFire still records EXEC_FAIL/BLOCKED until D6.
Status: DOCUMENTED (seams declared in LedgerEngine.cs:88-97; zero fills by design)

### SR-044 — partial-void seam twins repaired: PDEF + non-partial DEF is CS0111 (D6)
Three same-name twins meant the tree could not compile (or silently dropped
calls): (1) PassEngine `private void PortfolioPass()` vs RobotShell `partial
void PortfolioPass();` — same signature, CS0111. (2) DetectEngine `private void
DetectAllCandidates(SymCtx)` vs PassEngine's PDEF — same signature, CS0111.
(3) ZoneEngine `partial void SMC15_OnZoneCreated(string,int,...)` vs SMC15Engine
`private void SMC15_OnZoneCreated(string,SMC15_DIR,...)` — DIFFERENT overload,
so no CS0111 but the AddZone hook-4 call compiled away to a silent no-op (the
doctrine classification never ran at zone creation). Repairs: both (1)(2) DEFs
now carry `partial` (bodies untouched); the (3) seam signature was aligned to
SMC15_DIR end-to-end (PDEF + call site cast removed) and the DEF now carries
`partial`. Rule going forward: an implementing declaration must itself carry
`partial` AND match the seam signature exactly, else the compiler either errors
or deletes the call. tools/dup_audit.py is the new multi-file CS0111 gate
(same-name+arity PDEF+non-partial-DEF; the MqlCompat Clamp/Math* overloads are
full-signature-verified REVIEWED_OK, deleted after true repair per SR-037).
Status: FIXED (dup 0, static 0; baseline for D6)

### SR-045 — cTrader §38 send-path platform adaptations (D6)
ExecEngine.cs ports §38 (MQL5:25142-26624) TRUE; the platform boundary sits in
SendMarketSync/V76_AsyncSendSlice/OrderCalcMarginTwin and every deviation below
is call-site-journaled: (1) market SL/TP are pips-only on cTrader (no Absolute
market overload) — absolute plan prices convert via Symbol.PipSize off the live
quote, and tp==0 (DynTargets-off siblings) sends a null TP. (2) Fills stamp
Label=MagicLabel() (magic twin, SR-041) + Comment=report tag (V0/Vn/VA). (3)
OrderSendAsync -> ExecuteMarketOrderAsync + OnAsyncSliceFilled callback;
attribution rides the pending-fill ring + Positions.Opened exactly as in MQL5
(failures journaled, never silent). (4) OrderCalcMargin -> Symbol.
GetEstimatedMargin off normalized units; the price leg is dropped (live-quote
margining) and failures land in _lastMarginError (the GetLastError leg). (5)
SetTypeFillingBySymbol/SetDeviationInPoints + the deviation leg have no target
(account-level filling, no slippage arg) — dropped like the V93 Clamp
(SR-041.8). (6) TradeResult maps to the MQL5 retcode space (DONE/NO_MONEY/
MARKET_CLOSED/INVALID_VOLUME/CONNECTION/INVALID/ERROR); the MARKET_CLOSED leg
feeds the send backoff, while the AT-ban detector legs stay TRUE-ported but
inert (cTrader produces no AT retcodes). (7) Netting detection has no cBot twin
(AccountType lives in cAlgo.API.Internals), so the basket arms from
InpBasketEnableV70 alone and a hedging account is a documented precondition.
(8) V81 identity = the filled Position.Id (the primary always sends sync);
async siblings ride the ring; the netting fallback keeps the 5 s guard. (9)
POSITION_PROFIT/SWAP shims added (GrossProfit/Swap twins — MT5 PROFIT semantic
is price-PnL excl. swap, so PROFIT+SWAP callers stay exact; the 5/6 values
overlap the INTEGER-enum selectors exactly as in MQL5, dispatched by shim).
(10) Fail journals append a " cT:<ErrorCode>" leg (the only record of the
native failure; retry/break behaviour identical). (11) Tooling: Robot API calls
require the `this.` prefix (the checker resolves bare names to tree members
only — verified by probe); nullable (`double?`) locals are invisible to the
checker's ltypes pass, so the TP leg uses an inline ternary at the call site.
CEG/OOD/EE-label stay cold-neutral D8 seams; g_asyncExec=true unconditional
(MQL5:15510). static_check gains ExecuteMarketOrderAsync/GetEstimatedMargin/
ErrorCode allowlist entries (all verified cTrader API).
Status: FIXED (pattern; applied in ExecEngine.cs/send boundary)

CORRECTION (audit SR-046): item (7) above was wrong. `Account.AccountType`
(Hedged/Netted) IS a real cAlgo.API member - RobotShell has consumed it since
D1 and the user's real D2 build compiled it (SR-023). There never was a
"no twin" gap: the D6 basket simply never consumed the `_isNetting` snapshot.
The audit added the MQL5:15180-15189 force-off to the ModuleInitD6 basket arm
(all basket readers go through the `g_basketOnV70` flag, so the single choke
point covers volley + adds + journals). SR-045.7 is SUPERSEDED.

### SR-046 — audit Cycle 1: dead main loop + vanishing event path repaired
Seven current-scope ruptures, all repaired in-tree (no docs-only fixes):
(1) `SymbolPassLoop` was an open seam and `SymPass` had ZERO callers, so no
symbol was ever scanned - the engine was wired but never invoked. The shell's
OnTimer now runs GMT/news refresh + PortfolioPass + the MQL5:15777-15793 scan
loop (SMC15 hook 3 stays inside SymPass; D8 housekeepings will sequence their
own calls). (2) `ChartSymbolFastPass` was open (OnTick = account-refresh
only); now the MQL5:15724 chart leg. (3) The OnTick `!InpMultiSymbol` full-
context branch (MQL5:15704) was missing; added. (4) `UpdateScanPeriod`
(MQL5:15729) was open (pinned 1 Hz); TRUE-ported with TimeSpan re-arm per
SR-004 (real-build verification still pending) + hysteresis-bounded flip
journals. (5) `EE_IsProbing` (MQL5:33108) ported for the scan hook (cold=false
pre-D8). (6) `DecayConsecLossStreak` (MQL5:15840) was a D8-labelled seam but
is in-run paralysis protection - implemented (adds `g_awConsecDecay`,
MQL5:11325). (7) The v4.70 netting force-off was missing (SR-045.7's "no cBot
twin" claim was false - see correction above); added at the basket choke
point. Also retired: the stale D3 `#pragma` suppression in RobotShell (fields
now consumed) and the `dup_audit.py` tracked-files blind spot that hid the D6
CEG_Cell/SYN_AnyLive twins (deleted; canonicals in TradingCore/Session).
Verified false alarms (no change): `SessionEngine:56` int-compare (the twin
struct uses int, not the enum) and the Friday-late entry veto (twinned).
Status: FIXED (gates + syntax-parse + inventory re-verified)

### SR-047 — audit Cycle 2: mathematical verification (tools/math_audit.py)
Transcription-differential + independent-standard harness, all bounds hold:
T1 NormalizeLots bitwise-identical incl. the 1e-9 dust epsilon (15 vectors);
T2 CalcLots bitwise-identical across 6 symbol archetypes + zero/edge guards
(EURUSD 1%/15pip = 0.66 lots verified); T3 OrderCalcProfitLoss == the MT5
OrderCalcProfit terminal formula to 1.1e-16 (FP op-order only - the twin is
algebraically identical: dist/point x tv x point/tsz == dist/tsZ x tv); T4/T5
manual-Wilder ATR/RSI == textbook (full-history seed) to 6e-11/3.4e-9 on the
300-bar M1 window and <=0.21% on the 64-bar M15 window (5% seed-weight bound;
seed influence decays (13/14)^k); T6 RR-gate -0.0001 epsilon cliff documented
both sides; T7 lots->units exact with step-floor dust absorption. Findings
repaired: (1) timer-pass balance staleness - SnapshotAccountState copies the
shell _balance/_equity which refreshed on OnTick only; OnTimer now calls
RefreshAccountSnapshot() (MQL5 refreshes in both paths). Documented
assumptions (negligible impact): RSI returns 50.0 on 14+ identical closes
(terminal-flat behavior unverified); NormalizeDouble halves-away (MT5
half-mode unverified, affects only 8th-digit rounding); M15-ATR <=0.21%
window-seed gap. The harness caught two of its own comparison bugs first
(textbook off-by-one-bar + prev-close wiring) - method self-checks.
Status: FIXED (1 repair; harness green, persisted)

### SR-048 - audit Cycle 3: safety + platform-semantics sweep (CLEAN, 0 defects)
Ownership: every position-mutation path verified magic-gated - sends label
with MagicLabel() (Exec:1317/:1388); registry fills gated (Ledger:1863 pre
:1867, Ledger:1991, Exec:1722 pre :1735); selection scans gated (Exec:902/
918); weekend-flat sweep gated + reverse-iteration (Exec:912-925); no
ModifyPosition surface exists yet (SafeModifySL lives in the unported Manage
seam - nothing to mis-fire). Isolation: zero static shared position state,
per-slot new() everywhere (SR-034 pattern holds), per-symbol ctx array.
Events: Positions.Opened/Closed wired Ledger:465-466, unwired :478-479;
ScanHistoryBridge day-bounded like HistorySelect. Sends: sync error map
(NoMoney/MarketClosed/BadVolume/Disconnected/...) + async overload shape
matches the cached cTrader contract (compilation still NOT VERIFIED).
Pending-fill attribution is a CAP-modulo ring (Ledger:676) - bounded.
Retcode shims DONE=10009/ERROR=10011/POSITION_CLOSED=10096 match the MQL5
comments (:24911-24912); my initial memory of 10026 was WRONG - the source
is the authority, and the shim agrees with it. NON-DEFECT.
Status: CLEAN (no repairs; safety block verified end to end)

### SR-049 - audit Cycle 4: time/news/persistence sweep (CLEAN, 0 defects)
Clock: GMT auto-sentinel (-99) + both branches identical (D3Init:22-25 vs
MQL5:15525-15529); both g_gmtOffset call sites ADD exactly like MQL5:33457/
:25221 (incl. the original's quirky server+offset convention - parity, not
correction, is the mandate); TimeGMT==Server.Time documented (SR-028) with
the non-UTC failure mode stated (live-verification assumption, same class
as compilation NOT VERIFIED). News: NewsBlocked line-exact (inclusive
bounds, per-event block_min, NEWS_STRICT spike proxy); CSV parse twins
header-detect/empty-break/MAX cap; StringToTime covers yyyy.MM.dd HH:mm via
TryParseExact Invariant (no TZ shift, Kind-safe comparisons). PosState:
44-field join order + precisions identical; parse indices identical incl.
the v4.71 f[34]-be2 fix and meta_valid deliberately unrestored; >=35-col
gate both sides; List-pattern StringSplit (the Cycle-1 lesson applied).
Status: CLEAN (no repairs; time/news/persistence verified end to end)

### SR-050 - audit Cycle 5: entry-funnel sweep (CLEAN, 0 defects)
RunPreflight: 13/13 checks + 6b parole (V83 expiry) present in order; check
7 line-exact incl. the 4-band cascade (relief/late/sweep/hiScore), counters,
and funnel report. ValidateCandidate check 7 twins incl. the -0.001
tolerance; SweepBandAdmit/HiScoreBandAdmit char-identical (sweep-exclusion,
nested-band geometry). RRFloorFor/Idx + V68ParseInit exact (List split,
(0.5,10.0) sanity bounds, exact symbol match). Documented original-side
asymmetry faithfully preserved: RR-gate epsilon is NONE in preflight, -0.001
in ValidateCandidate, -0.0001 in BuildTradePlan (MQL5's own numbers, not a
port inconsistency).
Status: CLEAN (no repairs; funnel verified gate by gate)

### SR-051 - audit Cycle 6: loss-circuit sweep (CLEAN, 0 defects)
V66 burst rings: portfolio (==N once-per-chain trip, ring index
(head-N+8)%8, window + no-extension guards, Unix0 sentinel) and
same-symbol (oldest-slot overwrite, in-window count, per-symbol until)
twinned line by line. DecayConsecLossStreak (the Cycle-1 repair)
re-verified exact incl. the sliding-window re-arm. V67DayCapRefresh
twinned incl. the init-pass-vs-rollover counter rule; both call sites
(deal-fold path + exec admission gate, the V67-1 deadlock fix) present
with identical guard contexts.
Status: CLEAN (no repairs; loss circuits verified ring by ring)

### SR-052 - audit Cycle 7: money-guard sweep (CLEAN, 0 defects)
RefreshPortfolioSnapshot twinned end to end (O(1) exposure cache, live-SL
risk vs plan-risk fallback, 15 s fleet-bucket unit dedup, riskInPlayPct).
OrderCalcMarginTwin: GetEstimatedMargin off normalized units, price leg
documented as no-target (live-quote margining), error leg in
_lastMarginError; the 8-try halve-and-renormalize loop twins (0.80
free-margin factor, REJ_MARGIN both exits). Account snapshot parity
re-verified: MQL5 refreshes equity+balance+freeMargin on ALL paths
(:15589/:15714/timer); C# RefreshAccountSnapshot copies all three on all
three shell paths (OnTick x2 + OnTimer via the Cycle-2 fix).
Status: CLEAN (no repairs; money guards verified dollar by dollar)

## FIVE CONSECUTIVE CLEAN CYCLES ACHIEVED (Cycles 3-7)
C1: 11 defects found+repaired (structure/seams). C2: 1 found+repaired
(timer balance staleness) + math harness green. C3: CLEAN (safety/
semantics). C4: CLEAN (time/news/persistence). C5: CLEAN (entry funnel).
C6: CLEAN (loss circuits). C7: CLEAN (money guards). Counter = 5.
Standing unverified items (NOT defects): cTrader compilation (no Spotware
tooling in sandbox), Server.Time==UTC live confirmation (SR-028 documents
the failure mode), terminal-flat RSI + MT5 round-half conventions
(negligible, documented in SR-047). 242 MISSING functions remain D7/D8
scope (Manage/exit ladder, panel, diagnostics) - tracked in
docs/FUNCTION_INVENTORY.csv, none in the verified D6 runtime path.

### SR-053 - user-build compile sweep (17 errors + 13 warnings -> 0 errors)
The user's cTrader build log (2026-12-23) was mapped class-by-class against
this tree; every class was fixed at root cause + swept tree-wide + locked
with static_check regressions (check 4, R1-R6, negative-controlled):
- CS0759 (x2 in log, 6 suspected): ONLY ModuleInitD5b/ModuleDeinitD5b truly
  lacked defining declarations - added (Ledger). The other 4 (D3/D4/D5/D6)
  already had decls in MarketData.cs:81-88 (two per line); a repair attempt
  that duplicated them was SELF-CAUGHT by dup_audit (CS0756) and reverted.
- CS0104 File (x5): qualified System.IO.File (D4State/Ledger/News). The same
  rule then caught 5 more bare Path.* sites a broken manual sweep (basic-
  regex parens) had missed - all qualified System.IO.Path (zero-risk).
- CS0266: res.Error is ErrorCode? -> `?? ErrorCode.TechnicalError` (Exec:1330;
  null = unknown failure, same leg the async journal already defaults to).
- CS0029: `SymCtx B = FindCtxBySymbol(...)` (returns int) -> index + bounds
  guard + null (Indicator:193; the existing B==null guard now works as drawn).
- CS0165 zq/zo: `= null` init (Score; uses are haveQ/haveO-gated, null never
  reads; GetZoneById/GetZone assign out on all paths regardless).
- CS1503: (ENUM_SWEEP_CLASS) cast at SweepClassToString(outp.cls) (SweepIntel;
  value domain proven 0..3 at the three assignment sites above).
- CS0019 enum/int: (int) casts at Detect:609 + IFVG:1056/1057/1110/1170 (the
  last two were hidden from the first sweep by an over-broad ENUM_ exclusion -
  redone without it). IFVG:512 + the b.htfBias sites turned out to be
  RegimeBox.htfBias which is INT (Structs:126) - casts kept as defensive
  no-ops for uniformity with the (int)S.htfBias house pattern.
- CS0111/CS0121 (SYN_AnyLive/CEG_Cell dups): ABSENT here - single defs
  (Session:111/TradingCore:193, dup_audit 0). They exist only in the user's
  local file, which visibly contains the code TWICE (every error doubled at
  shifted line numbers = double-paste or two amalgams concatenated, one of
  them pre-audit). The fresh single-copy file below resolves them.
- CS0414 (x13 warnings): LEFT AS-IS - all are g_/counter parity fields whose
  readers live in D7/D8 (Manage/panel/diagnostics); warnings don't block the
  build and touching them would churn the audit baseline for zero benefit.
NOT in the user's log but fixed anyway (newer code than their file): the
Path sites, IFVG:1110/1170. Process scars (honest): (1) never parallel-edit
one file (two edits were lost to a last-writer-wins race, caught by gates);
(2) never end-anchor pairing regexes (missed same-line decls); (3) never
blanket-exclude ENUM_ lines from enum/int sweeps. Workspace note: this
session resumed on a fresh clone; mql5_reference/*.mq5 was never committed
(by design) and did not survive the snapshot - MQL5-diff auditing needs it
re-supplied; compilation work is unaffected. Status: FIXED + VERIFIED
(static 0 / dup 0 / math holds / parse 0 ERROR x39 / rules negative-controlled)

### SR-054 - user-build CS0019 sweep #2 (4 errors) + CS0414 disposition (13 warnings)
The 2026-12-23 user build (single-copy file, line numbers match the Drive
COMPILEFIX_CURRENT amalgam byte-for-byte, MD5 7115ff76...) reported 4x CS0019
at amalgam :17639/:17640/:19264 - sites SR-053's R6 missed (same scar as
SR-053: R6 watched only .htfBias/.structState and blanket-excluded ENUM_ lines):
- S.regime is INT-stored ENUM_REGIME (Structs:841; assignments (int)-cast at
  MarketData:652/RegimeMtf:124-127; switch cast at Score:139). Bare
  `S.regime ==/!= ENUM_REGIME.*` (Score:657, TradingCore:385) -> (int) casts,
  the house idiom (Quality:414, Score:441).
- S.structState is ENUM_STRUCT_DIR-typed; `(cond ? (int)STRUCT_BULL : (int)STRUCT_BEAR)`
  RHS is int -> cast LHS `(int)S.structState` (cf. twin at Score:206).
Tree-wide sweep (field-type map from Structs.Generated + all 335 ==/!= ENUM
sites + reversed compares (0) + switch labels): the 3 sites above are the ONLY
int/enum mismatches; every other `(int)ENUM_*` compare targets a genuinely
int-typed field (SweepTrack.state/cls, RegimeBox.htfBias, ...). No blind casts;
no behavior change (casts are value-preserving: REGIME_TRENDING=0,
REGIME_EXPANSION=2, STRUCT_BULL=1, STRUCT_BEAR=-1 - Enums.Generated:167/411).
static_check R6b/R6c added + negative-controlled (mutated copy flags all sites
incl. the Score:206 twin; fixed tree = 0).
CS0414 x13: 3 wired with evident in-tree increment+read (g_ifvg5VetoQBreak at
the IFVG quality-break exit + DeinitReport; g_ifvg5FeedBad read in DeinitReport;
g_vpPreviewTotal delta-gated increment in VP_OnSubBarPreview + VP_Deinit report,
value-identical to the old engine sum by construction - FoldFormingPreview's
early returns do not count). 2 removed as genuinely dead: SMC15_blocks (never
assigned; v3.16 gate never vetoes), g_posStateHistSL (structurally always 0 on
cTrader, SR-041). 8 kept as D7/D8 parity state, read as teardown telemetry
(ModuleDeinitD4: brkHourBlockN/brkHourLearnN/brkStallN/brkBreakSusp/
awRiskBlow/awRiskBlowMax + SMC15_lastGate*; ModuleDeinitD6: g_v500PlebDegr/
g_v500PlebLogT) - writers are the unported D7 Manage ladder / D8 governor+panel,
so values are true-to-field (0) until those ports land; NOT a claimed feature.
Full disposition + integrity: docs/COMPILE_FIX_2026-12-23.md. Status: FIXED
(static 0 / dup 0 / math holds / tree-sitter parse 0 ERROR x39 / R6b-R6c
negative-controlled); cTrader compilation still NOT VERIFIED (no Spotware
tooling in sandbox - real build evidence is the user's next cTrader compile).

### SR-055 - user RUNTIME crashes: OnStart NRE + per-tick OverflowException (no signal ever fired)
Two independent root causes, both proven against the user's 2026-12-23 Pepperstone
XAUUSD run of the SR-054 file (compiled clean, then crashed):
1. OnStart NullReferenceException immediately after the V88 banner, before
   `ELS3 INIT COMPLETE`: ModuleInitD6 called `V66ParseInit_IdxNews()` BEFORE
   allocating `g_idxHalfV66`/`g_nwStartV66`/`g_nwEndV66`. The default specs
   (InpIdxHalfV66="US30", InpNewsWinV66="15:28-16:05") make the parse WRITE those
   arrays -> NRE on null. Because the exception aborted OnStart, `Timer.Start(1)`
   never armed: OnTimer never ran all session; every log line came from
   OnTick -> ChartSymbolFastPass -> SymPass. Fix: the parse call moved to after
   the D6 allocation block (ExecEngine.cs). Same-class audit of the other init
   drops: D2 allocs-then-build (runtime-proven: universe printed), D3 scalars
   only, D4 allocs before AC/IFVG/VP/V68/SMC15/telemetry calls (runtime-proven),
   D5 TradingCore allocs then ledger (runtime-proven: LEDGER INIT printed).
2. OnTick OverflowException on essentially every pass, AFTER the detection
   lines: BarPassEngine.ProcessClosedBar's IFVG viz signature
   `isig = isig * 33 + ...` overflows ulong once ifvgCount reaches ~13
   (33^12 > (2^64-1)/33). cTrader compiles cBots with CHECKED arithmetic, so the
   multiply throws - mid-BackfillHistory replay, every pass. Consequences match
   the log exactly: warmupDone never set -> DetectAllCandidates (warmup-gated)
   never ran -> zero candidates/trades; the replay re-emits identical BOS lines
   each minute. Fix: `unchecked {}` around the accumulation (exact MQL5 ulong
   wrap semantics; the value is only a change-detection signature).
Same-defect-class sweep (all double->int/long casts + integer accumulators,
tree-wide): FIXED MqlString.ToLong with a saturating double->long (bare
`(long)(double)` on the %d/%u path threw under checked for NaN/+/-Inf; now
NaN->0, clamp to long range - identical for all finite in-range inputs) and
NaN guards at the two score->band Clamp casts (CtxStatsEngine qBand,
ExecEngine ctx_q_band; Clamp propagates NaN because both comparisons are
false, and the checked (int) cast then throws; band 0 = fail-safe cold cell,
zero change for finite scores). Verified SAFE, left untouched: IndicatorEngine
percentiles (cnt>=LOOKBACK/2 guards before any division), SpreadEngine pct
(ring-count gate, value 0..100 by construction), VP FoldRange indices (Setup
guarantees rowH>0 via tickSize fallback + mult>=1, and VP_OnPassImpl always
Setup-creates the engine before folding), FinalizeStops floor-log casts
(pt>0 guard at fn top; finite ratios), LedgerEngine day-R cast (rBase>0 guard;
real-money bounds), IFVG expBars cast (IFVG_Clamp-bounded), V501 p90 index fns
(n>=min-N guards), Clamp on +/-Inf (returns the bound - only NaN slips),
ACDetectEngine hash (already unchecked - the house precedent). static_check
R7 added: flags sig/hash/checksum/fnv self-multiply accumulation outside an
unchecked{} - negative-controlled (stripping the BarPassEngine wrap flags the
exact line; fixed tree = 0).
Telemetry `FileOpen failed ... being used by another process` (WARN, non-fatal):
a crashed-OnStart instance never reaches ModuleDeinitD4's handle close, so the
lock persists for the cTrader session; it clears once OnStart completes.
Full disposition + integrity: docs/RUNTIME_FIX_2026-12-23.md. Status: FIXED
(static 0 / dup 0 / math holds / tree-sitter parse 0 ERROR x39 / R7
negative-controlled; amalgam diff vs SR-054 file = 7 hunks at the 4 fix sites
only); cTrader runtime re-test NOT VERIFIED (user rebuild + restart required -
expect `ELS3 INIT COMPLETE`, timer passes, then candidate/preflight logs).
### SR-056 - v5.03 adoption: user build (Drive 12Ky7..., main:8311780) ported into tree
The user supplied EliteLiquidityScalperProV3_v5.03.cs (1,437,249 B, CRLF, no
trailing newline) via main-branch upload; Drive connector returns file bytes
only as chat text, so bytes were taken with `git show origin/main:path`
after the user uploaded there. CR-stripped diff vs the 76b6e03 amalgam: 31
code hunks / 202 changed lines, all additive over our tree - every 76b6e03
compile-fix marker present with identical counts (ModuleInitD5b x3,
System.IO.File x5, ?? TechnicalError x1, zq=null, (int)S.htfBias x11), so
v5.03 is a strict descendant and nothing regressed. Content: (a) v5.02 [CG]
Connection Governor - RefreshAccountSnapshot becomes the single writer for
_connected/_accountReady (v5.01 shipped a dead writer: conn=0 forever ->
REJ_BROKER on every setup -> 0 orders), plus ConnFault/ConnHealed adaptive
hold ladder (15/30/60/120/300 s) on real Disconnected retcodes, gate
self-test banner, broker_ok hold wiring (RobotShell/Exec/TradingCore/
MarketData); (b) SR-055 checked-arithmetic runtime fixes from the 2026-12-23
user runtime (cTrader compiles CHECKED): SaturateToLong for the %d/%u
formatter + unchecked ulong cast (MqlCompat), unchecked IFVG signature
multiply - overflowed at ifvgCount~13, aborting every pass mid-backfill
(BarPassEngine), NaN->band-0 guards on both qBand sites (CtxStats/Exec),
V66ParseInit_IdxNews moved AFTER the g_idxHalfV66/g_nw* allocations - was an
OnStart NRE aborting before INIT COMPLETE (Exec); (c) SR-054 warning cleanup:
BREAKOUT/SMC15/PLEB/IFVG teardown-telemetry reads, g_posStateHistSL +
SMC15_blocks field removals (zero code refs remain - only the removal
comments), (int) casts on two S.regime-vs-ENUM_REGIME sites (Score/
TradingCore), g_vpPreviewTotal delta-gated counter replacing the per-engine
previews sum (VPEngine). Port method: tools/port_v503.py applied the 31
hunks mechanically (amalgam indent stripped, old-block required EXACTLY ONCE
per file - two transcription misses were caught by its own guards and fixed
before any write), then tools/amalgamate.py rebuilt. Proof of fidelity: the
fresh amalgam is CR-stripped IDENTICAL to the user's v5.03 bytes except the
trailing newline (kept: repo LF convention + builder always terminates the
file; cTrader/paste agnostic) - diff shows only `\ No newline`. All new
identifiers match v5.03 occurrence counts exactly. Status: ADOPTED +
VERIFIED (static 0 / dup 0 / math ALL HOLD / parse 0 ERROR x39).
