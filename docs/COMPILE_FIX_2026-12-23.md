# EliteLiquidityScalper Pro v3 — Compile-Fix Report (2026-12-23, SR-054)

## 0. Source verification (Phase A)

| Item | Evidence |
|---|---|
| cTrader source (authoritative) | `EliteLiquidityScalperProV3_COMPILEFIX_CURRENT.cBot.cs` in Google Drive (1,401,899 bytes, MD5 `7115ff76c398f3ab26f2501c79e29f5d`) — **byte-identical** (same MD5) to `ctrader/EliteLiquidityScalperProV3.cBot.cs` on GitHub branch `arena/f07fda91-eliteliquidityscalper-pro-v3-m` (head `76b6e03`). The user's stated GitHub `main` contains only a README; the modular source of truth lives on that Arena branch and was extracted here (without switching branches) as the working tree. |
| MQL5 reference | `EliteLiquidityScalper_Pro_v3_MultiSymbol_v501.mq5` in Google Drive (1,762,446 bytes, MD5 `60de5640743fa6f1b6ed10b1566ff7ee`). Present and fullText-searchable; **not** committed to this public repo (per `.gitignore`: client IP). Field-name presence for all 13 CS0414 fields was confirmed against it by Drive fullText oracle (nonsense-token control `g_ZZZNoSuchToken98765` → 0 matches; probed fields → match). Line-level MQL5 diffing of the unported D7/D8 modules remains **NOT VERIFIED** in this session. |
| Working method | Surgical edits in the multi-file source (`ctrader/EliteLiquidityScalper/`), then regeneration of the single-file cBot with `tools/amalgamate.py`. No fix was applied to the amalgam by hand. |

## 1. Compiler errors reported (4 diagnostics, 3 sites) — FIXED

| # | Diagnostic | User line | Root cause | Correction (modular source) |
|---|---|---|---|---|
| 1 | CS0019 `int == ENUM_REGIME` (col 52) | 17639 | `SymCtx.regime` is **int-stored** `ENUM_REGIME` (`Structs.Generated.cs:841`, comment `// ENUM_REGIME, hysteresis-confirmed`; assignments are `(int)`-cast at `MarketData.cs:652`, `RegimeMtfEngine.cs:124-127`; the switch at `ScoreEngine.cs:139` casts `(ENUM_REGIME)S.regime`). The site compared it to a bare enum member. | `ScoreEngine.cs` (amalgam ex-17639): `S.regime == (int)ENUM_REGIME.REGIME_TRENDING` — the house idiom used at `QualityEngine.cs:414` and `ScoreEngine.cs:441`. |
| 2 | CS0019 `ENUM_STRUCT_DIR == int` (col 33) | 17640 | `SymCtx.structState` is **typed** `ENUM_STRUCT_DIR` (`Structs.Generated.cs:769`); the RHS ternary `(cond ? (int)STRUCT_BULL : (int)STRUCT_BEAR)` is `int`. | Same site: `(int)S.structState == (c.dir > 0 ? (int)ENUM_STRUCT_DIR.STRUCT_BULL : (int)ENUM_STRUCT_DIR.STRUCT_BEAR)` — matches the established twin at `ScoreEngine.cs:206`. |
| 3+4 | CS0019 `int != ENUM_REGIME` (cols 35, 78) | 19264 | Same int-stored `regime` as #1, both comparisons. | `TradingCoreEngine.cs` (amalgam ex-19264): `S.regime != (int)ENUM_REGIME.REGIME_TRENDING && S.regime != (int)ENUM_REGIME.REGIME_EXPANSION`. |

**Why SR-053 missed these:** its static-check rule R6 only watched `.htfBias`/`.structState` paths and blanket-excluded any line containing `ENUM_` — the same scar SR-053 itself recorded. R6 is now hardened (see §4).

**Tree-wide sweep (not just the reported lines):** a field-type map was built from `Structs.Generated.cs` (every `public <type> <field>`), then all 335 `==`/`!= ENUM_*` sites, all reversed `ENUM_* == lhs` sites (0 found), all `(int)ENUM_*` compares, ternary-`(int)` RHS patterns, and all `switch` governing expressions were classified. Result: the 3 sites above are the **only** int/enum mismatches in the tree. Every other `(int)ENUM_*` comparison targets a genuinely `int`-typed field (`SweepTrack.state`, `SweepClassRt.cls`, `RegimeBox.htfBias`, …) and is correct; every other bare-enum comparison targets a correctly typed enum field. No other CS0019-class defect was found.

## 2. Warnings reported (13 × CS0414) — disposition per field

CS0414 = private field assigned but its value never used. Investigation per field (assignments/reads traced tree-wide; MQL5 existence confirmed via Drive oracle):

