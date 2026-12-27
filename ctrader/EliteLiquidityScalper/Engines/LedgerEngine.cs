// LEDGER ENGINE — D5b: deal ledger + account state (§13/§14/§15 + snapshot/drawdown + V93 close guard).
//
// TRUE ports (MQL5 line refs on each method): RefreshPortfolioSnapshot (MQL5:5104),
// BumpSnapshotForSend (MQL5:5273), ReconcilePositions (MQL5:27918), portfolio counters
// (MQL5:17135), the pending-fill ring (MQL5:5178-5272), the AC position side table +
// AC_RiskKnown/AC_MaeR/AC_OnRecovered (MQL5:8895-9013), §13 deal processing (MQL5:15916-16550),
// RegisterPosTrackFromLive + PosState persistence (MQL5:16566-16975), §14 restart recovery
// (MQL5:16982), §15 day rollover + daily drawdown (MQL5:17051-17137), V66OnLossClose (MQL5:10295)
// + V68SymDayRefresh (MQL5:10191), the V93 close guard (MQL5:24868-24969), RetcodeToString
// (MQL5:25107) and AdaptiveSlippage (MQL5:17124).
//
// cTrader mappings (SR-041): MT5 per-deal pushes do not exist - each HistoricalTrade IS one
// closing deal (partials included); opens arrive via Positions.Opened plus the reconcile sweep;
// magic = Label (live) / Comment (history) == MagicLabel(); deal profit = NetProfit (the
// broker-computed DEAL_PROFIT+SWAP+COMMISSION total); entry-deal cost legs do not exist
// (close totals stay exact via NetProfit); RecoverSLFromHistory rung 2 is unavailable (cTrader
// history carries no opening-order SL) so the ladder runs STATE FILE > CURRENT-SL heuristic;
// tester = this.IsBacktesting; the state file lives at MyDocuments/ELS3_pos_v1.csv; closes go
// through this.ClosePosition with a DONE/POSITION_CLOSED/ERROR retcode shim.
//
// Seams (partial void, vanish until owned): TGOnClose (CtxStats D7/D8), AC_OnFill/AC_OnClose
// (AC drop), BEMath_OnClose (BE/exit drop), CEG_OnClose (CEG drop), TP1GovOnClose (TP1gov drop),
// KSOnClose (kill-switch drop), RRCOnClose (RR-cortex drop), EE_OnClose (entry-engine drop),
// MetaTrainOnClose (meta drop). BasketCloseAllV70 belongs to the basket overlay (D6+).
// AC_OnSubmitV + the g_acPend ring belong to the execution drop (§38, after D6+D8).
// Implements the PassEngine seams RefreshPortfolioSnapshot / ReconcilePositions /
// CheckDailyDrawdown / HandleDailyReset / SnapshotAccountState (D5 ledger).

