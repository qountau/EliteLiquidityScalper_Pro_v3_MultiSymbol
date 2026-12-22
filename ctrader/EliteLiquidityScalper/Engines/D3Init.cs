// D3 — DROP INIT (F-030/F-031/F-032/F-060 infra globals).
// Implements the ModuleInitD3/ModuleDeinitD3 seams (declared in MarketData.cs).
// Ports the engine-owned slice of MQL5 OnInit (MQL5:15524-15563).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:15524-15529 + decl defaults :4832-4835/:4971/:5365-5367/:5385.
        // Per-symbol engine state (spread/vol/ring/vwap/events) is reset by
        // InitSymCtx (D2, MQL5:InitSymCtx) - this covers the clock-scoped
        // globals only. EventSetMillisecondTimer has no cTrader equivalent at
        // this drop (the D11 scan scheduler owns cadence).
        partial void ModuleInitD3()
        {
            // --- GMT offset resolution (single time base everywhere: NEW-G fix) ---
            g_gmtAuto = (InpGMTOffsetHours <= -99);
            if (!g_gmtAuto)
                g_gmtOffset = InpGMTOffsetHours * 3600;
            else
                g_gmtOffset = (int)(TimeTradeServer() - TimeGMT()).TotalSeconds;

            g_sessQuality = ENUM_SESSION_QUALITY.SESSION_CLOSED;
            g_sessName = "CLOSED";
            g_vwapSessEpoch = Unix0;
            g_drawDirty = 0;
            g_lastEventStr = "";
            g_lastEventSym = "";
            g_lastEventTime = Unix0;
        }

        // MQL5 OnDeinit owns no engine state (file/chart teardown lives in
        // D10/D11) - the seam exists so the call chain stays complete.
        partial void ModuleDeinitD3()
        {
        }
    }
}
