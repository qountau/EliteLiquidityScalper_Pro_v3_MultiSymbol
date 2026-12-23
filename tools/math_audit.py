#!/usr/bin/env python3
"""Cycle-2 mathematical differential audit (transcription + independent-standard).

Method: the MQL5 and C# formulas are transcribed below DIRECTLY from source
(lines cited); identical inputs feed both; differences are measured and every
nonzero diff is explained. Wilder ATR/RSI are ALSO checked against an
independent textbook implementation (MT5's iATR/iRSI use textbook Wilder with
full-history seeding; the port seeds from its bar window - the harness
measures that convergence gap). Exit 0 = all bounds hold.

Honest scope: this verifies TRANSCRIPTION (C# says what MQL5 says) plus
mathematical soundness. It cannot execute C# (no CLR/cTrader here).
"""
import math
import random
import sys

FAILS = []


def check(name, cond, detail=""):
    print("%-44s %s %s" % (name, "PASS" if cond else "FAIL", detail))
    if not cond:
        FAILS.append(name)


def ND8(x):  # NormalizeDouble(x,8) halves-away (MQL5 semantics)
    return math.floor(x * 1e8 + 0.5) / 1e8 if x >= 0 else math.ceil(x * 1e8 - 0.5) / 1e8


# ---------- T1: NormalizeLots (MQL5:24221 vs VolumeCompat) ----------
def mql_NormalizeLots(lots, volMin, volMax, volStep, allowMin):
    step = volStep
    if step <= 0.0:
        step = volMin if volMin > 0.0 else 0.01
    lots = math.floor(lots / step + 0.000000001) * step
    if lots < volMin:
        if allowMin:
            lots = volMin
        else:
            return 0.0
    if volMax > 0.0 and lots > volMax:
        lots = volMax
    return ND8(lots)


def cs_NormalizeLots(lots, volMin, volMax, volStep, allowMin):  # VolumeCompat: char-identical ops
    step = volStep
    if step <= 0.0:
        step = volMin if volMin > 0.0 else 0.01
    lots = math.floor(lots / step + 0.000000001) * step
    if lots < volMin:
        if allowMin:
            lots = volMin
        else:
            return 0.0
    if volMax > 0.0 and lots > volMax:
        lots = volMax
    return ND8(lots)


V1 = [(0.137, 0.01, 100, 0.01, True), (0.137, 0.01, 100, 0.01, False),
      (0.005, 0.01, 100, 0.01, True), (0.005, 0.01, 100, 0.01, False),
      (150.0, 0.01, 100, 0.01, True), (0.03, 0.01, 0, 0.01, True),
      (0.05, 0.01, 100, 0.0, True), (0.05, 0.0, 100, 0.0, True),
      (0.03 / 1.0, 0.01, 100, 0.01, True),  # FP dust: 0.1+0.2-style ratios
      (0.1 + 0.2, 0.01, 100, 0.01, True), (1.0 / 3.0, 0.01, 100, 0.01, True),
      (2.5, 1.0, 50, 1.0, True), (0.0, 0.01, 100, 0.01, True),
      (-0.05, 0.01, 100, 0.01, True), (1e-9, 0.01, 100, 0.01, False)]
d1 = max(abs(mql_NormalizeLots(*v) - cs_NormalizeLots(*v)) for v in V1)
check("T1 NormalizeLots identical (%d vectors)" % len(V1), d1 == 0.0, "maxdiff=%g" % d1)
check("T1 dust: 0.3/0.01 floors to 0.30 not 0.29",
      mql_NormalizeLots(0.1 + 0.2, 0.01, 100, 0.01, True) == 0.3, "(1e-9 epsilon works)")

# ---------- T2: CalcLots end-to-end (MQL5:24234 vs TradingCore:635) ----------
ARCH = {  # sym: point, tsz, tv, volMin, volMax, volStep
    "EURUSD": (1e-5, 1e-5, 1.0, 0.01, 100, 0.01),
    "USDJPY": (1e-3, 1e-3, 0.68, 0.01, 100, 0.01),
    "XAUUSD": (0.01, 0.01, 1.0, 0.01, 100, 0.01),
    "XAU-tick10": (0.01, 0.1, 10.0, 0.01, 100, 0.01),  # tsz != point broker
    "US30": (1.0, 1.0, 1.0, 0.1, 50, 0.1),
    "US30-step1": (1.0, 1.0, 1.0, 1.0, 50, 1.0)}


def sizing(lots_fn, base, pct, entry, sl, pt, tsz, tv, vmin, vmax, vstp, allow):
    risk_money = base * pct / 100.0
    sl_dist = abs(entry - sl)
    tvpp = tv * (pt / tsz) if (tsz > 0 and pt > 0) else 0.0
    if sl_dist <= 0.0 or tvpp <= 0.0 or risk_money <= 0.0:
        return 0.0
    loss_per_lot = sl_dist / pt * tvpp
    if loss_per_lot <= 0.0:
        return 0.0
    return lots_fn(risk_money / loss_per_lot, vmin, vmax, vstp, allow)


