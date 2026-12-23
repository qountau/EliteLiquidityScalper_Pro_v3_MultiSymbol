// D4a — CONTEXTUAL STATISTICS + POSTURE + TUNER (F-061a; SECTION 31b [P]/[T]).
// Ports: RecordCtxStat (MQL5:22358), ContextualExpectancy (MQL5:22386),
// BlendStat (MQL5:22411), RichCtxExpectancy (MQL5:22420),
// RichRecordCtxStat (MQL5:22488), PoolLiqClass (MQL5:22524),
// SetupLiqClass (MQL5:22537), ContextualScoreAdj (MQL5:22558),
// PushRecentR (MQL5:22594), UpdateOperatingMode (MQL5:22601),
// AutoTuneOnClose (MQL5:27960), TemporalGovOffset (MQL5:33450).
// Close-path callers (RecordCtxStat/RichRecordCtxStat/AutoTuneOnClose/TGOnClose
// attribution) wire in D7; the read path is live in D4a.
//
// cTrader mappings: pure logic. g_rich eviction shifts references (audited:
// the overwritten tail slot is replaced by the new node, no aliasing).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:22358. Contextual statistics with shrinkage (Modules 30/31).
        private void RecordCtxStat(ENUM_ARCHETYPE arch, int regime, int sessQ, int dir, double R)
        {
            if (!InpStatsCtxEnable) return;
            int a = (int)arch;
            if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return;
            for (int k = 0; k < g_ctxStatCount; k++)
                if (g_ctxStats[k].arch == a && g_ctxStats[k].regime == regime &&
                    g_ctxStats[k].sessQ == sessQ && g_ctxStats[k].dir == dir)
                {
                    g_ctxStats[k].trades++;
                    if (R > 0.0) g_ctxStats[k].wins++;
                    g_ctxStats[k].sumR += R;
                    return;
                }
            if (g_ctxStatCount >= ElsConstants.CTXSTAT_NODES) return;
            CtxStatNode nd = new CtxStatNode();
            nd.arch = a; nd.regime = regime; nd.sessQ = sessQ; nd.dir = dir;
            nd.trades = 1; nd.wins = (R > 0.0) ? 1 : 0; nd.sumR = R;
            g_ctxStats[g_ctxStatCount++] = nd;
        }

        // MQL5:22386. Shrunk contextual expectancy: node statistic blended
        // toward the archetype GLOBAL by sample weight vs InpStatsShrinkK.
        private double ContextualExpectancy(ENUM_ARCHETYPE arch, int regime,
            int sessQ, int dir, ref int samples)
        {
            samples = 0;
            int a = (int)arch;
            if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return 0.0;
            int nN = 0;
            double sumN = 0.0;
            for (int k = 0; k < g_ctxStatCount; k++)
                if (g_ctxStats[k].arch == a && g_ctxStats[k].regime == regime &&
                    g_ctxStats[k].sessQ == sessQ && g_ctxStats[k].dir == dir)
                { nN = g_ctxStats[k].trades; sumN = g_ctxStats[k].sumR; break; }
            int nG = g_arch[a].trades;
            double sumG = g_arch[a].sum_R;
            samples = nN + nG;
            if (samples < ElsConstants.CTXSTAT_MIN_GLOB) return 0.0;
            if (nN <= 0) return 0.0;
            double eN = sumN / (double)nN;
            double eG = (nG > 0) ? sumG / (double)nG : 0.0;
            double w = (double)nN / ((double)nN + InpStatsShrinkK);
            return w * eN + (1.0 - w) * eG;
        }

        // MQL5:22411. Shrinkage helper: a node statistic blended toward its
        // blended PARENT by sample weight n/(n+K).
        private double BlendStat(int n, double sum, double parentE, double K)
        {
            if (n <= 0) return parentE;
            double e = sum / (double)n;
            double w = (double)n / ((double)n + K);
            return w * e + (1.0 - w) * parentE;
        }

        // MQL5:22420. v4.20 [P2-10]: RICH hierarchical contextual expectancy.
        // L5 leaf -> L4 (+q) -> L3 (arch/regime/sess/dir) -> L2 (legacy pooled
        // nodes) -> L1 (archetype global), each level blending toward its parent.
        private double RichCtxExpectancy(ENUM_ARCHETYPE arch, int regime, int sessQ,
            int dir, int liqClass, int qBand, int rrBand, int symIdx, ref int samples)
        {
            samples = 0;
            int a = (int)arch;
            if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return 0.0;
            if (!InpStatsRichOn) return 0.0;

            int nG = g_arch[a].trades;
            double eG = (nG > 0) ? g_arch[a].sum_R / (double)nG : 0.0;

            int nL2 = 0; double sumL2 = 0.0;
            for (int k = 0; k < g_ctxStatCount; k++)
                if (g_ctxStats[k].arch == a && g_ctxStats[k].regime == regime &&
                    g_ctxStats[k].sessQ == sessQ && g_ctxStats[k].dir == dir)
                { nL2 = g_ctxStats[k].trades; sumL2 = g_ctxStats[k].sumR; break; }
            double eL2 = BlendStat(nL2, sumL2, eG, 8.0);

            int nL3 = 0; double sumL3 = 0.0;
            for (int k = 0; k < g_richCount; k++)
                if (g_rich[k].arch == a && g_rich[k].regime == regime &&
                    g_rich[k].sessQ == sessQ && g_rich[k].dir == dir)
                { nL3 += g_rich[k].trades; sumL3 += g_rich[k].sumR; }
            double eL3 = BlendStat(nL3, sumL3, eL2, 6.0);

            int nL4 = 0; double sumL4 = 0.0;
            if (qBand >= 0)
                for (int k = 0; k < g_richCount; k++)
                    if (g_rich[k].arch == a && g_rich[k].regime == regime && g_rich[k].sessQ == sessQ &&
                        g_rich[k].dir == dir && g_rich[k].qBand == qBand)
                    { nL4 += g_rich[k].trades; sumL4 += g_rich[k].sumR; }
            double eL4 = (qBand >= 0) ? BlendStat(nL4, sumL4, eL3, 8.0) : eL3;

            int nL5 = 0; double sumL5 = 0.0;
            if (qBand >= 0 && rrBand >= 0 && liqClass >= 0)
                for (int k = 0; k < g_richCount; k++)
                    if (g_rich[k].arch == a && g_rich[k].regime == regime && g_rich[k].sessQ == sessQ &&
                        g_rich[k].dir == dir && g_rich[k].qBand == qBand &&
                        g_rich[k].liqClass == liqClass && g_rich[k].rrBand == rrBand &&
                        (g_rich[k].symIdx < 0 || symIdx < 0 || g_rich[k].symIdx == symIdx))
                    { nL5 += g_rich[k].trades; sumL5 += g_rich[k].sumR; }
            double eL5 = (qBand >= 0 && rrBand >= 0 && liqClass >= 0)
                         ? BlendStat(nL5, sumL5, eL4, InpStatsRichK) : eL4;

            samples = nG + nL3;
            if (nG + nL3 < ElsConstants.CTXSTAT_MIN_GLOB) return 0.0;
            return eL5;
        }

        // MQL5:22488. Record a closed trade into the rich leaf store (bounded;
        // a full store evicts the fewest-trades node).
        private void RichRecordCtxStat(ENUM_ARCHETYPE arch, int regime, int sessQ,
            int dir, int liqClass, int qBand, int rrBand, int symIdx, double R)
        {
            if (!InpStatsRichOn || !InpStatsCtxEnable) return;
            int a = (int)arch;
            if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return;
            DateTime now = TimeCurrent();
            for (int k = 0; k < g_richCount; k++)
                if (g_rich[k].arch == a && g_rich[k].regime == regime && g_rich[k].sessQ == sessQ &&
                    g_rich[k].dir == dir && g_rich[k].liqClass == liqClass && g_rich[k].qBand == qBand &&
                    g_rich[k].rrBand == rrBand && g_rich[k].symIdx == symIdx)
                {
                    g_rich[k].trades++;
                    if (R > 0.0) g_rich[k].wins++;
                    g_rich[k].sumR += R;
                    g_rich[k].last_used = now;
                    return;
                }
            if (g_richCount >= ElsConstants.CTX_RICH_NODES)
            {
                int victim = 0;
                for (int k = 1; k < g_richCount; k++)
                    if (g_rich[k].trades < g_rich[victim].trades) victim = k;
                for (int q = victim; q < g_richCount - 1; q++) g_rich[q] = g_rich[q + 1];
                g_richCount--;
            }
            RichCtxStatNode nd = new RichCtxStatNode();
            nd.arch = a; nd.regime = regime; nd.sessQ = sessQ; nd.dir = dir;
            nd.liqClass = liqClass; nd.qBand = qBand; nd.rrBand = rrBand; nd.symIdx = symIdx;
            nd.trades = 1; nd.wins = (R > 0.0) ? 1 : 0; nd.sumR = R; nd.last_used = now;
            g_rich[g_richCount++] = nd;
        }

        // MQL5:22524. v4.30 [P0-C]/v4.31 [audit-3c]: the pool's OWN liquidity
        // class, mapped from its own registry facts (tier, kind, cluster size).
        private int PoolLiqClass(LiquidityPool p)
        {
            if (p.tier == ENUM_LIQ_TIER.LIQ_TIER_1_EXTERNAL) return (int)ENUM_LIQ_CLASS.LIQ_EXTERNAL;
            if (p.kind == ENUM_LIQ_KIND.LIQ_KIND_EQH || p.kind == ENUM_LIQ_KIND.LIQ_KIND_EQL || p.cluster_size >= 2.0)
                return (int)ENUM_LIQ_CLASS.LIQ_EQUAL;
            if (p.tier == ENUM_LIQ_TIER.LIQ_TIER_2_SESSION) return (int)ENUM_LIQ_CLASS.LIQ_SESSION;
            return (int)ENUM_LIQ_CLASS.LIQ_INTERNAL;
        }

        // MQL5:22537. Setup-relevant liquidity class: swept side for reversals,
        // target side for continuations; the candidate's own registry links are
        // authoritative, the side aggregate is the fallback.
        private int SetupLiqClass(SymCtx S, SetupCandidate c)
        {
            bool reversal = (c.arch == ENUM_ARCHETYPE.ARCH_SWEEP_REV || c.arch == ENUM_ARCHETYPE.ARCH_CHOCH_REV);
            int sideClass = reversal ? ((c.dir > 0) ? S.liqBelowClass : S.liqAboveClass)
                                     : ((c.dir > 0) ? S.liqAboveClass : S.liqBelowClass);
            if (!InpLiqRegistryOn) return sideClass;
            ulong pid = reversal ? c.pool_id : c.target_pool_id;
            if (pid == 0) pid = c.pool_id;
            if (pid > 0)
                for (int k = 0; k < S.liqCount; k++)
                    if (S.liq[k].active && S.liq[k].pool_id == pid)
                        return PoolLiqClass(S.liq[k]);
            return sideClass;
        }

        // MQL5:22558. Bounded +/- CTX_SCORE_CAP score adjustment from the (rich)
        // shrunk contextual expectancy. The key mirrors exactly what
        // RegisterNewPosition captures at entry.
        private double ContextualScoreAdj(SymCtx S, SetupCandidate c, double preScore)
        {
            if (!InpStatsCtxEnable) return 0.0;
            int samples = 0;
            int liqCls = SetupLiqClass(S, c);
            double qScore = (c.pre_adj_score > 0.0) ? c.pre_adj_score : preScore;
            // SR-055: a NaN score would slip Clamp (both comparisons false)
            // and throw OverflowException on the checked (int) cast; band 0
            // is the fail-safe cold cell. No change for finite scores.
            int qBand = double.IsNaN(qScore) ? 0
                        : (int)MqlMath.Clamp(MqlMath.MathFloor(qScore / 25.0), 0, 3);
            int rrBand = (c.rr > 0.0) ? (int)MqlMath.Clamp(MqlMath.MathFloor(c.rr / 1.5), 0, 3) : -1;
            int symIdx = (S.selfIdx >= 0) ? S.selfIdx : -1;
            double e = 0.0;
            if (InpStatsRichOn)
                e = RichCtxExpectancy(c.arch, S.regime, (int)g_sessQuality, c.dir,
                                      liqCls, qBand, rrBand, symIdx, ref samples);
            else
                e = ContextualExpectancy(c.arch, S.regime, (int)g_sessQuality, c.dir, ref samples);
            if (samples < ElsConstants.CTXSTAT_MIN_GLOB) return 0.0;
            return MqlMath.Clamp(e * 12.0, -ElsConstants.CTX_SCORE_CAP, ElsConstants.CTX_SCORE_CAP);
        }

        // MQL5:22594. Recent-expectancy ring push (close path D7 calls it).
        private void PushRecentR(double R)
        {
            g_recentR[g_recentRIdx] = R;
            g_recentRIdx = (g_recentRIdx + 1) % ElsConstants.RECENT_R_RING;
            if (g_recentRCnt < ElsConstants.RECENT_R_RING) g_recentRCnt++;
        }

        // MQL5:22601. AGGRESSIVE / BALANCED / DEFENSIVE posture from drawdown
        // pressure, consecutive losses and the recent-R ring. Implements the
        // PassEngine UpdateOperatingMode seam (MQL5:15853, 1 Hz).
        partial void UpdateOperatingMode()
        {
            int mode = (int)ENUM_OP_MODE.OPMODE_BALANCED;
            string why = "balanced";

            double ddPct = 0.0;
            if (g_dayStartEquity > 0.0)
                ddPct = 100.0 * (g_dayStartEquity - g_equity) / g_dayStartEquity;
            double sumR = 0.0;
            for (int k = 0; k < g_recentRCnt; k++) sumR += g_recentR[k];
            int nR = g_recentRCnt;
            int maxCl = (InpMaxConsecLosses > 0) ? InpMaxConsecLosses : 99;

            if (ddPct >= InpMaxDailyLossPct * 0.5 || g_consecLosses >= MqlMath.MathMax(2, maxCl - 1))
            {
                mode = (int)ENUM_OP_MODE.OPMODE_DEFENSIVE;
                why = MqlString.StringFormat("dd %s%% / consec %d", MqlString.DoubleToString(ddPct, 1), g_consecLosses);
            }
            else if (nR >= 20 && sumR >= ElsConstants.OPMODE_EXP_HOT && ddPct < InpMaxDailyLossPct * 0.25)
            {
                mode = (int)ENUM_OP_MODE.OPMODE_AGGRESSIVE;
                why = MqlString.StringFormat("recent +%sR / %d trades", MqlString.DoubleToString(sumR, 1), nR);
            }
            else if (nR >= 20 && sumR <= ElsConstants.OPMODE_EXP_COLD)
            {
                mode = (int)ENUM_OP_MODE.OPMODE_DEFENSIVE;
                why = MqlString.StringFormat("recent %sR / %d trades", MqlString.DoubleToString(sumR, 1), nR);
            }

            if (!InpOpModeEnable)
            {
                g_opMode = (int)InpOpModeFixed;
                g_opModeWhy = "fixed";
                return;
            }
            if (mode != g_opMode)
            {
                g_opMode = mode;
                g_opModeWhy = why;
                g_opModeStamp = TimeCurrent();
                DiagLog(ElsConstants.DIAG_SYS, "-", "operating mode -> " + OpModeToString(mode) +
                    " (" + why + ")");
            }
        }

        // MQL5:27960. Portfolio-wide threshold auto-tuner (NEW-J fix): hard
        // bounds +/- InpTuneMaxAdj, moves in BOTH directions, rollback when a
        // loosening hurts measured expectancy. Close path (D7) calls it.
        private void AutoTuneOnClose(ENUM_ARCHETYPE arch, double R)
        {
            int a = (int)arch;
            if (a <= 0 || a >= (int)ENUM_ARCHETYPE.ARCH_COUNT) return;
            g_arch[a].trades++;
            if (R > 0.0) g_arch[a].wins++;
            g_arch[a].sum_R += R;

            if (!InpAutoTuneEnabled || InpThresholdMode != ENUM_THR_MODE.THR_ADAPTIVE) return;
            if (g_arch[a].trades < InpTuneMinSample) return;
            if (g_arch[a].trades - g_arch[a].last_adj_trades < InpTuneCooldown) return;

            double exp = g_arch[a].sum_R / (double)MqlMath.MathMax(1, g_arch[a].trades);
            double adj = g_arch[a].thr_adj;

            if (exp < -0.05 && adj < InpTuneMaxAdj)
            {
                g_arch[a].thr_adj = MqlMath.MathMin(adj + 2.0, InpTuneMaxAdj);
                g_arch[a].last_adj_trades = g_arch[a].trades;
                g_arch[a].prev_exp = exp;
                _log.Print("ELS3 TUNER: " + ArchetypeToString(arch) + " expectancy " + MqlString.DoubleToString(exp, 2) +
                    "R - threshold adj +2 -> " + MqlString.DoubleToString(g_arch[a].thr_adj, 1));
            }
            else if (exp > 0.20 && adj > -InpTuneMaxAdj)
            {
                g_arch[a].thr_adj = MqlMath.MathMax(adj - 2.0, -InpTuneMaxAdj);
                g_arch[a].last_adj_trades = g_arch[a].trades;
                g_arch[a].prev_exp = exp;
                _log.Print("ELS3 TUNER: " + ArchetypeToString(arch) + " expectancy " + MqlString.DoubleToString(exp, 2) +
                    "R - threshold adj -2 -> " + MqlString.DoubleToString(g_arch[a].thr_adj, 1));
            }
            else if (adj < 0.0 && exp < g_arch[a].prev_exp - 0.15)
            {
                g_arch[a].thr_adj = MqlMath.MathMin(0.0, adj + 2.0);
                g_arch[a].last_adj_trades = g_arch[a].trades;
                _log.Print("ELS3 TUNER: " + ArchetypeToString(arch) +
                    " rollback - threshold adj -> " + MqlString.DoubleToString(g_arch[a].thr_adj, 1));
            }

            double sum = 0.0; int n = 0;
            for (int k = 1; k < (int)ENUM_ARCHETYPE.ARCH_COUNT; k++)
                if (g_arch[k].trades > 0) { sum += g_arch[k].thr_adj; n++; }
            g_thresholdNow = MqlMath.Clamp(InpBaseScore + (n > 0 ? sum / n : 0.0),
                                           InpThresholdMin, InpThresholdMax);
        }

        // MQL5:33450. v4.42 [FIX-3]: learned temporal offset - per-class
        // hour-of-day and day-of-week realized expectancy (shrunk toward the
        // class mean, dead-zoned, asymmetrically capped).
        private double TemporalGovOffset(SymCtx S)
        {
            if (!InpTGovEnable) return 0.0;
            int cls = (int)S.cls;
            if (cls < 0) cls = 0;
            if (cls > 4) cls = 4;
            MqlDateTimeParts gdt = MqlTime.TimeToStruct(TimeCurrent().AddSeconds(g_gmtOffset));
            double off = 0.0;

            int hour = gdt.Hour;
            if (hour >= 0 && hour < 24)
            {
                double classN = 0.0, classSR = 0.0;
                for (int h = 0; h < 24; h++)
                {
                    classN += g_tgH[cls * 24 + h].n;
                    classSR += g_tgH[cls * 24 + h].sumR;
                }
                double prior = (classN >= 24.0) ? classSR / classN : 0.0;
                double n = g_tgH[cls * 24 + hour].n;
                if (n >= (double)InpHGovMinSamples)
                {
                    double expR = (g_tgH[cls * 24 + hour].sumR + 12.0 * prior) / (n + 12.0);
                    if (MqlMath.MathAbs(expR) >= 0.05)
                        off += -MqlMath.Clamp(expR * InpHGovGain, -InpHGovLoosen, InpHGovTighten);
                }
            }

            int dw = gdt.DayOfWeek;                      // 0=Sun..6=Sat
            if (dw >= 1 && dw <= 5)
            {
                int dowI = dw - 1;
                double classN = 0.0, classSR = 0.0;
                for (int d2 = 0; d2 < 5; d2++)
                {
                    classN += g_tgD[cls * 5 + d2].n;
                    classSR += g_tgD[cls * 5 + d2].sumR;
                }
                double prior = (classN >= 20.0) ? classSR / classN : 0.0;
                double n = g_tgD[cls * 5 + dowI].n;
                if (n >= (double)InpDowGovMinSamples)
                {
                    double expR = (g_tgD[cls * 5 + dowI].sumR + 12.0 * prior) / (n + 12.0);
                    if (MqlMath.MathAbs(expR) >= 0.05)
                        off += -MqlMath.Clamp(expR * InpDowGovGain, -InpDowGovLoosen, InpDowGovTighten);
                }
            }
            return off;
        }
    }
}