| Field | Evidence in tree | Disposition |
|---|---|---|
| `g_ifvg5VetoQBreak` | Never incremented/read. Its field comment (“live quality break abandon”) matches the IFVG quality-break exit site exactly; all 9 sibling veto counters increment at their sites and are read in `IFVG_DeinitReport`. | **Wired:** `g_ifvg5VetoQBreak++` at the quality-break site (`IFVGEngine.cs:1620`, alongside the existing `g_ifvg5ExcExit++`); read in `IFVG_DeinitReport` (`qBreakVeto=%d`). Counter-only; exit decision unchanged. |
| `g_ifvg5FeedBad` | Assigned `=1` at its evident site (`IFVGEngine.cs:517`, RegimeBox sync when feed is BROKEN/SYNTH); never read. | **Wired (read):** included in `IFVG_DeinitReport` (`feedBad=%d`). |
| `g_vpPreviewTotal` | Reset-only. Sole `FoldFormingPreview` caller is `VP_OnSubBarPreview`; sibling `g_vpFoldsTotal` increments at its fold site and the VP deinit report summed per-engine `previews`. | **Wired:** delta-gated increment in `VP_OnSubBarPreview` + report value in `VP_Deinit`. The delta gate matters: `FoldFormingPreview` early-returns (vol ≤ 0 / no committed session) **without** counting, so a blind `++` would diverge from the old engine-sum by exactly those no-op calls. With delta-gating the reported `previews=` value is identical to the old sum by construction. |
| `SMC15_blocks` | Declared, **never assigned anywhere** (initializer only — the only ref in the tree). The v3.16 SMC15 gate *never vetoes* (`allowed` is always true; former hard blocks are bounded score penalties — `SMC15_GateEntry` header). | **Removed** (declaration only; zero other references verified). No increment site exists without fabricating semantics for a veto that cannot happen. |
| `g_posStateHistSL` | Own comment: “always 0 on cTrader (rung 2 unavailable, SR-041)” — structurally constant zero (MT5-history rung has no cTrader equivalent). | **Removed** (declaration + its one reset token). Platform difference, documented; re-add if a cTrader history rung ever lands. |
| `g_brkHourBlockN`, `g_brkHourLearnN`, `g_brkStallN`, `g_brkBreakSusp`, `g_awRiskBlow`, `g_awRiskBlowMax` | Reset-only in the ported code. Writers live in unported modules: stall-scratch & risk-blow close accounting are D7 Manage-ladder functions; hour-book telemetry readers are D8 panel/diagnostics (the *live* hour counters `g_awHbHard/Soft/Learn` already increment in `ExecEngine`). | **Kept as parity state, read as teardown telemetry** in `ModuleDeinitD4` (“ELS3 BREAKOUT counters (D7/D8 writers pending): …”). Values are true-to-field (0 until D7/D8 land) — this connects the telemetry without inventing increments or claiming the features work. |
| `g_v500PlebDegr`, `g_v500PlebLogT` | “D8 owns the charge” (`ExecEngine.cs:164` state-block comment): writer + governor logic are in the unported D8 PLEB module. | **Kept, read as teardown telemetry** in `ModuleDeinitD6`. Same honest-0 caveat as above. |

Also read in the D4 teardown line: `SMC15_lastGate/Sym/Time` (real assigned panel-state awaiting the D8 panel port) — same write-only class, cleared as a side effect.

No trading logic, threshold, or risk parameter was changed by any CS0414 disposition: increments are counters at pre-existing decision sites (decision expressions untouched), reads are diagnostic-only, removals were of fields with zero functional effect.

## 3. Mathematical verification of the fixes

The fixes introduce **no arithmetic change** — casts are value-preserving and counters are diagnostic-only. Independent spot-check against the generated enum definitions (`Enums.Generated.cs:167-172, 411-418`):

- `ENUM_REGIME`: `REGIME_TRENDING=0, REGIME_RANGING=1, REGIME_EXPANSION=2, REGIME_CONTRACTION=3, REGIME_TRANSITION=4`. `S.regime` is written only with `(int)` casts of these members (`MarketData.cs:652`, `RegimeMtfEngine.cs:124-127` argmax), so `S.regime == (int)REGIME_TRENDING` ⇔ regime is TRENDING (0), and `!= (int)REGIME_EXPANSION` ⇔ not 2. Matches the MQL5 semantics (MQL5 enums compare as ints natively).
- `ENUM_STRUCT_DIR`: `STRUCT_BEAR=-1, STRUCT_NEUTRAL=0, STRUCT_BULL=1`. `(int)S.structState == (dir>0 ? 1 : -1)` ⇔ structure aligned with trade direction — identical predicate to the uncast enum form already used at `ACDetectEngine.cs:859`.
- VP report equivalence: `g_vpPreviewTotal` ≡ Σ engine `previews` (delta-gated at the sole call site; both reset together in `VP_ModuleInit` / engine recreation). The deinit report prints the same number as before.
- Existing financial-math harness re-run unchanged: `tools/math_audit.py` — ALL BOUNDS HOLD (NormalizeLots/CalcLots bitwise, OCPL 1.1e-16, Wilder bounds). No sizing/risk code was touched.