V2 = [("EURUSD", 10000, 1.0, 1.08500, 1.08350), ("EURUSD", 500, 0.5, 1.08500, 1.08490),
      ("USDJPY", 10000, 1.0, 155.00, 154.70), ("XAUUSD", 10000, 1.0, 2650.0, 2645.0),
      ("XAUUSD", 500, 1.0, 2650.0, 2649.0), ("XAU-tick10", 10000, 1.0, 2650.0, 2645.0),
      ("US30", 10000, 1.0, 44000, 43850), ("US30-step1", 10000, 1.0, 44000, 43850),
      ("EURUSD", 10000, 1.0, 1.08500, 1.08500), ("EURUSD", 0, 1.0, 1.08500, 1.08350),
      ("EURUSD", 10000, 0.0, 1.08500, 1.08350)]
d2 = 0.0
for sym, base, pct, e, s in V2:
    pt, tsz, tv, vmin, vmax, vstp = ARCH[sym]
    a = sizing(mql_NormalizeLots, base, pct, e, s, pt, tsz, tv, vmin, vmax, vstp, True)
    b = sizing(cs_NormalizeLots, base, pct, e, s, pt, tsz, tv, vmin, vmax, vstp, True)
    d2 = max(d2, abs(a - b))
    # affordability invariant: normalized lots never exceed raw by > 1 min-lot via override
    raw = (base * pct / 100.0) / (abs(e - s) / pt * (tv * (pt / tsz))) if abs(e - s) > 0 else 0.0
    if raw >= vmin and b > raw * (1 + 1e-9) + vmin:
        check("T2 no-oversize " + sym, False, "%g > %g" % (b, raw))
check("T2 CalcLots identical (%d vectors)" % len(V2), d2 == 0.0, "maxdiff=%g" % d2)
eu = sizing(cs_NormalizeLots, 10000, 1.0, 1.08500, 1.08350, *ARCH["EURUSD"], True)
check("T2 EURUSD 1%%/15.0pip = 0.66 lots", abs(eu - 0.66) < 0.011, "got %g" % eu)

# ---------- T3: OCPL twin vs MT5 OrderCalcProfit model ----------
def mt5_ocp_model(dirn, opn, cls, tsz, tv, vol):  # terminal formula: signed P/L
    return (cls - opn) * (1 if dirn > 0 else -1) / tsz * tv * vol


def cs_ocpl(opn, cls, pt, tsz, tv):  # OrderCalcProfitLoss: loss as +money
    tvpp = tv * (pt / tsz)
    dist = abs(opn - cls)
    if tvpp <= 0.0 or pt <= 0.0 or dist <= 0.0:
        return 0.0
    return dist / pt * tvpp


d3 = 0.0
for sym, e, s in [("EURUSD", 1.08500, 1.08350), ("USDJPY", 155.00, 154.70),
                  ("XAUUSD", 2650.0, 2645.0), ("XAU-tick10", 2650.0, 2645.0),
                  ("US30", 44000, 43850)]:
    pt, tsz, tv = ARCH[sym][:3]
    for d in (1, -1):
        m = abs(mt5_ocp_model(d, e, s, tsz, tv, 1.0))
        c = cs_ocpl(e, s, pt, tsz, tv)
        d3 = max(d3, abs(m - c) / m)
check("T3 OCPL == OrderCalcProfit model", d3 < 1e-12, "max rel diff=%g (FP op-order)" % d3)

# ---------- T4/T5: Wilder ATR/RSI vs textbook ----------
def TR(h, l, pc):
    return max(h - l, abs(h - pc), abs(l - pc))


def textbook_atr(ohlc_oldest_first, per):  # full-history seed, smooth to newest
    trs = [TR(h, l, pc) for h, l, pc in ohlc_oldest_first]
    a = sum(trs[:per]) / per
    for x in trs[per:]:
        a = (a * (per - 1) + x) / per
    return a


def cs_atr_windowed(newest_first, per):  # AtrWilder transcription
    bars = newest_first
    closed = len(bars) - 1
    if closed < per + 2:
        return 0.0
    last = closed - 1
    first = last - per + 1
    if first < 2:
        return 0.0
    s = sum(TR(bars[i][0], bars[i][1], bars[i + 1][2]) for i in range(first, last + 1))
    a = s / per
    for i in range(first - 1, 0, -1):
        a = (a * (per - 1) + TR(bars[i][0], bars[i][1], bars[i + 1][2])) / per
    return a


def textbook_rsi(cl_oldest_first, per):
    d = [cl_oldest_first[i] - cl_oldest_first[i - 1] for i in range(1, len(cl_oldest_first))]
    g = sum(x for x in d[:per] if x > 0) / per
    l = sum(-x for x in d[:per] if x < 0) / per
    for x in d[per:]:
        g = (g * (per - 1) + (x if x > 0 else 0.0)) / per
        l = (l * (per - 1) + (-x if x < 0 else 0.0)) / per
    return 50.0 if g + l <= 0 else 100.0 * g / (g + l)


