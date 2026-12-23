# RUNTIME FIX REPORT — 2026-12-23 (SR-055)

**Symptom (user run, SR-054 file `EliteLiquidityScalperProV3_COMPILEFIX2.cBot.cs`,
Pepperstone XAUUSD m1, HEDGING):** the cBot compiled and started, printed the V88
walk-forward banner, then `Crashed in OnStart with NullReferenceException` — and
`Crashed in OnTick with OverflowException` on essentially every minute thereafter.
Rich detection logging ran (BOS/CHoCH/sweeps/FVG/OB/IFVG parents, SMC15 zones) but
**no candidate ever fired and no trade was ever attempted**. The identical
`BOS DOWN through 4443.96` line repeated every minute.

Two independent root causes — both must be fixed for the bot to trade. This report
proves each from the code + the log ordering, lists every same-class site audited,
and states plainly what remains NOT VERIFIED.

---

## Root cause 1 — OnStart NullReferenceException (init-order defect, D6)

`ModuleInitD6()` (`Engines/ExecEngine.cs`) called `V66ParseInit_IdxNews()` as its
third statement — **before** allocating the arrays that function writes:

| Array written by the parse | Allocated later in ModuleInitD6 |
|---|---|
| `g_idxHalfV66[i] = true` | `g_idxHalfV66 = new bool[mx]` |
| `g_nwStartV66[g_nwNv66] = ...` | `g_nwStartV66 = new int[4]` |
| `g_nwEndV66[g_nwNv66] = ...` | `g_nwEndV66 = new int[4]` |

With the default parameters (`InpIdxHalfV66="US30"`,
`InpNewsWinV66="15:28-16:05"`, news windows enabled) the parse necessarily
dereferences null on the first matching symbol/window → NRE. The exception aborted
`OnStart` right after the V88 banner (last line in the log). Critical knock-on:
`Timer.Start(1)` sits **after** `ModuleInit()` in `OnStart`, so it never armed —
**OnTimer never ran during the whole session**. Every detection line in the log
came from `OnTick → ChartSymbolFastPass → SymPass`, and the D6 allocation block
(eeK/eeC caches, slip rings, basket state…) never executed.

**Fix:** moved the single `V66ParseInit_IdxNews();` call to immediately after the
D6 allocation block (`g_acLatEwma = new double[mx];`). No other statement moved;
the parse's own DiagLog lines are the only output ordering affected (the
allocations log nothing).

**Same-class audit (init order, all drops):** D2 allocates ctx/arrays before
`BuildUniverse()` (runtime-proven — universe table printed). D3 sets scalars only.
D4 allocates every array before calling `AC_ModuleInit / IFVG_ModuleInit /
VP_ModuleInit / VP_Init / V68ParseInit / SMC15_Init / TelemetryOpen`
(runtime-proven — VP armed, SMC15 preflight OK, telemetry attempted, ledger init
printed). D5 allocates TradingCore tables before `ModuleInitD5b` (runtime-proven).
D6 was the only inverted site.

## Root cause 2 — OnTick OverflowException every pass (checked ulong hash, D3b)

`ProcessClosedBar()` (`Engines/BarPassEngine.cs`) maintains the IFVG viz
change-signature:

```csharp
ulong isig = (ulong)S.ifvgCount;
for (int q = 0; q < S.ifvgCount; q++)
    isig = isig * 33 + (ulong)S.ifvgs[q].id * 7 + ...;
```

cTrader compiles cBots with **checked arithmetic**. `isig * 33` overflows `ulong`
once the accumulator exceeds `(2^64−1)/33 ≈ 5.6e17` — reached at **ifvgCount ≈ 13**
(33¹² ≈ 8.5e17 already exceeds the bound; the user's log shows `parent#19` at the
very first crash minute). In MQL5 the same multiply wraps silently; in checked C#
it throws `OverflowException: Arithmetic operation resulted in an overflow`.

Why the log looks the way it does — the throw lands **mid-`BackfillHistory`
replay**, inside `ProcessClosedBar`, after that bar's `IFVG_Update` parent line
prints but before the pass can finish:

1. `SymPass` sees `warmupDone == false` → calls `BackfillHistory`, which replays
   closed bars through `ProcessClosedBar`.
2. On the bar where live IFVG count reaches ~13, the viz signature throws →
   `OnTick` aborts → cTrader logs the crash.
3. `warmupDone` is never set → `DetectAllCandidates` (gated on `warmupDone` in
   `SymPass`) **never runs** → zero candidates → zero preflight logs → zero trades.
4. Next pass replays from the same un-warmed state → the same detection lines
   (including the repeated identical BOS line) print again, then the same crash.

This explains every element of the user's log: detection lines before each crash,
crash every minute from 00:01, no trade-related output at all.

**Fix:** wrapped the accumulation in `unchecked { ... }` — the exact MQL5 wrap
semantics. The value is only a change-detection signature (`isig != g_ifvgVizSig`
sets a redraw flag); wrapping changes no strategy state. Precedent already in tree:
`ACDetectEngine.cs:757` hashes under `unchecked(...)` for the same reason.

## Same-defect-class sweep (tree-wide, all `(int)`/`(long)` casts of computed doubles + integer accumulators)

Checked-arithmetic hazards were audited at every cast site reachable from the
per-tick/per-bar runtime paths. Dispositions:

**Fixed (reachable failure modes eliminated; zero change for all finite in-range inputs):**

