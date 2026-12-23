// D3b — NEWS ENGINE (F-060 infra; K5/NEW-Q CSV blackout).
// Ports: AddNewsEvent (MQL5:28015), NewsRefresh (MQL5:28027),
// NewsBlocked (MQL5:28091).
//
// cTrader mappings (SR-032): MQL5 reads InpNewsFile from MQL5/Files. The
// port resolves it as: (1) the path as-given when rooted/absolute,
// (2) beside the user's Documents folder otherwise (a visible, writable
// location - the cTrader process directory is not). A rooted InpNewsFile
// behaves exactly like MQL5's Files-relative name with full user control.
// Day-keyed reload, header skip, per-event block_min override, warn-once
// when missing (filter INACTIVE, entries NOT blocked) and the NEWS_STRICT
// chart-symbol spread-spike proxy are verbatim.

using System;
using System.Collections.Generic;
using System.IO;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D3b globals (MQL5 g_*) ----
        private NewsEvent[] g_news = new NewsEvent[ElsConstants.MAX_NEWS];   // MQL5:5311 blackout events from CSV
        private int g_newsCount = 0;   // MQL5:5312
        private bool g_newsWarned = false;   // MQL5:5313 missing-file warning latched
        private DateTime g_newsLoadedDay = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);   // MQL5:5314 day key of last load

        // MQL5:28015.
        private void AddNewsEvent(string d, string t, string m)
        {
            if (MqlString.StringLen(d) == 0 || MqlString.StringLen(t) == 0) return;
            DateTime ev = MqlString.StringToTime(d + " " + t);
            if (ev <= Unix0) return;
            if (g_newsCount >= ElsConstants.MAX_NEWS) return;
            int mins = (int)MqlString.StringToDouble(m);
            if (g_news[g_newsCount] == null) g_news[g_newsCount] = new NewsEvent();
            g_news[g_newsCount].time = ev;
            g_news[g_newsCount].block_min = (mins > 0) ? mins : 0;
            g_newsCount++;
        }

        // MQL5:28027.
        private void NewsRefresh(bool force)
        {
            if (InpNewsMode == ENUM_NEWS_MODE.NEWS_OFF) return;
            DateTime day = DayKeyOf(TimeCurrent());
            if (!force && day == g_newsLoadedDay) return;
            g_newsLoadedDay = day;
            g_newsCount = 0;

            string path = ResolveNewsPath(InpNewsFile);
            if (!System.IO.File.Exists(path))
            {
                if (!g_newsWarned)
                {
                    g_newsWarned = true;
                    DiagLog(ElsConstants.DIAG_WARN, "-", "news calendar '" + InpNewsFile +
                        "' not found - filter INACTIVE (entries NOT blocked). " +
                        "Place the file at '" + path + "' to activate it.");
                    _log.Print("ELS3 NEWS: calendar file '" + InpNewsFile +
                        "' not found - news filter INACTIVE (entries NOT blocked). " +
                        "Place the file at '" + path + "' to activate it.");
                }
                return;
            }

            string[] lines;
            try
            {
                lines = System.IO.File.ReadAllLines(path);
            }
            catch (Exception ex)
            {
                DiagLog(ElsConstants.DIAG_ERR, "-", "news FileOpen failed, error=" + ex.Message);
                _log.Print("ELS3 NEWS: FileOpen failed, error=" + ex.Message);
                return;
            }

            // NEW-Q fix: consume the first line's ALL fields explicitly
            int li = 0;
            if (li < lines.Length)
            {
                string[] f = lines[li].Split(';');
                string f1 = (f.Length > 0) ? f[0].Trim() : "";
                bool is_header = (f1.Contains("date") || f1.Contains("DATE") || f1.Contains("Date"));
                li++;
                if (!is_header)
                {
                    string f2 = (f.Length > 1) ? f[1].Trim() : "";
                    string f3 = (f.Length > 2) ? f[2].Trim() : "";
                    AddNewsEvent(f1, f2, f3);
                }
            }

            while (li < lines.Length && g_newsCount < ElsConstants.MAX_NEWS)
            {
                string[] f = lines[li].Split(';');
                li++;
                string d = (f.Length > 0) ? f[0].Trim() : "";
                string t = (f.Length > 1) ? f[1].Trim() : "";
                string m = (f.Length > 2) ? f[2].Trim() : "";
                if (MqlString.StringLen(d) == 0 && MqlString.StringLen(t) == 0 && MqlString.StringLen(m) == 0) break;
                AddNewsEvent(d, t, m);
            }
            DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.IntegerToString(g_newsCount) + " news event(s) loaded from " +
                InpNewsFile);
            _log.Print("ELS3 NEWS: loaded " + g_newsCount + " event(s) from " + InpNewsFile);
        }

        // MQL5:28091.
        private bool NewsBlocked()
        {
            if (InpNewsMode == ENUM_NEWS_MODE.NEWS_OFF || g_newsCount == 0) return false;
            DateTime now = TimeCurrent();
            for (int i = 0; i < g_newsCount; i++)
            {
                int pre = (g_news[i].block_min > 0) ? g_news[i].block_min : InpNewsBlockBefore;
                if (now >= g_news[i].time.AddSeconds(-(double)pre * 60.0) &&
                    now <= g_news[i].time.AddSeconds((double)InpNewsBlockAfter * 60.0))
                    return true;
            }
            // explicit strict mode only: spread-spike proxy blackout on the
            // chart symbol (portfolio-wide proxy would over-block)
            if (InpNewsMode == ENUM_NEWS_MODE.NEWS_STRICT && g_chartCtxIdx >= 0 &&
                g_ctx[g_chartCtxIdx].spreadSpike) return true;
            return false;
        }

        // SR-032: news calendar path resolution (see header).
        private string ResolveNewsPath(string f)
        {
            if (MqlString.StringLen(f) == 0) return f;
            try
            {
                if (System.IO.Path.IsPathRooted(f)) return f;
                string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (MqlString.StringLen(docs) > 0) return System.IO.Path.Combine(docs, f);
            }
            catch (Exception) { }
            return f;
        }
    }
}
