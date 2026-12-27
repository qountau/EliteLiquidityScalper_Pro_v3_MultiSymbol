// D2 — MARKET DATA + UNIVERSE (F-010/F-011/F-012/F-020/F-021/F-022 data half).
// Ports: SymClassOf, CorrGroupOf, EffectiveRiskPct, FindCtxBySymbol, InitSymCtx,
// ClearCandidate, CtxCreateHandles, SymTradeable, DetectBroker, AliasList,
// BuildSuffixList, ResolveSymbol, SynCompact, SynFamilyOfName, SynSpacedAliases,
// SynIsSynthetic, ParseRiskOverrides, ParseSymbolList, AddUniverseEntry,
// BuildUniverse, EnsureCtxForSymbol, PrintUniverseTable, AC_FindCtxByResolved,
// AC_NameInList, AC_IsPriority, AC_DedupeResolved, AC_ApplyActiveCap,
// UpdateMarketData, BackfillHistory, BiasToString, StructDirToString.
//
// cTrader mappings (see STATIC_REVIEW_NOTES SR-012..SR-019):
//  SymbolSelect/SymbolInfo* -> Symbols.GetSymbol + Symbol properties
//  CopyRates/iTime           -> MarketData.GetBars (copied newest-first)
//  iATR/iRSI handles         -> manual Wilder computations (exact parity)
//  tick.time                 -> Server.Time at observation (quote-change tracked)

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public static class MqlDefs
    {
        public const int INVALID_HANDLE = -1;
    }

    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D2 globals (MQL5 g_*) ----
        private SymCtx[] g_ctx;
        private int g_symCount;
        private int g_chartCtxIdx = -1;
        private string g_brokerName = "";
        private string g_symSuffix = "";
        private string g_symPrefix = "";
        // ---- D2.2 resolver catalog cache (SR-026) ----
        // cTrader logs a platform error for EVERY Symbols.GetSymbol /
        // MarketData.GetBars call naming a symbol the broker does not
        // carry (MQL5's SymbolSelect/SymbolInfoInteger probes are quiet).
        // D2.1 probed ~200 alias x suffix candidates per request, which
        // flooded the log and hit the 300KB cap. D2.2 enumerates the
        // broker catalog ONCE, then resolves every candidate against the
        // cache: names absent from the catalog return false WITHOUT
        // touching the API, so the platform never logs a miss.
        private List<string> _catalog = null;                    // actual-case broker names, session-cached
        private HashSet<string> _catalogExact = null;            // exact-case membership
        private Dictionary<string, string> _catalogUpper = null; // UPPER -> actual (first wins)
        private Dictionary<string, bool> _tradeableCache = null; // actual name -> M1-history verdict
        private bool _catalogFailed = false;                     // enumeration unsupported: direct-probe fallback
        private int g_acAliasN;
        private static readonly DateTime Unix0 = MqlTime.FromUnix(0);

        // ---- cTrader handles (side tables; SymCtx stays 1:1 with MQL5) ----
        private Symbol[] _cSym;
        private Bars[] _cBarsM1;
        private Bars[] _cBarsM15;
        private Bars[] _cBarsH4;
        private DateTime[] _lastQuoteT;

        // ================= LIFECYCLE DISPATCH =================
        // ModuleInit/ModuleDeinit are implemented ONCE here; per-drop partials
        // (implemented by later drops) vanish until then. Pass partials
        // (PortfolioPass/SymbolPassLoop/...) are implemented by the D11
        // integration drop when every stage exists.
        partial void ModuleInit()
        {
            ModuleInitD2();
            ModuleInitD3(); ModuleInitD4(); ModuleInitD5(); ModuleInitD6();
            ModuleInitD7(); ModuleInitD8(); ModuleInitD9(); ModuleInitD10();
            ModuleInitD11();
        }

        partial void ModuleDeinit()
        {
            ModuleDeinitD11(); ModuleDeinitD10(); ModuleDeinitD9();
            ModuleDeinitD8(); ModuleDeinitD7(); ModuleDeinitD6();
            ModuleDeinitD5(); ModuleDeinitD4(); ModuleDeinitD3();
            ModuleDeinitD2();
        }

        partial void ModuleInitD3(); partial void ModuleInitD4();
        partial void ModuleInitD5(); partial void ModuleInitD6();
        partial void ModuleInitD7(); partial void ModuleInitD8();
        partial void ModuleInitD9(); partial void ModuleInitD10();
        partial void ModuleInitD11();
        partial void ModuleDeinitD2(); partial void ModuleDeinitD3();
        partial void ModuleDeinitD4(); partial void ModuleDeinitD5();
        partial void ModuleDeinitD6(); partial void ModuleDeinitD7();
        partial void ModuleDeinitD8(); partial void ModuleDeinitD9();
        partial void ModuleDeinitD10(); partial void ModuleDeinitD11();

        // Engine-stage seams (implemented by their owning drops).
        partial void ProcessClosedBar(SymCtx S, int shift);
        partial void UpdateDynamicIndicators(SymCtx S);
        partial void UpdateMTFContext(SymCtx S);

        private void ModuleInitD2()
        {
            g_ctx = new SymCtx[ElsConstants.MAX_SYMBOLS];
            for (int i = 0; i < g_ctx.Length; i++) g_ctx[i] = new SymCtx();
            _cSym = new Symbol[ElsConstants.MAX_SYMBOLS];
            _cBarsM1 = new Bars[ElsConstants.MAX_SYMBOLS];
            _cBarsM15 = new Bars[ElsConstants.MAX_SYMBOLS];
            _cBarsH4 = new Bars[ElsConstants.MAX_SYMBOLS];
            _lastQuoteT = new DateTime[ElsConstants.MAX_SYMBOLS];
            for (int qi = 0; qi < _lastQuoteT.Length; qi++) _lastQuoteT[qi] = Unix0;
            g_symCount = 0;
            g_chartCtxIdx = -1;
            DetectBroker();
            BuildUniverse();
            PrintUniverseTable();
        }

        // ================= CLOCK =================
        // MQL5: TimeCurrent/TimeTradeServer -> cTrader Server.Time (correct in
        // live AND backtest). GmtNow/GMT-offset logic lands with D3 sessions.
        private DateTime TimeCurrent() { return Server.Time; }
        private DateTime TimeTradeServer() { return Server.Time; }

        // ================= DIAGLOG (minimal; full ring/file in D10) =================
        // ================= v5.02 [CG] CONNECTION GOVERNOR =================
        // Adaptive fail-closed hold ladder for REAL disconnections. Escalation:
        // 15s -> 30s -> 60s -> 120s -> 300s on consecutive Disconnected retcodes;
        // a confirmed fill (ConnHealed) fully resets the ladder; an expired hold
        // self-clears on the next account refresh (no flapping: the platform
        // suspends a disconnected cBot anyway - this only polices send retcodes).
        private void ConnFault()
        {
            _connFaults++;
            int[] ladder = { 15, 30, 60, 120, 300 };         // seconds, fail-closed
            int idx = (_connFaults <= ladder.Length) ? (_connFaults - 1) : (ladder.Length - 1);
            _connHoldUntil = TimeCurrent().AddSeconds(ladder[idx]);
            string since = (_connLastOk > MqlTime.FromUnix(0))
                ? " lastFill=" + MqlString.IntegerToString((long)(TimeCurrent() - _connLastOk).TotalSeconds) + "s ago"
                : " (no confirmed fill this run)";
            DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.StringFormat(
                "v5.02 CONNECTION GOVERNOR: Disconnected retcode #%d - gate CLOSED %d s (ladder 15/30/60/120/300, healed by a confirmed fill)%s",
                _connFaults, ladder[idx], since));
        }

        private void ConnHealed()
        {
            if (_connFaults == 0 && _connHoldUntil <= MqlTime.FromUnix(0)) return;   // nothing to heal
            _connFaults = 0;
            _connHoldUntil = MqlTime.FromUnix(0);
            _connLastOk = TimeCurrent();
            DiagLog(ElsConstants.DIAG_SYS, "-", "v5.02 CONNECTION GOVERNOR: confirmed fill - gate OPEN (ladder reset)");
        }

        private void DiagLog(int sev, string sym, string msg)
        {
            if (!InpDiagEnabled && sev != ElsConstants.DIAG_ERR) return;
            if (sev == ElsConstants.DIAG_INFO && !InpVerboseLogs) return;
            string tag = sev == ElsConstants.DIAG_WARN ? "WARN"
                : sev == ElsConstants.DIAG_ERR ? "ERR"
                : sev == ElsConstants.DIAG_TRADE ? "TRADE"
                : sev == ElsConstants.DIAG_SYS ? "SYS" : "INFO";
            _log.Print("ELS3 [" + tag + "] " + sym + ": " + msg);
        }

        // ================= SYMBOL CLASSIFICATION (MQL5:5851) =================
        private ENUM_SYM_CLASS SymClassOf(string canonical)
        {
            string u = MqlString.StringToUpper(canonical);
            if (MqlString.StringFind(u, "XAU") >= 0 || MqlString.StringFind(u, "XAG") >= 0 ||
                MqlString.StringFind(u, "XPT") >= 0 || MqlString.StringFind(u, "XPD") >= 0 ||
                u == "GOLD" || u == "SILVER" || u == "PLATINUM" || u == "PALLADIUM")
                return ENUM_SYM_CLASS.SYM_METAL;
            if (MqlString.StringFind(u, "OIL") >= 0 || MqlString.StringFind(u, "WTI") >= 0 ||
                MqlString.StringFind(u, "BRENT") >= 0 || MqlString.StringFind(u, "CRUDE") >= 0 ||
                MqlString.StringFind(u, "NGAS") >= 0 || MqlString.StringFind(u, "NATGAS") >= 0 ||
                MqlString.StringFind(u, "GAS") >= 0)
                return ENUM_SYM_CLASS.SYM_ENERGY;
            bool allAlpha = (MqlString.StringLen(u) == 6);
            if (allAlpha)
                for (int i = 0; i < 6; i++)
                {
                    int c = MqlString.StringGetCharacter(u, i);
                    if (c < 'A' || c > 'Z') { allAlpha = false; break; }
                }
            if (allAlpha) return ENUM_SYM_CLASS.SYM_FX;
            if (InpSynEnable && SynFamilyOfName(u) != ENUM_SYN_FAMILY.SYNFAM_NONE)
                return ENUM_SYM_CLASS.SYM_SYNTHETIC;
            bool hasDigit = false;
            for (int i = 0; i < MqlString.StringLen(u); i++)
            {
                int c = MqlString.StringGetCharacter(u, i);
                if (c >= '0' && c <= '9') { hasDigit = true; break; }
            }
            if (hasDigit) return ENUM_SYM_CLASS.SYM_INDEX;
            return ENUM_SYM_CLASS.SYM_OTHER;
        }

        private string CorrGroupOf(string canonical, ENUM_SYM_CLASS cls)
        {
            if (cls == ENUM_SYM_CLASS.SYM_SYNTHETIC)
            {
                ENUM_SYN_FAMILY f = SynFamilyOfName(canonical);
                if (f == ENUM_SYN_FAMILY.SYNFAM_BOOM) return "SYNBOOM";
                if (f == ENUM_SYN_FAMILY.SYNFAM_CRASH) return "SYNCRASH";
                if (f == ENUM_SYN_FAMILY.SYNFAM_VOL) return "SYNVOL";
                if (f == ENUM_SYN_FAMILY.SYNFAM_STEP) return "SYNSTEP";
                return "SYNOTHER";
            }
            if (cls == ENUM_SYM_CLASS.SYM_INDEX) return "INDEX";
            if (cls == ENUM_SYM_CLASS.SYM_METAL) return "METAL";
            if (cls == ENUM_SYM_CLASS.SYM_ENERGY) return "ENERGY";
            string u = MqlString.StringToUpper(canonical);
            if (MqlString.StringLen(u) == 6)
            {
                string b = MqlString.StringSubstr(u, 0, 3);
                string q = MqlString.StringSubstr(u, 3, 3);
                if (b != "USD") return b;
                return q;
            }
            return "OTHER";
        }

        private double EffectiveRiskPct(SymCtx S)
        {
            if (S.riskOverride > 0.0) return S.riskOverride;
            double mult = 1.0;
            if (S.cls == ENUM_SYM_CLASS.SYM_SYNTHETIC) mult = InpSynRiskScale;
            if (S.cls == ENUM_SYM_CLASS.SYM_INDEX) mult = InpIndexRiskScale;
            else if (S.cls == ENUM_SYM_CLASS.SYM_METAL) mult = InpMetalRiskScale;
            else if (S.cls == ENUM_SYM_CLASS.SYM_ENERGY) mult = InpEnergyRiskScale;
            return InpRiskPercent * mult;
        }

        // ================= SYNTHETIC NAME HELPERS (MQL5:3795+) =================
        private string SynCompact(string name)
        {
            string s = MqlString.StringToUpper(name ?? "");
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < MqlString.StringLen(s); i++)
            {
                int c = MqlString.StringGetCharacter(s, i);
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z'))
                    sb.Append((char)c);
            }
            return sb.ToString();
        }

        private ENUM_SYN_FAMILY SynFamilyOfName(string name)
        {
            string c = SynCompact(name);
            int len = MqlString.StringLen(c);
            if (len == 0) return ENUM_SYN_FAMILY.SYNFAM_NONE;
            if (MqlString.StringFind(c, "BOOM") == 0) return ENUM_SYN_FAMILY.SYNFAM_BOOM;
            if (MqlString.StringFind(c, "CRASH") == 0) return ENUM_SYN_FAMILY.SYNFAM_CRASH;
            if (MqlString.StringFind(c, "STEP") == 0) return ENUM_SYN_FAMILY.SYNFAM_STEP;
            if (MqlString.StringFind(c, "JUMP") == 0) return ENUM_SYN_FAMILY.SYNFAM_JUMP;
            if (MqlString.StringFind(c, "RANGEBREAK") == 0 || MqlString.StringFind(c, "RANGEBRK") == 0)
                return ENUM_SYN_FAMILY.SYNFAM_RANGE;
            if (MqlString.StringFind(c, "VOLATILITY") == 0) return ENUM_SYN_FAMILY.SYNFAM_VOL;
            if (len > 3 && MqlString.StringFind(c, "VOL") == 0) return ENUM_SYN_FAMILY.SYNFAM_VOL;
            if (MqlString.StringFind(c, "VIX") == 0) return ENUM_SYN_FAMILY.SYNFAM_VOL;
            if (MqlString.StringGetCharacter(c, 0) == 'V' && len > 1)
            {
                bool restDigits = true;
                for (int i = 1; i < len; i++)
                {
                    int ch = MqlString.StringGetCharacter(c, i);
                    if (ch < '0' || ch > '9') { restDigits = false; break; }
                }
                if (restDigits) return ENUM_SYN_FAMILY.SYNFAM_VOL;
            }
            return ENUM_SYN_FAMILY.SYNFAM_NONE;
        }

        private int SynSpacedAliases(string name, List<string> output)
        {
            output.Clear();
            ENUM_SYN_FAMILY f = SynFamilyOfName(name);
            string fam = "";
            if (f == ENUM_SYN_FAMILY.SYNFAM_BOOM) fam = "Boom";
            else if (f == ENUM_SYN_FAMILY.SYNFAM_CRASH) fam = "Crash";
            else if (f == ENUM_SYN_FAMILY.SYNFAM_STEP) fam = "Step";
            else if (f == ENUM_SYN_FAMILY.SYNFAM_JUMP) fam = "Jump";
            else if (f == ENUM_SYN_FAMILY.SYNFAM_RANGE) fam = "Range Break";
            else if (f == ENUM_SYN_FAMILY.SYNFAM_VOL) fam = "Volatility";
            else return 0;
            string c = SynCompact(name);
            int len = MqlString.StringLen(c);
            int ds = -1, de = len;
            for (int i = 0; i < len; i++)
            {
                int ch = MqlString.StringGetCharacter(c, i);
                bool isD = (ch >= '0' && ch <= '9');
                if (isD && ds < 0) ds = i;
                if (!isD && ds >= 0) { de = i; break; }
            }
            string num = (ds >= 0) ? MqlString.StringSubstr(c, ds, de - ds) : "";
            if (f == ENUM_SYN_FAMILY.SYNFAM_STEP || num == "")
            {
                output.Add((f == ENUM_SYN_FAMILY.SYNFAM_STEP) ? "Step Index" : fam + " Index");
                return 1;
            }
            output.Add(fam + " " + num + " Index");
            output.Add(fam + " " + num);
            return 2;
        }

        private bool SynIsSynthetic(string name)
        {
            return (InpSynEnable && SynFamilyOfName(name) != ENUM_SYN_FAMILY.SYNFAM_NONE);
        }

        // ================= BROKER DETECT + RESOLVER (MQL5:5489+) =================
        private bool SymTradeable(string s)
        {
            if (MqlString.StringLen(s) == 0) return false;
            // D2.2 (SR-026): catalog-gated probe. Names absent from the
            // broker catalog return false WITHOUT touching the API, so
            // cTrader never logs "Failed to get symbol" for a miss.
            // Verdict (SR-012) is unchanged: resolvable symbol with
            // available M1 history, now memoized per actual name.
            string actual = CatalogResolve(s);
            if (actual == "")
            {
                if (!_catalogFailed) return false;
                return DirectTradeable(s);   // enumeration unsupported: legacy direct probe
            }
            if (_tradeableCache.TryGetValue(actual, out bool cached)) return cached;
            bool ok = DirectTradeable(actual);
            _tradeableCache[actual] = ok;
            return ok;
        }

        // Single direct API probe; called ONLY for catalog members
        // (plus the _catalogFailed fallback path).
        private bool DirectTradeable(string s)
        {
            try
            {
                Symbol sym = Symbols.GetSymbol(s);
                if (sym == null) return false;
                Bars b = MarketData.GetBars(TimeFrame.Minute, s);
                return b != null && b.Count > 0;
            }
            catch { return false; }
        }

        // Enumerate the broker catalog ONCE per session (bounded), then
        // serve every membership test from memory. Enumeration itself is
        // quiet; only GetSymbol/GetBars-on-a-missing-name log errors.
        private void EnsureCatalog()
        {
            if (_catalog != null || _catalogFailed) return;
            _catalog = new List<string>();
            _catalogExact = new HashSet<string>();
            _catalogUpper = new Dictionary<string, string>();
            _tradeableCache = new Dictionary<string, bool>();
            try
            {
                // cTrader API: int indexer yields broker symbol-NAME strings
                // (official Symbols Sample pattern, used verbatim: for+i+Count).
                // Enumeration is quiet - it downloads nothing (SR-027).
                for (int si = 0; si < Symbols.Count; si++)
                {
                    string name = Symbols[si];
                    if (_catalog.Count >= 5000) break;   // safety bound, catalogued once
                    if (string.IsNullOrEmpty(name)) continue;
                    _catalog.Add(name);
                    _catalogExact.Add(name);
                    string up = MqlString.StringToUpper(name);
                    if (!_catalogUpper.ContainsKey(up)) _catalogUpper[up] = name;
                }
            }
            catch { _catalogFailed = true; /* fuzzy passes degrade gracefully */ }
        }

        // Resolve a candidate to its actual-case broker name, or "":
        // exact-case first, then case-insensitive. Pure memory lookup.
        private string CatalogResolve(string cand)
        {
            EnsureCatalog();
            if (_catalogFailed || _catalog == null) return "";
            if (_catalogExact.Contains(cand)) return cand;
            string up = MqlString.StringToUpper(cand);
            if (_catalogUpper.TryGetValue(up, out string actual)) return actual;
            return "";
        }

        private List<string> BrokerSymbolNames(int maxProbe)
        {
            EnsureCatalog();
            var names = new List<string>();
            if (_catalogFailed || _catalog == null) return names;
            int n = Math.Min(_catalog.Count, Math.Max(0, maxProbe));
            for (int i = 0; i < n; i++) names.Add(_catalog[i]);
            return names;
        }

        private void DetectBroker()
        {
            g_brokerName = Account.BrokerName ?? "";
            string c = MqlString.StringToLower(g_brokerName);
            if (MqlString.StringFind(c, "icmarket") >= 0) g_symSuffix = ".m";
            else if (MqlString.StringFind(c, "pepperstone") >= 0) g_symSuffix = ".m";
            else if (MqlString.StringFind(c, "ftmo") >= 0) g_symSuffix = ".m";
            else if (MqlString.StringFind(c, "fxtm") >= 0) g_symSuffix = ".m";
            else if (MqlString.StringFind(c, "alpari") >= 0) g_symSuffix = ".m";
            else if (MqlString.StringFind(c, "octa") >= 0) g_symSuffix = ".m";
            else if (MqlString.StringFind(c, " tick ") >= 0 || MqlString.StringFind(c, "tickmill") >= 0) g_symSuffix = ".tm";
            else if (MqlString.StringFind(c, "exness") >= 0) g_symSuffix = "";
            else if (MqlString.StringFind(c, "deriv") >= 0 || MqlString.StringFind(c, "binary") >= 0) g_symSuffix = "";
            else g_symSuffix = "";
            List<string> all = BrokerSymbolNames(400);
            int probe = Math.Min(all.Count, 400);
            // D2.3 (SR-027): a bare EURUSD in the catalog is POSITIVE
            // evidence of a no-suffix broker (cTrader Pepperstone) and
            // must clear a wrong broker-name default (e.g. ".m"). A
            // suffixed EURUSD anywhere still wins (MT5 behavior kept).
            bool sawBare = false;
            string preScan = g_symSuffix;
            for (int i = 0; i < probe; i++)
            {
                string un = MqlString.StringToUpper(all[i]);
                int p = MqlString.StringFind(un, "EURUSD");
                if (p < 0) continue;
                string tail = MqlString.StringSubstr(un, p + 6);
                if (MqlString.StringLen(tail) > 4) continue;
                if (MqlString.StringLen(tail) == 0) { sawBare = true; continue; }
                int c1 = MqlString.StringGetCharacter(tail, 0);
                if (c1 >= '0' && c1 <= '9') continue;
                if (tail == ".M") { g_symSuffix = ".m"; break; }
                if (tail == "M") { g_symSuffix = "m"; break; }
                if (tail == "#") { g_symSuffix = "#"; break; }
                if (tail == "_") { g_symSuffix = "_"; break; }
                if (tail == "C") { g_symSuffix = "c"; break; }
                if (tail == ".") { g_symSuffix = "."; break; }
                if (tail == ".PRO") { g_symSuffix = ".pro"; break; }
                if (tail == ".ECN") { g_symSuffix = ".ecn"; break; }
                if (tail == ".R") { g_symSuffix = ".r"; break; }
                if (tail == "!") { g_symSuffix = "!"; break; }
            }
            if (g_symSuffix == preScan && sawBare) g_symSuffix = "";
            g_symPrefix = "";
        }

        private int AliasList(string req, List<string> output)
        {
            output.Clear();
            string r = MqlString.StringToUpper(req);
            output.Add(r);
            var add = new List<string>();
            var synAl = new List<string>();
            SynSpacedAliases(r, synAl);
            foreach (string a2 in synAl)
            {
                if (add.Count >= ElsConstants.MAX_ALIASES) break;
                add.Add(a2);
            }
            string[] extra = null;
            if (r == "US30") extra = new[] { "DJ30", "DOW30", "DJI", "WS30", "US30CASH" };
            else if (r == "NAS100") extra = new[] { "USTEC", "NDX100", "US100", "NAS100CASH", "TECH100" };
            else if (r == "SPX500") extra = new[] { "US500", "SP500", "SPX", "US500CASH" };
            else if (r == "GER40") extra = new[] { "DAX40", "DE40", "GER30", "DAX", "DAX30", "DE30" };
            else if (r == "UK100") extra = new[] { "FTSE100", "UK100CASH" };
            else if (r == "FRA40") extra = new[] { "CAC40", "FR40" };
            else if (r == "EU50") extra = new[] { "STOXX50", "EUSTX50" };
            else if (r == "JPN225") extra = new[] { "NIKKEI225", "JP225" };
            else if (r == "AUS200") extra = new[] { "ASX200", "AU200" };
            else if (r == "HK50") extra = new[] { "HSI", "HK50CASH" };
            else if (r == "US2000") extra = new[] { "RUSSELL2000", "US2000CASH" };
            else if (r == "XAUUSD") extra = new[] { "GOLD", "GOLDUSD" };
            else if (r == "XAGUSD") extra = new[] { "SILVER", "SILVERUSD" };
            else if (r == "XPTUSD") extra = new[] { "PLATINUM" };
            else if (r == "XPDUSD") extra = new[] { "PALLADIUM" };
            else if (r == "USOIL") extra = new[] { "WTI", "CRUDOIL", "CL", "USOIL.SPOT" };
            else if (r == "UKOIL") extra = new[] { "BRENT", "UKOIL.SPOT" };
            else if (r == "NGAS") extra = new[] { "NATGAS", "NATURALGAS" };
            if (extra != null)
                foreach (string e in extra)
                {
                    if (add.Count >= ElsConstants.MAX_ALIASES + 8) break;
                    add.Add(e);
                }
            output.AddRange(add);
            return output.Count;
        }

        private int BuildSuffixList(List<string> output)
        {
            output.Clear();
            string[] list = { "", g_symSuffix, ".m", "m", ".cash", "cash", ".", "#", "_", "c", ".pro", ".ecn" };
            foreach (string s in list)
            {
                bool dup = false;
                foreach (string k in output) if (k == s) { dup = true; break; }
                if (!dup) output.Add(s);
            }
            return output.Count;
        }

        private string ResolveSymbol(string requested, out string whyNot)
        {
            whyNot = "";
            if (MqlString.StringLen(requested) == 0) { whyNot = "empty name"; return ""; }
            if (SymTradeable(requested)) return requested;
            var aliases = new List<string>();
            var sufs = new List<string>();
            AliasList(requested, aliases);
            BuildSuffixList(sufs);
            foreach (string a in aliases)
                foreach (string s in sufs)
                {
                    if (s == "") continue;
                    string cand = a + s;
                    // aliases are UPPERCASE; broker names may be mixed-case:
                    // probe exact, then case-insensitive scan for the candidate.
                    if (SymTradeable(cand)) return cand;
                    string ci = ResolveCaseInsensitive(cand);
                    if (ci != "") return ci;
                }
            foreach (string a in aliases)
            {
                if (SymTradeable(a)) return a;
                string ci = ResolveCaseInsensitive(a);
                if (ci != "") return ci;
            }
            if (MqlString.StringLen(g_symPrefix) > 0)
                foreach (string a in aliases)
                {
                    string cand = g_symPrefix + a;
                    if (SymTradeable(cand)) return cand;
                }
            List<string> all = BrokerSymbolNames(int.MaxValue);
            foreach (string a in aliases)
            {
                // D2.3 (SR-027): NAME-ONLY pre-filter (no API calls, no
                // downloads). MQL5 keeps the SHORTEST tradeable prefix
                // match, so probing the matches shortest-first and
                // returning the first tradeable hit reproduces MQL5
                // exactly with ~1 probe instead of ~2000.
                var matches = new List<string>();
                foreach (string nm in all)
                {
                    string un = MqlString.StringToUpper(nm);
                    if (MqlString.StringFind(un, a) != 0) continue;
                    matches.Add(nm);
                }
                // Stable shortest-first extraction (strict < keeps the
                // earliest catalog entry on ties, exactly like MQL5).
                while (matches.Count > 0)
                {
                    int bi = 0;
                    for (int k = 1; k < matches.Count; k++)
                        if (MqlString.StringLen(matches[k]) < MqlString.StringLen(matches[bi])) bi = k;
                    string m = matches[bi];
                    matches.RemoveAt(bi);
                    if (SymTradeable(m)) return m;
                }
            }
            string reqComp = SynCompact(requested);
            if (MqlString.StringLen(reqComp) > 0)
                foreach (string nm2 in all)
                {
                    // D2.3 (SR-027): name-only compact comparison FIRST;
                    // the API probe runs solely for compact-matches
                    // (MQL5 returns the first tradeable one in catalog
                    // order - preserved exactly, ~0-2 probes total).
                    if (SynCompact(nm2) != reqComp) continue;
                    if (SymTradeable(nm2)) return nm2;
                }
            whyNot = "no tradeable variant at this broker";
            return "";
        }

        // cTrader symbol lookup is case-sensitive; the MQL5 alias matrix is
        // uppercase. This preserves "case-insensitive matching" exactly.
        private string ResolveCaseInsensitive(string upperCand)
        {
            // D2.2 (SR-026): pure catalog-dictionary lookup. The old body
            // re-enumerated the whole broker catalog per candidate (called
            // ~200x per ResolveSymbol) - the log-flood amplifier.
            string actual = CatalogResolve(upperCand);
            if (actual != "" && SymTradeable(actual)) return actual;
            return "";
        }

        // ================= CONTEXT LIFECYCLE (MQL5:5945+) =================
        private int FindCtxBySymbol(string sym)
        {
            if (MqlString.StringLen(sym) == 0) return -1;
            for (int i = 0; i < g_symCount; i++)
                if (g_ctx[i].sym == sym) return i;
            return -1;
        }

        private void ReNew<T>(T[] arr) where T : new()
        {
            for (int i = 0; i < arr.Length; i++) arr[i] = new T();
        }

        private void InitSymCtx(SymCtx S, string canonical, string resolved,
            ENUM_SYM_CLASS cls, bool scanEnabled, bool managedOnly, double riskOverride)
        {
            S.canon = canonical;
            S.sym = resolved;
            S.cls = cls;
            S.corrGroup = CorrGroupOf(canonical, cls);
            S.isSyn = (cls == ENUM_SYM_CLASS.SYM_SYNTHETIC);
            S.synFam = S.isSyn ? SynFamilyOfName(canonical) : ENUM_SYN_FAMILY.SYNFAM_NONE;
            S.scanEnabled = scanEnabled;
            S.managedOnly = managedOnly;
            S.enabled = (MqlString.StringLen(resolved) > 0);
            S.status = S.enabled ? "OK" : "N/A";
            S.riskOverride = riskOverride;
            S.listOrder = g_symCount;

            Symbol cs = S.enabled ? SafeGetSymbol(resolved) : null;
            if (cs != null)
            {
                S.point = cs.TickSize;   // SR-013: cTrader TickSize ~= MT5 point
                S.digits = cs.Digits;
                S.tickSize = cs.TickSize;
                S.contract = cs.LotSize;
                double lot = cs.LotSize > 0 ? cs.LotSize : 100000.0;
                S.volMin = cs.VolumeInUnitsMin / lot;
                S.volMax = cs.VolumeInUnitsMax / lot;
                S.volStep = cs.VolumeInUnitsStep / lot;
                S.stopsLevel = 0;        // SR-014: cTrader exposes no stops/freeze
                S.freezeLevel = 0;       // level; FinalizeStops uses spread/ATR floors
            }
            else
            {
                S.point = 0; S.digits = 0; S.tickSize = 0; S.contract = 0;
                S.volMin = 0; S.volMax = 0; S.volStep = 0;
                S.stopsLevel = 0; S.freezeLevel = 0;
            }

            S.m1.Clear();
            S.m15.Clear();
            S.m5.Clear(); S.h1.Clear(); S.h4.Clear(); S.d1.Clear();   // D3b (SR-030)
            S.tick = new MqlTick();
            S.atrH = MqlDefs.INVALID_HANDLE;
            S.atr15H = MqlDefs.INVALID_HANDLE;
            S.atr = 0.0; S.atr15 = 0.0;
            S.atrFresh = false;
            S.lastM1Bar = Unix0; S.lastM15Bar = Unix0; S.lastEngBar = Unix0;
            S.lastM5Bar = Unix0; S.lastH1Bar = Unix0; S.lastH4Bar = Unix0; S.lastD1Bar = Unix0;   // D3b
            S.lastDocBar = Unix0; S.lastHtfBar = Unix0;   // D4a
            S.caughtUpBars = 0; S.skippedBars = 0;
            S.evictedEvents = 0; S.evictedSwings = 0;
            S.newM1 = false; S.newM15 = false;
            S.newM5 = false; S.newH1 = false; S.newH4 = false; S.newD1 = false;   // D3b
            S.newDoc = false; S.newHtf = false;   // D4a
            S.rsiU = new double[0]; S.rsiD = new double[0]; S.rsiAnchor = DateTime.MinValue;   // D3b (SR-031)
            S.warmupDone = false; S.dataOK = false;
            S.staleSec = 0; S.lastDiag = "";

            S.spreadPts = 0.0; S.spreadBase = 0.0;
            S.spreadTicks = 0; S.spreadSpike = false;

            Array.Clear(S.volWindow, 0, S.volWindow.Length);
            S.volWinIdx = 0; S.volWinCount = 0;
            S.volAvg = 0.0; S.volRatio = 1.0;
            S.volRegime = ENUM_VOLUME_REGIME.VOL_NORMAL;

            ReNew(S.sh); ReNew(S.sl2);
            S.shCount = 0; S.slCount = 0;
            S.structState = ENUM_STRUCT_DIR.STRUCT_NEUTRAL;
            S.lastSHprice = 0.0; S.lastSHtime = Unix0; S.lastSHvalid = false;
            S.lastSLprice = 0.0; S.lastSLtime = Unix0; S.lastSLvalid = false;
            S.freshEvtDir = 0; S.freshEvtTime = Unix0; S.freshIsChoch = false;

            S.htfBias = ENUM_HTF_BIAS.HTF_NEUTRAL;
            S.htfStrength = 0.0; S.htfFresh = false;

            ReNew(S.zones); S.zoneCount = 0;
            ReNew(S.events); S.evHead = 0;

            for (int k = 0; k < ElsConstants.MAX_CANDIDATES; k++) ClearCandidate(S.cands[k]);
            S.candCount = 0;
            for (int a = 0; a < (int)ENUM_ARCHETYPE.ARCH_COUNT; a++)
                for (int d = 0; d < 2; d++)
                    S.coolUntil[a, d] = Unix0;

            S.regime = (int)ENUM_REGIME.REGIME_RANGING;
            S.regimeCand = (int)ENUM_REGIME.REGIME_RANGING;
            S.regimeCandBars = 0; S.regimeBars = 0;
            S.regimePending = false; S.regimeConf = 0.0;
            S.biasH4 = 0; S.biasH1 = 0; S.biasM5 = 0;
            S.biasH4Valid = false; S.biasH1Valid = false; S.biasM5Valid = false;
            S.mtfH4Stamp = Unix0; S.mtfH1Stamp = Unix0; S.mtfM5Stamp = Unix0;
            S.mtfAlign = 0.0; S.mtfAlignAbs = 0.0; S.mtfConflict = false;
            S.selfIdx = -1;
            S.fastRange = 0.0; S.slowRange = 0.0;
            S.liqAboveBest = 0.0; S.liqBelowBest = 0.0;
            S.liqAboveClass = (int)ENUM_LIQ_CLASS.LIQ_INTERNAL;
            S.liqBelowClass = (int)ENUM_LIQ_CLASS.LIQ_INTERNAL;
            S.liqAboveQ = 0.0; S.liqBelowQ = 0.0;
            ReNew(S.swTrack); S.swTrackCount = 0; S.swNextId = 0;

            ReNew(S.liq);
            Array.Clear(S.liqPoolPx, 0, S.liqPoolPx.Length);
            S.liqCount = 0; S.liqNextId = 1;
            S.liqTotalCreated = 0; S.liqTotalExpired = 0;
            S.liqLastRegBar = Unix0; S.liqLastTgtId = 0; S.liqLastTgtQual = 0.0;

            ReNew(S.sbreak);
            S.sbreakCount = 0; S.sbreakNextId = 1; S.sbreakTotal = 0;
            S.chochConfirmedTotal = 0;

            ReNew(S.disps);
            S.dispCount = 0; S.dispNextId = 1; S.dispTotal = 0;
            S.zoneIdNext = 0; S.ifvgCount = 0; S.ifvgIdNext = 0;

            for (int i = 0; i < 2; i++)
            {
                S.campPnl[i] = 0.0; S.campAdds[i] = 0;
                S.campLastEntry[i] = Unix0;
            }

            S.detToday = 0; S.execToday = 0;
            S.lastReject = ENUM_REJECT.REJ_NONE;
            S.lastRejectTime = Unix0;
            S.lastEventStr = ""; S.lastEventTime = Unix0;

            Array.Clear(S.spreadRing, 0, S.spreadRing.Length);
            S.spreadRingIdx = 0; S.spreadRingCount = 0;
            S.spreadLastSampleMs = 0;
            S.spreadPctile = 50.0;
            S.spreadSortStamp = Unix0;

            S.rsiH = MqlDefs.INVALID_HANDLE;
            S.atrH4H = MqlDefs.INVALID_HANDLE;
            S.vwapDay = 0.0; S.vwapDaySigma = 0.0; S.vwapDayValid = false;
            S.vwapDayAnchor = Unix0;
            S.vwapPV = 0.0; S.vwapVV = 0.0; S.vwapPV2 = 0.0;
            S.vwapSess = 0.0; S.vwapSessSigma = 0.0; S.vwapSessValid = false;
            S.vwapSessAnchor = Unix0;
            S.vwapSessPV = 0.0; S.vwapSessVV = 0.0; S.vwapSessPV2 = 0.0;
            S.atrPct = 50; S.atrPctValid = false;
            S.bbwPct = 50; S.bbwNow = 0.0; S.bbwPctValid = false;
            S.h4AtrPct = 50; S.h4AtrPctValid = false;
            S.divBull = false; S.divBullTime = Unix0;
            S.divBear = false; S.divBearTime = Unix0;
            S.rsRatio = 1.0; S.rsValid = false;
        }

        private Symbol SafeGetSymbol(string name)
        {
            try { return Symbols.GetSymbol(name); }
            catch { return null; }
        }

        private void ClearCandidate(SetupCandidate c)
        {
            c.arch = ENUM_ARCHETYPE.ARCH_NONE; c.dir = 0;
            c.state = ENUM_CAND_STATE.CAND_ACTIVE;
            c.created = Unix0; c.expires = Unix0;
            c.trig = ENUM_TRIG.TRIG_MARKET; c.trig_level = 0.0;
            c.entry_ref = 0.0; c.sl_struct = 0.0; c.invalidation = 0.0;
            c.tp2_target = 0.0; c.rr = 0.0;
            c.score = 0.0; c.tier = ENUM_TIER.TIER_NONE;
            c.pre_adj_score = 0.0;
            c.factors = new ConfluenceFactors();
            c.note = "";
            c.tele_logged = false; c.attempts = 0;
            c.reject_code = ENUM_REJECT.REJ_NONE;
            c.src_zone_id = 0; c.src_zone_high = 0.0; c.src_zone_low = 0.0;
            c.chain_id = 0; c.chain_len = 0; c.env_mod = 1.0;
            c.regime = (int)ENUM_REGIME.REGIME_RANGING;
            c.stage = (int)ENUM_CAND_STAGE.STAGE_DETECTED;
            c.sw_class = (int)ENUM_SWEEP_CLASS.SWCLS_NONE;
            c.pool_id = 0; c.sweep_id = 0; c.disp_id = 0; c.break_id = 0;
            c.react_score = 0.0; c.zone_q = 0.0;
            c.target_pool_id = 0;
            c.route = 0;
            c.aware_sizeX = 1.0;
            c.lateFired = false;
            c.latency = 0.0; c.ee_chase = 0.0;
        }

        private void CtxCreateHandles(SymCtx S)
        {
            if (!S.enabled) return;
            int si = S.selfIdx;
            try
            {
                _cSym[si] = SafeGetSymbol(S.sym);
                _cBarsM1[si] = MarketData.GetBars(TimeFrame.Minute, S.sym);
                _cBarsM15[si] = MarketData.GetBars(TimeFrame.Minute15, S.sym);
                if (_cSym[si] == null || _cBarsM1[si] == null || _cBarsM15[si] == null ||
                    _cBarsM1[si].Count < 30 || _cBarsM15[si].Count < 5)
                    throw new Exception("bars unavailable");
                // ATR/RSI are computed manually (exact Wilder parity with iATR/
                // iRSI); the int fields keep their MQL5 valid/invalid semantics.
                S.atrH = 1; S.atr15H = 1;
            }
            catch (Exception ex)
            {
                S.enabled = false;
                S.status = "NO ATR";
                DiagLog(ElsConstants.DIAG_WARN, S.canon,
                    "(" + S.sym + ") disabled - ATR handle failed, err=" + ex.Message);
                return;
            }
            try
            {
                _cBarsH4[si] = MarketData.GetBars(TimeFrame.Hour4, S.sym);
                if (_cBarsH4[si] == null || _cBarsH4[si].Count < 30)
                    throw new Exception("H4 bars unavailable");
                S.atrH4H = 1;
                S.rsiH = 1;
            }
            catch (Exception ex)
            {
                DiagLog(ElsConstants.DIAG_WARN, S.canon,
                    "(" + S.sym + ") RSI/H4-ATR handle failed - " +
                    "divergence and H4 regime checks degraded to fail-safe, err=" + ex.Message);
            }
            D3bEnsureTfBars();   // D3b (SR-030): M5/H1/D1 leases for the MTF engines
            try
            {
                _cBarsM5[si] = MarketData.GetBars(TimeFrame.Minute5, S.sym);
                _cBarsH1[si] = MarketData.GetBars(TimeFrame.Hour, S.sym);
                _cBarsD1[si] = MarketData.GetBars(TimeFrame.Daily, S.sym);
                if (_cBarsM5[si] == null || _cBarsH1[si] == null || _cBarsD1[si] == null)
                    throw new Exception("M5/H1/D1 bars unavailable");
            }
            catch (Exception ex)
            {
                DiagLog(ElsConstants.DIAG_WARN, S.canon,
                    "(" + S.sym + ") M5/H1/D1 lease failed - " +
                    "MTF bias degrades to fail-safe neutral, err=" + ex.Message);
            }
            D4LeaseDocBars(S);   // D4a: doctrine-TF + doctrine-HTF leases for SMC15
        }

        // Exact Wilder ATR over a newest-first bar list, evaluated at the last
        // CLOSED bar ([1]) - matches MQL5 CopyBuffer(atrH,0,1,2)[0] bit-for-bit
        // given identical bars (seeded SMA over the oldest `period` TRs, then
        // Wilder smoothing forward). Returns 0 when history is insufficient.
        private double AtrWilder(List<MqlRates> bars, int period)
        {
            if (bars == null || period < 1) return 0.0;
            int closed = bars.Count - 1;   // exclude forming bar [0]
            if (closed < period + 2) return 0.0;
            int last = closed - 1;
            int first = last - period + 1;
            if (first < 2) return 0.0;
            double sum = 0.0;
            for (int i = first; i <= last; i++)
                sum += TrueRange(bars[i].High, bars[i].Low, bars[i + 1].Close);
            double atr = sum / period;
            for (int i = first - 1; i >= 1; i--)
                atr = (atr * (period - 1) + TrueRange(bars[i].High, bars[i].Low, bars[i + 1].Close)) / period;
            return atr;
        }

        private double TrueRange(double h, double l, double pc)
        {
            return Math.Max(h - l, Math.Max(Math.Abs(h - pc), Math.Abs(l - pc)));
        }

        // ================= UNIVERSE BUILD (MQL5:13637+) =================
        private int ParseRiskOverrides(List<string> names, List<double> pcts)
        {
            names.Clear(); pcts.Clear();
            string s = InpSymbolRiskOverrides;
            if (MqlString.StringLen(s) == 0) return 0;
            var parts = new List<string>();
            MqlString.StringSplit(s, (ushort)';', parts);
            foreach (string raw in parts)
            {
                if (MqlString.StringLen(raw) == 0) continue;
                string t = MqlString.StringTrimLeft(MqlString.StringTrimRight(raw));
                var kv = new List<string>();
                if (MqlString.StringSplit(t, (ushort)'=', kv) != 2) continue;
                string key = MqlString.StringTrimRight(kv[0]);
                double p = MqlString.StringToDouble(kv[1]);
                if (p <= 0.0 || p > 5.0) continue;
                names.Add(key); pcts.Add(p);
            }
            return names.Count;
        }

        private void ParseSymbolList(string list, List<string> output)
        {
            output.Clear();
            string s = list;
            if (MqlString.StringLen(s) == 0) return;
            MqlString.StringReplace(ref s, ";", ",");
            var tmp = new List<string>();
            MqlString.StringSplit(s, (ushort)',', tmp);
            foreach (string raw in tmp)
            {
                string t = MqlString.StringTrimLeft(MqlString.StringTrimRight(raw));
                if (MqlString.StringLen(t) > 0) output.Add(t);
            }
        }

        private bool AddUniverseEntry(string canonical, double riskOverride)
        {
            if (g_symCount >= ElsConstants.MAX_SYMBOLS) return false;
            for (int i = 0; i < g_symCount; i++)
                if (g_ctx[i].canon == canonical) return false;
            string why;
            string resolved = ResolveSymbol(canonical, out why);
            if (AC_DedupeResolved(canonical, resolved, riskOverride) >= 0) return false;
            ENUM_SYM_CLASS cls = SymClassOf(canonical);
            InitSymCtx(g_ctx[g_symCount], canonical, resolved, cls, true, false, riskOverride);
            g_ctx[g_symCount].selfIdx = g_symCount;
            if (resolved == "")
                DiagLog(ElsConstants.DIAG_WARN, canonical, "DISABLED - " + why);
            else
                CtxCreateHandles(g_ctx[g_symCount]);
            g_symCount++;
            return true;
        }

        private void BuildUniverse()
        {
            g_symCount = 0;
            g_chartCtxIdx = -1;
            var ovrNames = new List<string>();
            var ovrPcts = new List<double>();
            int nOvr = ParseRiskOverrides(ovrNames, ovrPcts);
            var names = new List<string>();
            var fx = new List<string>();
            ParseSymbolList(InpFXPairsCoreV68, fx);
            foreach (string x in fx)
                if (MqlString.StringLen(x) > 0 && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(x);
            var idx = new List<string>();
            ParseSymbolList(InpIdxCoreV65, idx);
            foreach (string x in idx)
                if (MqlString.StringLen(x) > 0 && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(x);
            var cust = new List<string>();
            ParseSymbolList(InpCustomSymbolList, cust);
            foreach (string x in cust)
                if (MqlString.StringLen(x) > 0 && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(x);
            var syn = new List<string>();
            ParseSymbolList(InpSynList, syn);
            foreach (string x in syn)
                if (MqlString.StringLen(x) > 0 && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(x);
            if (InpIncludeChartSymbol || !InpMultiSymbol)
            {
                string cs = Symbol.Name;
                bool present = false;
                foreach (string x in names) if (x == cs) { present = true; break; }
                if (!present && names.Count < ElsConstants.MAX_SYMBOLS * 2) names.Add(cs);
                for (int i = names.Count - 1; i > 0; i--)
                    if (names[i] == cs)
                    {
                        for (int j = i; j > 0; j--) names[j] = names[j - 1];
                        names[0] = cs;
                        break;
                    }
            }
            for (int i = 0; i < names.Count && g_symCount < ElsConstants.MAX_SYMBOLS; i++)
            {
                double rov = 0.0;
                for (int k = 0; k < nOvr; k++)
                    if (ovrNames[k] == names[i]) { rov = ovrPcts[k]; break; }
                AddUniverseEntry(names[i], rov);
                if (g_chartCtxIdx < 0 && g_symCount > 0 && g_ctx[g_symCount - 1].sym == Symbol.Name)
                    g_chartCtxIdx = g_symCount - 1;
            }
            AC_ApplyActiveCap();
            if (!InpMultiSymbol)
                for (int i = 0; i < g_symCount; i++)
                    if (i != g_chartCtxIdx) g_ctx[i].scanEnabled = false;
        }

        private int EnsureCtxForSymbol(string sym)
        {
            int i = FindCtxBySymbol(sym);
            if (i >= 0) return i;
            if (g_symCount >= ElsConstants.MAX_SYMBOLS) return -1;
            ENUM_SYM_CLASS cls = SymClassOf(sym);
            InitSymCtx(g_ctx[g_symCount], sym, sym, cls, false, true, 0.0);
            g_ctx[g_symCount].selfIdx = g_symCount;
            CtxCreateHandles(g_ctx[g_symCount]);
            int idx2 = g_symCount;
            g_symCount++;
            _log.Print("ELS3 RECOVERY: managed-only context created for unlisted symbol " + sym);
            return idx2;
        }

        private void PrintUniverseTable()
        {
            _log.Print("ELS3 UNIVERSE: broker='" + g_brokerName + "'  suffix='" + g_symSuffix +
                "'  prefix='" + g_symPrefix + "'");
            string scanList = "", capList = "", disList = "", priList = "";
            int nScan = 0, nCap = 0, nDis = 0;
            for (int i = 0; i < g_symCount; i++)
            {
                string row = MqlString.StringFormat("[%d]%s/%s/%.2f%%",
                    i, g_ctx[i].canon, g_ctx[i].sym, EffectiveRiskPct(g_ctx[i]));
                if (!g_ctx[i].enabled)
                {
                    if (nDis > 0) disList += " ";
                    disList += row; nDis++;
                    continue;
                }
                if (g_ctx[i].scanEnabled)
                {
                    if (nScan > 0) scanList += " ";
                    scanList += row; nScan++;
                    continue;
                }
                if (nCap > 0) capList += " ";
                capList += row; nCap++;
            }
            for (int i = 0; i < g_symCount; i++)
            {
                if (!g_ctx[i].enabled) continue;
                if (!AC_IsPriority(i)) continue;
                if (MqlString.StringLen(priList) > 0) priList += " ";
                priList += g_ctx[i].canon;
            }
            _log.Print("ELS3 UNIVERSE SCANNING (order = cap rank, " + nScan + "): " + scanList);
            _log.Print("ELS3 UNIVERSE CAPPED (not scanned - raise InpMaxSymbolsScan or add to InpACPriorityList, " + nCap + "): " + capList);
            _log.Print("ELS3 UNIVERSE DISABLED (unresolved at this broker, " + nDis + "): " + disList);
            _log.Print("ELS3 UNIVERSE PRIORITY (chart/metals/list - ranked ahead of the cap): " + priList);
            _log.Print("ELS3 UNIVERSE: " + nScan + " symbol(s) actively scanning across " +
                g_symCount + " contexts");
        }

        // ================= AC REGISTRY SUBMODULE (MQL5:8732+) =================
        private int AC_FindCtxByResolved(string resolved)
        {
            if (MqlString.StringLen(resolved) == 0) return -1;
            for (int i = 0; i < g_symCount; i++)
                if (g_ctx[i].sym == resolved) return i;
            return -1;
        }

        private bool AC_NameInList(string name, string list)
        {
            if (MqlString.StringLen(list) == 0 || MqlString.StringLen(name) == 0) return false;
            string u = MqlString.StringToUpper(name);
            string l = list;
            MqlString.StringReplace(ref l, ";", ",");
            MqlString.StringReplace(ref l, " ", "");
            var parts = new List<string>();
            MqlString.StringSplit(l, (ushort)',', parts);
            foreach (string raw in parts)
            {
                string p = MqlString.StringToUpper(raw);
                if (MqlString.StringLen(p) == 0) continue;
                if (u == p) return true;
                if (MqlString.StringFind(u, p) == 0 && MqlString.StringLen(u) <= MqlString.StringLen(p) + 4) return true;
            }
            return false;
        }

        private bool AC_IsPriority(int i)
        {
            if (i < 0 || i >= g_symCount) return false;
            if (i == g_chartCtxIdx) return true;
            if (AC_NameInList(g_ctx[i].canon, InpACPriorityList)) return true;
            if (AC_NameInList(g_ctx[i].sym, InpACPriorityList)) return true;
            if (InpACPriorityMetals && g_ctx[i].cls == ENUM_SYM_CLASS.SYM_METAL) return true;
            return false;
        }

        private int AC_DedupeResolved(string canonical, string resolved, double riskOverride)
        {
            if (!InpACEnable) return -1;
            int idx = AC_FindCtxByResolved(resolved);
            if (idx < 0) return -1;
            if (riskOverride > 0.0 && g_ctx[idx].riskOverride <= 0.0)
                g_ctx[idx].riskOverride = riskOverride;
            g_acAliasN++;
            DiagLog(ElsConstants.DIAG_SYS, resolved, "REGISTRY alias '" + canonical +
                "' resolves to existing context [" + idx + "] '" + g_ctx[idx].canon +
                "' - no duplicate context created");
            return idx;
        }

        private void AC_ApplyActiveCap()
        {
            int cap = Math.Max(1, InpMaxSymbolsScan);
            if (!InpACEnable)
            {
                int act = 0;
                for (int i = 0; i < g_symCount; i++)
                {
                    if (!g_ctx[i].enabled || !g_ctx[i].scanEnabled) continue;
                    act++;
                    if (act > cap)
                    {
                        g_ctx[i].scanEnabled = false;
                        g_ctx[i].status = "CAP";
                    }
                }
                if (g_chartCtxIdx >= 0 && g_chartCtxIdx < g_symCount && g_ctx[g_chartCtxIdx].enabled)
                {
                    g_ctx[g_chartCtxIdx].scanEnabled = true;
                    if (g_ctx[g_chartCtxIdx].status == "CAP") g_ctx[g_chartCtxIdx].status = "OK";
                }
                return;
            }
            var order = new List<int>();
            for (int pass = 0; pass < 2; pass++)
                for (int i = 0; i < g_symCount && order.Count < ElsConstants.MAX_SYMBOLS; i++)
                {
                    if (!g_ctx[i].enabled || !g_ctx[i].scanEnabled) continue;
                    bool pri = AC_IsPriority(i);
                    if ((pass == 0) == pri) order.Add(i);
                }
            for (int k = 0; k < order.Count; k++)
            {
                int i = order[k];
                if (k >= cap)
                {
                    g_ctx[i].scanEnabled = false;
                    g_ctx[i].status = "CAP";
                    DiagLog(ElsConstants.DIAG_SYS, g_ctx[i].sym,
                        "REGISTRY active-symbol cap " + cap +
                        " reached: scanning disabled (raise InpMaxSymbolsScan or list it in InpACPriorityList)");
                }
            }
            if (g_chartCtxIdx >= 0 && g_chartCtxIdx < g_symCount && g_ctx[g_chartCtxIdx].enabled)
            {
                g_ctx[g_chartCtxIdx].scanEnabled = true;
                if (g_ctx[g_chartCtxIdx].status == "CAP") g_ctx[g_chartCtxIdx].status = "OK";
            }
            string rank = "";
            for (int k = 0; k < order.Count && k < 12; k++)
            {
                if (k > 0) rank += " ";
                rank += g_ctx[order[k]].canon;
            }
            DiagLog(ElsConstants.DIAG_SYS, "-", "REGISTRY cap rank (priority first, configured order behind): " + rank);
        }

        // ================= DATA FEED (MQL5:17181+) =================
        private bool UpdateMarketData(SymCtx S)
        {
            S.newM1 = false;
            S.newM15 = false;
            int si = S.selfIdx;
            Symbol cs = (si >= 0 && si < ElsConstants.MAX_SYMBOLS) ? _cSym[si] : null;
            if (cs == null) cs = SafeGetSymbol(S.sym);
            if (cs == null)
            {
                S.dataOK = false;
                S.lastDiag = "no_tick";
                return false;
            }
            DateTime now = TimeCurrent();
            double prevBid = S.tick.Bid;
            double prevAsk = S.tick.Ask;
            var tk = new MqlTick();
            tk.Time = now;
            tk.Bid = cs.Bid;
            tk.Ask = cs.Ask;
            tk.Last = 0;
            tk.Volume = 0;
            tk.TimeMsc = MqlTime.ToUnixMs(now);
            tk.Flags = 0;
            S.tick = tk;
            if (S.tick.Bid <= 0.0 || S.tick.Ask <= 0.0)
            {
                S.dataOK = false;
                S.lastDiag = "bad_tick";
                return false;
            }
            // SR-015: cTrader exposes no per-tick timestamp for satellite symbols;
            // staleness = no QUOTE CHANGE within the window (fail-closed).
            if (si >= 0 && si < ElsConstants.MAX_SYMBOLS)
            {
                if (_lastQuoteT[si] == Unix0 || tk.Bid != prevBid || tk.Ask != prevAsk)
                    _lastQuoteT[si] = now;
                S.staleSec = MqlTime.ToUnix(now) - MqlTime.ToUnix(_lastQuoteT[si]);
                if (S.staleSec < 0) S.staleSec = 0;
            }
            else
                S.staleSec = 0;

            Bars b1 = (si >= 0 && si < ElsConstants.MAX_SYMBOLS) ? _cBarsM1[si] : null;
            if (b1 != null && b1.Count > 0)
            {
                DateTime t1 = b1.LastBar.OpenTime;
                if (t1 != S.lastM1Bar || S.m1.Count < 30)
                {
                    if (!CopyBarsNewestFirst(b1, ElsConstants.M1_HISTORY, S.m1) || S.m1.Count < 30)
                    {
                        S.dataOK = false;
                        S.lastDiag = "m1_copy";
                        return false;
                    }
                    S.newM1 = true;
                }
            }
            else
            {
                S.dataOK = false;
                S.lastDiag = "m1_copy";
                return false;
            }

            Bars b15 = (si >= 0 && si < ElsConstants.MAX_SYMBOLS) ? _cBarsM15[si] : null;
            if (b15 != null && b15.Count > 0)
            {
                DateTime t15 = b15.LastBar.OpenTime;
                if (t15 != S.lastM15Bar || S.m15.Count < 5)
                {
                    if (!CopyBarsNewestFirst(b15, ElsConstants.M15_HISTORY, S.m15) || S.m15.Count < 5)
                        S.lastDiag = "m15_copy";   // NON-FATAL: HTF goes soft-neutral
                    else
                        S.newM15 = true;
                }
            }
            else
                S.lastDiag = "m15_copy";

            RefreshTfSeries(S, si, _cBarsM5, ElsConstants.M5_HISTORY, S.m5,   // D3b (SR-030)
                ref S.lastM5Bar, ref S.newM5, "m5_copy", 12);
            RefreshTfSeries(S, si, _cBarsH1, ElsConstants.H1_HISTORY, S.h1,
                ref S.lastH1Bar, ref S.newH1, "h1_copy", 12);
            RefreshTfSeries(S, si, _cBarsH4, ElsConstants.H4_HISTORY, S.h4,
                ref S.lastH4Bar, ref S.newH4, "h4_copy", 12);
            RefreshTfSeries(S, si, _cBarsD1, ElsConstants.D1_HISTORY, S.d1,
                ref S.lastD1Bar, ref S.newD1, "d1_copy", 2);
            RefreshTfSeries(S, si, _cBarsDoc, ElsConstants.M15_HISTORY, S.mDoc,   // D4a
                ref S.lastDocBar, ref S.newDoc, "doc_copy", 12);
            RefreshTfSeries(S, si, _cBarsHtf, ElsConstants.H1_HISTORY, S.mHtf,
                ref S.lastHtfBar, ref S.newHtf, "htf_copy", 12);

            int atrPeriod = Math.Max(2, InpATRPeriod);
            if (S.newM1 && S.atrH != MqlDefs.INVALID_HANDLE)
            {
                double v = AtrWilder(S.m1, atrPeriod);
                if (v > 0.0)
                {
                    S.atr = v;
                    S.atrFresh = true;
                }
                else
                    S.atrFresh = false;
            }
            if (S.newM15 && S.atr15H != MqlDefs.INVALID_HANDLE)
            {
                double v15 = AtrWilder(S.m15, atrPeriod);
                if (v15 > 0.0) S.atr15 = v15;
            }

            S.dataOK = true;
            return true;
        }

        // cTrader Bars are oldest-first; the engine reads newest-first ([0]=forming).
        private bool CopyBarsNewestFirst(Bars bars, int want, List<MqlRates> dest)
        {
            dest.Clear();
            if (bars == null || bars.Count == 0) return false;
            int n = Math.Min(want, bars.Count);
            for (int k = 0; k < n; k++)
            {
                Bar b = bars[bars.Count - 1 - k];
                var r = new MqlRates();
                r.Time = b.OpenTime;
                r.Open = b.Open; r.High = b.High; r.Low = b.Low; r.Close = b.Close;
                r.TickVolume = b.TickVolume;
                r.Spread = 0;         // cTrader Bar exposes no per-bar spread
                r.RealVolume = 0;
                dest.Add(r);
            }
            return true;
        }

        private void BackfillHistory(SymCtx S)
        {
            S.warmupDone = true;
            int n = S.m1.Count;
            int maxBf = (int)Math.Min(ElsConstants.BACKFILL_BARS, n - 4);
            if (maxBf < 2) return;
            for (int i = maxBf; i >= 1; i--)
                ProcessClosedBar(S, i);
            if (S.m1.Count >= 2)
                S.lastEngBar = S.m1[1].Time;
            UpdateDynamicIndicators(S);
            UpdateMTFContext(S);
            DiagLog(ElsConstants.DIAG_SYS, S.sym, "warm-up backfill complete - " + maxBf +
                " M1 bars replayed, swings " + S.shCount + "H/" +
                S.slCount + "L, zones " + S.zoneCount +
                ", struct=" + StructDirToString(S.structState) +
                ", htf=" + BiasToString(S.htfBias));
        }

        private string BiasToString(ENUM_HTF_BIAS b)
        {
            if ((int)b > 0) return "BULL";
            if ((int)b < 0) return "BEAR";
            return "NEUTRAL";
        }

        private string StructDirToString(ENUM_STRUCT_DIR s)
        {
            if ((int)s > 0) return "BULL";
            if ((int)s < 0) return "BEAR";
            return "NEUTRAL";
        }
    }
}