using System;
using System.Collections.Generic;
using System.IO;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // ================= PART 0: MQL5 BUILTIN TWINS + DOWNSTREAM SEAMS =================
        // MQL5 ENUM_POSITION_TYPE values (builtin).
        private const int POSITION_TYPE_BUY = 0;
        private const int POSITION_TYPE_SELL = 1;
        // MQL5 ENUM_POSITION_PROPERTY_* selectors consumed by the ledger twins.
        private const int POSITION_TICKET = 0;
        private const int POSITION_TIME = 1;
        private const int POSITION_TYPE = 5;
        private const int POSITION_MAGIC = 6;
        private const int POSITION_VOLUME = 0;
        private const int POSITION_PRICE_OPEN = 1;
        private const int POSITION_SL = 2;
        private const int POSITION_TP = 3;
        // D6: MT5 double-enum values 4-6 (PRICE_CURRENT/SWAP/PROFIT). They
        // numerically overlap the INTEGER-enum selectors above (TYPE=5,
        // MAGIC=6) exactly as in MQL5 - no collision: each enum dispatches
        // through its own shim (Double vs Integer).
        private const int POSITION_PRICE_CURRENT = 4;
        private const int POSITION_SWAP = 5;
        private const int POSITION_PROFIT = 6;
        private const int POSITION_SYMBOL = 0;
        // MQL5 trade retcodes consumed by the V93 close guard (RetcodeToString covers all).
        private const uint TRADE_RETCODE_REQUOTE = 10004;
        private const uint TRADE_RETCODE_REJECT = 10006;
        private const uint TRADE_RETCODE_CANCEL = 10007;
        private const uint TRADE_RETCODE_PLACED = 10008;
        private const uint TRADE_RETCODE_DONE = 10009;
        private const uint TRADE_RETCODE_DONE_PARTIAL = 10010;
        private const uint TRADE_RETCODE_ERROR = 10011;
        private const uint TRADE_RETCODE_TIMEOUT = 10012;
        private const uint TRADE_RETCODE_INVALID = 10013;
        private const uint TRADE_RETCODE_INVALID_VOLUME = 10014;
        private const uint TRADE_RETCODE_INVALID_PRICE = 10015;
        private const uint TRADE_RETCODE_INVALID_STOPS = 10016;
        private const uint TRADE_RETCODE_TRADE_DISABLED = 10017;
        private const uint TRADE_RETCODE_MARKET_CLOSED = 10018;
        private const uint TRADE_RETCODE_NO_MONEY = 10019;
        private const uint TRADE_RETCODE_PRICE_CHANGED = 10020;
        private const uint TRADE_RETCODE_PRICE_OFF = 10021;
        private const uint TRADE_RETCODE_INVALID_EXPIRATION = 10022;
        private const uint TRADE_RETCODE_ORDER_CHANGED = 10023;
        private const uint TRADE_RETCODE_TOO_MANY_REQUESTS = 10024;
        private const uint TRADE_RETCODE_NO_CHANGES = 10025;
        private const uint TRADE_RETCODE_SERVER_DISABLES_AT = 10026;
        private const uint TRADE_RETCODE_CLIENT_DISABLES_AT = 10027;
        private const uint TRADE_RETCODE_LOCKED = 10028;
        private const uint TRADE_RETCODE_FROZEN = 10029;
        private const uint TRADE_RETCODE_INVALID_FILL = 10030;
        private const uint TRADE_RETCODE_CONNECTION = 10031;
        private const uint TRADE_RETCODE_ONLY_REAL = 10032;
        private const uint TRADE_RETCODE_LIMIT_ORDERS = 10033;
        private const uint TRADE_RETCODE_LIMIT_VOLUME = 10034;
        private const uint TRADE_RETCODE_POSITION_CLOSED = 10096;
        // MQL5:16725. The state-file name (a #define string, not in Constants.Generated).
        private const string POSSTATE_FILE = "ELS3_pos_v1.csv";

        // ---- downstream close-path hooks (owned by later drops; vanish until then) ----
        partial void TGOnClose(int ti, int ci, double R);
        partial void AC_OnFill(ulong ticket, string sym, int dir, ulong deal);
        partial void AC_OnClose(int ti, int ci, double R, double totalProfit);
        partial void BEMath_OnClose(SymCtx S, ulong tk, double mfeR, double lockedR);
        partial void CEG_OnClose(int ti, int ci, double totalProfit);
        partial void TP1GovOnClose(int ti, int ci);
        partial void KSOnClose(int ti, int ci, double R);
        partial void RRCOnClose(int ti, int ci, double R);
        partial void EE_OnClose(int ti, int ci, double R, double totalProfit);
        partial void MetaTrainOnClose(int ti, int ci, double R);

        // ================= PART 1: cTrader TRADE BRIDGE (SR-041) =================
        private Position _selPos = null;   // MQL5 selected-position semantics for the Get* twins
        private uint _lastCloseRetcode = 0;      // g_trade.ResultRetcode() shim for close sends
        private string _lastCloseError = "";     // cTrader Error text of the last failed close

        // The position label that carries InpMagicNumber (the §38 execution drop must stamp
        // BOTH Label and Comment with this; the ledger filters live positions by Label and
        // history deals by Comment because HistoricalTrade exposes no Label).
        private string MagicLabel()
        {
            string m = (InpMagicNumber ?? "").Trim();
            if (m == "") m = _magicNumber.ToString();
            return m;
        }

        private bool IsOurPosition(Position p)
        {
            return p != null && p.Label == MagicLabel();
        }

        private Position FindLivePosition(ulong ticket)
        {
            foreach (Position p in Positions)
                if (p != null && (ulong)p.Id == ticket) return p;
            return null;
        }

        // MQL5:PositionsTotal. Counts every account position; call sites filter by magic.
        private int PositionsTotal()
        {
            return Positions.Count;
        }

        // MQL5:PositionGetTicket(i). Selects (like MQL5) and returns the ticket, 0 when out of range.
        // Enumerates (no indexer dependency - Positions documents Count/Find/FindAll/FindById only).
        private ulong PositionGetTicket(int i)
        {
            _selPos = null;
            if (i < 0) return 0UL;
            int k = 0;
            foreach (Position p in Positions)
            {
                if (k == i)
                {
                    _selPos = p;
                    return (p != null) ? (ulong)p.Id : 0UL;
                }
                k++;
            }
            return 0UL;
        }

        private bool PositionSelectByTicket(ulong ticket)
        {
            _selPos = FindLivePosition(ticket);
            return _selPos != null;
        }

        private double PositionGetDouble(int prop)
        {
            if (_selPos == null) return 0.0;
            if (prop == POSITION_VOLUME) return _selPos.Quantity;   // lots, like MT5 VOLUME
            if (prop == POSITION_SL) return _selPos.StopLoss ?? 0.0;
            if (prop == POSITION_TP) return _selPos.TakeProfit ?? 0.0;
            if (prop == POSITION_PRICE_OPEN) return _selPos.EntryPrice;
            if (prop == POSITION_SWAP) return _selPos.Swap;
            if (prop == POSITION_PROFIT) return _selPos.GrossProfit;   // D6: price PnL excl. swap (MT5 PROFIT semantic; PROFIT+SWAP callers stay exact)
            return 0.0;
        }

        private long PositionGetInteger(int prop)
        {
            if (_selPos == null) return 0;
            if (prop == POSITION_TYPE)
                return (_selPos.TradeType == TradeType.Buy) ? POSITION_TYPE_BUY : POSITION_TYPE_SELL;
            if (prop == POSITION_TIME) return MqlTime.ToUnix(_selPos.EntryTime);
            // No cTrader magic field: ours iff the label matches (SR-041).
            if (prop == POSITION_MAGIC) return IsOurPosition(_selPos) ? _magicNumber : 0;
            if (prop == POSITION_TICKET) return (long)_selPos.Id;
            return 0;
        }

        private string PositionGetString(int prop)
        {
            if (_selPos == null) return "";
            if (prop == POSITION_SYMBOL) return _selPos.SymbolName ?? "";
            return "";
        }

        // History-deal ownership: tracked PositionId (ours by construction) or the Comment stamp.
        private bool IsOurHistoryDeal(HistoricalTrade ht)
        {
            if (ht == null) return false;
            if (FindPosTrack((ulong)ht.PositionId) >= 0) return true;
            return ht.Comment == MagicLabel();
        }

        // The cTrader OnTradeTransaction equivalent for CLOSES. Walks the account History bounded
        // to the current day (like MQL5 HistorySelect(g_dayKey, now+60)); every unseen closing deal
        // of ours is processed exactly once via the g_seenDeals dedup ring. Called from the
        // Positions.Closed/Modified events (immediacy) and from ReconcilePositions (1 Hz guarantee -
        // no event can be missed, backtest included). Idempotent by construction.
        private void ScanHistoryBridge()
        {
            DateTime from = g_dayKey;
            DateTime hi = TimeCurrent().AddSeconds(60);
            foreach (HistoricalTrade ht in History)
            {
                if (ht == null) continue;
                if (ht.ClosingTime < from || ht.ClosingTime > hi) continue;   // day-bounded, like HistorySelect
                if (!IsOurHistoryDeal(ht)) continue;
                ulong dealKey = (ulong)ht.ClosingDealId;
                if (DealAlreadySeen(dealKey)) continue;
                MarkDealSeen(dealKey);
                ProcessClosedDeal(ht);
            }
            // v3.16 [F6]: exposure changes on every deal batch, exactly like OnTradeTransaction.
            RefreshPortfolioSnapshot();
        }

        private void Ledger_OnPositionOpened(PositionOpenedEventArgs args)
        {
            if (args == null || args.Position == null) return;
            if (!IsOurPosition(args.Position)) return;   // the OnTradeTransaction magic gate
            ProcessOpenedDeal(args.Position);
            RefreshPortfolioSnapshot();
        }

        private void Ledger_OnPositionClosed(PositionClosedEventArgs args)
        {
            if (args == null || args.Position == null) return;
            ScanHistoryBridge();
        }

        private void Ledger_OnPositionModified(PositionModifiedEventArgs args)
        {
            if (args == null || args.Position == null) return;
            ScanHistoryBridge();   // partial closes arrive as closing deals; SL/TP touches re-scan free
        }

        // Raw full-close send with the V93 retcode shim. Returns the SEND verdict only; the
        // POSITION_CLOSED success-equivalence is applied by the callers (X2 funnel shape).
        private bool ExecuteCloseFull(Position p)
        {
            TradeResult res = null;
            try { res = this.ClosePosition(p); }
            catch { res = null; }
            if (res != null && res.IsSuccessful)
            {
                _lastCloseRetcode = TRADE_RETCODE_DONE;
                _lastCloseError = "";
                return true;
            }
            if (FindLivePosition((ulong)p.Id) == null)
            {
                // The server had already closed it (SL/TP/manual race) - X2 success-equivalent.
                _lastCloseRetcode = TRADE_RETCODE_POSITION_CLOSED;
                _lastCloseError = "";
                return false;
            }
            _lastCloseRetcode = TRADE_RETCODE_ERROR;
            _lastCloseError = (res != null) ? (" cT:" + res.Error) : " cT:EXCEPTION";
            return false;
        }

        // Raw partial-close send (lots -> normalized units, the documented cTrader pattern).
        private bool ExecuteClosePartial(Position p, double lots, out bool badSymbol)
        {
            badSymbol = false;
            Symbol sym = p.Symbol;
            if (sym == null) { badSymbol = true; return false; }
            double units = sym.NormalizeVolumeInUnits(sym.QuantityToVolumeInUnits(lots));
            if (units <= 0.0) return false;
            TradeResult res = null;
            try { res = this.ClosePosition(p, units); }
            catch { res = null; }
            if (res != null && res.IsSuccessful)
            {
                _lastCloseRetcode = TRADE_RETCODE_DONE;
                _lastCloseError = "";
                return true;
            }
            if (FindLivePosition((ulong)p.Id) == null)
            {
                _lastCloseRetcode = TRADE_RETCODE_POSITION_CLOSED;
                _lastCloseError = "";
                return false;
            }
            _lastCloseRetcode = TRADE_RETCODE_ERROR;
            _lastCloseError = (res != null) ? (" cT:" + res.Error) : " cT:EXCEPTION";
            return false;
        }

        // ================= PART 2: LEDGER STATE + LIFECYCLE =================
        // ---- pending-fill ring (MQL5:5004) ----
        private PendingFill[] g_pendingFill;
        private int g_pendingFillCount = 0;
        private long g_pfSeqNext = 0;                 // MQL5:4059 ring sequence
        // ---- book-position registry (MQL5:5300-5301; moved here from IFVGEngine in D5b) ----
        private PosTrack[] g_pos;
        private int g_posCount = 0;
        // ---- deal dedup ring (MQL5:5302) ----
        private ulong[] g_seenDeals;
        private int g_seenIdx = 0;
        private int g_seenCount = 0;
        // ---- AC forensic side table (MQL5:8534) ----
        private ACPosX[] g_acPx;
        // ---- persisted position state (MQL5:5056) ----
        private PosStateRec[] g_posState;
        private int g_posStateRecs = 0;
        private int g_posStateRestored = 0;
        // SR-054: g_posStateHistSL REMOVED (CS0414) - structurally always 0 on
        // cTrader (MT5-history rung 2 unavailable, SR-041); write-only constant
        // with no reader. Re-add if a cTrader history rung ever lands.
        private bool g_posStateLoaded = false;
        private bool g_posStateDirty = false;
        private DateTime g_posStateLastSave;
        // ---- day/account books (MQL5:4843; g_equity/g_dayStartEquity/g_consecLosses owned by D4) ----
        private double g_balance = 0.0;        // MQL5:4851 (SnapshotAccountState writes)
        private double g_freeMargin = 0.0;     // MQL5:4852 (SnapshotAccountState writes)
        private DateTime g_dayKey;
        private bool g_ddCloseDone = false;
        private int[] g_openByDir;
        private double g_openLots = 0.0;
        private double g_openRisk = 0.0;
        private double g_riskInPlayPct = 0.0;
        private int g_symbolsWithPos = 0;
        private bool g_recovered = false;
        // ---- session stats (MQL5:5379) ----
        private int g_statTrades = 0;
        private int g_statWins = 0;
        private double g_statSumR = 0.0;
        // ---- per-symbol consec-loss (MQL5:4927; pause/probation arrays owned by D5a/D4) ----
        private int[] g_symConsecLoss;
        // ---- v4.63 probation (MQL5:11378) ----
        private int[] g_nsProbClosed;
        private double[] g_nsProbNetR;
        private int[] g_nsProbState;
        private DateTime[] g_nsProbCoolUntil;
        private int[] g_nsProbExt;
        private int g_nsProbPass = 0;
        private int g_nsProbFail = 0;
        private int g_nsProbEFail = 0;
        private int g_nsProbExtN = 0;
        private int g_nsProbVerdictFail = 0;
        // ---- v4.74 parole (MQL5:4065; g_v74ParoleOn + g_v83ParoleArmT owned by D5a) ----
        private int g_v74ParoleWins = 0;
        private int g_v74ParoleArms = 0;
        // ---- v4.66 chain-breaker (MQL5:11339) ----
        private DateTime[] g_burstTsV66;
        private int g_burstHeadV66 = 0;
        private DateTime g_burstUntilV66;
        private int g_burstTrips = 0;
        private DateTime[][] g_symBurstTsV66;
        private DateTime[] g_symBurstUntilV66;
        private int g_symBurstTrips = 0;
        // ---- v4.68 per-symbol day caps (MQL5:11360) ----
        private int g_symDayKeyV68 = 0;
        private double[] g_symDayRV68;
        private bool[] g_symDayCappedV68;
        private int g_symDayCapTripsV68 = 0;
        // ---- v4.75/v4.78/v4.79/v4.80/v4.82/v4.88 fleet + day-R books (MQL5:4024) ----
        private int g_v75FleetHead = 0;
        private int[] g_v75FleetSym;
        private int[] g_v75FleetDir;
        private long[] g_v75FleetBucket;
        private int g_v75FleetDedup = 0;
        private int g_v79DedupNear = 0;
        private int g_v78StampN = 0;
        private int g_v82RingStampN = 0;
        private int g_v80DayRTrue = 0;
        private double g_v80DayRSum = 0.0;
        private int g_v80CapPortN = 0;
        private int g_v80CapSymN = 0;
        private double g_v88DayR = 0.0;
        // ---- v4.70 basket (MQL5:4009; the overlay switch owned by D5a) ----
        private int g_basketAddsV70 = 0;
        // ---- v4.93 close-guard counters (MQL5:4070) ----
        private int g_v93CloseSent = 0;
        private int g_v93CloseSkip = 0;
        private int g_v93CloseOkRC = 0;
        // ---- AWARE books (MQL5:11323; g_ifvgLossUntil owned by D4c) ----
        private int g_awWinRel = 0;
        private int g_awClosesV65 = 0;
        private DateTime[] g_awHbLossUntil;
        private int[] g_awFloorMetalDay;
        private DateTime g_lastTradeTime;
        private DateTime g_lastLossTime;

        // MQL5:15052 OnInit (ledger-owned slice) + :15593 recovery call order.
        partial void ModuleInitD5b();   // CS0759: defining declaration (no other exists - verified)
        partial void ModuleInitD5b()
        {
            int mx = ElsConstants.MAX_SYMBOLS;
            g_pos = new PosTrack[ElsConstants.MAX_POS_TRACK];   // registry moved from IFVGEngine (D5b owns it)
            for (int i = 0; i < g_pos.Length; i++) g_pos[i] = new PosTrack();
            g_posCount = 0;
            g_pendingFill = new PendingFill[ElsConstants.PENDING_FILL_CAP];
            for (int i = 0; i < g_pendingFill.Length; i++) g_pendingFill[i] = new PendingFill();
            g_seenDeals = new ulong[ElsConstants.DEAL_DEDUP_CAP];
            g_acPx = new ACPosX[ElsConstants.AC_PX_CAP];
            for (int i = 0; i < g_acPx.Length; i++) g_acPx[i] = new ACPosX();
            g_posState = new PosStateRec[ElsConstants.MAX_POS_TRACK];
            for (int i = 0; i < g_posState.Length; i++) g_posState[i] = new PosStateRec();
            g_openByDir = new int[2];
            g_symConsecLoss = new int[mx];
            g_nsProbClosed = new int[mx];
            g_nsProbNetR = new double[mx];
            g_nsProbState = new int[mx];
            g_nsProbCoolUntil = new DateTime[mx];
            g_nsProbExt = new int[mx];
            g_burstTsV66 = new DateTime[8];
            g_symBurstTsV66 = new DateTime[mx][];
            for (int i = 0; i < mx; i++) g_symBurstTsV66[i] = new DateTime[4];
            g_symBurstUntilV66 = new DateTime[mx];
            g_symDayRV68 = new double[mx];
            g_symDayCappedV68 = new bool[mx];
            g_v75FleetSym = new int[8];
            g_v75FleetDir = new int[8];
            g_v75FleetBucket = new long[8];
            g_awHbLossUntil = new DateTime[mx];
            g_awFloorMetalDay = new int[mx];
            g_posStateLastSave = Unix0;
            g_dayKey = Unix0;
            g_burstUntilV66 = Unix0;
            g_lastTradeTime = Unix0;
            g_lastLossTime = Unix0;   // v4.58 [R2]: decay clock armed on the first live loss
            // v4.66 [V66ParseInit]: burst-ring + chain-breaker resets (the InpIdxHalfV66 /
            // arch-veto parsing belongs to the admission drop, not the ledger).
            for (int i = 0; i < mx; i++)
            {
                g_symBurstUntilV66[i] = Unix0;
                for (int r = 0; r < 4; r++) g_symBurstTsV66[i][r] = Unix0;
            }
            for (int r = 0; r < 8; r++) g_burstTsV66[r] = Unix0;
            g_burstHeadV66 = 0; g_burstTrips = 0; g_symBurstTrips = 0;
            g_dayKeyV66 = 0; g_daySumRV66 = 0.0; g_dayCappedV66 = false;
            // v4.63/v4.64/v4.65/v4.68/v4.88 counter resets (MQL5:15094-15136).
            g_nsProbPass = 0; g_nsProbFail = 0; g_nsProbEFail = 0;
            g_nsProbExtN = 0; g_nsProbVerdictFail = 0; g_awClosesV65 = 0;
            g_v88DayR = 0.0; g_symDayKeyV68 = 0; g_symDayCapTripsV68 = 0;
            for (int i = 0; i < mx; i++) g_awFloorMetalDay[i] = 0;
            // ring / dedup / state-file / legacy-book / stat / fleet / guard resets.
            g_pendingFillCount = 0; g_pfSeqNext = 0;
            g_seenIdx = 0; g_seenCount = 0;
            g_posStateRecs = 0; g_posStateRestored = 0;
            g_posStateLoaded = false; g_posStateDirty = false;
            g_ddCloseDone = false; g_recovered = false;
            g_openLots = 0.0; g_openRisk = 0.0; g_riskInPlayPct = 0.0; g_symbolsWithPos = 0;
            g_statTrades = 0; g_statWins = 0; g_statSumR = 0.0;
            g_v74ParoleWins = 0; g_v74ParoleArms = 0;
            g_v75FleetHead = 0; g_v75FleetDedup = 0; g_v79DedupNear = 0;
            g_v78StampN = 0; g_v82RingStampN = 0;
            g_v80DayRTrue = 0; g_v80DayRSum = 0.0; g_v80CapPortN = 0; g_v80CapSymN = 0;
            g_basketAddsV70 = 0;
            g_v93CloseSent = 0; g_v93CloseSkip = 0; g_v93CloseOkRC = 0;
            g_awWinRel = 0;

            RefreshAccountSnapshot();   // the shell mirror is cold at OnStart - read Account.* first
            SnapshotAccountState();
            g_dayKey = DayKeyOf(TimeCurrent());
            PosStateLoad();
            Positions.Opened += Ledger_OnPositionOpened;
            Positions.Closed += Ledger_OnPositionClosed;
            Positions.Modified += Ledger_OnPositionModified;
            RecoverFromOpenPositions();   // MQL5:15593 - re-attach BEFORE the first pass
            RefreshPortfolioSnapshot();   // v3.16 [F6]: exposure cache valid from init
            _log.Print("ELS3 LEDGER INIT: day=" + MqlTime.TimeToString(g_dayKey, MqlTimeFmt.TIME_DATE) +
                " reattached=" + g_posCount + " dayRealized=" + MqlString.DoubleToString(g_dayRealized, 2) +
                " consec=" + g_consecLosses + " label='" + MagicLabel() + "'");
        }

        // MQL5:15654 OnDeinit (ledger-owned slice: :15676 state flush).
        partial void ModuleDeinitD5b();   // CS0759: defining declaration (impl below)
        partial void ModuleDeinitD5b()
        {
            Positions.Opened -= Ledger_OnPositionOpened;
            Positions.Closed -= Ledger_OnPositionClosed;
            Positions.Modified -= Ledger_OnPositionModified;
            PosStateFinalSave();
        }

        // ================= PART 3: SNAPSHOT + RECONCILE + COUNTERS =================
        // MQL5:5104. One pass over the registry fills every aggregate preflight needs.
        // Called from PortfolioPass (1 Hz), from ScanHistoryBridge after every deal batch
        // (fill / partial / close - the moments exposure actually changes), and once at init.
        partial void RefreshPortfolioSnapshot()
        {
            g_pf.stamp = TimeCurrent();
            g_pf.posCount = g_posCount;
            g_pf.openByDir[0] = 0; g_pf.openByDir[1] = 0;
            g_pf.openLots = 0.0; g_pf.openRisk = 0.0;
            g_pf.symbolsWithPos = 0;
            for (int c = 0; c < g_symCount; c++)
            { g_pf.symOpen[c] = 0; g_pf.symOpenDir[c, 0] = 0; g_pf.symOpenDir[c, 1] = 0; }
            for (int k = 0; k < ElsConstants.CORR_GROUP_COUNT; k++) g_pf.grpOpen[k] = 0;

            for (int i = 0; i < g_posCount; i++)
            {
                int ci = g_pos[i].symIdx;
                if (ci < 0 || ci >= g_symCount) continue;
                if (!PositionSelectByTicket(g_pos[i].ticket)) continue;

                double vol = PositionGetDouble(POSITION_VOLUME);
                double sl = PositionGetDouble(POSITION_SL);
                double entry = PositionGetDouble(POSITION_PRICE_OPEN);

                g_pf.openByDir[DirIdx(g_pos[i].dir)]++;
                g_pf.openLots += vol;
                double tvpp = TickValuePerPoint(g_ctx[ci]);
                if (sl > 0.0 && tvpp > 0.0)
                    g_pf.openRisk += Math.Abs(entry - sl) / g_ctx[ci].point * tvpp * vol;
                else
                    g_pf.openRisk += g_pos[i].risk_money;

                g_pf.symOpen[ci]++;
                g_pf.symOpenDir[ci, DirIdx(g_pos[i].dir)]++;
                g_pf.grpOpen[CorrGroupIndex(g_ctx[ci].corrGroup)]++;
            }

            for (int c = 0; c < g_symCount; c++)
                if (g_pf.symOpen[c] > 0) g_pf.symbolsWithPos++;

            // v4.80 [V78-2]: SIGNAL-unit books - group the open tracks by
            // (symbol, direction, 15 s entry window). A 3-slice fleet counts
            // ONE unit against every count-cap; a basket add entering minutes
            // later is its own unit. Rebuilt from server truth every pass, so
            // the in-flight send bumps wash out here.
            g_pf.unitPos = 0; g_pf.unitByDir[0] = 0; g_pf.unitByDir[1] = 0;
            for (int c = 0; c < g_symCount; c++) g_pf.symUnits[c] = 0;
            for (int k = 0; k < ElsConstants.CORR_GROUP_COUNT; k++) g_pf.grpUnits[k] = 0;
            for (int i = 0; i < g_posCount; i++)
            {
                int ciU = g_pos[i].symIdx;
                if (ciU < 0 || ciU >= g_symCount) continue;
                if (!PositionSelectByTicket(g_pos[i].ticket)) continue;
                long bkU = MqlTime.ToUnix(g_pos[i].entry_time) / 15;   // fleet followers share the bucket
                bool leadU = true;
                for (int j = 0; j < i; j++)
                {
                    if (g_pos[j].symIdx != ciU || g_pos[j].dir != g_pos[i].dir) continue;
                    if (!PositionSelectByTicket(g_pos[j].ticket)) continue;
                    long bkJ = MqlTime.ToUnix(g_pos[j].entry_time) / 15;
                    if (Math.Abs((double)(bkJ - bkU)) <= 1.0) { leadU = false; break; }   // adjacent 15 s buckets = same fleet window
                }
                if (!leadU) continue;   // follower slice: lots already counted
                g_pf.unitPos++;
                g_pf.unitByDir[DirIdx(g_pos[i].dir)]++;
                g_pf.symUnits[ciU]++;
                g_pf.grpUnits[CorrGroupIndex(g_ctx[ciU].corrGroup)]++;
            }

            g_pf.riskInPlayPct = 0.0;
            double bse = RiskBaseAmount();
            if (bse > 0.0) g_pf.riskInPlayPct = g_pf.openRisk / bse * 100.0;
        }

        // MQL5:5274. Optimistic exposure bump for an in-flight send (washed out by the
        // next 1 Hz refresh; the deal-driven snapshot rebuilds the true state).
        private void BumpSnapshotForSend(int si, SymCtx S, int dir, double lots,
                                         bool newUnitV80 = true)
        {
            g_pf.posCount++;
            int d = DirIdx(dir);
            g_pf.openByDir[d]++;
            g_pf.openLots += lots;
            if (si >= 0 && si < g_symCount)
            {
                g_pf.symOpen[si]++;
                g_pf.symOpenDir[si, d]++;
                g_pf.grpOpen[CorrGroupIndex(S.corrGroup)]++;
                if (g_pf.symOpen[si] == 1) g_pf.symbolsWithPos++;
                // v4.80 [V78-2]: sibling sends of one burst are FOLLOWERS - they
                // bump dollars/lots only, never a new signal unit. The primary's
                // bump creates the unit; the 1 Hz refresh reconciles from truth.
                if (newUnitV80)
                {
                    g_pf.unitPos++;
                    g_pf.unitByDir[d]++;
                    g_pf.symUnits[si]++;
                    g_pf.grpUnits[CorrGroupIndex(S.corrGroup)]++;
                }
            }
        }

        // MQL5:27918. Prune dead tracks, rebuild the legacy open-risk books, then run the
        // history bridge poll (SR-041: cTrader has no per-deal push for partials, so the 1 Hz
        // pass is the guaranteed poll; the dedup ring keeps it idempotent with the events).
        partial void ReconcilePositions()
        {
            for (int i = g_posCount - 1; i >= 0; i--)
                if (!PositionSelectByTicket(g_pos[i].ticket))
                    RemovePosTrack(i);

            g_openByDir[0] = 0; g_openByDir[1] = 0;
            g_openLots = 0.0; g_openRisk = 0.0;

            for (int i = 0; i < g_posCount; i++)
            {
                if (!PositionSelectByTicket(g_pos[i].ticket)) continue;
                int ci = g_pos[i].symIdx;
                if (ci < 0 || ci >= g_symCount) continue;
                double vol = PositionGetDouble(POSITION_VOLUME);
                double sl = PositionGetDouble(POSITION_SL);
                double entry = PositionGetDouble(POSITION_PRICE_OPEN);
                g_openByDir[DirIdx(g_pos[i].dir)]++;
                g_openLots += vol;
                double tvpp = TickValuePerPoint(g_ctx[ci]);
                if (sl > 0.0 && tvpp > 0.0)
                    g_openRisk += Math.Abs(entry - sl) / g_ctx[ci].point * tvpp * vol;
                else
                    g_openRisk += g_pos[i].risk_money;
            }
            double bse = RiskBaseAmount();
            g_riskInPlayPct = (bse > 0.0) ? g_openRisk / bse * 100.0 : 0.0;
            g_symbolsWithPos = CountSymbolsWithPositions();
            ScanHistoryBridge();
        }

        // PassEngine seam (no MQL5 counterpart - cTrader keeps the account snapshot in the
        // shell; this mirrors it into the g_* books PortfolioPass consumers read).
        partial void SnapshotAccountState()
        {
            g_equity = _equity;
            g_balance = _balance;
            g_freeMargin = _freeMargin;
        }

        // ---- portfolio position counters, derived from the live tracker (MQL5:17140) ----
        private int SymbolOpenCount(int si)
        {
            int n = 0;
            for (int i = 0; i < g_posCount; i++)
                if (g_pos[i].symIdx == si) n++;
            return n;
        }

        private int SymbolOpenCountDir(int si, int dir)
        {
            int n = 0;
            for (int i = 0; i < g_posCount; i++)
                if (g_pos[i].symIdx == si && g_pos[i].dir == dir) n++;
            return n;
        }

        private int CorrGroupOpenCount(string grp)
        {
            int n = 0;
            for (int i = 0; i < g_posCount; i++)
            {
                int ci = g_pos[i].symIdx;
                if (ci >= 0 && ci < g_symCount && g_ctx[ci].corrGroup == grp) n++;
            }
            return n;
        }

        private int CountSymbolsWithPositions()
        {
            int n = 0;
            for (int c = 0; c < g_symCount; c++)
                if (SymbolOpenCount(c) > 0) n++;
            return n;
        }

        // ================= PART 4: PENDING-FILL RING =================
        // MQL5:5178. Record one async send's attribution on the ring. Written only AFTER
        // the send was accepted by the server, so a fully rejected send leaves no phantom
        // entry that could mis-attribute a later same-symbol deal.
        private int PushPendingFill(SymCtx S, SetupCandidate c, int dir,
                                    double sl, double tp, double lots,
                                    bool is_addon, TradePlan plan,
                                    int v74_vtag = 0, int v74_fleet_n = 1,
                                    double v74_risk_w = 1.0)
        {
            int slot = g_pendingFillCount % ElsConstants.PENDING_FILL_CAP;
            g_pendingFill[slot].seq = ++g_pfSeqNext;   // v4.80 [V80-2]: monotonic ring sequence
            g_pendingFill[slot].sym = S.sym;
            g_pendingFill[slot].dir = dir;
            g_pendingFill[slot].arch = c.arch;
            g_pendingFill[slot].tier = c.tier;
            g_pendingFill[slot].is_addon = is_addon;
            g_pendingFill[slot].sl = sl;
            g_pendingFill[slot].tp = tp;
            g_pendingFill[slot].lots = lots;
            g_pendingFill[slot].sent = TimeCurrent();
            // v4.74 [V74-5]: volley attribution (defaults keep every legacy call
            // site byte-identical in behavior: solo runner, tag 0)
            g_pendingFill[slot].v74_vtag = v74_vtag;
            g_pendingFill[slot].v74_fleet_n = (v74_fleet_n > 0 ? v74_fleet_n : 1);
            g_pendingFill[slot].v74_risk_w = (v74_risk_w > 0.0 ? v74_risk_w : 1.0);   // v4.75 [V75-4]
            // v4.43 [FIX-1]: the authoritative plan rides the ring so an
            // async fill registers with the SAME geometry the send planned
            g_pendingFill[slot].p_gross_rr = plan.gross_rr;
            g_pendingFill[slot].p_net_rr = plan.net_rr;
            g_pendingFill[slot].p_cost_R = plan.cost_R;
            g_pendingFill[slot].p_sl_struct = plan.sl_struct;
            g_pendingFill[slot].p_sl_fb = plan.sl_fallback;
            g_pendingFillCount++;
            return slot;   // v4.80 [V80-2]: caller may patch fleet_n after the burst is known
        }

        // MQL5:5214. Patch a pushed ring entry's fleet size (the primary is pushed BEFORE
        // the sibling burst so its seq is lowest; the fleet size is only known after the burst).
        private void PatchPendingFillFleetN(int slot, int fleet_n)
        {
            if (slot < 0 || slot >= ElsConstants.PENDING_FILL_CAP) return;
            if (g_pendingFill[slot].sent <= Unix0) return;   // already consumed
            g_pendingFill[slot].v74_fleet_n = (fleet_n > 0 ? fleet_n : 1);
        }

        // MQL5:5231. Consume the matching pending-fill record by DEAL VOLUME + ring SEQUENCE.
        private bool TakePendingFillVol(string sym, int dir, double lots, PendingFill o)
        {
            DateTime now = TimeCurrent();
            int best = -1;          // volume+seq match
            int bestAny = -1;       // legacy oldest fallback
            for (int i = 0; i < ElsConstants.PENDING_FILL_CAP; i++)
            {
                if (g_pendingFill[i].sent <= Unix0) continue;   // empty slot
                if (MqlTime.ToUnix(now) - MqlTime.ToUnix(g_pendingFill[i].sent) > ElsConstants.PENDING_FILL_TTL)
                { g_pendingFill[i].sent = Unix0; g_pendingFill[i].sym = ""; continue; }   // expired: prune
                if (g_pendingFill[i].sym != sym || g_pendingFill[i].dir != dir) continue;
                if (bestAny < 0 || g_pendingFill[i].sent < g_pendingFill[bestAny].sent)
                    bestAny = i;   // oldest match
                if (lots > 0.0 && Math.Abs(g_pendingFill[i].lots - lots) < 0.0000001)
                    if (best < 0 || g_pendingFill[i].seq < g_pendingFill[best].seq)
                        best = i;   // lowest seq volume match
            }
            if (best < 0) best = bestAny;   // fallback: legacy oldest
            if (best < 0) return false;

            CopyPendingFill(o, g_pendingFill[best]);
            g_pendingFill[best].sent = Unix0;   // consume
            g_pendingFill[best].sym = "";
            return true;
        }

        // MQL5:5260. v4.77 legacy wrapper: sym+dir oldest match (basket adds, restart
        // recovery, any call site without a deal volume at hand).
        private bool TakePendingFill(string sym, int dir, PendingFill o)
        {
            return TakePendingFillVol(sym, dir, 0.0, o);
        }

        private void CopyPendingFill(PendingFill dst, PendingFill src)
        {
            dst.sym = src.sym; dst.dir = src.dir; dst.arch = src.arch; dst.tier = src.tier;
            dst.is_addon = src.is_addon; dst.sl = src.sl; dst.tp = src.tp; dst.lots = src.lots;
            dst.sent = src.sent; dst.seq = src.seq;
            dst.p_gross_rr = src.p_gross_rr; dst.p_net_rr = src.p_net_rr; dst.p_cost_R = src.p_cost_R;
            dst.p_sl_struct = src.p_sl_struct; dst.p_sl_fb = src.p_sl_fb;
            dst.v74_vtag = src.v74_vtag; dst.v74_fleet_n = src.v74_fleet_n; dst.v74_risk_w = src.v74_risk_w;
        }

        // ================= PART 5: AC POSITION SIDE TABLE =================
        // MQL5:8895. Clear one forensic row (AC_ClearX over the class twin).
        private void AC_ClearX(ACPosX x)
        {
            x.used = false;
            x.ticket = 0;
            x.sym = "";
            x.dir = 0;
            x.riskValid = false;
            x.src = 4;
            x.slOrig = 0.0; x.tpOrig = 0.0; x.riskMoney = 0.0; x.lotsOrig = 0.0;
            x.entryTime = Unix0;
            x.arch = 0; x.route = 0; x.regime = 0; x.sess = 0; x.tier = 0; x.slMode = 0;
            x.reqPrice = 0.0; x.fillPrice = 0.0; x.slipSpr = 0.0;
            x.spreadSub = 0.0; x.spreadFill = 0.0;
            x.rrGross = 0.0; x.rrNet = 0.0;
            x.slDistATR = 0.0; x.slDistSpr = 0.0; x.chaseATR = 0.0; x.atrEntry = 0.0;
            x.subMs = 0; x.latFillMs = 0; x.decMicros = 0.0;
            x.maeR = 0.0; x.mfeR = 0.0;
        }

        // MQL5:8914.
        private int AC_PxFind(ulong ticket)
        {
            for (int i = 0; i < ElsConstants.AC_PX_CAP; i++)
                if (g_acPx[i].used && g_acPx[i].ticket == ticket) return i;
            return -1;
        }

        // MQL5:8921.
        private void AC_PxClear(int i)
        {
            if (i < 0 || i >= ElsConstants.AC_PX_CAP) return;
            AC_ClearX(g_acPx[i]);
        }

        // MQL5:8927.
        private int AC_PxAdd(ulong ticket)
        {
            int f = AC_PxFind(ticket);
            if (f >= 0) return f;
            for (int i = 0; i < ElsConstants.AC_PX_CAP; i++)
                if (!g_acPx[i].used)
                {
                    AC_ClearX(g_acPx[i]);
                    g_acPx[i].used = true;
                    g_acPx[i].ticket = ticket;
                    return i;
                }
            return -1;
        }

        // MQL5:8942.
        private int AC_PxEnsure(int ti)
        {
            if (ti < 0 || ti >= g_posCount) return -1;
            int x = AC_PxFind(g_pos[ti].ticket);
            if (x >= 0) return x;
            x = AC_PxAdd(g_pos[ti].ticket);
            if (x < 0) return -1;
            g_acPx[x].dir = g_pos[ti].dir;
            g_acPx[x].sym = (g_pos[ti].symIdx >= 0 && g_pos[ti].symIdx < g_symCount) ? g_ctx[g_pos[ti].symIdx].sym : "";
            g_acPx[x].riskValid = (g_pos[ti].risk_money > 0.0 && g_pos[ti].sl_init > 0.0);
            g_acPx[x].src = g_acPx[x].riskValid ? 0 : 4;
            g_acPx[x].slOrig = g_pos[ti].sl_init;
            g_acPx[x].tpOrig = g_pos[ti].tp2;
            g_acPx[x].riskMoney = g_pos[ti].risk_money;
            g_acPx[x].lotsOrig = g_pos[ti].lots;
            g_acPx[x].entryTime = g_pos[ti].entry_time;
            g_acPx[x].arch = (int)g_pos[ti].arch;
            g_acPx[x].tier = (int)g_pos[ti].tier;
            g_acPx[x].regime = g_pos[ti].ctx_regime;
            return x;
        }

        // MQL5:8969. v4.44 [AC-S]: R statistics are allowed only for positions whose ORIGINAL
        // risk basis is KNOWN. InpACEnable=false -> v4.43 semantics exactly (risk_money > 0 gates).
        private bool AC_RiskKnown(int ti)
        {
            if (ti < 0 || ti >= g_posCount) return false;
            if (!InpACEnable) return (g_pos[ti].risk_money > 0.0 && !g_pos[ti].r_unknown);
            int x = AC_PxFind(g_pos[ti].ticket);
            if (x >= 0) return (g_acPx[x].riskValid && g_pos[ti].risk_money > 0.0);
            return (g_pos[ti].risk_money > 0.0 && !g_pos[ti].r_unknown);
        }

        // MQL5:8978.
        private double AC_MaeR(ulong ticket)
        {
            int x = AC_PxFind(ticket);
            return (x >= 0) ? g_acPx[x].maeR : 0.0;
        }

        // MQL5:8984. Management risk distance: the side table's original stop first, the
        // live server stop as fallback, floored at InpSLFloorATRMult x ATR. Consumed by
        // the D7 exit engine; lives here with the table it reads.
        private double AC_MgmtRiskDist(int ti, double atr)
        {
            if (ti < 0 || ti >= g_posCount) return 0.0;
            double d = 0.0;
            int x = AC_PxFind(g_pos[ti].ticket);
            if (x >= 0 && g_acPx[x].slOrig > 0.0) d = Math.Abs(g_pos[ti].entry - g_acPx[x].slOrig);
            if (d > 0.0) return d;
            if (PositionSelectByTicket(g_pos[ti].ticket))
            {
                double sl = PositionGetDouble(POSITION_SL);
                if (sl > 0.0) d = Math.Abs(g_pos[ti].entry - sl);
            }
            double floorD = (atr > 0.0) ? InpSLFloorATRMult * atr : 0.0;
            return Math.Max(d, floorD);
        }

        // MQL5:9004.
        private void AC_OnRecovered(int ti)
        {
            if (!InpACEnable) return;
            if (ti < 0 || ti >= g_posCount) return;
            int x = AC_PxEnsure(ti);
            if (x < 0) return;
            g_acPx[x].riskValid = (g_pos[ti].risk_money > 0.0 && !g_pos[ti].r_unknown);
            g_acPx[x].src = g_pos[ti].r_unknown ? 4 : 3;
        }

        // ================= PART 6a: §13 OPEN/FIND/V66/V68 =================
        // MQL5:15948. NEW-A fix: a deal is processed exactly once (ring-buffer dedup).
        private bool DealAlreadySeen(ulong deal)
        {
            for (int i = 0; i < g_seenCount; i++)
                if (g_seenDeals[i] == deal) return true;
            return false;
        }

        // MQL5:15955.
        private void MarkDealSeen(ulong deal)
        {
            g_seenDeals[g_seenIdx] = deal;
            g_seenIdx = (g_seenIdx + 1) % ElsConstants.DEAL_DEDUP_CAP;
            if (g_seenCount < ElsConstants.DEAL_DEDUP_CAP) g_seenCount++;
        }

        // MQL5:15962 ProcessOpenedDeal. The cTrader port takes the live Position directly
        // (the Positions.Opened event carries it; there is no entry-deal ticket to read).
        // Entry-deal commission/swap banking is 0.0 here (SR-041: cTrader exposes no entry-deal
        // cost leg; close totals stay exact because every closing deal prices NetProfit).
        private void ProcessOpenedDeal(Position p)
        {
            ulong posId = (ulong)p.Id;
            string dsym = p.SymbolName ?? "";
            int ddir = (p.TradeType == TradeType.Buy) ? 1 : -1;
            double dvol = p.Quantity;
            if (FindPosTrack(posId) >= 0)
            {
                // v3.16 [F7]: already registered - consume-and-drop the matching ring entry
                // so a satisfied send can never leak its attribution onto a later deal.
                // v4.31 [audit-4]: entry-cost banking is N/A (see header above).
                PendingFill pf_drop = new PendingFill();
                bool v82Drop = TakePendingFillVol(dsym, ddir, dvol, pf_drop);   // v4.80 [V80-2]: volume+seq
                // v4.82 [V82-2]: RING SAFETY NET (verdict + stamp, MQL5:15987-16022).
                if (v82Drop && pf_drop.v74_vtag == 0 && pf_drop.v74_fleet_n >= 2)
                {
                    int tiS82 = FindPosTrack(posId);
                    if (tiS82 >= 0 && !g_pos[tiS82].is_addon &&
                        g_pos[tiS82].v74_vtag == 0 && g_pos[tiS82].v74_fleet_n == 1)
                    {
                        g_pos[tiS82].v74_vtag = 0;
                        g_pos[tiS82].v74_fleet_n = pf_drop.v74_fleet_n;
                        g_pos[tiS82].v74_risk_w = 1.0;   // the bullet IS the fleet's risk basis
                        g_posStateDirty = true;
                        g_v78StampN++;
                        g_v82RingStampN++;
                        if (PositionSelectByTicket(posId))
                            DiagLog(ElsConstants.DIAG_SYS, dsym, MqlString.StringFormat(
                                "volley slice-0 stamped: V0 scalp bullet is the %.2f-lot primary (fleet of %d; ring-safety)",
                                PositionGetDouble(POSITION_VOLUME), pf_drop.v74_fleet_n));
                        else
                            DiagLog(ElsConstants.DIAG_SYS, dsym, MqlString.StringFormat(
                                "volley slice-0 stamped: V0 scalp bullet (fleet of %d; ring-safety)",
                                pf_drop.v74_fleet_n));
                    }
                }
                AC_OnFill(posId, dsym, ddir, 0UL);   // v4.44 [AC hook 4]; deal id N/A on cTrader opens
                return;   // already registered
            }

            // v3.16 [F7]: consume the pending-fill attribution ring BEFORE the fallback
            // registration (the send wrote archetype/tier/add-on attribution there).
            PendingFill pf = new PendingFill();
            bool attributed = TakePendingFillVol(dsym, ddir, dvol, pf);   // v4.80 [V80-2]: volume+seq

            if (!PositionSelectByTicket(posId)) return;
            int si = EnsureCtxForSymbol(dsym);
            if (si < 0) return;

            if (attributed)
            {
                RegisterPosTrackFromLive(si, posId, pf.is_addon, pf.arch, pf.tier);
                AC_OnFill(posId, dsym, ddir, 0UL);   // v4.44 [AC hook 4]
                // v4.74 [V74-5]: async volley slice attribution; v4.80 [V80-2]: volume+seq
                // matching puts the PRIMARY's deal on the slice-0 record.
                {
                    int tiV = FindPosTrack(posId);
                    if (tiV >= 0)
                    {
                        g_pos[tiV].v74_vtag = pf.v74_vtag;
                        g_pos[tiV].v74_fleet_n = (pf.v74_fleet_n > 0 ? pf.v74_fleet_n : 1);
                        g_pos[tiV].v74_risk_w = (pf.v74_risk_w > 0.0 ? pf.v74_risk_w : 1.0);   // v4.75 [V75-4]
                        if (pf.v74_vtag == 0 && pf.v74_fleet_n >= 2 && PositionSelectByTicket(posId))
                        {
                            g_v78StampN++;   // v4.78 [V78-1]: the stamp - one line, the whole fleet truth
                            DiagLog(ElsConstants.DIAG_SYS, dsym, MqlString.StringFormat(
                                "volley slice-0 stamped: V0 scalp bullet is the %.2f-lot primary (fleet of %d)",
                                PositionGetDouble(POSITION_VOLUME), pf.v74_fleet_n));
                        }
                    }
                }
                // v4.43 [FIX-1]: the ring's plan snapshot lands on the track so
                // async-registered positions carry the same honest geometry.
                {
                    int tiP = FindPosTrack(posId);
                    if (tiP >= 0)
                    {
                        g_pos[tiP].plan_gross_rr = pf.p_gross_rr;
                        g_pos[tiP].plan_net_rr = pf.p_net_rr;
                        g_pos[tiP].plan_cost_R = pf.p_cost_R;
                        g_pos[tiP].sl_struct_orig = pf.p_sl_struct;
                        g_pos[tiP].sl_fallback = pf.p_sl_fb;
                        g_pos[tiP].r_unknown = false;
                    }
                }
                // campaign bookkeeping the sync path performs at registration time
                g_ctx[si].campLastEntry[DirIdx(ddir)] = TimeCurrent();
                if (pf.is_addon) g_ctx[si].campAdds[DirIdx(ddir)]++;
                if (pf.is_addon && g_basketOnV70) g_basketAddsV70++;   // v4.70 [V70-1]: basket add fired (async fill)
                g_lastTradeTime = TimeCurrent();
                DiagLog(ElsConstants.DIAG_TRADE, dsym,
                    (pf.is_addon ? "ADD-ON " : (ddir > 0 ? "BUY " : "SELL")) +
                    MqlString.DoubleToString(PositionGetDouble(POSITION_VOLUME), 2) + " lots (async fill)" +
                    "  sl=" + PriceToStr(g_ctx[si], PositionGetDouble(POSITION_SL)) +
                    "  tp2=" + PriceToStr(g_ctx[si], PositionGetDouble(POSITION_TP)) +
                    "  [" + ArchetypeToString(pf.arch) + " " + TierToString(pf.tier) + "]");
                if (InpVerboseLogs)
                    _log.Print("ELS3 EXEC: " + dsym + " async fill registered from pending-fill ring (ticket " +
                        posId.ToString() + ")");
            }
            else
            {
                RegisterPosTrackFromLive(si, posId, false);
                DiagLog(ElsConstants.DIAG_SYS, dsym, "external/manual entry detected - position " +
                    posId.ToString() + " registered for management");
                if (InpVerboseLogs)
                    _log.Print("ELS3: external/manual entry detected - position " + posId.ToString() +
                        " on " + dsym + " registered for management");
            }
        }

        // MQL5:16547.
        private int FindPosTrack(ulong ticket)
        {
            for (int i = 0; i < g_posCount; i++)
                if (g_pos[i].ticket == ticket) return i;
            return -1;
        }

        // MQL5:16554.
        private void RemovePosTrack(int idx)
        {
            if (idx < 0 || idx >= g_posCount) return;
            for (int i = idx; i < g_posCount - 1; i++)
                g_pos[i] = g_pos[i + 1];
            g_pos[g_posCount - 1] = new PosTrack();   // drop the aliased tail slot (class twins)
            g_posCount--;
            g_posStateDirty = true;   // v4.43 [FIX-4]: rewrite drops the closed ticket
            g_drawDirty |= ElsConstants.DRAW_POS;   // v3.14: viz flag (position closed)
        }

        // MQL5:10191. v4.68 [V68-4]: per-symbol daily R bookkeeping rollover (the V67-proven
        // shape: refresh runs at BOTH the admission gate and the close path).
        private void V68SymDayRefresh(DateTime nowT)
        {
            if (InpSymDayLossCapRV68 >= 0.0)
                return;   // per-symbol cap disabled - nothing to refresh
            int dkV68 = DayKeyV66(nowT);
            if (dkV68 != g_symDayKeyV68)
            {
                int cappedNow = 0;
                for (int i = 0; i < g_symCount && i < ElsConstants.MAX_SYMBOLS; i++)
                {
                    if (g_symDayCappedV68[i]) cappedNow++;
                    g_symDayRV68[i] = 0.0;
                    g_symDayCappedV68[i] = false;
                }
                if (g_symDayKeyV68 != 0 && cappedNow > 0)
                    DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.StringFormat(
                        "v4.68 SYMBOL DAY CAP RESET: day %d rolled with %d symbol(s) capped - every symbol begins the new day clean",
                        g_symDayKeyV68, cappedNow));
                g_symDayKeyV68 = dkV68;
            }
        }

        // MQL5:10295. v4.66 [V66-1/2]: burst bookkeeping on every realized loss.
        private void V66OnLossClose(int ci, DateTime nowT)
        {
            // [V66-1] portfolio burst ring - trips ONLY on N CONSECUTIVE losses (no
            // intervening win) whose closes all land inside the window. g_consecLosses is
            // already updated by the caller (this loss included; any win resets it).
            if (InpBurstEnableV66 && InpBurstLossN > 1 && InpBurstLossN <= 8 && InpBurstWindowMin > 0)
            {
                g_burstTsV66[g_burstHeadV66] = nowT;
                g_burstHeadV66 = (g_burstHeadV66 + 1) % 8;
                // v4.67 [V67-2]: trip EXACTLY ONCE per chain - only on the transition
                // into breach (consec == N).
                if (g_consecLosses == InpBurstLossN)
                {
                    int slotV66 = (g_burstHeadV66 - InpBurstLossN + 8) % 8;   // Nth-most-recent loss stamp
                    DateTime nthTs = g_burstTsV66[slotV66];
                    if (nthTs > Unix0 && MqlTime.ToUnix(nowT) - MqlTime.ToUnix(nthTs) <= (long)InpBurstWindowMin * 60 &&
                        MqlTime.ToUnix(nowT) + (long)InpBurstCoolMin * 60 > MqlTime.ToUnix(g_burstUntilV66))
                    {
                        g_burstUntilV66 = nowT.AddSeconds((long)InpBurstCoolMin * 60);
                        g_burstTrips++;
                        DiagLog(ElsConstants.DIAG_WARN, (ci >= 0 && ci < g_symCount ? g_ctx[ci].sym : "-"),
                            MqlString.StringFormat("v4.66 LOSS BURST: %d CONSECUTIVE losses closed within %d min - ALL new entries paused %d min until %s (the chain dies here)",
                                g_consecLosses, InpBurstWindowMin, InpBurstCoolMin, Dtm(g_burstUntilV66)));
                    }
                }
            }
            // [V66-2] same-symbol burst ring (cross-archetype)
            if (InpSymBurstEnableV66 && InpSymBurstN > 1 && InpSymBurstWinMin > 0 &&
                ci >= 0 && ci < ElsConstants.MAX_SYMBOLS)
            {
                int oldest = 0;
                for (int r = 1; r < 4; r++)
                    if (g_symBurstTsV66[ci][r] < g_symBurstTsV66[ci][oldest]) oldest = r;
                int slot = oldest;   // overwrite the oldest ring slot (fixed 4-slot ring)
                g_symBurstTsV66[ci][slot] = nowT;
                int inWin = 0;
                long winSec2 = (long)InpSymBurstWinMin * 60;
                for (int r = 0; r < 4; r++)
                    if (g_symBurstTsV66[ci][r] > Unix0 && MqlTime.ToUnix(nowT) - MqlTime.ToUnix(g_symBurstTsV66[ci][r]) <= winSec2)
                        inWin++;
                if (inWin >= InpSymBurstN && MqlTime.ToUnix(nowT) + (long)InpSymBurstCoolMin * 60 > MqlTime.ToUnix(g_symBurstUntilV66[ci]))
                {
                    g_symBurstUntilV66[ci] = nowT.AddSeconds((long)InpSymBurstCoolMin * 60);
                    g_symBurstTrips++;
                    DiagLog(ElsConstants.DIAG_WARN, g_ctx[ci].sym,
                        MqlString.StringFormat("v4.66 SYMBOL BURST: %d losses on %s within %d min - symbol entries paused %d min (cross-archetype)",
                            inWin, g_ctx[ci].sym, InpSymBurstWinMin, InpSymBurstCoolMin));
                }
            }
        }

        // ================= PART 6b: §13 CLOSE PROCESSING =================
        // MQL5:16108 ProcessClosedDeal. One HistoricalTrade == one MT5 OUT deal: profit is the
        // broker-computed NetProfit (== DEAL_PROFIT+SWAP+COMMISSION), volume is Quantity (lots).
        // NEW-B fix preserved exactly: full close <=> the position no longer exists on the server.
        private void ProcessClosedDeal(HistoricalTrade ht)
        {
            g_awClosesV65++;   // v4.65 [W4]: sample telemetry (AWARE span/trades names short runs)
            double profit = ht.NetProfit;
            double volume = ht.Quantity;
            ulong posId = (ulong)ht.PositionId;

            g_dayRealized += profit;

            // NEW-B fix: full close <=> position no longer exists on the server.
            bool fully_closed = !PositionSelectByTicket(posId);
            int ti = FindPosTrack(posId);
            if (ti < 0) return;   // untracked (manual) close

            // v4.93 [X1]: the in-flight close this deal fulfils is DONE - clear
            // the guard immediately. On a partial close the surviving position
            // must never inherit a stale 60 s suppression of its TP2/BE closes.
            g_pos[ti].close_req_time = Unix0;
            g_pos[ti].close_guard_latched = false;

            int ci = g_pos[ti].symIdx;
            if (ci >= 0 && ci < g_symCount)
                g_ctx[ci].campPnl[DirIdx(g_pos[ti].dir)] += profit;

            if (!fully_closed && PositionSelectByTicket(posId))
            {
                // partial close: update tracked volume, mark TP1 stage done.
                // v4.31 [audit-4]: the banked partial profit is ACCUMULATED on
                // the track - the v4.30 code dropped it entirely, so a winner
                // that banked TP1 and stopped at BE was scored from the final
                // (near-zero or commission-negative) deal alone.
                g_pos[ti].banked_money += profit;
                g_pos[ti].lots = PositionGetDouble(POSITION_VOLUME);
                g_pos[ti].tp1_done = true;
                g_posStateDirty = true;   // v4.43 [FIX-4]: management transition persists
                DiagLog(ElsConstants.DIAG_TRADE, (ci >= 0 ? g_ctx[ci].sym : "?"),
                    "TP1 PARTIAL " + MqlString.DoubleToString(volume, 2) + " lots, remaining=" +
                    MqlString.DoubleToString(g_pos[ti].lots, 2) + "  pnl=" + MqlString.DoubleToString(profit, 2));
                return;   // NOT a campaign-end event
            }

            // ---- full close: risk bookkeeping, stats, autotuner ----
            // v4.31 [audit-4]: R is the TOTAL realized outcome of the whole
            // position - final deal + every banked partial + entry costs -
            // divided by the initial full-lot risk.
            double totalProfit = profit + g_pos[ti].banked_money;
            double R = 0.0;
            if (g_pos[ti].risk_money > 0.0)
                R = totalProfit / g_pos[ti].risk_money;

            // v5.00 [IFVG-R3/BE-R3]: close-time learners (only the FINAL full close lands here).
            if (ci >= 0 && ci < g_symCount)
            {
                if (g_pos[ti].arch == ENUM_ARCHETYPE.ARCH_IFVG)
                {
                    int pzId = 0;
                    for (int q = g_ctx[ci].ifvgCount - 1; q >= 0; q--)
                        if (g_ctx[ci].ifvgs[q].traded)
                        { pzId = g_ctx[ci].ifvgs[q].parent_zone_id; break; }
                    IFVG_OnTradeClosed(g_ctx[ci], pzId, R);
                }
                BEMath_OnClose(g_ctx[ci], g_pos[ti].ticket, g_pos[ti].mfe_R, 0.0);
            }
            // v4.56 [P2.1]: FVG_RETEST live bookkeeping + de-graduation guard
            if (g_pos[ti].arch == ENUM_ARCHETYPE.ARCH_FVG_RETEST && g_fvgrLive)
            {
                g_fvgrLiveN++;
                if (totalProfit > 0.0) g_fvgrLiveW++;
                g_fvgrLiveR += R;
                if (g_fvgrLiveN >= 20 && 100.0 * g_fvgrLiveW / (double)g_fvgrLiveN < 40.0)
                {
                    g_fvgrLive = false;
                    DiagLog(ElsConstants.DIAG_SYS, (ci >= 0 && ci < g_symCount ? g_ctx[ci].sym : "-"), MqlString.StringFormat(
                        "FVG_RETEST live DE-GRADUATED to shadow (liveN=%d liveWR=%.0f%%) - must re-earn routing",
                        g_fvgrLiveN, 100.0 * g_fvgrLiveW / (double)g_fvgrLiveN));
                    g_fvgrShDone = 0; g_fvgrShWin = 0; g_fvgrShR = 0.0;   // fresh shadow verdict
                }
            }
            // v4.63 [W4]: new-symbol probation book (the chart symbol is exempt).
            if (InpNewSymProbEnable && ci >= 0 && ci < g_symCount && ci < ElsConstants.MAX_SYMBOLS &&
                ci != g_chartCtxIdx && g_nsProbState[ci] == 0)
            {
                g_nsProbClosed[ci]++;
                g_nsProbNetR[ci] += R;
                // v4.64 [V64-1]: EARLY-FAIL - a satellite bleeding past the floor
                // inside its sample is priced NOW, not at close N/6.
                bool v64EFail = (InpNewSymFailRV64 > 0.0 &&
                                 g_nsProbNetR[ci] <= -InpNewSymFailRV64);
                // v4.65 [W2]: the verdict checkpoint moves with extensions.
                int v65CheckN = InpNewSymProbN * (1 + g_nsProbExt[ci]);
                if (v64EFail || g_nsProbClosed[ci] >= v65CheckN)
                {
                    if (v64EFail)
                    {
                        g_nsProbState[ci] = 2;
                        g_nsProbCoolUntil[ci] = TimeCurrent().AddSeconds((long)InpNewSymProbCoolMin * 60);
                        if (g_nsProbClosed[ci] < InpNewSymProbN)
                        {
                            g_nsProbEFail++;
                            DiagLog(ElsConstants.DIAG_WARN, g_ctx[ci].sym, MqlString.StringFormat(
                                "new-symbol probation EARLY-FAILED (netR %.2f at close %d/%d, floor %.1fR) - cooldown %d min, then a half-size re-probe",
                                g_nsProbNetR[ci], g_nsProbClosed[ci], InpNewSymProbN, InpNewSymFailRV64, InpNewSymProbCoolMin));
                        }
                        else
                        {
                            g_nsProbFail++;
                            DiagLog(ElsConstants.DIAG_WARN, g_ctx[ci].sym, MqlString.StringFormat(
                                "new-symbol probation FAILED (n=%d netR=%.2f, deep floor %.1fR) - cooldown %d min, then a half-size re-probe",
                                g_nsProbClosed[ci], g_nsProbNetR[ci], InpNewSymFailRV64, InpNewSymProbCoolMin));
                        }
                    }
                    else if (g_nsProbNetR[ci] >= 0.0)
                    {
                        g_nsProbState[ci] = 1;
                        g_nsProbPass++;
                        DiagLog(ElsConstants.DIAG_SYS, g_ctx[ci].sym, MqlString.StringFormat(
                            "new-symbol probation PASSED (n=%d netR=%.2f) - full size from here",
                            g_nsProbClosed[ci], g_nsProbNetR[ci]));
                    }
                    else if (g_nsProbNetR[ci] <= -InpNewSymVerdictFailRV65 ||
                             g_nsProbExt[ci] >= InpNewSymMaxExtV65)
                    {
                        // real negative book (or extensions exhausted) -> SHORT cooldown.
                        g_nsProbState[ci] = 2;
                        g_nsProbCoolUntil[ci] = TimeCurrent().AddSeconds((long)InpNewSymCoolVerdictV65 * 60);
                        g_nsProbVerdictFail++;
                        DiagLog(ElsConstants.DIAG_WARN, g_ctx[ci].sym, MqlString.StringFormat(
                            "new-symbol probation VERDICT-FAILED (n=%d netR=%.2f) - weak-evidence cooldown %d min (deep bleeds use %d), then a half-size re-probe",
                            g_nsProbClosed[ci], g_nsProbNetR[ci], InpNewSymCoolVerdictV65, InpNewSymProbCoolMin));
                    }
                    else
                    {
                        // noise band: extend the sample, keep trading at 0.50x.
                        g_nsProbExt[ci]++;
                        g_nsProbExtN++;
                        DiagLog(ElsConstants.DIAG_SYS, g_ctx[ci].sym, MqlString.StringFormat(
                            "new-symbol probation EXTENDED (n=%d netR=%.2f inside the noise band %.1fR..0) - %d more closes at 0.50x before the verdict",
                            g_nsProbClosed[ci], g_nsProbNetR[ci], InpNewSymVerdictFailRV65,
                            InpNewSymProbN));
                    }
                }
            }
            // v4.66 [V66-8]: day cumulative R bookkeeping (EVERY close - wins
            // count toward recovery, losses toward the cap). A new day resets.
            // v4.75 [V75-4]: fleet closes contribute their TRUE dollar weight.
            double v75_rw = ((g_pos[ti].v74_fleet_n >= 2 && g_pos[ti].v74_risk_w > 0.0)
                             ? g_pos[ti].v74_risk_w : 1.0);
            // v4.80 [V80-1]: TRUE-DOLLAR day-R. v4.89 [DAY-R UNITS FIX]: 1R in DOLLARS
            // is base x InpRiskPercent/100 (CalcLots prices every position exactly so).
            double rBaseV89 = RiskBaseAmount() * InpRiskPercent / 100.0;
            double rTrueV80 = (rBaseV89 > 0.0) ? (totalProfit / rBaseV89) : (R * v75_rw);
            g_v80DayRSum += rTrueV80;
            g_v88DayR += rTrueV80;   // v4.88 [P1]: portfolio TRUE day netR (midnight reset; wins count too)
            g_v80DayRTrue += (int)MqlMath.MathRound(rTrueV80 * 100.0);
            if (InpDayLossCapRV66 < 0.0)
            {
                V67DayCapRefresh(TimeCurrent());   // v4.67 [V67-1]: shared with the admission gate
                g_daySumRV66 += rTrueV80;
                if (!g_dayCappedV66 && g_daySumRV66 <= InpDayLossCapRV66)
                {
                    g_dayCappedV66 = true;
                    g_v80CapPortN++;
                    DiagLog(ElsConstants.DIAG_WARN, (ci >= 0 && ci < g_symCount ? g_ctx[ci].sym : "-"),
                        MqlString.StringFormat("v4.66 DAY CAP: cumulative day R %.2f <= %.2f (TRUE dollars: $%.2f charged / risk base) - new entries halted until the next day (open positions keep managing)",
                            g_daySumRV66, InpDayLossCapRV66,
                            g_daySumRV66 * rBaseV89));   // v4.89: R x 1R-dollars = TRUE dollars
                }
            }
            // v4.68 [V68-4]: per-symbol day R bookkeeping - every close of THIS symbol counts.
            if (InpSymDayLossCapRV68 < 0.0 && ci >= 0 && ci < g_symCount && ci < ElsConstants.MAX_SYMBOLS)
            {
                V68SymDayRefresh(TimeCurrent());
                g_symDayRV68[ci] += rTrueV80;   // v4.80 [V80-1]: TRUE dollars (fleet-geometry-independent)
                if (!g_symDayCappedV68[ci] && g_symDayRV68[ci] <= InpSymDayLossCapRV68)
                {
                    g_symDayCappedV68[ci] = true;
                    g_symDayCapTripsV68++;
                    g_v80CapSymN++;
                    DiagLog(ElsConstants.DIAG_WARN, g_ctx[ci].sym, MqlString.StringFormat(
                        "v4.68 SYMBOL DAY CAP: cumulative day R %.2f <= %.2f - THIS symbol halts new entries until the next day (portfolio cap separate; open positions keep managing)",
                        g_symDayRV68[ci], InpSymDayLossCapRV68));
                }
            }
            if (totalProfit < 0.0)
            {
                // v4.75 [V75-4]: ONE fleet = ONE loss event. The first closed slice of a
                // fleet charges every loss counter; its siblings never re-charge the breakers.
                bool v75_charge = true;
                if (g_pos[ti].v74_fleet_n >= 2)
                {
                    // v4.79 [V79-2]: RAW entry-time proximity <= 45 s.
                    long v80_t0 = MqlTime.ToUnix(g_pos[ti].entry_time);
                    for (int q = 0; q < 8; q++)
                        if (g_v75FleetSym[q] == ci && g_v75FleetDir[q] == g_pos[ti].dir &&
                            MqlMath.MathAbs((double)(g_v75FleetBucket[q] - v80_t0)) <= 45.0)
                        { g_v75FleetDedup++; g_v79DedupNear++; v75_charge = false; break; }
                    if (v75_charge)
                    {
                        g_v75FleetHead = (g_v75FleetHead + 1) % 8;
                        g_v75FleetBucket[g_v75FleetHead] = v80_t0;   // stores the RAW entry time now
                        g_v75FleetSym[g_v75FleetHead] = ci;
                        g_v75FleetDir[g_v75FleetHead] = g_pos[ti].dir;
                    }
                }
                if (v75_charge)
                {
                    g_consecLosses++;
                    g_lastLossTime = TimeCurrent();   // v4.58 [R2]: decay clock restarts on every loss
                    // v4.66 [V66-1/2]: burst bookkeeping on every realized loss
                    V66OnLossClose(ci, TimeCurrent());
                    // v4.74 [V74-7]: score-parole - after a deep enough loss streak the
                    // book only admits high-score entries until it wins its way back.
                    if (InpV74ParoleArmN > 0 && g_consecLosses >= InpV74ParoleArmN && !g_v74ParoleOn)
                    {
                        g_v74ParoleOn = true;
                        g_v74ParoleWins = 0;
                        g_v74ParoleArms++;
                        g_v83ParoleArmT = TimeCurrent();   // v4.83 [V83-recon]: flat-book expiry clock starts at the arm
                        DiagLog(ElsConstants.DIAG_WARN, (ci >= 0 && ci < g_symCount ? g_ctx[ci].sym : "?"), MqlString.StringFormat(
                            "v4.74 PAROLE ARMED: %d consecutive losses - only score >= %.0f entries fill until %d consecutive wins",
                            g_consecLosses, InpV74ParoleScore, InpV74ParoleWinN));
                    }
                    // v4.42 [FIX-5]: escalating pause + probation.
                    if (g_consecLosses >= InpMaxConsecLosses && InpMaxConsecLosses > 0)
                    {
                        int over = g_consecLosses - InpMaxConsecLosses;
                        double esc = MqlMath.MathPow(InpConsecEscalate, (double)MqlMath.MathMax(0, over));
                        long pmin = (long)MqlMath.MathRound(InpConsecCooldownMin * esc);
                        if (InpConsecMaxMin > 0 && pmin > InpConsecMaxMin) pmin = InpConsecMaxMin;
                        g_haltUntil = TimeCurrent().AddSeconds(pmin * 60);
                        g_probationLeft = InpConsecProbation;
                        DiagLog(ElsConstants.DIAG_WARN, (ci >= 0 ? g_ctx[ci].sym : "?"),
                            MqlString.IntegerToString(g_consecLosses) + " consecutive losses - entries paused " +
                            MqlString.IntegerToString(pmin) + " min until " + Dtm(g_haltUntil) +
                            " (escalated, probation " + MqlString.IntegerToString(InpConsecProbation) +
                            " entries; persists across midnight by design)");
                    }
                    // v4.42 [FIX-5b]: per-symbol loss streak.
                    if (ci >= 0 && ci < g_symCount && ci < ElsConstants.MAX_SYMBOLS && InpSymConsecMax > 0)
                    {
                        g_symConsecLoss[ci]++;
                        if (g_symConsecLoss[ci] >= InpSymConsecMax)
                        {
                            g_symPauseUntil[ci] = TimeCurrent().AddSeconds((long)InpSymConsecCooldownMin * 60);
                            g_symProbation[ci] = InpConsecProbation;
                            g_symConsecLoss[ci] = 0;
                            DiagLog(ElsConstants.DIAG_WARN, g_ctx[ci].sym,
                                MqlString.IntegerToString(InpSymConsecMax) + " consecutive symbol losses - " +
                                g_ctx[ci].sym + " paused " + MqlString.IntegerToString(InpSymConsecCooldownMin) +
                                " min (probation follows; the kill-switch watches the bigger picture)");
                        }
                    }
                    // v4.59 [F1/F7]: per-symbol loss stamps for the evidence gates (the
                    // masked-hour lockout uses the position's OWN entry hour, not the close hour).
                    if (ci >= 0 && ci < ElsConstants.MAX_SYMBOLS)
                    {
                        int openHourV59 = (int)((MqlTime.ToUnix(g_pos[ti].entry_time) % 86400) / 3600);
                        if (InpHourLossLockMin > 0 && openHourV59 >= 0 && openHourV59 <= 23 &&
                            g_brkHourBlock[openHourV59])
                            g_awHbLossUntil[ci] = TimeCurrent().AddSeconds((long)InpHourLossLockMin * 60);
                        if (InpIFVGReentryCoolV66 > 0 && g_pos[ti].arch == ENUM_ARCHETYPE.ARCH_IFVG)
                            g_ifvgLossUntil[ci] = TimeCurrent().AddSeconds((long)InpIFVGReentryCoolV66 * 60);
                    }
                }   // v4.75 [V75-4]: end of the v75_charge gate
            }
            else if (totalProfit > 0.0)
            {
                if (InpConsecWinRelease && g_consecLosses >= InpConsecL1V60) g_awWinRel++;   // v4.56 [AWARE]
                g_consecLosses = 0;
                if (ci >= 0 && ci < ElsConstants.MAX_SYMBOLS) g_symConsecLoss[ci] = 0;   // v4.42 [FIX-5b]
                // v4.74 [V74-7]: wins under parole count toward release
                if (g_v74ParoleOn)
                {
                    g_v74ParoleWins++;
                    if (g_v74ParoleWins >= InpV74ParoleWinN)
                    {
                        g_v74ParoleOn = false;
                        DiagLog(ElsConstants.DIAG_SYS, (ci >= 0 && ci < g_symCount ? g_ctx[ci].sym : "?"),
                            "v4.74 PAROLE RELEASED: the book won its way back to full admission");
                    }
                }
            }

            // session statistics for the dashboard (R multiples are exact for
            // EA-managed positions: initial risk money is tracked at fill time)
            g_statTrades++;
            if (totalProfit > 0.0) g_statWins++;
            if (AC_RiskKnown(ti)) g_statSumR += R;   // v4.44 [AC-S]: R statistics only for a KNOWN risk basis

            // A5 (v3.10): per-session-quality learning feed.
            int sq = g_pos[ti].sessQ;
            if (sq >= 0 && sq < 4)
            {
                g_sessTrades[sq]++;
                if (AC_RiskKnown(ti)) g_sessSumR[sq] += R;   // v4.44 [AC-S]
            }

            if (AC_RiskKnown(ti)) AutoTuneOnClose(g_pos[ti].arch, R);   // v4.44 [AC-S]

            // v4.0 + v4.20 [P2-10]: contextual statistics + recent-expectancy ring.
            {
                int regE = (g_pos[ti].ctx_regime >= 0) ? g_pos[ti].ctx_regime
                    : (ci >= 0 ? g_ctx[ci].regime : (int)ENUM_REGIME.REGIME_RANGING);
                if (AC_RiskKnown(ti))   // v4.44 [AC-S]
                {
                    RecordCtxStat(g_pos[ti].arch, regE, g_pos[ti].sessQ, g_pos[ti].dir, R);
                    RichRecordCtxStat(g_pos[ti].arch, regE, g_pos[ti].sessQ, g_pos[ti].dir,
                        g_pos[ti].ctx_liq_class, g_pos[ti].ctx_q_band,
                        g_pos[ti].ctx_rr_band, ci, R);
                }
            }
            if (AC_RiskKnown(ti)) PushRecentR(R);   // v4.44 [AC-S]
            if (InpOpModeEnable) UpdateOperatingMode();

            DiagLog(ElsConstants.DIAG_TRADE, (ci >= 0 ? g_ctx[ci].sym : "?"),
                "CLOSE " + (g_pos[ti].dir > 0 ? "BUY" : "SELL") +
                "  pnl=" + MqlString.DoubleToString(totalProfit, 2) + "  R=" + MqlString.DoubleToString(R, 2) +
                "  [" + ArchetypeToString(g_pos[ti].arch) + "]" +
                "  consec=" + MqlString.IntegerToString(g_consecLosses) +
                (g_pos[ti].plan_gross_rr > 0.0
                    ? "  planRR=" + MqlString.DoubleToString(g_pos[ti].plan_gross_rr, 2) +
                      " netRR=" + MqlString.DoubleToString(g_pos[ti].plan_net_rr, 2) +
                      " real=" + MqlString.DoubleToString(R, 2)
                    : "") +
                (g_pos[ti].r_unknown ? "  (risk basis unknown)" : ""));

            // v4.44 [AC-S]: R-EVIDENCE FLOWS ONLY FROM KNOWN-RISK POSITIONS.
            bool acKnown = AC_RiskKnown(ti);

            // v4.41 [TP1GOV hook]: reach-rate evidence from the closed position
            if (acKnown) TP1GovOnClose(ti, ci);

            // v4.42 [TG/KS/RRC hooks]
            if (acKnown) { TGOnClose(ti, ci, R); KSOnClose(ti, ci, R); RRCOnClose(ti, ci, R); }

            // v4.40 [EE hook 6]: entry-engine close attribution
            if (acKnown) EE_OnClose(ti, ci, R, totalProfit);

            // v4.1 PATCH 5: meta training capture + bounded online update
            if (acKnown) MetaTrainOnClose(ti, ci, R);

            // v4.44 [AC hook 6]: forensic record (every close; risk_valid carried on the row)
            CEG_OnClose(ti, ci, totalProfit);   // v4.90 [CEG]: fleet-deduped cohort evidence (own dedup)
            AC_OnClose(ti, ci, R, totalProfit);

            RemovePosTrack(ti);
        }

        // ================= PART 7: RECOVERY LADDER + POSSTATE =================
        // MQL5:16566. v3.16 [F7]: arch/tier attribution parameters (defaults preserve the
        // recovery/manual behaviour: no attribution known -> ARCH_NONE/TIER_NONE).
        private void RegisterPosTrackFromLive(int si, ulong ticket, bool is_addon,
                                              ENUM_ARCHETYPE arch = ENUM_ARCHETYPE.ARCH_NONE,
                                              ENUM_TIER tier = ENUM_TIER.TIER_NONE)
        {
            if (si < 0 || si >= g_symCount) return;
            if (!PositionSelectByTicket(ticket)) return;
            if (FindPosTrack(ticket) >= 0) return;
            if (g_posCount >= ElsConstants.MAX_POS_TRACK) return;

            int d = (PositionGetInteger(POSITION_TYPE) == POSITION_TYPE_BUY) ? 1 : -1;
            double entr = PositionGetDouble(POSITION_PRICE_OPEN);
            double sl = PositionGetDouble(POSITION_SL);
            double tp = PositionGetDouble(POSITION_TP);
            double lots = PositionGetDouble(POSITION_VOLUME);

            double risk_dist = Math.Abs(entr - sl);
            double tvpp = TickValuePerPoint(g_ctx[si]);
            double risk_money = 0.0;
            if (risk_dist > 0.0 && tvpp > 0.0)
                risk_money = risk_dist / g_ctx[si].point * tvpp * lots;

            // v4.43 [FIX-4]: RECOVERY LADDER for the original risk basis.
            // Authority order on cTrader: (1) the persisted state file, (2) the v4.42
            // current-SL heuristic as the documented last resort. The MT5 rung (2)
            // OPENING-ORDER SL has no cTrader source (HistoricalTrade carries no
            // opening-order SL/TP), so it is absent here by platform necessity (SR-041):
            // file-less restarts answer via the heuristic + the AC onSide rule below,
            // which switches R statistics off while every exit stage keeps running.
            string psrc = "CURRENT-SL heuristic";
            bool be_done = (sl > 0.0 && ((d > 0 && sl >= entr) || (d < 0 && sl <= entr)));
            PosStateRec prec = new PosStateRec();
            // degenerate records (sl_init=0) are rejected here so the heuristic answers
            // instead - risk_dist must never be fabricated from a zero stop.
            bool from_file = (PosStateRestore(ticket, prec) && prec.sl_init > 0.0);
            if (from_file)
            {
                sl = prec.sl_init;
                if (prec.tp2 > 0.0) tp = prec.tp2;
                risk_dist = Math.Abs(entr - sl);
                risk_money = prec.risk_money;
                be_done = prec.tp1_done;
                psrc = "STATE FILE";
                g_posStateRestored++;
            }
            // v4.44 [AC-S]: the onSide rule - a stop that has already moved to
            // break-even / lock / trail is NOT the original risk basis. The stop stays
            // as the MANAGEMENT surrogate; only the R statistics are switched off.
            // InpACEnable=false keeps the exact v4.43 heuristic.
            bool beLock = false;
            if (InpACEnable && psrc == "CURRENT-SL heuristic" && sl > 0.0 &&
                ((d > 0 && sl >= entr) || (d < 0 && sl <= entr)))
            {
                beLock = true;
                risk_money = 0.0;
                psrc = "CURRENT-SL moved (BE/lock) - surrogate only, R stats off";
            }
            if (!beLock && risk_dist > 0.0 && tvpp > 0.0 && risk_money <= 0.0)
                risk_money = risk_dist / g_ctx[si].point * tvpp * lots;
            bool r_unk = (risk_dist <= 0.0) || beLock;

            g_pos[g_posCount].ticket = ticket;
            g_pos[g_posCount].dir = d;
            g_pos[g_posCount].symIdx = si;
            g_pos[g_posCount].entry = entr;
            g_pos[g_posCount].sl_init = sl;
            g_pos[g_posCount].tp2 = tp;
            g_pos[g_posCount].tp1 = (sl > 0.0 && risk_dist > 0.0) ? entr + d * risk_dist : 0.0;
            g_pos[g_posCount].risk_money = risk_money;
            g_pos[g_posCount].lots = lots;
            g_pos[g_posCount].arch = arch;   // v3.16 [F7]: attribution travels
            g_pos[g_posCount].tier = tier;   // with the registration
            g_pos[g_posCount].tp1_done = be_done;
            g_pos[g_posCount].is_addon = is_addon;
            g_pos[g_posCount].entry_time = MqlTime.FromUnix(PositionGetInteger(POSITION_TIME));
            g_pos[g_posCount].sessQ = (int)g_sessQuality;   // A5: approx (recovery)
            g_pos[g_posCount].tp1_price = 0.0;   // v3.17: planned on first manage pass
            g_pos[g_posCount].mfe_R = 0.0;
            g_pos[g_posCount].mfe_price = entr;
            g_pos[g_posCount].be_activated = false;
            g_pos[g_posCount].be2_activated = false;   // v4.65 [W1]
            g_pos[g_posCount].trail_active = false;
            g_pos[g_posCount].trail_anchor = entr;
            g_pos[g_posCount].small_pos = false;
            g_pos[g_posCount].runner_logged = false;
            g_pos[g_posCount].v71_fp_done = (from_file ? prec.v71_fp_done : false);   // v4.71 [V71-1]
            g_pos[g_posCount].v71_fp_price = (from_file ? prec.v71_fp_price : 0.0);   // v4.71 [V71-1]
            // v4.74 [V74-5]: volley + escrow state (absent rows parse safe: solo runner)
            g_pos[g_posCount].v74_vtag = (from_file ? prec.v74_vtag : 0);
            g_pos[g_posCount].v74_fleet_n = (from_file && prec.v74_fleet_n > 0 ? prec.v74_fleet_n : 1);
            g_pos[g_posCount].v74_esc_stage = (from_file ? prec.v74_esc_stage : 0);
            // v4.75 [V75-2/V75-4]: banked-latch + fleet risk weight
            g_pos[g_posCount].v71_fp_banked = (from_file ? prec.v71_fp_banked : false);
            g_pos[g_posCount].v74_risk_w = (from_file && prec.v74_risk_w > 0.0 ? prec.v74_risk_w : 1.0);
            g_pos[g_posCount].meta_valid = false;   // v4.1 PATCH 5: no executing candidate
            g_pos[g_posCount].banked_money = 0.0;   // v4.31 [audit-4]: cTrader has no entry-deal cost leg (SR-041)
            g_pos[g_posCount].ctx_regime = -1;   // v4.20: context unknown at recovery
            g_pos[g_posCount].ctx_liq_class = -1;
            g_pos[g_posCount].ctx_q_band = -1;
            g_pos[g_posCount].ctx_rr_band = -1;
            g_pos[g_posCount].meta_label_time = Unix0;
            g_pos[g_posCount].entry_atr = 0.0;   // v4.42 [RRC]: ATR at entry unknown -> close skips channels
            g_pos[g_posCount].mae_dist = 0.0;
            g_pos[g_posCount].ctx_hour = -1;   // v4.42 [TG]: temporal keys unknown at recovery
            g_pos[g_posCount].ctx_dow = -1;
            // v4.43: trade-plan snapshot (known when the file carried it)
            g_pos[g_posCount].plan_gross_rr = (from_file ? prec.plan_gross_rr : 0.0);
            g_pos[g_posCount].plan_net_rr = (from_file ? prec.plan_net_rr : 0.0);
            g_pos[g_posCount].plan_cost_R = (from_file ? prec.plan_cost_R : 0.0);
            g_pos[g_posCount].sl_struct_orig = (from_file ? prec.sl_struct_orig : 0.0);
            g_pos[g_posCount].sl_fallback = (from_file ? prec.sl_fallback : false);
            g_pos[g_posCount].r_unknown = r_unk;
            g_pos[g_posCount].entry_score = 0.0;   // v4.47 [P3]: unknown at recovery
            g_pos[g_posCount].entry_zone_q = 0.0;
            g_pos[g_posCount].last_mgmt = Unix0;
            g_pos[g_posCount].close_req_time = Unix0;   // v4.93 [X1]: no in-flight close at registration
            g_pos[g_posCount].close_guard_latched = false;   // v4.93 [X1]: journal latch reset
            g_posCount++;
            g_posStateDirty = true;   // v4.43 [FIX-4]: persist the fresh track
            DiagLog(ElsConstants.DIAG_SYS, g_ctx[si].sym,
                "position " + ticket.ToString() + " recovered (basis: " + psrc +
                (r_unk ? "; risk basis unknown - ATR management basis" : "") + ")");
            g_drawDirty |= ElsConstants.DRAW_POS;   // v3.14: viz flag (position registered)
            AC_OnRecovered(g_posCount - 1);   // v4.44 [AC-S]: forensic side table
        }

        // MQL5:16730. OFF inside backtests unless asked (this.IsBacktesting covers both
        // backtesting and optimization, like MQL_TESTER).
        private bool PosStateOn()
        {
            if (!InpPosStateSave) return false;
            if (this.IsBacktesting && !InpPosStateTester) return false;
            return true;
        }

        // MQL5:16737. Flat CSV, one record per line (values comma-joined inside the line,
        // file delimiter ';' - identical conventions to the MQL5 FILE_CSV writer).
        private string PosStateJoinRow(PosStateRec r)
        {
            return MqlString.IntegerToString((long)r.ticket) + "," +
                   MqlString.IntegerToString(r.dir) + "," +
                   MqlString.DoubleToString(r.entry, 8) + "," +
                   MqlString.DoubleToString(r.sl_init, 8) + "," +
                   MqlString.DoubleToString(r.tp2, 8) + "," +
                   MqlString.DoubleToString(r.risk_money, 2) + "," +
                   MqlString.DoubleToString(r.lots, 2) + "," +
                   MqlString.DoubleToString(r.banked_money, 2) + "," +
                   MqlString.IntegerToString(r.arch) + "," +
                   MqlString.IntegerToString(r.tier) + "," +
                   MqlString.IntegerToString(r.tp1_done ? 1 : 0) + "," +
                   MqlString.IntegerToString(r.is_addon ? 1 : 0) + "," +
                   MqlString.IntegerToString(r.entry_time) + "," +
                   MqlString.IntegerToString(r.sessQ) + "," +
                   MqlString.DoubleToString(r.tp1_price, 8) + "," +
                   MqlString.DoubleToString(r.mfe_R, 4) + "," +
                   MqlString.DoubleToString(r.mfe_price, 8) + "," +
                   MqlString.IntegerToString(r.be_activated ? 1 : 0) + "," +
                   MqlString.IntegerToString(r.trail_active ? 1 : 0) + "," +
                   MqlString.DoubleToString(r.trail_anchor, 8) + "," +
                   MqlString.IntegerToString(r.small_pos ? 1 : 0) + "," +
                   MqlString.DoubleToString(r.entry_atr, 8) + "," +
                   MqlString.DoubleToString(r.mae_dist, 8) + "," +
                   MqlString.IntegerToString(r.ctx_regime) + "," +
                   MqlString.IntegerToString(r.ctx_liq_class) + "," +
                   MqlString.IntegerToString(r.ctx_q_band) + "," +
                   MqlString.IntegerToString(r.ctx_rr_band) + "," +
                   MqlString.IntegerToString(r.ctx_hour) + "," +
                   MqlString.IntegerToString(r.ctx_dow) + "," +
                   MqlString.DoubleToString(r.plan_gross_rr, 4) + "," +
                   MqlString.DoubleToString(r.plan_net_rr, 4) + "," +
                   MqlString.DoubleToString(r.plan_cost_R, 4) + "," +
                   MqlString.DoubleToString(r.sl_struct_orig, 8) + "," +
                   MqlString.IntegerToString(r.sl_fallback ? 1 : 0) + "," +
                   MqlString.IntegerToString(r.be2_activated ? 1 : 0) + "," +   // v4.65 [W1]: column 35
                   MqlString.IntegerToString(r.meta_valid ? 1 : 0) + "," +   // column 36
                   MqlString.IntegerToString(r.v71_fp_done ? 1 : 0) + "," +   // v4.71 [V71-1]: column 37
                   MqlString.DoubleToString(r.v71_fp_price, 8) + "," +   // v4.71 [V71-1]: column 38
                   MqlString.IntegerToString(r.v74_vtag) + "," +   // v4.74 [V74-5]: column 39
                   MqlString.IntegerToString(r.v74_fleet_n) + "," +   // v4.74 [V74-5]: column 40
                   MqlString.IntegerToString(r.v74_esc_stage) + "," +   // v4.74 [V74-5]: column 41
                   MqlString.IntegerToString(r.v71_fp_banked ? 1 : 0) + "," +   // v4.75 [V75-2]: column 42
                   MqlString.DoubleToString(r.v74_risk_w, 4);   // v4.75 [V75-4]: column 43
        }

        // MQL5:16784.
        private void PosStateFromTrack(PosTrack p, PosStateRec r)
        {
            r.ticket = p.ticket;
            r.dir = p.dir;
            r.entry = p.entry;
            r.sl_init = p.sl_init;
            r.tp2 = p.tp2;
            r.risk_money = p.risk_money;
            r.lots = p.lots;
            r.banked_money = p.banked_money;
            r.arch = (int)p.arch;
            r.tier = (int)p.tier;
            r.tp1_done = p.tp1_done;
            r.is_addon = p.is_addon;
            r.entry_time = MqlTime.ToUnix(p.entry_time);
            r.sessQ = p.sessQ;
            r.tp1_price = p.tp1_price;
            r.mfe_R = p.mfe_R;
            r.mfe_price = p.mfe_price;
            r.be_activated = p.be_activated;
            r.be2_activated = p.be2_activated;   // v4.65 [W1]
            r.trail_active = p.trail_active;
            r.trail_anchor = p.trail_anchor;
            r.small_pos = p.small_pos;
            r.entry_atr = p.entry_atr;
            r.mae_dist = p.mae_dist;
            r.ctx_regime = p.ctx_regime;
            r.ctx_liq_class = p.ctx_liq_class;
            r.ctx_q_band = p.ctx_q_band;
            r.ctx_rr_band = p.ctx_rr_band;
            r.ctx_hour = p.ctx_hour;
            r.ctx_dow = p.ctx_dow;
            r.plan_gross_rr = p.plan_gross_rr;
            r.plan_net_rr = p.plan_net_rr;
            r.plan_cost_R = p.plan_cost_R;
            r.sl_struct_orig = p.sl_struct_orig;
            r.sl_fallback = p.sl_fallback;
            r.meta_valid = p.meta_valid;
            r.v71_fp_done = p.v71_fp_done;   // v4.71 [V71-1]
            r.v71_fp_price = p.v71_fp_price;   // v4.71 [V71-1]
            r.v74_vtag = p.v74_vtag;   // v4.74 [V74-5]
            r.v74_fleet_n = p.v74_fleet_n;   // v4.74 [V74-5]
            r.v74_esc_stage = p.v74_esc_stage;   // v4.74 [V74-5]
            r.v71_fp_banked = p.v71_fp_banked;   // v4.75 [V75-2]
            r.v74_risk_w = p.v74_risk_w;   // v4.75 [V75-4]
        }

        // MQL5:16832. Every field is assigned (tolerant of older short rows), so a reused
        // record can never carry stale state - the ZeroMemory(r) equivalent.
        private bool PosStateParseRow(string row, PosStateRec r)
        {
            List<string> f = new List<string>();
            if (MqlString.StringSplit(row, (ushort)',', f) < ElsConstants.POSSTATE_COLS) return false;
            r.ticket = (ulong)MqlString.StringToInteger(f[0]);
            r.dir = (int)MqlString.StringToInteger(f[1]);
            r.entry = MqlString.StringToDouble(f[2]);
            r.sl_init = MqlString.StringToDouble(f[3]);
            r.tp2 = MqlString.StringToDouble(f[4]);
            r.risk_money = MqlString.StringToDouble(f[5]);
            r.lots = MqlString.StringToDouble(f[6]);
            r.banked_money = MqlString.StringToDouble(f[7]);
            r.arch = (int)MqlString.StringToInteger(f[8]);
            r.tier = (int)MqlString.StringToInteger(f[9]);
            r.tp1_done = (MqlString.StringToInteger(f[10]) != 0);
            r.is_addon = (MqlString.StringToInteger(f[11]) != 0);
            r.entry_time = MqlString.StringToInteger(f[12]);
            r.sessQ = (int)MqlString.StringToInteger(f[13]);
            r.tp1_price = MqlString.StringToDouble(f[14]);
            r.mfe_R = MqlString.StringToDouble(f[15]);
            r.mfe_price = MqlString.StringToDouble(f[16]);
            r.be_activated = (MqlString.StringToInteger(f[17]) != 0);
            r.trail_active = (MqlString.StringToInteger(f[18]) != 0);
            r.trail_anchor = MqlString.StringToDouble(f[19]);
            r.small_pos = (MqlString.StringToInteger(f[20]) != 0);
            r.entry_atr = MqlString.StringToDouble(f[21]);
            r.mae_dist = MqlString.StringToDouble(f[22]);
            r.ctx_regime = (int)MqlString.StringToInteger(f[23]);
            r.ctx_liq_class = (int)MqlString.StringToInteger(f[24]);
            r.ctx_q_band = (int)MqlString.StringToInteger(f[25]);
            r.ctx_rr_band = (int)MqlString.StringToInteger(f[26]);
            r.ctx_hour = (int)MqlString.StringToInteger(f[27]);
            r.ctx_dow = (int)MqlString.StringToInteger(f[28]);
            r.plan_gross_rr = MqlString.StringToDouble(f[29]);
            r.plan_net_rr = MqlString.StringToDouble(f[30]);
            r.plan_cost_R = MqlString.StringToDouble(f[31]);
            r.sl_struct_orig = MqlString.StringToDouble(f[32]);
            r.sl_fallback = (MqlString.StringToInteger(f[33]) != 0);
            r.be2_activated = (f.Count > 34) && (MqlString.StringToInteger(f[34]) != 0);   // v4.65 [W1]: column 35, v4.71 be2 fix
            // f[35] = meta_valid: deliberately NOT restored (features are
            // entry-time only; a restarted position never fabricates them)
            r.meta_valid = false;
            r.v71_fp_done = (f.Count > 36) && (MqlString.StringToInteger(f[36]) != 0);   // v4.71 [V71-1]: column 37
            r.v71_fp_price = (f.Count > 37) ? MqlString.StringToDouble(f[37]) : 0.0;   // v4.71 [V71-1]: column 38
            r.v74_vtag = (f.Count > 38) ? (int)MqlString.StringToInteger(f[38]) : 0;   // v4.74 [V74-5]: column 39
            r.v74_fleet_n = (f.Count > 39) ? (int)MqlString.StringToInteger(f[39]) : 1;   // v4.74 [V74-5]: column 40
            r.v74_esc_stage = (f.Count > 40) ? (int)MqlString.StringToInteger(f[40]) : 0;   // v4.74 [V74-5]: column 41
            r.v71_fp_banked = (f.Count > 41) && (MqlString.StringToInteger(f[41]) != 0);   // v4.75 [V75-2]: column 42
            r.v74_risk_w = (f.Count > 42) ? MqlString.StringToDouble(f[42]) : 0.0;   // v4.75 [V75-4]: column 43
            return (r.ticket != 0);
        }

        private void CopyPosStateRec(PosStateRec dst, PosStateRec src)
        {
            dst.ticket = src.ticket; dst.dir = src.dir; dst.entry = src.entry;
            dst.sl_init = src.sl_init; dst.tp2 = src.tp2; dst.risk_money = src.risk_money;
            dst.lots = src.lots; dst.banked_money = src.banked_money;
            dst.arch = src.arch; dst.tier = src.tier;
            dst.tp1_done = src.tp1_done; dst.is_addon = src.is_addon;
            dst.entry_time = src.entry_time; dst.sessQ = src.sessQ;
            dst.tp1_price = src.tp1_price; dst.mfe_R = src.mfe_R; dst.mfe_price = src.mfe_price;
            dst.be_activated = src.be_activated; dst.be2_activated = src.be2_activated;
            dst.trail_active = src.trail_active; dst.trail_anchor = src.trail_anchor;
            dst.small_pos = src.small_pos; dst.entry_atr = src.entry_atr; dst.mae_dist = src.mae_dist;
            dst.ctx_regime = src.ctx_regime; dst.ctx_liq_class = src.ctx_liq_class;
            dst.ctx_q_band = src.ctx_q_band; dst.ctx_rr_band = src.ctx_rr_band;
            dst.ctx_hour = src.ctx_hour; dst.ctx_dow = src.ctx_dow;
            dst.plan_gross_rr = src.plan_gross_rr; dst.plan_net_rr = src.plan_net_rr;
            dst.plan_cost_R = src.plan_cost_R; dst.sl_struct_orig = src.sl_struct_orig;
            dst.sl_fallback = src.sl_fallback; dst.meta_valid = src.meta_valid;
            dst.v71_fp_done = src.v71_fp_done; dst.v71_fp_price = src.v71_fp_price;
            dst.v74_vtag = src.v74_vtag; dst.v74_fleet_n = src.v74_fleet_n;
            dst.v74_esc_stage = src.v74_esc_stage; dst.v71_fp_banked = src.v71_fp_banked;
            dst.v74_risk_w = src.v74_risk_w;
        }

        // MQL5:16885.
        private bool PosStateLoad()
        {
            g_posStateLoaded = true;
            g_posStateRecs = 0;
            if (!PosStateOn()) return false;
            string fn = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), POSSTATE_FILE);
            if (!System.IO.File.Exists(fn)) return false;
            string[] lines;
            try { lines = System.IO.File.ReadAllLines(fn); }
            catch { return false; }
            if (lines.Length < 1 || lines[0] != "ELS3_POS_V1") return false;
            for (int i = 1; i < lines.Length && g_posStateRecs < ElsConstants.MAX_POS_TRACK; i++)
            {
                string row = lines[i];
                if (MqlString.StringLen(row) < 4) continue;   // blank line
                PosStateRec r = new PosStateRec();
                if (!PosStateParseRow(row, r)) continue;
                g_posState[g_posStateRecs++] = r;
            }
            return true;
        }

        // MQL5:16906.
        private bool PosStateRestore(ulong ticket, PosStateRec rec)
        {
            if (!PosStateOn()) return false;
            if (!g_posStateLoaded) PosStateLoad();
            for (int i = 0; i < g_posStateRecs; i++)
                if (g_posState[i].ticket == ticket)
                { CopyPosStateRec(rec, g_posState[i]); return true; }
            return false;
        }

        // MQL5:16916. Full rewrite from the live registry (closed tickets drop out).
        private void PosStateSave(bool force)
        {
            if (!PosStateOn()) return;
            if (!force && !g_posStateDirty) return;
            DateTime now = TimeCurrent();
            if (!force && g_posStateLastSave > Unix0 &&
                MqlTime.ToUnix(now) - MqlTime.ToUnix(g_posStateLastSave) < ElsConstants.POSSTATE_SAVE_SEC) return;
            string fn = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), POSSTATE_FILE);
            StreamWriter w = null;
            try
            {
                w = new StreamWriter(fn, false, System.Text.Encoding.ASCII);
                w.WriteLine("ELS3_POS_V1");
                int written = 0;
                for (int i = 0; i < g_posCount; i++)
                {
                    if (!PositionSelectByTicket(g_pos[i].ticket)) continue;   // closed/pruned
                    PosStateRec r = new PosStateRec();
                    PosStateFromTrack(g_pos[i], r);
                    w.WriteLine(PosStateJoinRow(r));
                    written++;
                }
                w.Flush();
                w.Close();
                w = null;
                g_posStateDirty = false;
                g_posStateLastSave = now;
                if (InpPlanVerbose && written > 0)
                    _log.Print("ELS3 POSSTATE: saved " + written + " open position record(s)");
            }
            catch { return; }
            finally { if (w != null) { try { w.Close(); } catch { } } }
        }

        // MQL5:16942.
        private void PosStateHousekeeping()
        {
            PosStateSave(false);   // throttled + dirty-gated
        }

        // MQL5:16947.
        private void PosStateFinalSave()
        {
            PosStateSave(true);   // deinit: flush state for the next start
        }

        // ================= PART 8: §14/§15/V93/MISC =================
        // MQL5:16982. §14: rebuild the open-position registry and day statistics from
        // server history across ALL symbols under our magic. Recovery never opens trades.
        private void RecoverFromOpenPositions()
        {
            // 1) live positions under our magic, any symbol
            int total = PositionsTotal();
            for (int i = 0; i < total; i++)
            {
                ulong tk = PositionGetTicket(i);
                if (tk == 0) continue;
                if (PositionGetInteger(POSITION_MAGIC) != _magicNumber) continue;
                string psym = PositionGetString(POSITION_SYMBOL);
                int si = EnsureCtxForSymbol(psym);
                if (si < 0) continue;
                RegisterPosTrackFromLive(si, tk, false);
            }

            // 2) today's closed deals -> realized P&L and consecutive-loss state
            DateTime from = g_dayKey;
            DateTime hi = TimeCurrent().AddSeconds(60);
            // aggregate net result per position id (simple O(n^2), n is small)
            ulong[] ids = new ulong[ElsConstants.MAX_POS_TRACK * 2];
            double[] pnls = new double[ElsConstants.MAX_POS_TRACK * 2];
            DateTime[] ptms = new DateTime[ElsConstants.MAX_POS_TRACK * 2];
            for (int z = 0; z < ptms.Length; z++) ptms[z] = Unix0;
            int n = 0;
            foreach (HistoricalTrade ht in History)
            {
                if (ht == null) continue;
                if (ht.ClosingTime < from || ht.ClosingTime > hi) continue;
                if (!IsOurHistoryDeal(ht)) continue;   // the DEAL_MAGIC filter (SR-041)
                double p = ht.NetProfit;
                g_dayRealized += p;
                ulong pid = (ulong)ht.PositionId;
                int slot = -1;
                for (int k = 0; k < n; k++) if (ids[k] == pid) { slot = k; break; }
                if (slot < 0 && n < ElsConstants.MAX_POS_TRACK * 2) { slot = n; ids[n] = pid; pnls[n] = 0.0; n++; }
                if (slot >= 0)
                {
                    pnls[slot] += p;
                    if (ht.ClosingTime > ptms[slot]) ptms[slot] = ht.ClosingTime;
                }
            }

            // consecutive losses from today's fully closed positions (newest first, counted
            // until the first net winner). Order-agnostic selection walk: cTrader documents
            // no History enumeration order, so latest-close-time picks the order (SR-041).
            bool[] used = new bool[ElsConstants.MAX_POS_TRACK * 2];
            g_consecLosses = 0;
            for (int step = 0; step < n; step++)
            {
                int pick = -1;
                for (int k = 0; k < n; k++)
                    if (!used[k] && (pick < 0 || ptms[k] > ptms[pick])) pick = k;
                if (pick < 0) break;
                used[pick] = true;
                if (pnls[pick] < 0.0) g_consecLosses++;
                else break;
            }

            // seed session trade statistics from today's recovered history
            for (int k = 0; k < n; k++)
            {
                g_statTrades++;
                if (pnls[k] > 0.0) g_statWins++;
            }
            if (g_consecLosses >= InpMaxConsecLosses && InpMaxConsecLosses > 0)
            {
                g_haltUntil = TimeCurrent().AddSeconds((long)InpConsecCooldownMin * 60);
                DiagLog(ElsConstants.DIAG_WARN, "-", "consecutive-loss pause restored (" +
                    MqlString.IntegerToString(g_consecLosses) + " losses)");
            }

            g_dayStartEquity = g_equity - g_dayRealized;
            if (g_dayStartEquity <= 0.0) g_dayStartEquity = g_equity;
            g_recovered = (g_posCount > 0 || g_dayRealized != 0.0);
            if (g_posCount > 0)
                DiagLog(ElsConstants.DIAG_SYS, "-", MqlString.IntegerToString(g_posCount) +
                    " open position(s) re-attached across symbols");
        }

        // MQL5:17059. §15: DAY ROLLOVER - scoped resets only (NEW-O fix).
        partial void HandleDailyReset()
        {
            DateTime nowKey = DayKeyOf(TimeCurrent());
            if (nowKey == g_dayKey) return;

            g_dayKey = nowKey;
            g_dayRealized = 0.0;
            g_v88DayR = 0.0;   // v4.88 [P1]: portfolio TRUE day-R book resets at midnight
            g_dailyHalt = false;
            g_ddCloseDone = false;
            g_dayStartEquity = g_equity;
            for (int i = 0; i < 2; i++)
            {
                g_openByDir[i] = 0;
            }
            for (int c = 0; c < g_symCount; c++)
                for (int i = 0; i < 2; i++)
                {
                    g_ctx[c].campPnl[i] = 0.0;
                    g_ctx[c].campAdds[i] = 0;
                    g_ctx[c].detToday = 0;
                    g_ctx[c].execToday = 0;
                }
            for (int c63 = 0; c63 < g_symCount && c63 < ElsConstants.MAX_SYMBOLS; c63++)
                g_awFloorMetalDay[c63] = 0;   // v4.63 [W3]: metal floor daily budget resets
            // DELIBERATELY PRESERVED across midnight (audit NEW-O):
            //   g_consecLosses, g_haltUntil  - losing streaks span days.
            DiagLog(ElsConstants.DIAG_SYS, "-", "new trading day " + MqlTime.TimeToString(nowKey, MqlTimeFmt.TIME_DATE) +
                "  day_start_equity=" + MqlString.DoubleToString(g_dayStartEquity, 2) +
                "  consec_losses=" + MqlString.IntegerToString(g_consecLosses) + " (preserved)");
        }

        // MQL5:17091.
        partial void CheckDailyDrawdown()
        {
            if (g_dailyHalt || g_dayStartEquity <= 0.0) return;
            double dd_pct = (g_dayStartEquity - g_equity) / g_dayStartEquity * 100.0;
            if (dd_pct < InpMaxDailyLossPct) return;

            g_dailyHalt = true;
            DiagLog(ElsConstants.DIAG_ERR, "-", "daily drawdown limit hit (" + MqlString.DoubleToString(dd_pct, 2) +
                "% >= " + MqlString.DoubleToString(InpMaxDailyLossPct, 2) + "%) - new entries halted");
            if (InpDDHardClose && !g_ddCloseDone)
            {
                g_ddCloseDone = true;
                CloseAllOurPositions("DAILY_DD_LIMIT");
            }
        }

        // MQL5:17108. Close every position under our magic on ANY symbol (portfolio-wide).
        private void CloseAllOurPositions(string reason)
        {
            for (int i = PositionsTotal() - 1; i >= 0; i--)
            {
                ulong tk = PositionGetTicket(i);
                if (tk == 0) continue;
                if (PositionGetInteger(POSITION_MAGIC) != _magicNumber) continue;
                string psym = PositionGetString(POSITION_SYMBOL);
                // No SetTypeFillingBySymbol on cTrader (filling mode is account-level, SR-041).
                if (!V93_SweepClose(tk))   // v4.93 [X1]: guarded, honest retcodes
                    DiagLog(ElsConstants.DIAG_ERR, psym, "close-all FAILED ticket=" + tk.ToString() +
                        " retcode=" + MqlString.IntegerToString(_lastCloseRetcode) +
                        " (" + reason + ")" + _lastCloseError);
            }
        }

        // MQL5:24868. True when this ticket already has a close/partial request in flight.
        private bool V93_CloseInFlight(int ti)
        {
            if (InpCloseGuardTOUTV93 <= 0) return false;   // guard OFF = exact v4.92
            if (ti < 0 || ti >= g_posCount) return false;
            if (g_pos[ti].close_req_time <= Unix0) return false;
            long age = MqlTime.ToUnix(TimeCurrent()) - MqlTime.ToUnix(g_pos[ti].close_req_time);
            if (age >= InpCloseGuardTOUTV93)
            {
                // genuinely lost request (rejected upstream, connection drop):
                // re-arm the ticket so a later pass can try again
                g_pos[ti].close_req_time = Unix0;
                DiagLog(ElsConstants.DIAG_WARN, (g_pos[ti].symIdx >= 0 ? g_ctx[g_pos[ti].symIdx].sym : "?"),
                    MqlString.StringFormat("v4.93 close guard: request on #%I64u older than %ds - re-arming",
                        g_pos[ti].ticket, InpCloseGuardTOUTV93));
                return false;
            }
            if (!g_pos[ti].close_guard_latched)
            {
                g_pos[ti].close_guard_latched = true;   // one journal per ticket
                g_v93CloseSkip++;
                DiagLog(ElsConstants.DIAG_SYS, (g_pos[ti].symIdx >= 0 ? g_ctx[g_pos[ti].symIdx].sym : "?"),
                    MqlString.StringFormat("v4.93 close guard: close of #%I64u already in flight (%ds ago) - re-sends suppressed",
                        g_pos[ti].ticket, (int)age));
            }
            else
                g_v93CloseSkip++;
            return true;
        }

        // MQL5:24898. Mark a close/partial request as in flight (call at SEND time).
        private void V93_MarkCloseSent(int ti)
        {
            if (ti < 0 || ti >= g_posCount) return;
            g_pos[ti].close_req_time = TimeCurrent();
            g_pos[ti].close_guard_latched = false;
            g_v93CloseSent++;
        }

        // MQL5:24909. v4.93 [X2]: success-equivalent retcodes for a CLOSE request.
        private bool V93_CloseOkRetcode(uint rc)
        {
            if (rc == TRADE_RETCODE_DONE) return true;   // 10009: filled/accepted
            if (rc == TRADE_RETCODE_POSITION_CLOSED) return true;   // 10096: position already closed
            if (rc == TRADE_RETCODE_PLACED) return true;   // 10008: order placed (async accepted)
            return false;
        }

        // MQL5:24919. Guarded full close: the guard + retcode handling live here.
        private bool V93_PositionClose(int ti, ulong ticket)
        {
            if (V93_CloseInFlight(ti)) return false;   // suppressed re-send
            V93_MarkCloseSent(ti);
            Position p = FindLivePosition(ticket);
            if (p == null)
            {
                // No ticket to send to - the position is already gone, which is the
                // X2 POSITION_CLOSED success-equivalent (never re-sent, never an error).
                _lastCloseRetcode = TRADE_RETCODE_POSITION_CLOSED;
                g_v93CloseOkRC++;
                return true;
            }
            bool sent = ExecuteCloseFull(p);
            if (sent || V93_CloseOkRetcode(_lastCloseRetcode))
            {
                if (!sent) g_v93CloseOkRC++;   // server already had it - success
                return true;
            }
            // genuine failure: re-arm so the next pass retries cleanly
            g_pos[ti].close_req_time = Unix0;
            DiagLog(ElsConstants.DIAG_ERR, (g_pos[ti].symIdx >= 0 ? g_ctx[g_pos[ti].symIdx].sym : "?"),
                MqlString.StringFormat("v4.93 close FAILED rc=%u (%s) - guard re-armed for retry",
                    _lastCloseRetcode, RetcodeToString(_lastCloseRetcode)) + _lastCloseError);
            return false;
        }

        // MQL5:24937. Guarded partial close.
        private bool V93_PositionClosePartial(int ti, ulong ticket, double part)
        {
            if (V93_CloseInFlight(ti)) return false;
            V93_MarkCloseSent(ti);
            Position p = FindLivePosition(ticket);
            if (p == null)
            {
                _lastCloseRetcode = TRADE_RETCODE_POSITION_CLOSED;
                g_v93CloseOkRC++;
                return true;
            }
            bool badSymbol;
            bool sent = ExecuteClosePartial(p, part, out badSymbol);
            if (!badSymbol && (sent || V93_CloseOkRetcode(_lastCloseRetcode)))
            {
                if (!sent) g_v93CloseOkRC++;
                return true;
            }
            g_pos[ti].close_req_time = Unix0;
            DiagLog(ElsConstants.DIAG_ERR, (g_pos[ti].symIdx >= 0 ? g_ctx[g_pos[ti].symIdx].sym : "?"),
                MqlString.StringFormat("v4.93 partial close FAILED rc=%u (%s) - guard re-armed for retry",
                    _lastCloseRetcode, RetcodeToString(_lastCloseRetcode)) + _lastCloseError);
            return false;
        }

        // MQL5:5814. v4.93 [X1/X2]: guarded sweep close for TRACKLESS positions. An untracked
        // position still closes (the sweeps are safety nets); a missing ticket is the
        // already-closed success-equivalent, never retried into a reject.
        private bool V93_SweepClose(ulong ticket)
        {
            int ti = FindPosTrack(ticket);
            if (ti >= 0)
                return V93_PositionClose(ti, ticket);   // tracked: full guard
            Position p = FindLivePosition(ticket);
            bool sent;
            if (p == null)
            {
                sent = false;
                _lastCloseRetcode = TRADE_RETCODE_POSITION_CLOSED;
            }
            else
                sent = ExecuteCloseFull(p);
            if (sent || V93_CloseOkRetcode(_lastCloseRetcode))
            {
                if (!sent) g_v93CloseOkRC++;
                return true;
            }
            return false;
        }

        // MQL5:25107. v3.15 diag helper: retcode -> short string.
        private string RetcodeToString(uint rc)
        {
            switch (rc)
            {
                case TRADE_RETCODE_REQUOTE: return "REQUOTE";
                case TRADE_RETCODE_REJECT: return "REJECTED";
                case TRADE_RETCODE_CANCEL: return "CANCELED";
                case TRADE_RETCODE_PLACED: return "PLACED";
                case TRADE_RETCODE_DONE: return "DONE";
                case TRADE_RETCODE_DONE_PARTIAL: return "DONE_PARTIAL";
                case TRADE_RETCODE_ERROR: return "ERROR";
                case TRADE_RETCODE_TIMEOUT: return "TIMEOUT";
                case TRADE_RETCODE_INVALID: return "INVALID_REQUEST";
                case TRADE_RETCODE_INVALID_VOLUME: return "INVALID_VOLUME";
                case TRADE_RETCODE_INVALID_PRICE: return "INVALID_PRICE";
                case TRADE_RETCODE_INVALID_STOPS: return "INVALID_STOPS";
                case TRADE_RETCODE_TRADE_DISABLED: return "TRADE_DISABLED";
                case TRADE_RETCODE_MARKET_CLOSED: return "MARKET_CLOSED";
                case TRADE_RETCODE_NO_MONEY: return "NO_MONEY";
                case TRADE_RETCODE_PRICE_CHANGED: return "PRICE_CHANGED";
                case TRADE_RETCODE_PRICE_OFF: return "OFF_QUOTE";
                case TRADE_RETCODE_INVALID_EXPIRATION: return "INVALID_EXPIRATION";
                case TRADE_RETCODE_ORDER_CHANGED: return "ORDER_CHANGED";
                case TRADE_RETCODE_TOO_MANY_REQUESTS: return "TOO_MANY_REQUESTS";
                case TRADE_RETCODE_NO_CHANGES: return "NO_CHANGES";
                case TRADE_RETCODE_SERVER_DISABLES_AT: return "SERVER_DISABLES_AT";
                case TRADE_RETCODE_CLIENT_DISABLES_AT: return "CLIENT_DISABLES_AT";
                case TRADE_RETCODE_LOCKED: return "LOCKED";
                case TRADE_RETCODE_FROZEN: return "FROZEN";
                case TRADE_RETCODE_INVALID_FILL: return "INVALID_FILL";
                case TRADE_RETCODE_CONNECTION: return "NO_CONNECTION";
                case TRADE_RETCODE_ONLY_REAL: return "ONLY_REAL";
                case TRADE_RETCODE_LIMIT_ORDERS: return "LIMIT_ORDERS";
                case TRADE_RETCODE_LIMIT_VOLUME: return "LIMIT_VOLUME";
            }
            return "RETCODE_" + MqlString.IntegerToString(rc);
        }

        // MQL5:17126. Adaptive slippage per symbol: bounded [base, 4x base] scaling with
        // the symbol's own spread pressure (NEW-I fix).
        private ulong AdaptiveSlippage(SymCtx S)
        {
            double bse = (double)MqlMath.MathMax(5, InpSlippageBasePts);
            if (S.spreadBase <= 0.0 || S.spreadPts <= bse) return (ulong)bse;
            double factor = 1.0 + 0.5 * (S.spreadPts / S.spreadBase - 1.0);
            return (ulong)MqlMath.Clamp(bse * factor, bse, bse * 4.0);
        }
    }
}
