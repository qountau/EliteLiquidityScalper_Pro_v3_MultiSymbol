// D4d — VOLUME PROFILE ENGINE + ARCH_VA_REV detector (F-063; §35).
// Ports MQL5:6566-6591 (InpVP* inputs — codegen'd in Parameters),
// 6643-6990 (CVolProfile + VP registry), 8050-8064 (FP registry slice:
// g_fpEng + FP_Eng), 8088-8210 (VP_Init/Deinit/OnPass), 22783-22972
// (DetectVAReversal, v4.97 [VP-4] video entry model).
// CFPEngine FP-slice: TRUE ports of exactly the 12 accessors + AvgVolume
// + backing fields the VA detector consumes (MQL5:7035-7155, 7729-7741).
// The class is partial: the FlowForge phase adds the engine body
// (warm-up/finalize/signals/telemetry) and builds engines in FP_Init;
// until then FP_Eng returns null and the detector runs its MQL5-defined
// no-FP path (trap + M1 control-shift fallback) — degraded mode, never
// a stub.
// C# mapping note: MQL5 `input` globals are visible inside class methods;
// C# nested classes have no outer this, so the six consumed inputs ride
// as explicit method parameters (Setup/DeriveLevels/NearestLevel/
// FoldFormingPreview), passed live from Inp* at every call site — same
// values MQL5 reads, zero staleness. The MQL5 `base` field is spelled
// @base (reserved word; same identifier).
// DEFERRED (own phases, never stubs): CFPEngine body + FP_Init/Deinit/
// OnPass (FlowForge phase), VP_Draw* visuals (D9 viz), g_vpArchFired feed
// (D6 entry path), InpVPCoolMinV97 enforcement (D6, MQL5:26594).
//
// cTrader mappings: MQL5 datetime-0 -> Unix0 in Robot code (SR-036) /
// default(DateTime) inside the standalone classes; ArrayResize <->
// System.Array.Resize (identical preserve + zero-fill); Print ->
// _log.Print; (datetime)seconds -> AddSeconds.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:6667. v4.97 [VP-1]: per-symbol session volume profile.
        // (CLASS, not struct: heap-allocated via new like CFPEngine.)
        public class CVolProfile
        {
            public string sym;
            public int si;                // owning context index
            public bool ready;
            public DateTime sessDay;           // session day key (reset anchor)
            public DateTime lastFoldedBar;     // last CLOSED M1 bar folded (O(1) guard)
            public double rowH;              // row height, price units
            public double @base;             // bottom row price (MQL5: base)
            public int nRows;             // rows in use
            public double[] rows = new double[0];   // volume per row (parallel to base + i*rowH)
            public double totVol;            // session total volume folded
            // derived (cached until next committed fold)
            public bool lvlOk;
            public double poc, vah, val;
            public double[] hvn = new double[ElsConstants.VP_LEVELS_MAX];
            public double[] hvnVol = new double[ElsConstants.VP_LEVELS_MAX];
            public int hvnN;
            public double[] lvn = new double[ElsConstants.VP_LEVELS_MAX];
            public double[] lvnVol = new double[ElsConstants.VP_LEVELS_MAX];
            public int lvnN;
            // forming-minute preview (sub-clock fold, never committed)
            public DateTime prevBar;
            public double[] prevRows = new double[0];   // rows snapshot before the preview fold
            public int prevN;
            public double prevTot;
            public bool prevActive;
            public long folds;             // telemetry: committed folds
            public long previews;          // telemetry: preview folds (sub-clock)

            // --- lifecycle -------------------------------------------------
            public void Setup(string symbol, int idx, double tickSize, int rowTicks)
            {
                sym = symbol; si = idx; ready = false;
                sessDay = default(DateTime); lastFoldedBar = default(DateTime);
                double t = (tickSize > 0.0) ? tickSize : 0.0001;
                int mult = MqlMath.MathMax(1, rowTicks);
                rowH = t * mult;
                @base = 0.0; nRows = 0;
                Array.Resize(ref rows, 0);
                totVol = 0.0;
                lvlOk = false;
                poc = vah = val = 0.0;
                hvnN = 0; lvnN = 0;
                prevBar = default(DateTime); prevN = 0; prevTot = 0.0; prevActive = false;
                Array.Resize(ref prevRows, 0);
                folds = 0; previews = 0;
            }

            // O(1) row-range fold of one bar's volume across [lo..hi] rows
            // (classic TPO-style spread: volume divided across touched rows).
            public void FoldRange(double lo, double hi, double vol)
            {
                if (vol <= 0.0 || hi < lo) return;
                if (nRows == 0)
                {
                    @base = MqlMath.MathFloor(lo / rowH) * rowH;
                    nRows = 1;
                    Array.Resize(ref rows, 1);
                    rows[0] = 0.0;
                }
                int i0 = (int)MqlMath.MathFloor((lo - @base) / rowH);
                int i1 = (int)MqlMath.MathFloor((hi - @base) / rowH);
                if (i0 < 0 || i1 >= ElsConstants.VP_MAX_ROWS)
                {
                    // out-of-grid: session price range exceeded 512 rows - widen
                    // by shifting the base down only if the low side grew; if the
                    // high side grew beyond the cap, drop that volume (bounded).
                    if (i0 < 0)
                    {
                        int add = -i0;
                        if (nRows + add > ElsConstants.VP_MAX_ROWS) { add = ElsConstants.VP_MAX_ROWS - nRows; }
                        if (add <= 0) return;
                        Array.Resize(ref rows, nRows + add);
                        for (int i = nRows - 1; i >= 0; i--) rows[i + add] = rows[i];
                        for (int j = 0; j < add; j++) rows[j] = 0.0;
                        @base -= add * rowH;
                        nRows += add;
                        i0 = 0;
                        i1 = (int)MqlMath.MathFloor((hi - @base) / rowH);
                    }
                    else return;
                }
                if (i1 < i0) i1 = i0;
                if (i1 >= nRows)
                {
                    int add = i1 - nRows + 1;
                    if (nRows + add > ElsConstants.VP_MAX_ROWS) { add = ElsConstants.VP_MAX_ROWS - nRows; i1 = nRows + add - 1; }
                    if (add <= 0) return;
                    Array.Resize(ref rows, nRows + add);
                    for (int j = nRows; j < nRows + add; j++) rows[j] = 0.0;
                    nRows += add;
                }
                double share = vol / (double)(i1 - i0 + 1);
                for (int k = i0; k <= i1; k++) rows[k] += share;
            }

            // Fold ONE closed M1 bar (O(1)). New day -> reset first.
            public void FoldClosedBar(DateTime barTime, DateTime dayKey,
                                      double lo, double hi, double vol)
            {
                if (dayKey != sessDay)
                {
                    sessDay = dayKey;
                    nRows = 0; totVol = 0.0; lvlOk = false;
                    Array.Resize(ref rows, 0);
                    lastFoldedBar = default(DateTime);
                    prevActive = false; prevBar = default(DateTime);   // stale preview dies at rollover
                }
                if (barTime <= lastFoldedBar) return;  // O(1) guard: fold each bar once
                DropPreview();                        // v4.97 fix: remove the forming-minute preview first
                lastFoldedBar = barTime;
                FoldRange(lo, hi, vol);
                totVol += vol;
                folds++;
                lvlOk = false;                        // levels re-derive on demand
            }

            // v4.97 [VP-2]: fold the FORMING minute's partial volume for a live
            // preview. Snapshot first; the next preview restores the snapshot
            // first, so the forming minute never accumulates. Restore happens
            // lazily - preview state self-heals even if a preview pass is missed.
            public void FoldFormingPreview(DateTime formingTime, double lo,
                                           double hi, double vol, bool subClockFold)
            {
                if (vol <= 0.0 || !subClockFold) return;
                if (sessDay == default(DateTime)) return;   // nothing committed yet - preview on empty grid is noise
                if (prevActive && prevBar == formingTime)
                {
                    // same forming minute: ACCUMULATE this sub-bar onto the preview
                    // (prevRows stays the pre-forming COMMITTED snapshot)
                }
                else
                {
                    // new forming minute (or first preview): drop any stale preview
                    // (its minute is closing - FoldClosedBar will commit the full
                    // bar), then snapshot the clean committed state
                    if (prevActive)
                    {
                        Array.Resize(ref rows, prevN);
                        for (int i = 0; i < prevN; i++) rows[i] = prevRows[i];
                        nRows = prevN; totVol = prevTot;
                    }
                    Array.Resize(ref prevRows, nRows);
                    for (int i = 0; i < nRows; i++) prevRows[i] = rows[i];
                    prevN = nRows; prevTot = totVol; prevBar = formingTime;
                    prevActive = true;
                }
                FoldRange(lo, hi, vol);
                totVol += vol;
                lvlOk = false;
                previews++;
            }

            // Drop any active preview (call before reading levels after a bar
            // closes so a stale preview never leaks into committed state).
            public void DropPreview()
            {
                if (!prevActive) return;
                Array.Resize(ref rows, prevN);
                for (int i = 0; i < prevN; i++) rows[i] = prevRows[i];
                nRows = prevN; totVol = prevTot;
                prevActive = false; prevBar = default(DateTime); lvlOk = false;
            }

            // Derive POC / VAH / VAL / HVN / LVN (cached). O(nRows) once per
            // committed fold, nRows bounded by VP_MAX_ROWS.
            public void DeriveLevels(int vaPct, int hvnRatio, int lvnRatio, int hvnMax, int lvnMax)
            {
                if (lvlOk) return;
                poc = vah = val = 0.0; hvnN = 0; lvnN = 0;
                lvlOk = (nRows > 0 && totVol > 0.0);
                if (!lvlOk) return;
                int pocI = 0; double best = -1.0;
                for (int i = 0; i < nRows; i++)
                    if (rows[i] > best) { best = rows[i]; pocI = i; }
                poc = @base + (pocI + 0.5) * rowH;

                // value area: two-sided expansion around POC until
                // >= vaPct% of session volume (classic algorithm).
                double va = rows[pocI];
                int up = pocI, dn = pocI;
                double target = totVol * MqlMath.Clamp(vaPct / 100.0, 0.5, 0.95);
                while (va < target && (up < nRows - 1 || dn > 0))
                {
                    double upV = (up < nRows - 1) ? rows[up + 1] : -1.0;
                    double dnV = (dn > 0) ? rows[dn - 1] : -1.0;
                    if (upV >= dnV) { up++; va += (upV > 0.0 ? upV : 0.0); }
                    else { dn--; va += (dnV > 0.0 ? dnV : 0.0); }
                }
                vah = @base + (up + 1.0) * rowH;
                val = @base + (double)dn * rowH;

                // HVN / LVN from mean row volume (exclude empty tail rows)
                double mean = totVol / (double)nRows;
                if (mean > 0.0)
                {
                    int run = 0;
                    for (int i = 0; i < nRows; i++)
                    {
                        bool hvnR = (rows[i] >= mean * hvnRatio / 100.0);
                        bool lvnR = (rows[i] > 0.0 && rows[i] <= mean * lvnRatio / 100.0);
                        if (hvnR) run++; else run = 0;
                        if (hvnR && run >= 2 && hvnN < ElsConstants.VP_LEVELS_MAX &&
                            (hvnN == 0 || @base + (i + 0.5) * rowH != hvn[hvnN - 1]))
                        {
                            // keep the strongest nodes: replace the weakest if full
                            double p = @base + (i + 0.5) * rowH;
                            if (hvnN < hvnMax) { hvn[hvnN] = p; hvnVol[hvnN] = rows[i]; hvnN++; }
                            else
                            {
                                int wk = 0;
                                for (int w = 1; w < hvnN; w++) if (hvnVol[w] < hvnVol[wk]) wk = w;
                                if (rows[i] > hvnVol[wk]) { hvn[wk] = p; hvnVol[wk] = rows[i]; }
                            }
                        }
                    }
                    // LVN: thinnest rows that are NOT inside the value area
                    run = 0;
                    for (int i = 0; i < nRows; i++)
                    {
                        double p = @base + (i + 0.5) * rowH;
                        bool inVA = (p <= vah && p >= val);
                        bool lvnC = (rows[i] > 0.0 && !inVA &&
                                     rows[i] <= mean * lvnRatio / 100.0);
                        if (lvnC) run++; else run = 0;
                        if (lvnC && run >= 1 && lvnN < ElsConstants.VP_LEVELS_MAX && lvnN < lvnMax * 3)
                        {
                            lvn[lvnN] = p; lvnVol[lvnN] = rows[i]; lvnN++;
                        }
                    }
                }
            }

            // Nearest tradable level of the requested kinds (bitmask:
            // 1=POC 2=VAH 4=VAL 8=HVN 16=LVN). Fills lvl; true when any level
            // of an enabled kind exists. Straight best-distance scan.
            public bool NearestLevel(double px, int mask, VPLevel lvl,
                                     int vaPct, int hvnRatio, int lvnRatio, int hvnMax, int lvnMax)
            {
                DeriveLevels(vaPct, hvnRatio, lvnRatio, hvnMax, lvnMax);
                if (!lvlOk) return false;
                bool found = false;
                double bestD = double.MaxValue;
                if ((mask & 1) != 0 && poc > 0.0)
                { double d = MqlMath.MathAbs(px - poc); if (d < bestD) { bestD = d; lvl.kind = 0; lvl.price = poc; lvl.vol = 0.0; found = true; } }
                if ((mask & 2) != 0 && vah > 0.0)
                { double d = MqlMath.MathAbs(px - vah); if (d < bestD) { bestD = d; lvl.kind = 1; lvl.price = vah; lvl.vol = 0.0; found = true; } }
                if ((mask & 4) != 0 && val > 0.0)
                { double d = MqlMath.MathAbs(px - val); if (d < bestD) { bestD = d; lvl.kind = 2; lvl.price = val; lvl.vol = 0.0; found = true; } }
                if ((mask & 8) != 0)
                    for (int h = 0; h < hvnN; h++)
                    {
                        double d = MqlMath.MathAbs(px - hvn[h]);
                        if (d < bestD) { bestD = d; lvl.kind = 3; lvl.price = hvn[h]; lvl.vol = hvnVol[h]; found = true; }
                    }
                if ((mask & 16) != 0)
                    for (int l = 0; l < lvnN; l++)
                    {
                        double d = MqlMath.MathAbs(px - lvn[l]);
                        if (d < bestD) { bestD = d; lvl.kind = 4; lvl.price = lvn[l]; lvl.vol = lvnVol[l]; found = true; }
                    }
                return found;
            }

            public string LevelKindStr(int k)
            {
                switch (k)
                {
                    case 0: return "POC";
                    case 1: return "VAH";
                    case 2: return "VAL";
                    case 3: return "HVN";
                    case 4: return "LVN";
                }
                return "?";
            }
        }

        // === PART 2: CFPEngine FP-slice + registries + VP lifecycle ===

        // MQL5:7035. PARTIAL: FlowForge footprint sensor - D4d ports the
        // backing fields + read accessors the VA_REV detector consumes
        // (verbatim bodies, MQL5:7129-7155 + 7729-7741). The FlowForge phase
        // adds the engine body (Init/OnPass/FinalizeBar/Signals/telemetry) in
        // a second file part; FP_Init builds engines there. Until then FP_Eng
        // returns null and the VA detector runs its MQL5-defined no-FP path.
        public partial class CFPEngine
        {
            private string m_sym;
            private int m_si;
            private int m_state;               // 0 warm-up pending, 1 live, 2 dead (no tick feed)
            private int m_ps;                  // footprint bar seconds (v4.96: may be a sub-M1 sub-bar clock)
            private FPBar[] m_hist = new FPBar[ElsConstants.FP_HIST_SIZE];
            private int m_cnt;
            private int m_sigDir;              // last evaluated flow signal direction (0 = none)
            private int m_sigScore;            // its confluence score (2..5)
            private DateTime m_sigTime;
            private int m_minScore;            // effective min confluence score

            public CFPEngine(string sym, int si, int fpTFSecUnused, int minScore)
            {
                m_sym = sym;
                m_si = si;
                m_state = 0;
                m_ps = 60;
                m_cnt = 0;
                m_sigDir = 0;
                m_sigScore = 0;
                m_sigTime = default(DateTime);
                m_minScore = minScore;
            }

            public string Sym() { return m_sym; }
            public int State() { return m_state; }
            public int BarSec() { return m_ps; }
            public int MinScore() { return m_minScore; }
            public int SigDir() { return m_sigDir; }
            public int SigScore() { return m_sigScore; }
            public DateTime SigTime() { return m_sigTime; }
            public bool LastAbsL() { return (m_cnt > 0) ? m_hist[0].absL : false; }
            public bool LastAbsS() { return (m_cnt > 0) ? m_hist[0].absS : false; }
            public bool LastAbsLAt(int i) { return (i >= 0 && i < m_cnt) ? m_hist[i].absL : false; }
            public bool LastAbsSAt(int i) { return (i >= 0 && i < m_cnt) ? m_hist[i].absS : false; }
            public double HistDelta(int i) { return (i >= 0 && i < m_cnt) ? m_hist[i].delta : 0.0; }
            public double HistVol(int i) { return (i >= 0 && i < m_cnt) ? m_hist[i].vol : 0.0; }
            public double HistHigh(int i) { return (i >= 0 && i < m_cnt) ? m_hist[i].high : 0.0; }
            public double HistLow(int i) { return (i >= 0 && i < m_cnt) ? m_hist[i].low : 0.0; }
            public int HistN() { return m_cnt; }
            public double AvgVolAt(int bars) { return AvgVolume(bars); }

            public double AvgVolume(int bars)
            {
                int n = MqlMath.MathMin(bars, m_cnt);
                if (n <= 0)
                    return 0.0;
                double s = 0.0;
                for (int i = 0; i < n; i++)
                    s += m_hist[i].vol;
                return s / n;
            }
        }

        // MQL5:6947 + 8055: sensor registries (index-aligned, one per ctx).
        private CVolProfile[] g_vpEng = new CVolProfile[ElsConstants.MAX_SYMBOLS];
        private CFPEngine[] g_fpEng = new CFPEngine[ElsConstants.MAX_SYMBOLS];
        private int g_vpReadyN = 0;
        private int g_vpFoldsTotal = 0;
        private int g_vpPreviewTotal = 0;
        private int g_vpArchDetect = 0;
        private int g_vpArchArmed = 0;
        private int g_vpArchFired = 0;
        private int g_vpDrawCycles = 0;
        private double g_vpLastLevelsSig = 0.0;

        private CVolProfile VP_Eng(int si)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return null;
            return g_vpEng[si];
        }

        private CFPEngine FP_Eng(int si)
        {
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return null;
            return g_fpEng[si];
        }

        // D4d: re-init-safe array reset (MQL5 folds this into VP_Init/FP_Init
        // heads; C# splits it so ModuleInitD4 owns the reset and VP_Init owns
        // the engine build, mirroring AC_ModuleInit/IFVG_ModuleInit).
        private void VP_ModuleInit()
        {
            for (int i = 0; i < ElsConstants.MAX_SYMBOLS; i++) { g_vpEng[i] = null; g_fpEng[i] = null; }
            g_vpReadyN = 0; g_vpFoldsTotal = 0; g_vpPreviewTotal = 0;
            g_vpArchDetect = 0; g_vpArchArmed = 0; g_vpArchFired = 0;
            g_vpDrawCycles = 0; g_vpLastLevelsSig = 0.0;
        }

        // MQL5:8088. v4.97 [VP hook 1]: lifecycle - build one engine per
        // enabled context + replay today's closed M1 bars (called from OnStart
        // AFTER symbol resolution; re-init safe). NOTE the MQL5 head resets
        // g_vpEng/g_vpReadyN/etc - VP_ModuleInit owns that in C#.
        private void VP_Init()
        {
            if (!InpVPEnableV97)
            {
                _log.Print("ELS3 v4.97 VOLUME PROFILE: engine OFF (InpVPEnableV97=false) - exact v4.96 behaviour");
                return;
            }
            int built = 0;
            for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
            {
                if (!g_ctx[i].enabled) continue;
                CVolProfile e = new CVolProfile();
                if (e == null) continue;
                e.Setup(g_ctx[i].sym, i, g_ctx[i].tickSize, InpVPRowTicksV97);
                // session backfill: replay today's closed M1 bars into the grid
                DateTime dk = DayKeyOf(TimeCurrent());
                int nb = g_ctx[i].m1.Count;
                if (nb > 1)
                {
                    for (int k = nb - 1; k >= 1; k--)          // oldest -> newest
                    {
                        if (DayKeyOf(g_ctx[i].m1[k].Time) != dk) continue;
                        e.FoldClosedBar(g_ctx[i].m1[k].Time, dk,
                                        g_ctx[i].m1[k].Low, g_ctx[i].m1[k].High,
                                        (double)g_ctx[i].m1[k].TickVolume);
                    }
                }
                g_vpEng[i] = e;
                if (e.lastFoldedBar > Unix0) g_vpReadyN++;
                built++;
            }
            _log.Print("ELS3 v4.97 VOLUME PROFILE armed: " + built.ToString() + " symbol engine(s), " +
                  g_vpReadyN.ToString() + " with session data | rows=" + InpVPRowTicksV97.ToString() + " ticks," +
                  " VA=" + InpVPVASizePctV97.ToString() + "%, HVN>=" + InpVPHVNRatioV97.ToString() + "%, LVN<=" + InpVPLVNRatioV97.ToString() + "%" +
                  " | sub-clock fold " + (InpVPSubClockFoldV97 ? "ON" : "off") +
                  " | archetype " + (InpVPArchEnableV97 ? "LIVE" : "off") +
                  " | visuals " + (InpVPDrawProfileV97 ? "chart-symbol" : "off") +
                  " | O(1) per closed M1 bar, no full recompute");
        }

        // MQL5:8133. v4.97 [VP hook 2]: teardown + end-of-run report.
        private void VP_Deinit()
        {
            if (!InpVPEnableV97)
            {
                for (int i = 0; i < ElsConstants.MAX_SYMBOLS; i++) g_vpEng[i] = null;
                return;
            }
            int live = 0; long folds = 0;
            for (int i = 0; i < ElsConstants.MAX_SYMBOLS; i++)
            {
                if (g_vpEng[i] == null) continue;
                if (g_vpEng[i].lastFoldedBar > Unix0) live++;
                folds += g_vpEng[i].folds;
                g_vpEng[i] = null;
            }
            // SR-054: previews now come from g_vpPreviewTotal (delta-gated at the
            // sole FoldFormingPreview call site in VP_OnSubBarPreview; reset
            // together with the engines in VP_ModuleInit) - identical value to
            // the old per-engine sum by construction.
            _log.Print(string.Format("ELS3 v4.97 VOLUME PROFILE report: engines={0} folds={1} previews={2} " +
                        "| archetype: detect={3} armed={4} fired={5} | viz cycles={6} | levels=P90 VA70 HVN/LVN",
                        live, (int)folds, g_vpPreviewTotal,
                        g_vpArchDetect, g_vpArchArmed, g_vpArchFired, g_vpDrawCycles));
        }

        // MQL5:8162. v4.97 [VP hook 3]: per-symbol pass - committed M1 fold
        // guard for symbols whose FP engine runs M1 (the FP hook covers
        // sub-clock previews and FP-clock folds; this catches the case where
        // the FP engine is disabled or M5-clock synthetics still want the M1
        // profile for their OWN trading levels). Also refreshes viz on the
        // chart symbol.
        private void VP_OnPass(int si, SymCtx S) { VP_OnPassImpl(si, S); }
        private void VP_OnPassImpl(int si, SymCtx S)
        {
            if (!InpVPEnableV97) return;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS || !S.enabled) return;
            if (g_vpEng[si] == null)
            {
                CVolProfile e2 = new CVolProfile();
                if (e2 == null) return;
                e2.Setup(S.sym, si, S.tickSize, InpVPRowTicksV97);
                g_vpEng[si] = e2;
            }
            CVolProfile e = g_vpEng[si];
            int nb = S.m1.Count;
            if (nb < 2) return;
            DateTime dk = DayKeyOf(TimeCurrent());
            // v4.97 PART7 catch-up: fold every CLOSED same-day M1 bar newer
            // than the engine's last fold, OLDEST -> NEWEST. Pass 1 locates
            // the oldest unfolded same-day bar (scan toward older bars; stop
            // at the anchor or the day edge); pass 2 folds from there down to
            // the newest. A lazy init replays the whole session tail once
            // (<= M1_HISTORY); steady state is 1-2 folds - O(1).
            int startK = 1;
            for (int k = 1; k < nb; k++)
            {
                if (DayKeyOf(S.m1[k].Time) != dk) break;   // day edge: older bars belong to yesterday's session
                if (S.m1[k].Time <= e.lastFoldedBar) break;// anchor: everything older is already folded
                startK = k;                               // keep extending while unfolded + same-day
            }
            for (int k = startK; k >= 1; k--)             // higher k = older -> this is oldest-first
            {
                if (S.m1[k].Time <= e.lastFoldedBar) continue;   // defense-in-depth (guard also inside)
                if (DayKeyOf(S.m1[k].Time) != dk) continue;
                e.FoldClosedBar(S.m1[k].Time, dk, S.m1[k].Low, S.m1[k].High,
                                (double)S.m1[k].TickVolume);
                g_vpFoldsTotal++;                          // telemetry: one TRUE committed fold
            }
            if (si == g_chartCtxIdx)
            {
                // signature: levels + total volume + row count -> viz refresh
                e.DeriveLevels(InpVPVASizePctV97, InpVPHVNRatioV97, InpVPLVNRatioV97, InpVPHVNMaxRowsV97, InpVPLVNMaxRowsV97);
                double sig = e.totVol * 1.0e-9 + (double)e.nRows * 1.0e-4
                           + e.poc * 1.0e-6 + e.vah * 1.0e-7 + e.val * 1.0e-8;
                if (MqlMath.MathAbs(sig - g_vpLastLevelsSig) > 1.0e-12)
                {
                    g_vpLastLevelsSig = sig;
                    g_drawDirty |= ElsConstants.DRAW_VP;
                }
            }
        }

        // MQL5:6960. v4.97 [VP-2]: sub-clock preview hook - called from the
        // FP engine's sub-bar close path (chart symbol only; other symbols'
        // visuals are journal-only per the user's Q2 answer, so previews are
        // chart-only).
        private void VP_OnSubBarPreview(int si, double lo, double hi, double vol)
        {
            if (!InpVPEnableV97 || !InpVPSubClockFoldV97) return;
            if (si < 0 || si >= ElsConstants.MAX_SYMBOLS) return;
            if (si != g_chartCtxIdx) return;         // chart symbol only
            if (g_vpEng[si] == null) return;
            DateTime ft = Unix0;
            int nm1 = g_ctx[si].m1.Count;            // v4.97 PART6: no array-NULL compare in MQL5
            if (nm1 > 0)
                ft = g_ctx[si].m1[0].Time;
            if (ft <= Unix0) return;
            // SR-054 (CS0414): count via the engine's own delta - FoldFormingPreview
            // early-returns (vol<=0 / no committed session yet) WITHOUT previews++,
            // so a blind g_vpPreviewTotal++ could diverge from the per-engine sum
            // by exactly those no-op calls. Delta-gating keeps the VP_Deinit
            // report value identical to the old sum by construction.
            long prevBefore = g_vpEng[si].previews;
            g_vpEng[si].FoldFormingPreview(ft, lo, hi, vol, InpVPSubClockFoldV97);
            if (g_vpEng[si].previews != prevBefore) g_vpPreviewTotal++;
            if (g_chartCtxIdx == si)
                g_drawDirty |= ElsConstants.DRAW_VP;              // live preview moves the profile
        }

        // === PART 3: ARCH_VA_REV detector (MQL5:22773-22972) ===
        // v4.97 [VP-4] ARCH_VA_REV detector - the video's entry model.
        // "You're at your key level. One side gets trapped or absorbed,
        //  other side takes control - that's when you enter. Look at that
        //  delta. Look at the exhaustion after the delta as well."
        // dir > 0: sellers were absorbed/trapped at the level, buyers took
        // control (delta flip up) -> BUY the rejection. dir < 0 mirrored.
        // Evidence sources: the FlowForge engine (absorption flags, delta,
        // fresh signals) + M1 structure (failed extreme = trap) + the
        // session profile levels. Every gate prices a near-miss code.
        private bool DetectVAReversal(SymCtx S, int dir, DateTime now, SetupCandidate c)
        {
            int siVa = S.selfIdx;                       // v4.57 [USER-G] pattern: typed near-misses
            CVolProfile vp = VP_Eng(siVa);
            if (vp == null) { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VALEVEL); return false; }

            // session must have enough volume for honest levels (>= 30 M1 bars)
            if (vp.totVol <= 0.0 || vp.lastFoldedBar <= Unix0)
            { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VALEVEL); return false; }

            double atr = CandATR(S);
            if (atr <= 0.0) { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VALEVEL); return false; }

            // ---- STEP 1 (video): "You're at your key level" ------------------
            // nearest tradable level by the enabled level sets
            double px = (dir > 0) ? S.tick.Bid : S.tick.Ask;
            if (px <= 0.0) { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VALEVEL); return false; }
            int mask = 2 | 4;                                    // VAH + VAL always tradable
            if (InpVPAllowVAPocV97) mask |= 1;                  // POC opt-in
            if (InpVPAllowVANodesV97) mask |= 8 | 16;             // HVN + LVN opt-in
            VPLevel lvl = new VPLevel();
            if (!vp.NearestLevel(px, mask, lvl,
                                 InpVPVASizePctV97, InpVPHVNRatioV97, InpVPLVNRatioV97, InpVPHVNMaxRowsV97, InpVPLVNMaxRowsV97))
            { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VALEVEL); return false; }
            double tol = (double)InpVPLevelTolATRV97 / 100.0 * atr;   // proximity band
            double over = (double)InpVPMaxOvershootATRV97 / 100.0 * atr; // broken-level band
            double dist = px - lvl.price;
            // near the level, and NOT broken through it beyond the overshoot
            if (MqlMath.MathAbs(dist) > tol)
            { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VALEVEL); return false; }
            bool brokeThrough = (dir > 0 && dist < -over) || (dir < 0 && dist > over);
            if (brokeThrough)
            { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VAAPPROACH); return false; }

            // ---- STEP 2 (video): "one side gets absorbed or trapped" ---------
            // Evidence A: FlowForge absorption flags inside the window, at the
            // level, AGAINST the direction we fade (dir>0 -> sellers absorbed).
            // Evidence B (trap): a failed extreme - price pierced the level but
            // the newest closed M1 bar closed back on the near side.
            CFPEngine fp = FP_Eng(siVa);
            double qAbsorb = 0.0;                    // 0..1 absorption evidence
            double qTrap = 0.0;                   // 0..1 trap evidence
            double qExhaust = 0.0;                   // 0..1 post-delta exhaustion

            int nM1 = S.m1.Count;
            if (nM1 < 3) { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VAEVIDENCE); return false; }

            // B: trap - the window's extreme pierced the level, newest close back
            double extPierce = 0.0;
            bool trapped = false;
            for (int k = 1; k <= MqlMath.MathMin(InpVPEvidenceBarsV97, 5) && k < nM1; k++)
            {
                double hiK = S.m1[k].High, loK = S.m1[k].Low;
                if (dir > 0 && loK < lvl.price - 0.10 * atr) extPierce = MqlMath.MathMax(extPierce, lvl.price - loK);
                if (dir < 0 && hiK > lvl.price + 0.10 * atr) extPierce = MqlMath.MathMax(extPierce, hiK - lvl.price);
            }
            double closeNew = S.m1[1].Close;
            if (extPierce > 0.0)
            {
                bool back = (dir > 0) ? (closeNew > lvl.price) : (closeNew < lvl.price);
                if (back)
                {
                    trapped = true;
                    qTrap = MqlMath.Clamp(extPierce / (0.5 * atr), 0.30, 1.0);   // deeper pierce, better trap
                }
            }

            // A: absorption from the footprint engine (the strongest evidence)
            if (fp != null && fp.State() == 1)
            {
                int depth = (int)MqlMath.MathMax(2, (InpVPEvidenceBarsV97 * 60 + fp.BarSec() - 1) / MqlMath.MathMax(1, fp.BarSec()));
                int hN = fp.HistN();
                for (int k = 0; k < depth && k < hN; k++)
                {
                    bool absorbedAgainst = false;
                    if (dir > 0 && fp.LastAbsLAt(k)) absorbedAgainst = true;        // sellers absorbed -> buy side evidence
                    if (dir < 0 && fp.LastAbsSAt(k)) absorbedAgainst = true;        // buyers absorbed -> sell side evidence
                    if (!absorbedAgainst) continue;
                    // the absorbed bar must have traded AT the level
                    double tolL = 0.35 * atr + tol;
                    if (fp.HistHigh(k) >= lvl.price - tolL && fp.HistLow(k) <= lvl.price + tolL)
                    {
                        double fresh = 1.0 - (double)k / (double)MqlMath.MathMax(1, depth);
                        double mag = (fp.HistVol(k) > 0.0) ? MqlMath.Clamp(fp.HistVol(k) / (2.0 * fp.AvgVolAt(20)), 0.0, 1.5) : 0.0;
                        qAbsorb = MqlMath.MathMax(qAbsorb, MqlMath.Clamp(0.55 * fresh + 0.45 * MqlMath.Clamp(mag, 0.0, 1.0), 0.0, 1.0));
                    }
                }
            }

            if (qAbsorb <= 0.0 && !trapped)
            { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VAEVIDENCE); return false; }

            // ---- STEP 3 (video): "the other side takes control" --------------
            // fresh ALIGNED FlowForge signal (stacked/absorption confluence) or
            // a delta flip: the newest footprint bar's delta turns toward dir
            // after the absorbed window printed against it.
            double qControl = 0.0;
            bool control = false;
            if (fp != null && fp.State() == 1)
            {
                if (fp.SigDir() == dir && fp.SigScore() >= MqlMath.MathMax(3, fp.MinScore() - 1))
                {
                    long age = (long)MqlTime.ToUnix(TimeCurrent()) - (long)MqlTime.ToUnix(fp.SigTime());
                    if (age >= 0 && age <= 90)
                    { control = true; qControl = MqlMath.Clamp((double)fp.SigScore() / 5.0, 0.5, 1.0); }
                }
                int hN2 = fp.HistN();
                if (!control && hN2 >= 2)
                {
                    double dNew = fp.HistDelta(0);
                    double dOld = 0.0;
                    for (int k2 = 1; k2 < 4 && k2 < hN2; k2++) dOld += fp.HistDelta(k2);
                    double dNewR = (fp.HistVol(0) > 0.0) ? dNew / fp.HistVol(0) : 0.0;
                    double dOldR = 0.0;
                    double vOld = 0.0;
                    for (int k3 = 1; k3 < 4 && k3 < hN2; k3++) vOld += fp.HistVol(k3);
                    if (vOld > 0.0) dOldR = dOld / vOld;
                    // flip: prior bars leaned AGAINST dir, newest bar leans WITH dir
                    bool flipped = (dir > 0) ? (dOldR < -0.10 && dNewR > 0.12) : (dOldR > 0.10 && dNewR < -0.12);
                    if (flipped) { control = true; qControl = 0.45 + 0.35 * MqlMath.Clamp(MqlMath.MathAbs(dNewR), 0.0, 0.6); }
                }
                // "exhaustion after the delta" - the absorbed side's aggression
                // is fading: |delta ratio| of the newest bar is materially below
                // the absorbed window's mean magnitude.
                int hN4 = fp.HistN();
                if (hN4 >= 3)
                {
                    double m0 = (fp.HistVol(0) > 0.0) ? MqlMath.MathAbs(fp.HistDelta(0) / fp.HistVol(0)) : 0.0;
                    double mW = 0.0; int cw = 0;
                    for (int k4 = 1; k4 <= 3 && k4 < hN4; k4++)
                        if (fp.HistVol(k4) > 0.0) { mW += MqlMath.MathAbs(fp.HistDelta(k4) / fp.HistVol(k4)); cw++; }
                    if (cw > 0 && mW > 0.0 && m0 < 0.6 * mW)
                        qExhaust = MqlMath.Clamp((mW - m0) / mW, 0.0, 1.0) * 0.8;
                }
            }
            // M1 fallback control-shift: newest closed bar closes strongly with
            // dir (body >= 55% of range in direction) after the trap window.
            if (!control && nM1 >= 2)
            {
                double body = MqlMath.MathAbs(S.m1[1].Close - S.m1[1].Open);
                double rng = S.m1[1].High - S.m1[1].Low;
                if (rng > 0.0)
                {
                    bool withDir = (dir > 0) ? (S.m1[1].Close > S.m1[1].Open) : (S.m1[1].Close < S.m1[1].Open);
                    if (withDir && body / rng >= 0.55 && trapped)
                    { control = true; qControl = 0.40; }
                }
            }

            if (!control)
            { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VACONTROL); return false; }

            // ---- composite evidence quality (0..1) ---------------------------
            double q = MqlMath.MathMax(qAbsorb, qTrap * 0.85) * (0.70 + 0.30 * qControl) + 0.15 * qExhaust * qControl;
            q = MqlMath.Clamp(q, 0.0, 1.0);
            if (q < InpVPMinQualityV97)
            { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_VAEVIDENCE); return false; }

            g_vpArchDetect++;

            // ---- geometry (video: "short once sellers take control under
            //      the VAH" - enter at the reaction bar, stop beyond the level)
            InitCandidate(c, ENUM_ARCHETYPE.ARCH_VA_REV, dir);
            double buf = InpSLBufferATR * atr;
            c.sl_struct = (dir > 0) ? (lvl.price - buf - 0.25 * atr) : (lvl.price + buf + 0.25 * atr);
            // entry: the newest closed bar's CLOSE - the video model enters
            // WHEN control shifts ("that's when you enter"), not on a retrace
            // wait; the confirmation already printed on the closed bar.
            c.entry_ref = S.m1[1].Close;
            if (c.entry_ref <= 0.0) c.entry_ref = px;
            c.trig = ENUM_TRIG.TRIG_MARKET;
            c.trig_level = 0.0;
            c.zone_q = q;                                           // evidence quality rides the graph
            c.chain_id = (int)lvl.price;                              // level-keyed causal chain
            if (q < 0.55) c.aware_sizeX = 0.70;                          // soft-evidence size pricing (AWARE channel)

            if (!SetCommonTargets(S, c, false))
            { AC_Near(siVa, (int)ENUM_ARCHETYPE.ARCH_VA_REV, ElsConstants.AC_NR_RR); return false; }

            c.expires = now.AddSeconds(InpCandLifeBars * ElsConstants.SECONDS_PER_M1);
            c.note = MqlString.StringFormat("%s@%s %s q=%.2f ctl=%.2f%s%s",
                                  vp.LevelKindStr(lvl.kind),
                                  PriceToStr(S, lvl.price),
                                  (dir > 0 ? "BUY" : "SELL"),
                                  q, qControl,
                                  (qAbsorb > 0.0 ? " ABS" : ""),
                                  (trapped ? " TRAP" : ""));
            g_vpArchArmed++;
            return true;
        }
    }
}