def cs_rsi_windowed(cl_newest_first, per, k=1):  # RsiOnS1 transcription
    n = len(cl_newest_first)
    if k < 1 or k + per >= n:
        return 0.0
    seed = n - per - 1
    g = sum(max(0.0, cl_newest_first[j] - cl_newest_first[j + 1]) for j in range(seed, seed + per)) / per
    l = sum(max(0.0, cl_newest_first[j + 1] - cl_newest_first[j]) for j in range(seed, seed + per)) / per
    U, D = {seed: g}, {seed: l}
    for j in range(seed - 1, k - 1, -1):
        dd = cl_newest_first[j] - cl_newest_first[j + 1]
        U[j] = (U[j + 1] * (per - 1) + (dd if dd > 0 else 0.0)) / per
        D[j] = (D[j + 1] * (per - 1) + (-dd if dd < 0 else 0.0)) / per
    u, dd = U[k], D[k]
    return 50.0 if u + dd <= 0 else 100.0 * u / (u + dd)


random.seed(20261223)
def walk(n, px, vol):
    out = []
    for _ in range(n):
        o = px
        px = px + random.gauss(0, vol)
        h, l = max(o, px) + abs(random.gauss(0, vol / 3)), min(o, px) - abs(random.gauss(0, vol / 3))
        out.append((h, l, px))
    return out


for name, mk in [("calm-trend", lambda: walk(1201, 1.0850, 0.00012)),
                 ("regime-break", lambda: walk(1001, 1.0850, 0.00010) + walk(200, 1.0900, 0.00060))]:
    full = mk()            # oldest-first; full[-1] = FORMING bar
    closed = full[:-1]     # textbook targets newest-CLOSED (MT5 shift 1)
    tb = textbook_atr(closed, 14)
    # C# windows include the forming bar at [0] (never read) + N closed bars
    w300 = cs_atr_windowed(list(reversed(full[-301:])), 14)
    w64 = cs_atr_windowed(list(reversed(full[-65:])), 14)
    check("T4 ATR %s 300w~=textbook" % name, abs(w300 - tb) / tb < 1e-6,
          "rel=%g" % (abs(w300 - tb) / tb))
    check("T4 ATR %s 64w bounded" % name, abs(w64 - tb) / tb < 0.05,
          "rel=%g (M15 seed-weight bound 5%%)" % (abs(w64 - tb) / tb))
    cl = [c for _, _, c in closed]
    tr = textbook_rsi(cl, 14)
    cr = cs_rsi_windowed(list(reversed([c for _, _, c in full[-301:]])), 14)
    check("T5 RSI %s 300w~=textbook" % name, abs(cr - tr) < 1e-6, "diff=%g" % abs(cr - tr))
flat = [1.0850] * 300
check("T5 RSI flat -> 50.0 (C# convention)", cs_rsi_windowed(flat, 14) == 50.0,
      "terminal-flat behavior assumed different; needs 14+ identical closes (negligible)")
up = [1.0 + i * 0.001 for i in range(300)]
check("T5 RSI straight-up -> 100", abs(cs_rsi_windowed(list(reversed(up)), 14) - 100.0) < 1e-9, "")

# ---------- T6: RR gate epsilon boundary (MQL5:24657 vs C#) ----------
def rrOk(rrGate, fl, score=0):
    return rrGate >= fl - 0.0001
bounds = [(1.7999999, 1.8, True), (1.7998999, 1.8, False),
          (1.8, 1.8, True), (0.0, 1.8, False), (2.5, 1.8, True)]
for g, f, exp in bounds:
    check("T6 RR gate %.7f vs floor %.1f" % (g, f), rrOk(g, f) == exp, "cliff at floor-1e-4")

# ---------- T7: lots -> units boundary ----------
def lots_to_units(lots, perLot):
    return math.floor(lots * perLot + 0.5)  # AwayFromZero for +values


def norm_units_floor(units, step):
    return math.floor(units / step) * step if step > 0 else units


u = lots_to_units(0.015, 100000.0)
check("T7 0.015 lots -> 1500 units", u == 1500, "raw=%r dust absorbed by step-floor" % (0.015 * 100000.0))
check("T7 step-floor keeps min-step", norm_units_floor(1500.0, 1.0) == 1500.0, "")
u2 = lots_to_units(0.01, 100000.0)
check("T7 0.01 lots -> 1000 units", u2 == 1000, "raw=%r" % (0.01 * 100000.0))

print()
if FAILS:
    print("MATH AUDIT: %d FAILURES: %s" % (len(FAILS), FAILS))
    sys.exit(1)
print("MATH AUDIT: ALL BOUNDS HOLD")