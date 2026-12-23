// D3 — SESSION ENGINE (F-030; SECTION 17).
// Ports: GmtNow (MQL5:17258), SessOverlapActive (MQL5:17269),
// UpdateSessionInfo (MQL5:17283), SessionToString (MQL5:30784),
// SYN_AnyLive (MQL5:5776).
//
// cTrader mappings: clock via Clock.cs (SR-028). DayOfWeek convention is
// identical (Sunday=0) so the weekend-guard weekday numbers port 1:1.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D3 globals (MQL5 g_*) ----
        private ENUM_SESSION_QUALITY g_sessQuality = ENUM_SESSION_QUALITY.SESSION_CLOSED; // MQL5:4832
        private string g_sessName = "CLOSED";            // MQL5:4833
        private int g_gmtOffset = 0;                     // MQL5:4834 server - GMT seconds (live-derived)
        private bool g_gmtAuto = true;                   // MQL5:4835
        private DateTime g_vwapSessEpoch;                // MQL5:4971 init Unix0 in ModuleInitD3

        // MQL5:17258.
        private DateTime GmtNow()
        {
            if (g_gmtAuto) return TimeGMT();
            return TimeTradeServer().AddSeconds(-(double)g_gmtOffset);
        }

        // MQL5:17269. A3 fix (v3.10): dedicated London/NY overlap window. The
        // core kill-zone inputs (7-10 and 12-15 GMT by default) intentionally
        // do NOT intersect, so without this explicit window a genuine overlap
        // reward was unreachable - exactly the config trap the verification
        // pass flagged under finding #9.
        private bool SessOverlapActive()
        {
            MqlDateTimeParts dt = MqlTime.TimeToStruct(GmtNow());
            return (dt.Hour >= InpOverlapStart && dt.Hour < InpOverlapEnd);
        }

        // MQL5:17283. SECTION 17: SESSION ENGINE (fixes #9, NEW-G; section 11).
        // Clock-scoped: ONE quality model shared by every symbol (FX and
        // index CFDs share the London/NY liquidity cycle). The CORE-open
        // edge event is journalled into EVERY enabled context so the
        // SESS_DISP archetype works per symbol (v3 change).
        private void UpdateSessionInfo()
        {
            MqlDateTimeParts dt = MqlTime.TimeToStruct(GmtNow());
            int h = dt.Hour;

            bool closed = false;
            if (InpWeekendGuard)
            {
                if (dt.DayOfWeek == 6) closed = true;                       // Saturday
                else if (dt.DayOfWeek == 5 && h >= InpFridayCutoffGMT) closed = true; // Friday late
                else if (dt.DayOfWeek == 0 && h < 22) closed = true;        // Sunday early
            }

            // v4.92 [SYN-3]: synthetics trade 24/7 - the real-market weekend
            // closed-state never applies while a synthetic context is enabled.
            if (closed && SYN_AnyLive())
                closed = false;

            ENUM_SESSION_QUALITY q = ENUM_SESSION_QUALITY.SESSION_LOW;
            if (closed)
                q = ENUM_SESSION_QUALITY.SESSION_CLOSED;
            else
            {
                bool core = (h >= InpCoreLondonStart && h < InpCoreLondonEnd) ||
                            (h >= InpCoreNYStart && h < InpCoreNYEnd);
                if (core) q = ENUM_SESSION_QUALITY.SESSION_CORE;
                else if (h >= InpCoreLondonStart && h < InpExtEndHour) q = ENUM_SESSION_QUALITY.SESSION_EXTENDED;
            }

            // Session-open EDGE event (audit #6 class fix: edge-triggered, fires
            // exactly once per transition into a core session, journalled into
            // every symbol's own event store).
            if (q == ENUM_SESSION_QUALITY.SESSION_CORE && g_sessQuality != ENUM_SESSION_QUALITY.SESSION_CORE)
            {
                // v3.16: kill-zone-session VWAP anchor - every symbol's session
                // VWAP resets at the London and NY kill-zone opens (2/day)
                g_vwapSessEpoch = TimeCurrent();
                for (int c = 0; c < g_symCount; c++)
                    if (g_ctx[c].enabled)
                        JournalEvent(g_ctx[c], ENUM_EVENT_TYPE.EV_SESS_CORE_OPEN, +1, TimeCurrent(), 30, 0.0, 1.0, 0.0);
            }

            if (q != g_sessQuality)
            {
                g_sessQuality = q;
                DiagLog(ElsConstants.DIAG_SYS, "-", "session " + g_sessName + " -> " + SessionToString(q));
            }
            g_sessName = SessionToString(g_sessQuality);
        }

        // MQL5:30784.
        private string SessionToString(ENUM_SESSION_QUALITY q)
        {
            switch (q)
            {
                case ENUM_SESSION_QUALITY.SESSION_CLOSED: return "CLOSED";
                case ENUM_SESSION_QUALITY.SESSION_LOW: return "LOW";
                case ENUM_SESSION_QUALITY.SESSION_EXTENDED: return "EXTENDED";
                case ENUM_SESSION_QUALITY.SESSION_CORE: return "CORE";
            }
            return "?";
        }

        // MQL5:5776.
        private bool SYN_AnyLive()
        {
            if (!InpSynEnable) return false;
            for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
                if (g_ctx[i].enabled && g_ctx[i].isSyn) return true;
            return false;
        }
    }
}
