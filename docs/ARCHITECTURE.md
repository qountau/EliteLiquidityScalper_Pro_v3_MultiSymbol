# cTrader Architecture — EliteLiquidityScalper Pro v3 (from MT5 v501)

## Layout (development: multi-file; release: single-file amalgamation)

```
ctrader/EliteLiquidityScalper/
  Parameters.Generated.cs   852 [Parameter]s, 86 groups, generated, 1:1 defaults
  Enums.Generated.cs        47 enums, generated, 1:1 members/values
  Constants.Generated.cs    316 consts, generated, 1:1 values
  MqlCompat.cs              MQL5 parity shim (math/string/time/volume/log/perf)
  RobotShell.cs             Robot lifecycle (OnStart/OnStop/OnTick/OnTimer/OnBar)
  MarketData/               Universe.cs, SymbolContext.cs, DataFeed.cs, Synthetics.cs
  Engines/                  Session/Volume/Spread/Structure/Liquidity/NewsFilter
  Strategy/                 Scoring, Archetypes/*, Smc15, EntryEngine, TriggerEval, Ifvg/*, SessionGate
  Trading/                  TradeLedger, RiskManager, BasketManager, FleetManager,
                            ExitLadder, CloseGuard, Execution.cs
  Governors/                Ceg, Tp1Gov, Temporal, KillSwitch, RrCortex, Breaker
  Adaptive/                 AdaptiveCore, EdgeBook, MetaLabel, PlebAms, Aware
  Sensors/                  Footprint, VolumeProfile
  Diagnostics/              Telemetry, Persistence, DiagLog
  UI/                       ChartViz, Dashboard
```

`tools/amalgamate.py` concatenates all `.cs` files (dedup usings, keep one
namespace) into `EliteLiquidityScalperProV3.cBot.cs` — the single file the user
pastes into a new cTrader cBot. Multi-file layout is the maintainable source of
truth; the amalgamation is a build artifact.

## Non-negotiable parity conventions

1. Newest-first bar arrays (`[0]` = forming bar) — mirrors `ArraySetAsSeries`.
2. UTC DateTime + Unix-second arithmetic for all time logic.
3. `MqlMath.NormalizeDouble` (away-from-zero) for every price/lot rounding.
4. `MqlString.StringFormat` for all 287 format sites (census-verified specifiers).
5. Identical log text for journal-critical lines (diffable MT5/cTrader logs).
6. K1 rule: engines read closed bars only; the forming bar is never an input.
7. Traceability: every ported function cites its MQL5 line (`// MQL5:NNNNN`).

## Module drop order (dependency order)

D1 compat+shell+params (THIS DROP) → D2 MarketData/SymbolContext →
D3 engines → D4 strategy/archetypes → D5 trading core (ledger/risk/plan) →
D6 basket/fleet → D7 exits → D8 governors/adaptive → D9 sensors →
D10 UI/telemetry → D11 amalgamation + install/test docs.
