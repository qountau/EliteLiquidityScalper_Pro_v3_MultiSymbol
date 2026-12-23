// D4a — SMC DOCTRINE ENGINE v3.16 (F-061a; modules 4.1-4.12 + gate).
// Ports: SMC15_GmtOff/HourInWindow/ServerHour/KZWindow/InLondonKZ/InNYKZ/
// InKillZone/ATR (MQL5:2244-2317), UpdateSwingsTF/UpdateBOSTF/UpdateHTF/PDOf
// (MQL5:2349-2476), UpdateDailyPools/UpdateClusters/UpdateSessions (MQL5:2478-
// 2570), CheckPoolSweeps (MQL5:2572), UpdateFVGs (MQL5:2603),
// UpdateZoneSweeps (MQL5:2665), ZoneHasImbalance (MQL5:2692), FindZone (MQL5:
// 2719), OnZoneCreated (MQL5:2738), NearestOpposingPool (MQL5:2770), PathIFC
// (MQL5:2797), SMTDivergence (MQL5:2832), IsDistribution (MQL5:2864), RR (MQL5:
// 2877), ResetGate (MQL5:2891), GateEntry (MQL5:2899), Update (MQL5:2990),
// Preflight (MQL5:3013), Init (MQL5:3037), TF (MQL5:10512).
// SMC15_states/StateIndex already live in LiquidityEngine (D3b storage).
//
// cTrader mappings: the doctrine TF and HTF are leased per symbol at their
// EFFECTIVE configured TFs (_cBarsDoc/_cBarsHtf -> S.mDoc/S.mHtf), so ANY
// user TF setting works with zero TimeFrame comparisons. W1 (PWH/PWL) is
// derived from the D1 lease (prior Mon-Sun week). The SMT partner resolves
// through the scanned universe (fail-safe false when absent - the documented
// neutral). TF bar length is measured from the series itself.

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ---- D4a doctrine leases (mirrors the D3b TF-lease pattern) ----
        private Bars[] _cBarsDoc;
        private Bars[] _cBarsHtf;

        private void D4EnsureDocBars()
        {
            if (_cBarsDoc == null) _cBarsDoc = new Bars[ElsConstants.MAX_SYMBOLS];
            if (_cBarsHtf == null) _cBarsHtf = new Bars[ElsConstants.MAX_SYMBOLS];
        }

        // Called from CtxCreateHandles (S.cls is set by then). Same rule as
        // SMC15_TF without the g_symCount dependency (universe still building).
        private void D4LeaseDocBars(SymCtx S)
        {
            D4EnsureDocBars();
            int si = S.selfIdx;
            try
            {
                TimeFrame effDoc = (InpFXTFEnable && S.cls == ENUM_SYM_CLASS.SYM_FX)
                    ? InpFXDoctrineTF : InpSMC15_DoctrineTF;
                _cBarsDoc[si] = MarketData.GetBars(effDoc, S.sym);
                if (_cBarsDoc[si] == null || _cBarsDoc[si].Count < 5)
                    throw new Exception("doctrine bars unavailable");
            }
            catch (Exception ex)
            {
                _cBarsDoc[si] = null;
                DiagLog(ElsConstants.DIAG_WARN, S.canon,
                    "(" + S.sym + ") doctrine-TF lease failed - " +
                    "SMC15 gates degrade to fail-safe neutral, err=" + ex.Message);
            }
            try
            {
                _cBarsHtf[si] = MarketData.GetBars(InpSMC15_HTF, S.sym);
                if (_cBarsHtf[si] == null || _cBarsHtf[si].Count < 5)
                    throw new Exception("doctrine-HTF bars unavailable");
            }
            catch (Exception ex)
            {
                _cBarsHtf[si] = null;
                DiagLog(ElsConstants.DIAG_WARN, S.canon,
                    "(" + S.sym + ") doctrine-HTF lease failed - " +
                    "SMC15 HTF bias degrades to fail-safe neutral, err=" + ex.Message);
            }
        }

        // ---- D4a doctrine globals (MQL5:2200-2212) ----
        private List<SMC15_ZoneVerdict> SMC15_zones = new List<SMC15_ZoneVerdict>();
        private int SMC15_zoneNext = 0;
        private SMC15_Gate SMC15_lastGate = new SMC15_Gate();
        private string SMC15_lastGateSym = "";
        private DateTime SMC15_lastGateTime;
        // SR-054: SMC15_blocks (pre-v3.16 hard-veto counter) REMOVED - it was
        // never assigned anywhere (CS0414) and the v3.16 gate never vetoes
        // (allowed is always true; former blocks are bounded score penalties,
        // see SMC15_GateEntry). No increment site exists without fabricating
        // semantics. Re-add with the D8 panel port if MQL5 parity requires it.
        private int g_smc15Off = 0;
        private DateTime g_smc15OffT;

        // ---- guarded newest-first series readers (0/Unix0 when missing) ----
        private double DQ(List<MqlRates> s, int k, int field)
        {
            if (s == null || k < 0 || k >= s.Count) return 0.0;
            if (field == 0) return s[k].Open;
            if (field == 1) return s[k].High;
            if (field == 2) return s[k].Low;
            return s[k].Close;
        }

        private DateTime DQTime(List<MqlRates> s, int k)
        {
            if (s == null || k < 0 || k >= s.Count) return Unix0;
            return s[k].Time;
        }

        private int DQCount(List<MqlRates> s) { return (s == null) ? 0 : s.Count; }

        private int DQBarShift(List<MqlRates> s, DateTime t)
        {
            if (s == null) return -1;
            for (int k = 0; k < s.Count; k++)
                if (s[k].Time == t) return k;
            for (int k = 0; k < s.Count; k++)
                if (s[k].Time <= t) return k;   // inexact: bar containing t
            return -1;
        }

        private SymCtx SMC15_Ctx(string sym)
        {
            int si = FindCtxBySymbol(sym);
            if (si < 0 || si >= g_symCount) return null;
            return g_ctx[si];
        }

        // Median closed-bar span of the doctrine series (any configured TF).
        private double SMC15_DocSecs(SymCtx S)
        {
            if (S == null || S.mDoc == null || S.mDoc.Count < 6) return 600.0;
            List<double> spans = new List<double>();
            for (int k = 1; k <= 5; k++)
            {
                double d = (S.mDoc[k].Time - S.mDoc[k + 1].Time).TotalSeconds;
                if (d > 0) spans.Add(d);
            }
            if (spans.Count == 0) return 600.0;
            spans.Sort();
            return spans[spans.Count / 2];
        }

        // Prior completed Mon-Sun week high/low from the D1 lease (PWH/PWL).
        private void SMC15_PriorWeek(SymCtx S, ref double hi, ref double lo)
        {
            hi = 0.0; lo = 0.0;
            if (S == null || S.d1 == null || S.d1.Count < 6) return;
            DateTime now = TimeCurrent();
            int backToMonday = ((int)now.DayOfWeek + 6) % 7;   // Monday = 0
            DateTime weekStart = now.Date.AddDays(-backToMonday);
            DateTime prevStart = weekStart.AddDays(-7);
            double h = 0.0, l = 0.0;
            for (int k = 1; k < S.d1.Count; k++)
            {
                DateTime bt = S.d1[k].Time;
                if (bt < prevStart) break;
                if (bt >= weekStart) continue;
                if (h <= 0.0 || S.d1[k].High > h) h = S.d1[k].High;
                if (l <= 0.0 || S.d1[k].Low < l) l = S.d1[k].Low;
            }
            hi = h; lo = l;
        }

        private string SMC15_Version() { return "SMC Doctrine Engine v3.16 (13 modules, codes 25-36)"; }

        private void SMC15_Log(int code, string sym, string msg)
        {
            if (!InpSMC15_Verbose) return;
            _log.Print("[SMC15|" + code + "|" + sym + "] " + msg);
        }

        private string SMC15_PoolTag(int k)
        {
            switch (k)
            {
                case (int)SMC15_POOL_KIND.POOL_PDH: return "PDH";
                case (int)SMC15_POOL_KIND.POOL_PDL: return "PDL";
                case (int)SMC15_POOL_KIND.POOL_PWH: return "PWH";
                case (int)SMC15_POOL_KIND.POOL_PWL: return "PWL";
                case (int)SMC15_POOL_KIND.POOL_ASIA_H: return "ASIA_H";
                case (int)SMC15_POOL_KIND.POOL_ASIA_L: return "ASIA_L";
                case (int)SMC15_POOL_KIND.POOL_EQH: return "EQH";
                case (int)SMC15_POOL_KIND.POOL_EQL: return "EQL";
            }
            return "?";
        }

        // MQL5:2244.
        private int SMC15_GmtOff()
        {
            DateTime now = TimeCurrent();
            if (g_smc15OffT <= Unix0 || (now - g_smc15OffT).TotalSeconds >= 60)
            {
                g_smc15OffT = now;
                if (InpSMC15_UTCOffset <= -99)
                {
                    int autoOff = (int)MqlMath.MathRound((TimeTradeServer() - TimeGMT()).TotalSeconds / 3600.0);
                    if (autoOff >= -14 && autoOff <= 14) g_smc15Off = autoOff;
                    else if (g_smc15Off == 0 && InpSMC15_Verbose)
                        _log.Print("[SMC15] auto UTC offset unresolved yet (" + autoOff + ") - will retry");
                }
                else
                    g_smc15Off = InpSMC15_UTCOffset;
            }
            return g_smc15Off;
        }

        // MQL5:2263.
        private bool SMC15_HourInWindow(int h, int a, int b)
        {
            if (a == b) return false;
            if (a < b) return (h >= a && h < b);
            return (h >= a || h < b);
        }

        // MQL5:2270.
        private int SMC15_ServerHour()
        {
            return MqlTime.TimeToStruct(TimeCurrent()).Hour;
        }

        // MQL5:2278. Kill Zone bounds in SERVER hours.
        private void SMC15_KZWindow(bool london, ref int a, ref int b)
        {
            int off = ((SMC15_GmtOff() % 24) + 24) % 24;
            if (london)
            { a = (InpSMC15_LondonKZStart + off + 24) % 24; b = (InpSMC15_LondonKZEnd + off + 24) % 24; }
            else
            { a = (InpSMC15_NYKZStart + off + 24) % 24; b = (InpSMC15_NYKZEnd + off + 24) % 24; }
        }

        private bool SMC15_InLondonKZ()
        {
            int a = 0, b = 0;
            SMC15_KZWindow(true, ref a, ref b);
            return SMC15_HourInWindow(SMC15_ServerHour(), a, b);
        }

        private bool SMC15_InNYKZ()
        {
            int a = 0, b = 0;
            SMC15_KZWindow(false, ref a, ref b);
            return SMC15_HourInWindow(SMC15_ServerHour(), a, b);
        }

        private bool SMC15_InKillZone() { return (SMC15_InLondonKZ() || SMC15_InNYKZ()); }

        // MQL5:2304. Manual true-range ATR (no handle lifecycle).
        private double SMC15_ATR(List<MqlRates> s, int period)
        {
            if (period < 1) return 0.0;
            if (DQCount(s) < period + 3) return 0.0;
            double sum = 0.0; int cnt = 0;
            for (int i = 1; i <= period; i++)
            {
                double h = DQ(s, i, 1), l = DQ(s, i, 2), pc = DQ(s, i + 1, 3);
                if (h <= 0.0 || l <= 0.0 || pc <= 0.0) continue;
                double tr = MqlMath.MathMax(h - l, MqlMath.MathMax(MqlMath.MathAbs(h - pc), MqlMath.MathAbs(l - pc)));
                sum += tr; cnt++;
            }
            return (cnt > 0 ? sum / cnt : 0.0);
        }

        // MQL5:10512. v4.56 [P2.4]: per-class doctrine TF (leases resolve it).
        private TimeFrame SMC15_TF(int si)
        {
            if (InpFXTFEnable && si >= 0 && si < ElsConstants.MAX_SYMBOLS && si < g_symCount &&
                g_ctx[si].cls == ENUM_SYM_CLASS.SYM_FX)
                return InpFXDoctrineTF;
            return InpSMC15_DoctrineTF;
        }

        // MQL5:2349. 4.1 Trading-TF structure: fractal swings on the newest
        // confirmable doctrine bar (reads S.mDoc - the leased doctrine TF).
        private void SMC15_UpdateSwingsTF(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            List<MqlRates> s = S.mDoc;
            int side = MqlMath.MathMax(1, InpSMC15_SwingBars);
            int k = side + 1;
            if (DQCount(s) < k + side + 2) return;
            double hh = DQ(s, k, 1), ll = DQ(s, k, 2);
            DateTime tt = DQTime(s, k);
            if (hh > 0.0)
            {
                bool isH = true;
                for (int j = 1; j <= side && isH; j++)
                    if (!(DQ(s, k - j, 1) < hh && DQ(s, k + j, 1) < hh)) isH = false;
                if (isH && tt > SMC15_states[si].lastSwingHighT)
                { SMC15_states[si].lastSwingHigh = hh; SMC15_states[si].lastSwingHighT = tt; SMC15_states[si].hasSwingHigh = true; }
            }
            if (ll > 0.0)
            {
                bool isL = true;
                for (int j = 1; j <= side && isL; j++)
                    if (!(DQ(s, k - j, 2) > ll && DQ(s, k + j, 2) > ll)) isL = false;
                if (isL && tt > SMC15_states[si].lastSwingLowT)
                { SMC15_states[si].lastSwingLow = ll; SMC15_states[si].lastSwingLowT = tt; SMC15_states[si].hasSwingLow = true; }
            }
        }

        // MQL5:2373. 4.1 BOS on the doctrine TF; IDM = pullback extreme of
        // the impulse leg (inducement level for the OB validator).
        private void SMC15_UpdateBOSTF(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            List<MqlRates> d = S.mDoc;
            double c = DQ(d, 1, 3);
            if (c <= 0.0) return;
            if (SMC15_states[si].hasSwingHigh && SMC15_states[si].lastSwingHigh > 0.0 && c > SMC15_states[si].lastSwingHigh)
            {
                SMC15_states[si].bosDir = 1;
                SMC15_states[si].hasSwingHigh = false;
                int sb = DQBarShift(d, SMC15_states[si].lastSwingHighT);
                if (sb > 1)
                {
                    double m = double.MaxValue;
                    for (int i = 1; i < sb; i++) { double lv = DQ(d, i, 2); if (lv > 0.0 && lv < m) m = lv; }
                    if (m < double.MaxValue) { SMC15_states[si].idmLevel = m; SMC15_states[si].idmValid = true; }
                }
                else SMC15_states[si].idmValid = false;
            }
            if (SMC15_states[si].hasSwingLow && SMC15_states[si].lastSwingLow > 0.0 && c < SMC15_states[si].lastSwingLow)
            {
                SMC15_states[si].bosDir = -1;
                SMC15_states[si].hasSwingLow = false;
                int sb = DQBarShift(d, SMC15_states[si].lastSwingLowT);
                if (sb > 1)
                {
                    double m = -double.MaxValue;
                    for (int i = 1; i < sb; i++) { double hv = DQ(d, i, 1); if (hv > 0.0 && hv > m) m = hv; }
                    if (m > -double.MaxValue) { SMC15_states[si].idmLevel = m; SMC15_states[si].idmValid = true; }
                }
                else SMC15_states[si].idmValid = false;
            }
        }

        // MQL5:2405. 4.11 + 4.3 HTF structure bias + dealing range /
        // equilibrium (reads S.mHtf - the leased doctrine HTF).
        private void SMC15_UpdateHTF(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            List<MqlRates> ht = S.mHtf;
            DateTime h0 = DQTime(ht, 0);
            if (h0 <= Unix0 || h0 == SMC15_states[si].lastHTFBar) return;
            SMC15_states[si].lastHTFBar = h0;
            int side = MqlMath.MathMax(2, InpSMC15_SwingBars);
            int k = side + 1;
            if (DQCount(ht) < k + side + 2) return;
            double hh = DQ(ht, k, 1), ll = DQ(ht, k, 2);
            DateTime tt = DQTime(ht, k);
            if (hh > 0.0)
            {
                bool isH = true;
                for (int j = 1; j <= side && isH; j++)
                    if (!(DQ(ht, k - j, 1) < hh && DQ(ht, k + j, 1) < hh)) isH = false;
                if (isH && tt > SMC15_states[si].htfSwingHighT)
                {
                    SMC15_states[si].htfSwingHigh = hh; SMC15_states[si].htfSwingHighT = tt; SMC15_states[si].htfHasSwingHigh = true;
                    SMC15_states[si].rangeHigh = hh;
                }
            }
            if (ll > 0.0)
            {
                bool isL = true;
                for (int j = 1; j <= side && isL; j++)
                    if (!(DQ(ht, k - j, 2) > ll && DQ(ht, k + j, 2) > ll)) isL = false;
                if (isL && tt > SMC15_states[si].htfSwingLowT)
                {
                    SMC15_states[si].htfSwingLow = ll; SMC15_states[si].htfSwingLowT = tt; SMC15_states[si].htfHasSwingLow = true;
                    SMC15_states[si].rangeLow = ll;
                }
            }
            if (SMC15_states[si].rangeHigh > 0.0 && SMC15_states[si].rangeLow > 0.0 &&
                SMC15_states[si].rangeHigh > SMC15_states[si].rangeLow)
            {
                SMC15_states[si].rangeEQ = (SMC15_states[si].rangeHigh + SMC15_states[si].rangeLow) / 2.0;
                SMC15_states[si].rangeValid = true;
            }
            double c = DQ(ht, 1, 3);
            if (c > 0.0)
            {
                if (SMC15_states[si].htfHasSwingHigh && c > SMC15_states[si].htfSwingHigh)
                {
                    SMC15_states[si].htfHasSwingHigh = false; SMC15_states[si].htfBosDir = 1;
                    if (SMC15_states[si].htfBias != (int)SMC15_BIAS.SMC15_BIAS_BULL)
                    { SMC15_states[si].htfBias = (int)SMC15_BIAS.SMC15_BIAS_BULL; SMC15_Log(ElsConstants.SMC15_C_HTF_BIAS, sym, "HTF bias -> BULL (BOS up)"); }
                }
                if (SMC15_states[si].htfHasSwingLow && c < SMC15_states[si].htfSwingLow)
                {
                    SMC15_states[si].htfHasSwingLow = false; SMC15_states[si].htfBosDir = -1;
                    if (SMC15_states[si].htfBias != (int)SMC15_BIAS.SMC15_BIAS_BEAR)
                    { SMC15_states[si].htfBias = (int)SMC15_BIAS.SMC15_BIAS_BEAR; SMC15_Log(ElsConstants.SMC15_C_HTF_BIAS, sym, "HTF bias -> BEAR (BOS down)"); }
                }
            }
        }

        // MQL5:2468. Premium/discount of a price inside the dealing range
        // (2% equilibrium band; fail-safe neutral without a valid range).
        private int SMC15_PDOf(double price, int si)
        {
            if (!SMC15_states[si].rangeValid) return (int)SMC15_PD.SMC15_PD_EQ;
            double hi = SMC15_states[si].rangeHigh, lo = SMC15_states[si].rangeLow, eq = SMC15_states[si].rangeEQ;
            double band = 0.02 * (hi - lo);
            if (band <= 0.0) return (int)SMC15_PD.SMC15_PD_EQ;
            if (price < eq - band) return (int)SMC15_PD.SMC15_PD_DISCOUNT;
            if (price > eq + band) return (int)SMC15_PD.SMC15_PD_PREMIUM;
            return (int)SMC15_PD.SMC15_PD_EQ;
        }

        // MQL5:2478. 4.4 Daily/weekly/Asian pool slots (prices refresh every
        // update; swept flags reset only on a new day). W1 comes from the D1
        // lease via SMC15_PriorWeek (no W1 lease exists).
        private void SMC15_UpdateDailyPools(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            double pwh = 0.0, pwl = 0.0;
            SMC15_PriorWeek(S, ref pwh, ref pwl);
            SMC15_states[si].pools[0].kind = (int)SMC15_POOL_KIND.POOL_PDH; SMC15_states[si].pools[0].price = DQ(S.d1, 1, 1);
            SMC15_states[si].pools[1].kind = (int)SMC15_POOL_KIND.POOL_PDL; SMC15_states[si].pools[1].price = DQ(S.d1, 1, 2);
            SMC15_states[si].pools[2].kind = (int)SMC15_POOL_KIND.POOL_PWH; SMC15_states[si].pools[2].price = pwh;
            SMC15_states[si].pools[3].kind = (int)SMC15_POOL_KIND.POOL_PWL; SMC15_states[si].pools[3].price = pwl;
            SMC15_states[si].pools[4].kind = (int)SMC15_POOL_KIND.POOL_ASIA_H; SMC15_states[si].pools[4].price = (SMC15_states[si].asiaValid ? SMC15_states[si].asiaHigh : 0.0);
            SMC15_states[si].pools[5].kind = (int)SMC15_POOL_KIND.POOL_ASIA_L; SMC15_states[si].pools[5].price = (SMC15_states[si].asiaValid ? SMC15_states[si].asiaLow : 0.0);
        }

        // Live bid for the cluster scan (0.0 when the symbol is unreachable).
        private double SMC15_Bid(string sym)
        {
            try
            {
                Symbol sy = SafeGetSymbol(sym);
                if (sy != null) return sy.Bid;
            }
            catch { }
            return 0.0;
        }

        // MQL5:2488. 4.5 Equal-high/low clusters: local extremes (2 bars
        // each side) with >= 1 ATR-tolerance touch; nearest EQH above /
        // EQL below the bid win slots 6/7.
        private void SMC15_UpdateClusters(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            List<MqlRates> s = S.mDoc;
            int L = InpSMC15_ClusterLookback;
            if (L < 10 || DQCount(s) < L + 4) return;
            double atr = SMC15_ATR(s, 14);
            if (atr <= 0.0) return;
            double tol = atr * InpSMC15_EqTolATR;
            double bid = SMC15_Bid(sym);
            if (bid <= 0.0) bid = DQ(s, 1, 3);
            if (bid <= 0.0) return;
            double bestH = 0.0, bestL = 0.0;
            for (int i = 2; i < L - 1; i++)
            {
                double h = DQ(s, i, 1);
                if (h > 0.0 && h > DQ(s, i - 1, 1) && h > DQ(s, i - 2, 1) &&
                    h >= DQ(s, i + 1, 1) && h >= DQ(s, i + 2, 1))
                {
                    int cnt = 0;
                    for (int j = 2; j < L - 1; j++)
                    { if (j == i) continue; double h2 = DQ(s, j, 1); if (h2 > 0.0 && MqlMath.MathAbs(h2 - h) <= tol) cnt++; }
                    if (cnt >= 1 && h > bid && (bestH == 0.0 || h < bestH)) bestH = h;
                }
                double l = DQ(s, i, 2);
                if (l > 0.0 && l < DQ(s, i - 1, 2) && l < DQ(s, i - 2, 2) &&
                    l <= DQ(s, i + 1, 2) && l <= DQ(s, i + 2, 2))
                {
                    int cnt = 0;
                    for (int j = 2; j < L - 1; j++)
                    { if (j == i) continue; double l2 = DQ(s, j, 2); if (l2 > 0.0 && MqlMath.MathAbs(l2 - l) <= tol) cnt++; }
                    if (cnt >= 1 && l < bid && (bestL == 0.0 || l > bestL)) bestL = l;
                }
            }
            SMC15_states[si].pools[6].kind = (int)SMC15_POOL_KIND.POOL_EQH; SMC15_states[si].pools[6].price = bestH;
            SMC15_states[si].pools[7].kind = (int)SMC15_POOL_KIND.POOL_EQL; SMC15_states[si].pools[7].price = bestL;
        }

        // MQL5:2524. 4.4 + 4.5 Sessions: day rollover resets the Asian range
        // and all swept flags; each new H1 bar rebuilds the Asian range
        // from today's H1 bars inside the Asian window (H1 lease).
        private void SMC15_UpdateSessions(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            DateTime now = TimeCurrent();
            int day = now.Year * 1000 + now.DayOfYear;
            bool newDay = (day != SMC15_states[si].dayStamp);
            if (newDay)
            {
                SMC15_states[si].dayStamp = day;
                SMC15_states[si].asiaHigh = 0.0; SMC15_states[si].asiaLow = 0.0; SMC15_states[si].asiaValid = false;
                SMC15_states[si].manipExtreme = 0.0; SMC15_states[si].manipValid = false;
                for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++)
                { SMC15_states[si].pools[k].swept = false; SMC15_states[si].pools[k].sweepTime = Unix0; }
            }
            DateTime h1 = DQTime(S.h1, 0);
            if (h1 > Unix0 && h1 != SMC15_states[si].lastH1Bar)
            {
                SMC15_states[si].lastH1Bar = h1;
                double ah = 0.0, al = 0.0;
                for (int i = 1; i <= 24; i++)
                {
                    DateTime bt = DQTime(S.h1, i);
                    if (bt <= Unix0) break;
                    if (bt.Year * 1000 + bt.DayOfYear != day) break;
                    if (SMC15_HourInWindow(bt.Hour, InpSMC15_AsiaStartH, InpSMC15_AsiaEndH))
                    {
                        double hhp = DQ(S.h1, i, 1), llp = DQ(S.h1, i, 2);
                        if (hhp > 0.0 && (ah == 0.0 || hhp > ah)) ah = hhp;
                        if (llp > 0.0 && (al == 0.0 || llp < al)) al = llp;
                    }
                }
                if (ah > 0.0 && al > 0.0)
                {
                    SMC15_states[si].asiaHigh = ah; SMC15_states[si].asiaLow = al; SMC15_states[si].asiaValid = true;
                    SMC15_Log(ElsConstants.SMC15_C_ASIA_RANGE, sym, MqlString.StringFormat("Asian range %s / %s",
                        MqlString.DoubleToString(al, S.digits), MqlString.DoubleToString(ah, S.digits)));
                }
                if (newDay) SMC15_UpdateClusters(sym, si);
            }
            SMC15_UpdateDailyPools(sym, si);
        }

        // MQL5:2572. 4.5 + 4.8 Pool sweep detection on the last closed
        // doctrine bar + Power-of-3: an Asian-pool sweep during London
        // marks manipulation done.
        private void SMC15_CheckPoolSweeps(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            double bh = DQ(S.mDoc, 1, 1), bl = DQ(S.mDoc, 1, 2);
            if (bh <= 0.0 || bl <= 0.0) return;
            for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++)
            {
                double price = SMC15_states[si].pools[k].price;
                if (price <= 0.0 || SMC15_states[si].pools[k].swept) continue;
                bool hit;
                if (k == (int)SMC15_POOL_KIND.POOL_PDH || k == (int)SMC15_POOL_KIND.POOL_PWH ||
                    k == (int)SMC15_POOL_KIND.POOL_ASIA_H || k == (int)SMC15_POOL_KIND.POOL_EQH) hit = (bh >= price);
                else hit = (bl <= price);
                if (hit)
                {
                    SMC15_states[si].pools[k].swept = true;
                    SMC15_states[si].pools[k].sweepTime = DQTime(S.mDoc, 1);
                    SMC15_Log(ElsConstants.SMC15_C_POOL_SWEPT, sym, MqlString.StringFormat("%s swept @ %s",
                        SMC15_PoolTag(k), MqlString.DoubleToString(price, S.digits)));
                    if ((k == (int)SMC15_POOL_KIND.POOL_ASIA_L || k == (int)SMC15_POOL_KIND.POOL_ASIA_H) && SMC15_InLondonKZ())
                    { SMC15_states[si].manipExtreme = price; SMC15_states[si].manipValid = true; }
                }
            }
        }

        // MQL5:2603. 4.x Doctrine-TF FVG tracker (no repaint): 3-candle gaps
        // on CLOSED bars (A=3, C=1); a zone dies on a CLOSING trade-through
        // of its far edge or by TF-bar age. Oldest evicted past the cap.
        private void SMC15_UpdateFVGs(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            List<MqlRates> s = S.mDoc;
            if (DQCount(s) < 5) return;
            double aH = DQ(s, 3, 1), aL = DQ(s, 3, 2);
            double cH = DQ(s, 1, 1), cL = DQ(s, 1, 2);
            DateTime ct = DQTime(s, 1);
            if (aH <= 0.0 || aL <= 0.0 || cH <= 0.0 || cL <= 0.0 || ct <= Unix0) return;
            double nLo = 0.0, nHi = 0.0;
            int nDir = 0;
            if (aH < cL) { nLo = aH; nHi = cL; nDir = +1; }
            else if (aL > cH) { nLo = cH; nHi = aL; nDir = -1; }
            if (nDir != 0 && nHi > nLo)
            {
                bool dup = false;
                for (int k = 0; k < SMC15_states[si].fvgCount && !dup; k++)
                    if (SMC15_states[si].fvgT[k] == ct) dup = true;
                if (!dup)
                {
                    if (SMC15_states[si].fvgCount >= ElsConstants.SMC15_FVG_MAX)
                    {
                        for (int k = 0; k < ElsConstants.SMC15_FVG_MAX - 1; k++)
                        {
                            SMC15_states[si].fvgLo[k] = SMC15_states[si].fvgLo[k + 1];
                            SMC15_states[si].fvgHi[k] = SMC15_states[si].fvgHi[k + 1];
                            SMC15_states[si].fvgDir[k] = SMC15_states[si].fvgDir[k + 1];
                            SMC15_states[si].fvgT[k] = SMC15_states[si].fvgT[k + 1];
                        }
                        SMC15_states[si].fvgCount = ElsConstants.SMC15_FVG_MAX - 1;
                    }
                    int q = SMC15_states[si].fvgCount;
                    SMC15_states[si].fvgLo[q] = nLo; SMC15_states[si].fvgHi[q] = nHi;
                    SMC15_states[si].fvgDir[q] = nDir; SMC15_states[si].fvgT[q] = ct;
                    SMC15_states[si].fvgCount++;
                }
            }
            // lifecycle: TF-bar expiry + close-through invalidation (compact).
            double c1 = DQ(s, 1, 3);
            double maxAgeSec = (double)InpIFVGHTFFVGMaxAge * SMC15_DocSecs(S);
            int keep = 0;
            for (int k = 0; k < SMC15_states[si].fvgCount; k++)
            {
                bool live = true;
                if ((ct - SMC15_states[si].fvgT[k]).TotalSeconds > maxAgeSec) live = false;
                else if (c1 > 0.0)
                {
                    if (SMC15_states[si].fvgDir[k] > 0 && c1 < SMC15_states[si].fvgLo[k]) live = false;
                    if (SMC15_states[si].fvgDir[k] < 0 && c1 > SMC15_states[si].fvgHi[k]) live = false;
                }
                if (live)
                {
                    if (keep != k)
                    {
                        SMC15_states[si].fvgLo[keep] = SMC15_states[si].fvgLo[k];
                        SMC15_states[si].fvgHi[keep] = SMC15_states[si].fvgHi[k];
                        SMC15_states[si].fvgDir[keep] = SMC15_states[si].fvgDir[k];
                        SMC15_states[si].fvgT[keep] = SMC15_states[si].fvgT[k];
                    }
                    keep++;
                }
            }
            SMC15_states[si].fvgCount = keep;
        }

        // MQL5:2646. 4.1 IDM sweep tracking on registered zones (a swept
        // IDM validates the OB; zones older than 3 days are consumed).
        private void SMC15_UpdateZoneSweeps(string sym, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            int n = SMC15_zones.Count;
            if (n == 0) return;
            double bh = DQ(S.mDoc, 1, 1), bl = DQ(S.mDoc, 1, 2);
            DateTime bt = DQTime(S.mDoc, 0);
            if (bh <= 0.0 || bl <= 0.0 || bt <= Unix0) return;
            double slack = SMC15_states[si].atrTF * InpSMC15_IDMSlackATR;
            for (int z = 0; z < n; z++)
            {
                if (SMC15_zones[z].consumed || SMC15_zones[z].symbol != sym) continue;
                if ((bt - SMC15_zones[z].created).TotalSeconds > 3 * 86400) { SMC15_zones[z].consumed = true; continue; }
                if (SMC15_zones[z].idmLevel > 0.0 && !SMC15_zones[z].idmSwept)
                {
                    if (SMC15_zones[z].dir == (int)SMC15_DIR.SMC15_LONG && bl <= SMC15_zones[z].idmLevel - slack)
                    {
                        SMC15_zones[z].idmSwept = true;
                        SMC15_Log(ElsConstants.SMC15_C_IDM_SWEPT, sym, MqlString.StringFormat("IDM %s swept -> OB validated",
                            MqlString.DoubleToString(SMC15_zones[z].idmLevel, S.digits)));
                    }
                    if (SMC15_zones[z].dir == (int)SMC15_DIR.SMC15_SHORT && bh >= SMC15_zones[z].idmLevel + slack)
                    {
                        SMC15_zones[z].idmSwept = true;
                        SMC15_Log(ElsConstants.SMC15_C_IDM_SWEPT, sym, MqlString.StringFormat("IDM %s swept -> OB validated",
                            MqlString.DoubleToString(SMC15_zones[z].idmLevel, S.digits)));
                    }
                }
            }
        }

        // MQL5:2692. 4.10 Imbalance footprint check for a zone (an
        // overlapping doctrine-TF FVG or a 1.5-ATR displacement leg).
        private bool SMC15_ZoneHasImbalance(string sym, SMC15_DIR dir, double zh, double zl, double atr)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return false;
            List<MqlRates> s = S.mDoc;
            if (DQCount(s) < 16) return false;
            for (int i = 1; i <= 10; i++)
            {
                if (dir == SMC15_DIR.SMC15_LONG)
                {
                    double bottom = DQ(s, i + 2, 1), top = DQ(s, i, 2);
                    if (top > bottom && bottom <= zh && zl <= top) return true;
                    double o = DQ(s, i, 0), c = DQ(s, i, 3), h = DQ(s, i, 1), l = DQ(s, i, 2);
                    if (atr > 0.0 && (h - l) >= 1.5 * atr && c > o && l <= zh && h >= zl) return true;
                }
                else
                {
                    double bottom = DQ(s, i, 2), top = DQ(s, i + 2, 1);
                    if (top > bottom && bottom <= zh && zl <= top) return true;
                    double o = DQ(s, i, 0), c = DQ(s, i, 3), h = DQ(s, i, 1), l = DQ(s, i, 2);
                    if (atr > 0.0 && (h - l) >= 1.5 * atr && c < o && l <= zh && h >= zl) return true;
                }
            }
            return false;
        }

        // MQL5:2719. Zone registry lookup (symbol + dir + bounds, 3-point tol).
        private int SMC15_FindZone(string sym, SMC15_DIR dir, double zoneHigh, double zoneLow)
        {
            SymCtx S = SMC15_Ctx(sym);
            double tol = 3.0 * ((S != null && S.point > 0.0) ? S.point : 0.0);
            if (tol <= 0.0) tol = 0.00001;
            int n = SMC15_zones.Count;
            for (int i = n - 1; i >= 0; i--)
            {
                if (SMC15_zones[i].consumed) continue;
                if (SMC15_zones[i].symbol != sym || SMC15_zones[i].dir != (int)dir) continue;
                if (MqlMath.MathAbs(SMC15_zones[i].high - zoneHigh) <= tol && MqlMath.MathAbs(SMC15_zones[i].low - zoneLow) <= tol)
                    return i;
            }
            return -1;
        }

        // MQL5:2738. 4.2 Zone classification at creation (FRESH push):
        // IDM / imbalance / tier / P-D. Ring-capped registry.
        // D6 repair (SR-044): was `private void` - a same-arity twin of
        // ZoneEngine's `partial void SMC15_OnZoneCreated(...);` that did
        // NOT merge with it (different param type: overload, not impl),
        // so the AddZone call site silently vanished. Now the implementing
        // declaration; the seam signature was aligned to SMC15_DIR to match.
        partial void SMC15_OnZoneCreated(string sym, SMC15_DIR dir, double zoneHigh, double zoneLow)
        {
            if (!InpSMC15_Enable) return;
            if (zoneHigh <= zoneLow) return;
            if (SMC15_FindZone(sym, dir, zoneHigh, zoneLow) >= 0) return;
            int si = SMC15_StateIndex(sym);
            SymCtx S = SMC15_Ctx(sym);
            SMC15_ZoneVerdict v = new SMC15_ZoneVerdict();
            v.symbol = sym; v.dir = (int)dir; v.high = zoneHigh; v.low = zoneLow;
            v.created = (S != null) ? DQTime(S.mDoc, 0) : TimeCurrent();
            v.consumed = false;
            v.hasImbalance = SMC15_ZoneHasImbalance(sym, dir, zoneHigh, zoneLow, SMC15_states[si].atrTF);
            v.idmLevel = 0.0; v.idmSwept = false;
            if (SMC15_states[si].idmValid && SMC15_states[si].idmLevel > 0.0)
            {
                double idm = SMC15_states[si].idmLevel;
                double span = zoneHigh - zoneLow;
                if (dir == SMC15_DIR.SMC15_LONG && idm <= zoneLow + 0.25 * span) v.idmLevel = idm;
                if (dir == SMC15_DIR.SMC15_SHORT && idm >= zoneHigh - 0.25 * span) v.idmLevel = idm;
            }
            if (v.idmLevel > 0.0) v.tier = (int)SMC15_TIER.SMC15_TIER_1;
            else if (v.hasImbalance) v.tier = (int)SMC15_TIER.SMC15_TIER_2;
            else v.tier = (int)SMC15_TIER.SMC15_TIER_3;
            v.pdSide = SMC15_PDOf((zoneHigh + zoneLow) / 2.0, si);
            int n = SMC15_zones.Count;
            if (n < ElsConstants.SMC15_ZONE_CAP) SMC15_zones.Add(v);
            else { SMC15_zones[SMC15_zoneNext] = v; SMC15_zoneNext = (SMC15_zoneNext + 1) % ElsConstants.SMC15_ZONE_CAP; }
            SMC15_Log(ElsConstants.SMC15_C_TIER, sym, MqlString.StringFormat("zone %s [%s-%s] -> T%s  idm=%s  imb=%s",
                (dir == SMC15_DIR.SMC15_LONG ? "LONG" : "SHORT"),
                MqlString.DoubleToString(zoneLow, (S != null) ? S.digits : 5),
                MqlString.DoubleToString(zoneHigh, (S != null) ? S.digits : 5),
                MqlString.IntegerToString(v.tier),
                MqlString.DoubleToString(v.idmLevel, (S != null) ? S.digits : 5),
                (v.hasImbalance ? "Y" : "N")));
        }

        // MQL5:2770. 4.12 Nearest opposing liquidity pool (primary target
        // magnet): nearest UNSWEPT pool wins, else nearest pool of any state.
        private double SMC15_NearestOpposingPool(string sym, SMC15_DIR dir, double entry, int si)
        {
            SymCtx S = SMC15_Ctx(sym);
            double pt = (S != null && S.point > 0.0) ? S.point : 0.0;
            if (pt <= 0.0) pt = 0.00001;
            double bestUnswept = 0.0, bestAny = 0.0;
            for (int k = 0; k < ElsConstants.SMC15_POOL_SLOTS; k++)
            {
                double p = SMC15_states[si].pools[k].price;
                if (p <= 0.0) continue;
                if (dir == SMC15_DIR.SMC15_LONG && p > entry + pt)
                {
                    if (!SMC15_states[si].pools[k].swept && (bestUnswept == 0.0 || p < bestUnswept)) bestUnswept = p;
                    if (bestAny == 0.0 || p < bestAny) bestAny = p;
                }
                if (dir == SMC15_DIR.SMC15_SHORT && p < entry - pt)
                {
                    if (!SMC15_states[si].pools[k].swept && (bestUnswept == 0.0 || p > bestUnswept)) bestUnswept = p;
                    if (bestAny == 0.0 || p > bestAny) bestAny = p;
                }
            }
            if (bestUnswept > 0.0) return bestUnswept;
            return bestAny;
        }

        // MQL5:2797. 4.9 Nearest UNFILLED IFC (doctrine FVG) on the
        // entry->target path (intermediate magnet; 0 = none).
        private double SMC15_PathIFC(string sym, SMC15_DIR dir, double entry, double liqTarget)
        {
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return 0.0;
            List<MqlRates> s = S.mDoc;
            int look = 40;
            if (DQCount(s) < look + 4) return 0.0;
            if (dir == SMC15_DIR.SMC15_LONG)
            {
                double best = 0.0;
                for (int i = 1; i <= look; i++)
                {
                    double bottom = DQ(s, i + 2, 1), top = DQ(s, i, 2);
                    if (bottom <= 0.0 || top <= bottom) continue;
                    double mn = double.MaxValue;
                    for (int j = 1; j < i; j++) { double l = DQ(s, j, 2); if (l > 0.0 && l < mn) mn = l; }
                    if (mn <= bottom) continue;
                    if (bottom > entry && bottom < liqTarget && (best == 0.0 || bottom < best)) best = bottom;
                }
                return best;
            }
            double bestS = 0.0;
            for (int i = 1; i <= look; i++)
            {
                double top = DQ(s, i + 2, 2), bottom = DQ(s, i, 1);
                if (top <= 0.0 || top <= bottom) continue;
                double mx = -double.MaxValue;
                for (int j = 1; j < i; j++) { double h = DQ(s, j, 1); if (h > 0.0 && h > mx) mx = h; }
                if (mx >= top) continue;
                if (top < entry && top > liqTarget && (bestS == 0.0 || top > bestS)) bestS = top;
            }
            return bestS;
        }

        // MQL5:2832. 4.6 SMT-lite divergence: my fresh extreme unconfirmed
        // by the partner. Partner resolves through the scanned universe;
        // fail-safe false when absent (the documented neutral).
        private bool SMC15_SMTDivergence(string sym, string partner, SMC15_DIR dir)
        {
            if (MqlString.StringLen(partner) == 0) return false;
            SymCtx S = SMC15_Ctx(sym);
            SymCtx P = SMC15_Ctx(partner);
            if (S == null || P == null) return false;
            int N = InpSMC15_SMTBars, W = InpSMC15_SMTWindow;
            if (N < 5 || W < 1) return false;
            if (DQCount(S.mDoc) < N + 2 || DQCount(P.mDoc) < N + 2) return false;
            int myIdx = 0, parIdx = 0;
            if (dir == SMC15_DIR.SMC15_LONG)
            {
                double myV = double.MaxValue, parV = double.MaxValue;
                for (int i = 1; i <= N; i++)
                {
                    double a = DQ(S.mDoc, i, 2); if (a > 0.0 && a < myV) { myV = a; myIdx = i; }
                    double b = DQ(P.mDoc, i, 2); if (b > 0.0 && b < parV) { parV = b; parIdx = i; }
                }
                if (myIdx < 1 || myIdx > W) return false;
                return (parIdx - myIdx) > W;
            }
            double myV2 = -double.MaxValue, parV2 = -double.MaxValue;
            for (int i = 1; i <= N; i++)
            {
                double a = DQ(S.mDoc, i, 1); if (a > 0.0 && a > myV2) { myV2 = a; myIdx = i; }
                double b = DQ(P.mDoc, i, 1); if (b > 0.0 && b > parV2) { parV2 = b; parIdx = i; }
            }
            if (myIdx < 1 || myIdx > W) return false;
            return (parIdx - myIdx) > W;
        }

        // MQL5:2864. 4.8 AMD distribution phase: manipulation done (Asian
        // sweep in London) on the right side of entry, inside a kill zone.
        private bool SMC15_IsDistribution(SMC15_DIR dir, double entry, int si)
        {
            if (!SMC15_states[si].manipValid) return false;
            double mx = SMC15_states[si].manipExtreme;
            if (mx <= 0.0) return false;
            if (dir == SMC15_DIR.SMC15_LONG && !(mx < entry)) return false;
            if (dir == SMC15_DIR.SMC15_SHORT && !(mx > entry)) return false;
            return SMC15_InKillZone();
        }

        // MQL5:2877. 4.12 RR helper (computed & reported, not fixed).
        private double SMC15_RR(double entry, double sl, double target, SMC15_DIR dir)
        {
            if (entry <= 0.0 || sl <= 0.0 || target <= 0.0) return 0.0;
            if (dir == SMC15_DIR.SMC15_LONG)
            { if (sl >= entry || target <= entry) return 0.0; return (target - entry) / (entry - sl); }
            if (sl <= entry || target >= entry) return 0.0;
            return (entry - target) / (sl - entry);
        }

        // MQL5:2891. Gate reset (passthrough defaults; tier 3 = unproven).
        private void SMC15_ResetGate(SMC15_Gate g)
        {
            g.allowed = true; g.blockCode = 0; g.reason = "OK"; g.scoreAdjust = 0.0;
            g.tier = (int)SMC15_TIER.SMC15_TIER_3; g.idmSwept = false; g.pdSide = (int)SMC15_PD.SMC15_PD_EQ;
            g.htfBias = (int)SMC15_BIAS.SMC15_BIAS_NONE; g.inKillZone = false; g.smtDivergence = false;
            g.target = 0.0; g.ifcTarget = 0.0;
        }

        // MQL5:2899. THE GATE - call where a candidate signal is finalized
        // (before scoring/order send). v3.16: the doctrine DEGRADES the
        // score, it never vetoes - every former hard block is a bounded
        // penalty inside the MaxScoreAdj budget. Returns the gate verdict
        // (always allowed=true in v3.16) + score adjust + pool target + IFC.
        private SMC15_Gate SMC15_GateEntry(string sym, SMC15_DIR dir, double entry, double zHigh, double zLow)
        {
            SMC15_Gate g = new SMC15_Gate();
            SMC15_ResetGate(g);
            if (!InpSMC15_Enable) return g;
            int si = SMC15_StateIndex(sym);
            int zi = SMC15_FindZone(sym, dir, zHigh, zLow);
            if (zi < 0) { SMC15_OnZoneCreated(sym, dir, zHigh, zLow); zi = SMC15_FindZone(sym, dir, zHigh, zLow); }
            int tier = (int)SMC15_TIER.SMC15_TIER_3;
            double idmL = 0.0;
            bool idmSwept = false, hasImb = false;
            if (zi >= 0)
            {
                tier = SMC15_zones[zi].tier; idmL = SMC15_zones[zi].idmLevel;
                idmSwept = SMC15_zones[zi].idmSwept; hasImb = SMC15_zones[zi].hasImbalance;
            }
            g.tier = tier; g.idmSwept = idmSwept;
            //--- context
            g.pdSide = SMC15_PDOf(entry, si);
            bool pdAligned = (dir == SMC15_DIR.SMC15_LONG ? (g.pdSide == (int)SMC15_PD.SMC15_PD_DISCOUNT || g.pdSide == (int)SMC15_PD.SMC15_PD_EQ)
                                                          : (g.pdSide == (int)SMC15_PD.SMC15_PD_PREMIUM || g.pdSide == (int)SMC15_PD.SMC15_PD_EQ));
            g.htfBias = SMC15_states[si].htfBias;
            bool biasAligned = (g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_NONE) ? true
                : (dir == SMC15_DIR.SMC15_LONG ? g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_BULL : g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_BEAR);
            g.inKillZone = SMC15_InKillZone();
            g.smtDivergence = (InpSMC15_UseSMT ? SMC15_SMTDivergence(sym, InpSMC15_SMTPartner, dir) : false);
            bool amdOK = (InpSMC15_UsePo3 ? SMC15_IsDistribution(dir, entry, si) : false);
            int confl = 0;
            if (pdAligned && SMC15_states[si].rangeValid) confl++;
            if (g.inKillZone) confl++;
            if (biasAligned && g.htfBias != (int)SMC15_BIAS.SMC15_BIAS_NONE) confl++;
            if (g.smtDivergence) confl++;
            if (amdOK) confl++;
            //--- quality gates (soft penalties inside the budget)
            if (InpSMC15_StrictImbalance && !hasImb)
            { g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_IMB; g.reason = "no imbalance footprint (soft)"; }
            if (InpSMC15_UseIDM && idmL > 0.0 && !idmSwept)
            { g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_IDM; g.reason = "IDM not swept yet (soft)"; }
            if (InpSMC15_UseTiers && tier == (int)SMC15_TIER.SMC15_TIER_3 && confl < InpSMC15_Tier3Confluences)
            {
                g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_T3;
                g.reason = MqlString.StringFormat("T3 confluences %s/%s (soft)",
                    MqlString.IntegerToString(confl), MqlString.IntegerToString(InpSMC15_Tier3Confluences));
            }
            if (InpSMC15_UsePD && SMC15_states[si].rangeValid && !pdAligned)
            {
                g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_PD; g.reason = "wrong side of equilibrium (soft)";
                SMC15_Log(ElsConstants.SMC15_C_PD_STATE, sym, "penalized: " + g.reason);
            }
            if (InpSMC15_StructBias && g.htfBias != (int)SMC15_BIAS.SMC15_BIAS_NONE && !biasAligned)
            { g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_BIAS; g.reason = "counter HTF structure (soft)"; }
            if (InpSMC15_UseSessions && !g.inKillZone)
            { g.scoreAdjust -= ElsConstants.DOCTRINE_PEN_KZ; g.reason = "outside kill zones (soft)"; }
            //--- bonuses (bounded, in-budget)
            if (InpSMC15_UsePD && SMC15_states[si].rangeValid && pdAligned)
            {
                double half = (SMC15_states[si].rangeHigh - SMC15_states[si].rangeLow) / 2.0;
                if (half > 0.0)
                {
                    double depth = (dir == SMC15_DIR.SMC15_LONG ? (SMC15_states[si].rangeEQ - entry) / half
                                                               : (entry - SMC15_states[si].rangeEQ) / half);
                    depth = MqlMath.MathMax(0.0, MqlMath.MathMin(1.0, depth));
                    g.scoreAdjust += 5.0 * depth;
                }
            }
            if (InpSMC15_UseTiers)
            { if (tier == (int)SMC15_TIER.SMC15_TIER_1) g.scoreAdjust += 5.0; else if (tier == (int)SMC15_TIER.SMC15_TIER_3) g.scoreAdjust -= 5.0; }
            if (g.smtDivergence) { g.scoreAdjust += 5.0; SMC15_Log(ElsConstants.SMC15_C_SMT, sym, "SMT divergence confirmed"); }
            if (amdOK) { g.scoreAdjust += 5.0; SMC15_Log(ElsConstants.SMC15_C_AMD, sym, "AMD distribution alignment"); }
            double cap = (double)InpSMC15_MaxScoreAdj;
            g.scoreAdjust = MqlMath.MathMax(-cap, MqlMath.MathMin(cap, g.scoreAdjust));
            //--- targets
            if (InpSMC15_UsePools) g.target = SMC15_NearestOpposingPool(sym, dir, entry, si);
            if (InpSMC15_UseIFCTargets && g.target > 0.0)
            {
                g.ifcTarget = SMC15_PathIFC(sym, dir, entry, g.target);
                if (g.ifcTarget > 0.0)
                    SMC15_Log(ElsConstants.SMC15_C_IFC_TARGET, sym, MqlString.StringFormat("IFC magnet %s before target %s",
                        MqlString.DoubleToString(g.ifcTarget, 5), MqlString.DoubleToString(g.target, 5)));
            }
            if (InpSMC15_Verbose)
                SMC15_Log(ElsConstants.SMC15_C_TIER, sym, MqlString.StringFormat("gate OK T%s score%s pd=%s kz=%s bias=%s tgt=%s",
                    MqlString.IntegerToString(tier),
                    (g.scoreAdjust >= 0.0 ? "+" : "") + MqlString.DoubleToString(g.scoreAdjust, 1),
                    (g.pdSide == (int)SMC15_PD.SMC15_PD_DISCOUNT ? "D" : (g.pdSide == (int)SMC15_PD.SMC15_PD_PREMIUM ? "P" : "EQ")),
                    (g.inKillZone ? "Y" : "N"),
                    (g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_BULL ? "BULL" : (g.htfBias == (int)SMC15_BIAS.SMC15_BIAS_BEAR ? "BEAR" : "-")),
                    MqlString.DoubleToString(g.target, 5)));
            SMC15_lastGate = g; SMC15_lastGateSym = sym; SMC15_lastGateTime = TimeCurrent();
            return g;
        }

        // MQL5:2990. Per-bar doctrine engine update (self-throttling):
        // no-ops unless a new doctrine-TF bar has formed.
        private void SMC15_Update(string sym)
        {
            if (!InpSMC15_Enable) return;
            if (MqlString.StringLen(sym) == 0) return;
            int si = SMC15_StateIndex(sym);
            SymCtx S = SMC15_Ctx(sym);
            if (S == null) return;
            DateTime t0 = DQTime(S.mDoc, 0);
            if (t0 <= Unix0) return;
            if (SMC15_states[si].lastTFBar == t0) return;
            SMC15_states[si].lastTFBar = t0;
            SMC15_states[si].atrTF = SMC15_ATR(S.mDoc, 14);
            SMC15_UpdateSwingsTF(sym, si);
            SMC15_UpdateBOSTF(sym, si);
            SMC15_UpdateFVGs(sym, si);
            SMC15_UpdateZoneSweeps(sym, si);
            SMC15_CheckPoolSweeps(sym, si);
            SMC15_UpdateSessions(sym, si);
            SMC15_UpdateHTF(sym, si);
        }

        // MQL5:3013. Preflight (codes 25-36): bad doctrine inputs refuse to
        // start the bot instead of failing per-candidate. The MQL5 _Symbol
        // log context becomes the first scanned symbol (diagnostic only).
        private bool SMC15_Preflight()
        {
            string ctxSym = (g_symCount > 0) ? g_ctx[0].sym : "-";
            bool ok = true;
            if (InpSMC15_AsiaStartH < 0 || InpSMC15_AsiaStartH > 23 ||
                InpSMC15_AsiaEndH < 1 || InpSMC15_AsiaEndH > 24 ||
                InpSMC15_AsiaStartH >= InpSMC15_AsiaEndH)
            { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "bad Asian window inputs"); }
            if (InpSMC15_LondonKZStart >= InpSMC15_LondonKZEnd || InpSMC15_NYKZStart >= InpSMC15_NYKZEnd)
            { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "bad Kill Zone inputs"); }
            if (InpSMC15_UTCOffset != -99 && (InpSMC15_UTCOffset < -14 || InpSMC15_UTCOffset > 14))
            { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "UTC offset out of range"); }
            if (InpSMC15_SwingBars < 1 || InpSMC15_SwingBars > 10)
            { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "swing bars out of range"); }
            if (InpSMC15_MaxScoreAdj < 0 || InpSMC15_MaxScoreAdj > 50)
            { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "score adjustment cap out of range"); }
            if (InpSMC15_UseSMT && MqlString.StringLen(InpSMC15_SMTPartner) > 0)
            {
                if (SafeGetSymbol(InpSMC15_SMTPartner) == null)
                { ok = false; SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, "SMT partner unavailable: " + InpSMC15_SMTPartner); }
            }
            SMC15_Log(ElsConstants.SMC15_C_PREFLIGHT, ctxSym, (ok ? "preflight OK" : "preflight FAILED"));
            return ok;
        }

        // MQL5:3037. Doctrine init (called from ModuleInitD4).
        private bool SMC15_Init()
        {
            if (!InpSMC15_Enable)
            { _log.Print("[SMC15] master switch OFF - reproducing v3.14 behavior exactly"); return true; }
            if (!SMC15_Preflight()) return false;
            int off = SMC15_GmtOff();
            _log.Print("[SMC15] " + SMC15_Version() + " active (modules 4.1-4.12, gates fail-safe)  UTC-off " +
                (InpSMC15_UTCOffset <= -99 ? "auto" : "fixed") + "=" + MqlString.IntegerToString(off));
            return true;
        }
    }
}