| Site | Hazard | Fix |
|---|---|---|
| `MqlCompat.cs` `MqlString.ToLong` | bare `(long)(double)a` on the `%d/%u` format path throws under checked for NaN/±Inf/huge | saturating conversion (`SaturateToLong`: NaN→0, clamp to long range); `ulong→long` via `unchecked` |
| `CtxStatsEngine.cs` qBand | `Clamp(NaN,…)` returns NaN (both comparisons false) → checked `(int)` cast throws | `double.IsNaN(qScore) ? 0 : …` (band 0 = fail-safe cold cell) |
| `ExecEngine.cs` ctx_q_band | same NaN-score path at position registration | same guard |

**Audited and verified SAFE (left untouched):**

| Site | Why safe |
|---|---|
| `IndicatorEngine.cs` atrPct/bbwPct `(int)MathRound(100.0*below/cnt)` | `cnt >= LOOKBACK/2` guard precedes division (H4 variant uses a constant denominator); values ∈ [0,100] |
| `SpreadEngine.cs:119` pct cast | gated on `spreadRingCount >= SPREAD_RANK_MIN`; percentile is 0..100 by construction |
| `VPEngine.cs` FoldRange row indices | `Setup` guarantees `rowH > 0` (tickSize fallback 0.0001, mult ≥ 1) and `VP_OnPassImpl` always Setup-creates the engine before folding; ratios are session-bounded |
| `TradingCoreEngine.cs` FinalizeStops floor-log casts | `pt <= 0` early-return at fn top; finite spread/price ratios |
| `LedgerEngine.cs` day-R cast `(int)MathRound(rTrue*100)` | `rBaseV89 > 0` guard; real-money bounds keep \|rTrue\| ≪ 2×10⁷ |
| `IFVGEngine.cs` expBars cast | wrapped in `IFVG_Clamp(...)` (finite bounds, constant-table inputs) |
| `ExecEngine.cs` V501 p90 index casts | `n >= min-N` guards → index ∈ [0, n−1] |
| `CtxStats/Exec` rrBand casts | `c.rr > 0` guard sends NaN to −1; +Inf → `Clamp` returns the bound 3 |
| `MqlMath.Clamp` on ±Inf generally | comparisons route Inf to the bound; only NaN slips through (guarded at the two cast sites above) |
| `ACDetectEngine.cs:757` event hash | already `unchecked(...)` |
| bitmap/signature `double sig` sites (IFVG/VP) | floating point — no integer overflow possible |

**Regression guard:** `tools/static_check.py` rule **R7** flags any
sig/hash/checksum/fnv self-multiply accumulation outside an `unchecked{}`.
Negative-controlled: stripping the BarPassEngine wrap in a throwaway copy flags
the exact `isig` line (exit 1); the fixed tree reports 0.

## Non-fatal observation — telemetry file lock

`TELEMETRY FileOpen failed … being used by another process` (WARN only): a
crashed-OnStart instance never reaches teardown, so the telemetry handle opened
in D4 stays held for the cTrader session and the next start cannot open it. With
root cause 1 fixed, clean stops close the handle (`ModuleDeinitD4`) and the
warning should disappear. No code change made for this.

## Verification performed (this sandbox)

- `tools/amalgamate.py` — 38 files → new amalgam (below).
- `tools/static_check.py` — **0 issues** (incl. R7); R7 negative control **PASS**.
- `tools/dup_audit.py` — **0 issues**. `tools/math_audit.py` — **ALL BOUNDS HOLD**.
- Tree-sitter C# parse — **0 ERROR nodes across 39 files** (syntax only; this is
  NOT a compiler build).
- Amalgam diff vs the SR-054 file — **7 hunks, at the 4 fix sites only**
  (ExecEngine init ×2, BarPassEngine viz, CtxStats bands, ExecEngine ctx band,
  MqlCompat ToLong ×2). No other behavior touched; no thresholds/params changed.

## NOT VERIFIED — requires the user's cTrader

There is no Spotware/.NET cTrader toolchain in this sandbox, so the following are
**honestly NOT VERIFIED** until the user rebuilds and restarts in cTrader Automate:

- That the fixed file compiles clean in cTrader (expected: same clean build as
  SR-054 — the edits are type-preserving; tree-sitter parse is supporting
  evidence only).
- That `ELS3 INIT COMPLETE` now prints, the 1 s timer arms, warmup completes,
  and the first candidate/preflight/order logs appear.
- Broker-specific execution correctness (volume/price/margin on Pepperstone).

**Expected healthy log after restart:** `… V88 P4 WALK-FORWARD HOUR BOOK armed`
→ `v4.66 index satellite …` / `v4.66 news window …` DiagLines (the parse now
runs) → basket/volley arm lines → `ELS3 v4.92 SYNTHETIC: …` → `ELS3 INIT
COMPLETE` → per-second timer passes; on the first minutes, backfill completes
silently and candidate detection begins (look for `VALID SETUP DETECTED` /
preflight / execution lines at INFO verbosity, and `Crashed in OnTick/OnStart`
should be absent).

## Delivery integrity

- File: `EliteLiquidityScalperProV3_RUNTIMEFIX1.cBot.cs` (cTrader single-file build)
- Size: 1,407,974 bytes · Lines: 24,228
- SHA-256: `8589285fcace00baa07f6c856bc2aafe1dbb27728e47a8e03c64d604adba6ee1`
- MD5: `022c1e7742e6788592920a773031de81`
- Modular source of truth: `ctrader/EliteLiquidityScalper/` (38 files); this file
  is generated by `tools/amalgamate.py` — edit modular files only.
- Superseded runtime-crash file: Drive `EliteLiquidityScalperProV3_COMPILEFIX2.cBot.cs`
  (SR-054 — compiles, but crashes at runtime for the reasons above; do not run).
- Original MQL5 (`EliteLiquidityScalper_Pro_v3_MultiSymbol_v501.mq5`) untouched.
