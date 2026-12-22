// D3 — EVENT STORE (F-060 infra; SECTION 20).
// Ports: AgeBars (MQL5:17835), JournalEvent (MQL5:17840), FindEvent (MQL5:17895),
// InvalidateEventsByPrice (MQL5:17917), EventToString (MQL5:30901).
//
// cTrader mappings: none (pure logic over SymCtx.events). datetime math uses
// tick-exact DateTime arithmetic; FindEvent's MQL5 out-copy becomes an explicit
// field clone so callers can never alias the ring.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D3 globals (MQL5 g_*) ----
        private int g_drawDirty = 0;                     // MQL5:5385 4-bit dirty mask (DRAW_*)
        private string g_lastEventStr = "";              // MQL5:5365 freshest event across symbols
        private string g_lastEventSym = "";              // MQL5:5366
        private DateTime g_lastEventTime;                // MQL5:5367 init Unix0 in ModuleInitD3

        // MQL5:17835.
        private int AgeBars(DateTime t, DateTime now)
        {
            return (int)(((now.Ticks - t.Ticks)) / TimeSpan.TicksPerMinute);
        }

        // MQL5:17840.
        private void JournalEvent(SymCtx S, ENUM_EVENT_TYPE t, int dir, DateTime bar_time,
            int window_bars, double level, double strength, double aux)
        {
            MarketEvent e = new MarketEvent();
            e.type = t;
            e.dir = dir;
            e.time = bar_time;
            e.valid_until = bar_time.AddSeconds((double)window_bars * ElsConstants.SECONDS_PER_M1);
            e.level = level;
            e.strength = strength;
            e.aux = aux;
            e.active = true;

            // C1 fix (v3.10): the ring used to overwrite the head slot
            // unconditionally, so a busy symbol could evict still-active,
            // unexpired events (OB validity spans up to InpOBExpiryBars = 90
            // minutes). Now a dead slot (inactive or expired) is reused first,
            // scanning in ring order; only when EVERY slot holds a live event
            // is the one with the least remaining validity evicted - and every
            // forced eviction is counted for the dashboard.
            int victim = -1;
            for (int k = 0; k < ElsConstants.MAX_EVENTS; k++)
            {
                int idx = (S.evHead + k) % ElsConstants.MAX_EVENTS;
                if (!S.events[idx].active || S.events[idx].valid_until <= bar_time)
                { victim = idx; break; }
            }
            if (victim < 0)
            {
                victim = 0;
                DateTime best = S.events[0].valid_until;
                for (int k = 1; k < ElsConstants.MAX_EVENTS; k++)
                    if (S.events[k].valid_until < best)
                    { best = S.events[k].valid_until; victim = k; }
                S.evictedEvents++;
                DiagLog(ElsConstants.DIAG_WARN, S.sym, "event ring full of live events - evicted " +
                    EventToString(S.events[victim].type) + " (forced evictions: " +
                    MqlString.IntegerToString(S.evictedEvents) + ")");
            }
            S.events[victim] = e;
            g_drawDirty |= ElsConstants.DRAW_EVENTS;     // v3.14: viz flag (journal append)
            if (victim == S.evHead)
                S.evHead = (S.evHead + 1) % ElsConstants.MAX_EVENTS;

            // dashboard feed: freshest journalled event (view layer only)
            S.lastEventStr = EventToString(t);
            S.lastEventTime = bar_time;
            g_lastEventStr = S.lastEventStr;
            g_lastEventSym = S.sym;
            g_lastEventTime = bar_time;
        }

        // MQL5:17895. MQL5 copies the event into &out; the C# port clones it
        // so the caller can never mutate the ring through the reference.
        private bool FindEvent(SymCtx S, ENUM_EVENT_TYPE t, int dir, DateTime now,
            int max_age_bars, out MarketEvent outEv)
        {
            outEv = null;
            bool found = false;
            for (int i = 0; i < ElsConstants.MAX_EVENTS; i++)
            {
                if (!S.events[i].active) continue;
                if (S.events[i].type != t || S.events[i].dir != dir) continue;
                if (now > S.events[i].valid_until)
                {
                    S.events[i].active = false;          // lazy expiry
                    continue;
                }
                if (max_age_bars >= 0 && AgeBars(S.events[i].time, now) > max_age_bars)
                    continue;
                if (!found || S.events[i].time > outEv.time)
                {
                    outEv = CloneEvent(S.events[i]);
                    found = true;
                }
            }
            return found;
        }

        private MarketEvent CloneEvent(MarketEvent src)
        {
            MarketEvent c = new MarketEvent();
            c.type = src.type; c.dir = src.dir;
            c.time = src.time; c.valid_until = src.valid_until;
            c.level = src.level; c.strength = src.strength; c.aux = src.aux;
            c.active = src.active;
            return c;
        }

        // MQL5:17917. Price-based event invalidation (sweep reclaim etc.) -
        // runs every bar.
        private void InvalidateEventsByPrice(SymCtx S, int i)
        {
            DateTime now = S.m1[i].Time;
            for (int k = 0; k < ElsConstants.MAX_EVENTS; k++)
            {
                if (!S.events[k].active) continue;
                if (now > S.events[k].valid_until) { S.events[k].active = false; continue; }
                if (S.events[k].type == ENUM_EVENT_TYPE.EV_SWEEP_BSL && S.m1[i].Close > S.events[k].level)
                    S.events[k].active = false;          // raid level reclaimed
                if (S.events[k].type == ENUM_EVENT_TYPE.EV_SWEEP_SSL && S.m1[i].Close < S.events[k].level)
                    S.events[k].active = false;
            }
        }

        // MQL5:30901.
        private string EventToString(ENUM_EVENT_TYPE t)
        {
            switch (t)
            {
                case ENUM_EVENT_TYPE.EV_SWEEP_BSL: return "BSL SWEEP";
                case ENUM_EVENT_TYPE.EV_SWEEP_SSL: return "SSL SWEEP";
                case ENUM_EVENT_TYPE.EV_DISP_UP: return "DISP UP";
                case ENUM_EVENT_TYPE.EV_DISP_DN: return "DISP DOWN";
                case ENUM_EVENT_TYPE.EV_BOS_UP: return "BOS UP";
                case ENUM_EVENT_TYPE.EV_BOS_DN: return "BOS DOWN";
                case ENUM_EVENT_TYPE.EV_CHOCH_UP: return "CHoCH UP";
                case ENUM_EVENT_TYPE.EV_CHOCH_DN: return "CHoCH DOWN";
                case ENUM_EVENT_TYPE.EV_FVG_UP_CREATED: return "FVG+ MADE";
                case ENUM_EVENT_TYPE.EV_FVG_UP_RETEST: return "FVG+ RETEST";
                case ENUM_EVENT_TYPE.EV_FVG_DN_CREATED: return "FVG- MADE";
                case ENUM_EVENT_TYPE.EV_FVG_DN_RETEST: return "FVG- RETEST";
                case ENUM_EVENT_TYPE.EV_OB_UP_CREATED: return "OB+ MADE";
                case ENUM_EVENT_TYPE.EV_OB_UP_RETEST: return "OB+ RETEST";
                case ENUM_EVENT_TYPE.EV_OB_DN_CREATED: return "OB- MADE";
                case ENUM_EVENT_TYPE.EV_OB_DN_RETEST: return "OB- RETEST";
                case ENUM_EVENT_TYPE.EV_SESS_CORE_OPEN: return "KZ OPEN";
            }
            return "NONE";
        }
    }
}
