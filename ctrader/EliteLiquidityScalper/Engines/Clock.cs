// D3 — CLOCK (MQL5 clock built-ins -> cTrader).
// Ports: TimeCurrent/TimeGMT/TimeTradeServer/GetTickCount/DayKeyOf (MQL5:5458).
//
// cTrader mappings (SR-028):
//  TimeCurrent/TimeTradeServer -> Server.Time (one server clock in cTrader;
//    in backtests this is the simulated bar time, so session/gating logic
//    stays deterministic - never DateTime.UtcNow/Now here).
//  TimeGMT -> Server.Time (cTrader exposes no GMT clock; cTrader servers run
//    UTC. MQL5 auto-derives g_gmtOffset = server-GMT, which is 0 here by the
//    same formula. A non-UTC broker server would shift session windows
//    uniformly - MQL5 has no manual override either).
//  GetTickCount -> (uint)Environment.TickCount (ms since boot, wraps; uint
//    subtraction preserves MQL5 wraparound semantics; wall-clock use is
//    interval-only, never absolute, so backtests are unaffected).
//  DayKeyOf -> UTC-midnight truncation (MQL5 code truncates the epoch day,
//    NOT server-midnight, despite the VWAP comment - the code is ported).

using System;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:TimeCurrent / TimeTradeServer live in MarketData.cs (D2) -
        // this file adds only the clock built-ins D2 did not need.

        // MQL5:TimeGMT (SR-028: == Server.Time, see header).
        private DateTime TimeGMT()
        {
            return Server.Time;
        }

        // MQL5:GetTickCount.
        private uint GetTickCount()
        {
            return (uint)Environment.TickCount;
        }

        // MQL5:5458.
        private DateTime DayKeyOf(DateTime t)
        {
            return new DateTime(t.Ticks - (t.Ticks % TimeSpan.TicksPerDay), DateTimeKind.Utc);
        }
    }
}