## 4. Tests actually executed

| Test | Result |
|---|---|
| `python3 tools/amalgamate.py` | PASS — 38 files → single-file cBot regenerated (24,190 amalgam lines reported by the tool; 24,189 lines / 1,405,373 bytes on disk). |
| `python3 tools/static_check.py` (member-resolution + SR-053/SR-054 regression rules) | PASS — `--- 0 issue(s) ---` |
| `python3 tools/dup_audit.py` | PASS — `--- 0 issue(s) ---` |
| `python3 tools/math_audit.py` | PASS — `MATH AUDIT: ALL BOUNDS HOLD` |
| static_check R6b/R6c negative control: mutated copy with the 3 original sites reverted (plus the `ScoreEngine:206` twin) | PASS — checker flags all mutated sites (exit 1); fixed tree = 0. Proves the regression rules actually bite where SR-053's R6 did not. |
| Tree-wide enum/int sweep (field-type map × 335 comparison sites + reversed compares + switch labels) | PASS — exactly the 3 reported sites were mismatched; no others found. |
| tree-sitter C# parse (39 files, PyPI `tree-sitter-c-sharp`) | PASS — 0 ERROR nodes. **Syntax only — not a type-check.** |
| Amalgam diff vs. previous Drive CURRENT file | Surgical: only the SR-054 hunks (81 diff lines). |

## 5. Honest status / NOT VERIFIED

- **cTrader compilation: NOT VERIFIED.** This sandbox has no Spotware/.NET cTrader Automate tooling, and generic-host internet restrictions prevent fetching the SDK. A tree-sitter parse is not a build and is not represented as one. The next real evidence is the user's own cTrader build of the delivered file. (The 4 CS0019s are nonetheless certainly fixed: they are pure type errors at the cast level, verified by declaration tracing + the sweep + negative-controlled rules.)
- **D7/D8 parity: PARTIAL / NOT VERIFIED (unchanged scope boundary from SR-053 / FINAL_AUDIT_REPORT).** The Manage/exit ladder, V500 PLEB governor charge, AWARE risk-blow close accounting, stall scratch, and panel/diagnostics remain unported (242 MISSING functions per `docs/FUNCTION_INVENTORY.csv`). The 8 kept CS0414 fields are parity state for those ports with teardown reads only — they do **not** make those features work, and this report does not claim otherwise.
- **Additional write-only candidates** found by a crude static scan beyond the 13 reported (e.g. `g_lastEventStr/Sym/Time`, `g_opModeWhy/Stamp`, `g_lastTradeTime`, `g_v76BurstUsMax`, `_freeMargin`): likely additional CS0414-class warnings on a real build and/or D8 panel state. **Not verified** (no compiler here); left untouched in this surgical fix and recorded here so they are not rediscovered as surprises. Recommend triaging them with the D7/D8 port.
- **MQL5 line-level parity for the 3 wired increments** (`g_ifvg5VetoQBreak++`, VP delta-gate): inferred from conclusive in-tree evidence (field comments + sibling-counter pattern + sole call site), and MQL5 field existence confirmed by Drive oracle — but the exact MQL5 statements were not diffed line-by-line in this session. Counters are diagnostic-only either way; no entry/exit decision depends on them.

## 6. Delivery integrity

- Deliverable: `ctrader/EliteLiquidityScalperProV3.cBot.cs` (complete single-file cBot; multi-file source of truth in `ctrader/EliteLiquidityScalper/`, regenerate with `python3 tools/amalgamate.py` — do not hand-edit the amalgam).
- Size: **1,405,373 bytes**, 24,189 lines.
- SHA-256: `ef5423646374334e689196547f739378d1f37c11361dafa0ef1f99b115fecb83`
- MD5: `162cf9ce241199cb5d738782608b18c9`
- Previous (Drive CURRENT / pre-fix) MD5 for reference: `7115ff76c398f3ab26f2501c79e29f5d`.
- Supporting files changed: `ctrader/EliteLiquidityScalper/Engines/{ScoreEngine,TradingCoreEngine,IFVGEngine,VPEngine,SMC15Engine,LedgerEngine,D4State,ExecEngine}.cs`, `tools/static_check.py` (R6b/R6c), `docs/STATIC_REVIEW_NOTES.md` (SR-054), this report.
- The original MQL5 source was not modified or committed (Drive-only, per `.gitignore`).
- **Release assessment for this fix scope: PASS for the 4 CS0019 errors; PARTIAL overall** — D7/D8 functionality and a real cTrader build remain outstanding as above. Do not deploy live off this fix alone.
