#!/usr/bin/env python3
"""Static member-resolution checker for the amalgamated cBot (compiler substitute).

Checks, on the SINGLE-FILE build (default: ctrader/EliteLiquidityScalperProV3.cBot.cs):
  1. Every `X.Y` / `X[i].Y` access resolves: X is a known type / local / param /
     field with a known type, and Y is a member of that (element) type, or an
     allowlisted framework / cAlgo.API member.
  2. Every bare identifier inside a method body resolves to a local, param,
     member of the enclosing class, known type, or allowlisted name.
  3. No duplicate non-method member definitions within one class (partial blocks).
  4. Compile-error-class regressions (SR-053): partial decl/impl pairing
     (CS0759), bare File/Directory/Path (CS0104), ErrorCode nullable assign
     (CS0266), FindCtxBySymbol misuse (CS0029), short-circuited out-assign
     (CS0165), enum/int mixing on verified-enum paths (CS0019/CS1503),
     int-stored .regime vs ENUM_REGIME and ENUM_STRUCT_DIR field vs (int) RHS
     (SR-054 R6b/R6c), integer hash accumulation outside unchecked{}
     (SR-055 R7 - checked-overflow regression guard).

Usage: python3 tools/static_check.py [path/to/unified.cs]
Exit 0 = clean. Calibrated on D2.3 (user-compile-verified): must report zero.
"""
import re
import sys

PATH = sys.argv[1] if len(sys.argv) > 1 else "ctrader/EliteLiquidityScalperProV3.cBot.cs"

KEYWORDS = set("""abstract as base bool break byte case catch char checked class const
continue decimal default delegate do double else enum event explicit extern false
finally fixed float for foreach get goto if implicit in int interface internal is
lock long namespace new null object operator out override params partial private
protected public readonly ref return sbyte sealed set short sizeof stackalloc
static string struct switch this throw true try typeof uint ulong unchecked
unsafe ushort using value var virtual void volatile where while add remove yield
async await dynamic nameof when global""".split())

FRAMEWORK = {
    "DateTime": "Now UtcNow Today Ticks Year Month Day Hour Minute Second Millisecond "
                "DayOfWeek DayOfYear Date Kind AddSeconds AddMinutes AddHours AddDays "
                "AddMilliseconds AddTicks Subtract Compare Parse TryParse ToString Equals "
                "ToUniversalTime ToLocalTime UnixEpoch SpecifyKind ToShortDateString "
                "ToShortTimeString ToLongDateString".split(),
    "TimeSpan": "Ticks TicksPerDay TicksPerHour TicksPerMinute TicksPerSecond TotalSeconds "
                "TotalMinutes TotalHours TotalDays TotalMilliseconds FromSeconds FromMinutes "
                "FromHours FromDays FromMilliseconds Compare ToString Zero".split(),
    "Math": "Abs Max Min Round Floor Ceiling Pow Sqrt Log Exp Sign PI E Truncate".split(),
    "Array": "Sort Clear Resize Copy Length Rank GetLength BinarySearch IndexOf".split(),
    "String": "IsNullOrEmpty IsNullOrWhiteSpace Format Join Concat Compare Empty Length "
              "Contains StartsWith EndsWith Substring IndexOf LastIndexOf Trim TrimStart "
              "TrimEnd ToUpper ToUpperInvariant ToLower ToLowerInvariant Replace Split "
              "ToCharArray PadLeft PadRight Remove Insert".split(),
    "Environment": "TickCount NewLine".split(),
    "Convert": "ToInt32 ToInt64 ToUInt32 ToUInt64 ToDouble ToString ToDateTime ToBoolean".split(),
    "NumberStyles": "Any Integer Float Number HexNumber".split(),
    "List": "Add AddRange Clear Count Remove RemoveAt Insert Contains IndexOf Sort ToArray".split(),
    "Dictionary": "Add Clear Count ContainsKey TryGetValue Remove Keys Values".split(),
    "StringBuilder": "Append AppendLine AppendFormat Clear Length ToString".split(),
    "CultureInfo": "InvariantCulture CurrentCulture".split(),
    "DayOfWeek": "Sunday Monday Tuesday Wednesday Thursday Friday Saturday".split(),
    "DateTimeKind": "Utc Local Unspecified".split(),
    "File": "Exists ReadAllLines ReadAllText WriteAllText WriteAllLines AppendAllText Delete Copy Move".split(),
    "Path": "IsPathRooted Combine GetFileName GetDirectoryName GetFullPath".split(),
    "DateTimeStyles": "None AllowWhiteSpaces AssumeUniversal".split(),
    "StreamWriter": "WriteLine Write Flush Close Dispose AutoFlush Encoding".split(),
    "FileInfo": "Exists Length Delete Name FullName OpenWrite Create".split(),
    "Encoding": "ASCII UTF8 Unicode UTF32 Default GetString GetBytes GetByteCount".split(),
    "Stopwatch": "StartNew Start Stop Elapsed ElapsedMilliseconds ElapsedTicks".split(),
    "object": "ToString GetHashCode Equals GetType".split(),
    "Type": "GetType".split(),
    "Exception": "Message StackTrace ToString".split(),
    "char": "IsDigit IsWhiteSpace ToString Parse".split(),
    "int": "Parse TryParse MaxValue MinValue ToString".split(),
    "uint": "Parse TryParse MaxValue MinValue ToString".split(),
    "long": "Parse TryParse MaxValue MinValue ToString".split(),
    "ulong": "Parse TryParse MaxValue MinValue ToString".split(),
    "double": "Parse TryParse NaN PositiveInfinity NegativeInfinity Epsilon MaxValue MinValue ToString IsNaN IsInfinity".split(),
    "float": "Parse TryParse NaN PositiveInfinity NegativeInfinity Epsilon MaxValue MinValue ToString IsNaN".split(),
    "bool": "Parse TryParse ToString".split(),
    "MidpointRounding": "AwayFromZero ToEven".split(),
    "StringComparison": "Ordinal OrdinalIgnoreCase InvariantCulture InvariantCultureIgnoreCase CurrentCulture".split(),
    "StringSplitOptions": "None RemoveEmptyEntries".split(),
    "Enum": "Parse TryParse GetNames GetValues ToObject".split(),
    "HashSet": "Add Clear Count Contains Remove".split(),
    "Convert_Inv": "",
}
FRAMEWORK["string"] = FRAMEWORK["String"]

CALGO = {
    "Robot": "Server Symbol Symbols MarketData Positions Orders PendingOrders History "
             "Account Bars TimeFrame Chart Print OnStart OnStop OnTick OnTimer OnBar "
             "ExecuteMarketOrder ExecuteMarketOrderAsync PlaceLimitOrder PlaceStopOrder ModifyPosition "
             "ClosePosition CancelPendingOrder WithdrawAll".split(),
    "Server": "Time TimeZone".split(),
    "Symbol": "Name Code Bid Ask Spread Digits PipSize PipValue TickSize TickValue "
              "VolumeInUnitsMin VolumeInUnitsMax VolumeInUnitsStep LotSize "
              "DynamicLeverageList MarginRequired GetEstimatedMargin QuantityToVolumeInUnits "
              "VolumeToQuantity NormalizeVolumeInUnits".split(),
    "Symbols": "Count GetSymbol".split(),
    "MarketData": "GetBars GetTicks GetSymbol".split(),
    "Bars": "LastBar LastValue OpenTimes OpenPrices HighPrices LowPrices ClosePrices TickVolumes "
             "OpenTime OpenPrice HighPrice LowPrice ClosePrice TickVolume Count".split(),
    "Bar": "OpenTime Open High Low Close TickVolume".split(),
    "TimeFrame": "Minute Minutes Hour Hours Daily Minute5 Minute15 Hour4".split(),
    "Position": "Id SymbolName TradeType VolumeInUnits EntryPrice CurrentPrice "
                "StopLoss TakeProfit NetProfit GrossProfit Swap Commissions Label "
                "Comment MagicNumber Pips Quantity Symbol EntryTime Margin Channel "
                "Deals HasTrailingStop LastUpdateTime StopLossBreakEven StopLossTriggerMethod "
                "Close ModifyStopLossPips ModifyStopLossPrice ModifyTakeProfit "
                "ModifyTakeProfitPips ModifyTakeProfitPrice ModifyTrailingStop ModifyVolume "
                "Reverse".split(),
    "Positions": "Count Find FindById FindAll Opened Closed Modified".split(),
    "PendingOrder": "Id SymbolName TradeType VolumeInUnits TargetPrice StopLoss "
                    "TakeProfit Label Comment".split(),
    "PendingOrders": "Count".split(),
    "HistoricalTrade": "SymbolName NetProfit ClosingTime EntryTime VolumeInUnits Quantity "
                "PositionId Comment ClosingDealId ClosingPrice Pips TradeType EntryPrice "
                "Label GrossProfit Commissions Swap Balance Symbol Channel ClosingDeal".split(),
    "History": "Count FindByPositionId".split(),
    "Account": "Balance Equity Number Type PreciseLeverage".split(),
    "AccountType": "Netted Hedged".split(),
    "TradeType": "Buy Sell".split(),
    "OrderType": "Market Limit Stop StopLimit".split(),
    "TradeOperation": "Buy Sell".split(),
    "Error": "Code Description".split(),
    "ErrorCode": "TechnicalError BadVolume NoMoney MarketClosed Disconnected EntityNotFound".split(),
    "TradeResult": "IsSuccessful Error Position PendingOrder".split(),
    "Chart": "DrawTrendLine DrawHorizontalLine DrawVerticalLine DrawText DrawRectangle "
             "RemoveObject RemoveAllObjects Objects".split(),
    "IndicatorDataSeries": "Count".split(),
    "Timer": "Start Stop".split(),
}

BARE_OK = set("""Parameter Output Robot TimeFrame TradeType AccountType Server
cAlgo API System Collections Generic Diagnostics Globalization Text IO Linq
EliteLiquidityScalper ElsConstants MqlDefs MqlMath MqlString MqlTime MqlPerf
VolumeCompat true false null get set add remove value""".split())

MODS = r'(?:public|private|protected|internal|static|readonly|const|volatile|partial|sealed|override|virtual|extern|unsafe|new|async|\s)+'


def strip(src):
    out = []
    i, n = 0, len(src)
    while i < n:
        c = src[i]
        if c == '$' and i + 1 < n and src[i + 1] == '"':
            i += 1
            c = '"'
        if c == '"' and not (i > 0 and src[i - 1] == '@' and False):
            verb = i > 0 and src[i - 1] == '@'
            out.append('""')
            i += 1
            while i < n:
                if src[i] == '"' and not verb:
                    if i > 0 and src[i - 1] == '\\':
                        i += 1
                        continue
                    break
                if src[i] == '"' and verb:
                    if i + 1 < n and src[i + 1] == '"':
                        i += 2
                        continue
                    break
                if src[i] == '\n':
                    out.append('\n')
                i += 1
            i += 1
        elif c == "'" and i + 2 < n and src[i + 2] == "'":
            out.append("''")
            i += 3
        elif c == '/' and i + 1 < n and src[i + 1] == '/':
            while i < n and src[i] != '\n':
                i += 1
        elif c == '/' and i + 1 < n and src[i + 1] == '*':
            i += 2
            while i + 1 < n and not (src[i] == '*' and src[i + 1] == '/'):
                if src[i] == '\n':
                    out.append('\n')
                i += 1
            i += 2
        else:
            out.append(c)
            i += 1
    return ''.join(out)


def brace_match(s, open_idx):
    depth = 0
    for i in range(open_idx, len(s)):
        if s[i] == '{':
            depth += 1
        elif s[i] == '}':
            depth -= 1
            if depth == 0:
                return i
    return -1


def split_top_commas(s):
    parts, depth, cur = [], 0, ''
    for ch in s:
        if ch in '([{<':
            depth += 1
        elif ch in ')]}>':
            depth -= 1
        if ch == ',' and depth == 0:
            parts.append(cur)
            cur = ''
        else:
            cur += ch
    parts.append(cur)
    return parts


def main():
    src = strip(open(PATH, encoding='utf-8').read())

    def lineno(pos):
        return src.count('\n', 0, pos) + 1

    types = {}
    order = []
    for m in re.finditer(r'\b(enum|class|struct)\s+([A-Za-z_][A-Za-z0-9_]*)\s*(<[^;{}]*>)?\s*([:{])', src):
        kind, name = m.group(1), m.group(2)
        ob = src.index('{', m.end() - 1)
        cb = brace_match(src, ob)
        body = src[ob + 1:cb]
        if name not in types:
            types[name] = {'kind': kind, 'members': set(), 'mtype': {}, 'member_lines': {}}
            order.append(name)
        T = types[name]
        if kind == 'enum':
            for em in re.finditer(r'^\s*([A-Za-z_][A-Za-z0-9_]*)\s*(?:=[^,}]+)?\s*(?:[,}]|$)', body, re.M):
                T['members'].add(em.group(1))
                T['mtype'][em.group(1)] = 'enumval'
        else:
            depth = 0
            for mm in re.finditer(r'[{}]|[^\{\}]+', body):
                tok = mm.group(0)
                if tok == '{':
                    depth += 1
                elif tok == '}':
                    depth -= 1
                elif depth == 0:
                    for decl in tok.split(';'):
                        d = decl.strip()
                        d = re.sub(r'(?m)^\s*#\w+[^\n]*\n?', '', d).strip()
                        if not d or d.startswith('}'): continue
                        d = re.sub(r'^\s*(\[[^\[\]]*\]\s*)+', '', d)
                        if not d or d.startswith('['):
                            continue
                        fm = re.match(MODS + r'([\w<>\[\],\s\?\.]+?)\s+([A-Za-z_][A-Za-z0-9_]*)(\s*(?:<[^;{}()]*>)?\s*\([^;{}]*\))?\s*(=>|\{|=|$)', d)
                        if not fm or fm.group(2) in KEYWORDS:
                            continue
                        is_method = bool(fm.group(3))
                        if is_method:
                            T['members'].add(fm.group(2))
                            T['mtype'][fm.group(2)] = 'method'
                            T['member_lines'].setdefault(fm.group(2), lineno(ob + mm.start()))
                        else:
                            # field/property: register every name in a multi-decl
                            rest = d[fm.start(1):]
                            rest = re.split(r'=>|\{|=', rest, maxsplit=1)[0]
                            for part in split_top_commas(rest):
                                toks = re.findall(r'[A-Za-z_][A-Za-z0-9_]*', part)
                                if not toks:
                                    continue
                                nm = toks[-1]
                                if nm in KEYWORDS:
                                    continue
                                T['members'].add(nm)
                                T['mtype'][nm] = fm.group(1).strip().split()[-1]
                                T['member_lines'].setdefault(nm, lineno(ob + mm.start()))

    errors = []
    for name in order:
        if types[name]['kind'] == 'enum':
            continue
        seen = {}
        for m in re.finditer(r'\b(class|struct)\s+' + re.escape(name) + r'\b[^{]*\{', src):
            ob = src.index('{', m.end() - 1)
            cb = brace_match(src, ob)
            body = src[ob + 1:cb]
            depth = 0
            for mm in re.finditer(r'[{}]|[^\{\}]+', body):
                tok = mm.group(0)
                if tok == '{':
                    depth += 1
                elif tok == '}':
                    depth -= 1
                elif depth == 0:
                    for decl in tok.split(';'):
                        d = decl.strip()
                        d = re.sub(r'(?m)^\s*#\w+[^\n]*\n?', '', d).strip()
                        if not d or d.startswith('}'): continue
                        d = re.sub(r'^\s*(\[[^\[\]]*\]\s*)+', '', d)
                        if not d or d.startswith('['):
                            continue
                        fm = re.match(MODS + r'([\w<>\[\],\s\?\.]+?)\s+([A-Za-z_][A-Za-z0-9_]*)(\s*(?:<[^;{}()]*>)?\s*\([^;{}]*\))?\s*(=>|\{|=|$)', d)
                        if not fm or fm.group(2) in KEYWORDS or fm.group(3):
                            continue
                        rest = re.split(r'=>|\{|=', d[fm.start(1):], maxsplit=1)[0]
                        for part in split_top_commas(rest):
                            toks = re.findall(r'[A-Za-z_][A-Za-z0-9_]*', part)
                            if not toks or toks[-1] in KEYWORDS:
                                continue
                            nm = toks[-1]
                            cur = lineno(ob + mm.start())
                            if nm in seen:
                                errors.append(f"{PATH}:{cur}: duplicate member {name}.{nm} (also line {seen[nm]})")
                            else:
                                seen[nm] = cur

    KNOWN_TYPES = set(types) | set(FRAMEWORK) | set(CALGO) | {
        'bool', 'int', 'uint', 'long', 'ulong', 'double', 'float', 'decimal',
        'string', 'char', 'byte', 'object', 'void', 'DateTime', 'TimeSpan',
        'List', 'Dictionary', 'Nullable', 'IEnumerable', 'Exception'}

    COLL_MEMBERS = {'Count', 'Length', 'Add', 'AddRange', 'Clear', 'Remove',
                    'RemoveAt', 'Insert', 'Contains', 'IndexOf', 'Sort', 'ToArray',
                    'CopyTo', 'GetLength', 'Rank'}

    def base_type(t):
        t = (t or '').strip()
        t = re.sub(r'<.*', '', t)
        t = re.sub(r'\[.*\]$', '', t).replace('?', '')
        return t.split('.')[-1]

    def is_array(t):
        return bool(re.search(r'\[[,\s]*\]$', (t or '').strip()))

    ARR_MEMBERS = {'Length', 'Rank', 'GetLength', 'CopyTo', 'Clone', 'GetEnumerator'}

    def elem_type(t):
        t = (t or '').strip()
        m = re.match(r'List\s*<\s*([A-Za-z_][A-Za-z0-9_\.]*)', t)
        if m:
            return m.group(1).split('.')[-1]
        m = re.match(r'([A-Za-z_][A-Za-z0-9_\.]*)\s*\[\s*\]', t)
        if m:
            return m.group(1).split('.')[-1]
        return None

    def check_member(ln, where, tname, Y):
        if is_array(tname) and Y in ARR_MEMBERS:
            return
        t = base_type(tname)
        if t in ('var', '', 'Exception'):
            return
        if t in types:
            if Y not in types[t]['members']:
                errors.append(f"{PATH}:{ln}: {where}: ({t}) has no member {Y}")
        elif t in FRAMEWORK:
            if Y not in FRAMEWORK[t]:
                errors.append(f"{PATH}:{ln}: {where}: ({t}) has no member {Y}")
        elif t in CALGO:
            if Y not in CALGO[t]:
                errors.append(f"{PATH}:{ln}: {where}: ({t}) has no member {Y}")
        elif t in ('List', 'Dictionary', 'HashSet'):
            if Y not in COLL_MEMBERS and Y not in FRAMEWORK.get(t, []):
                errors.append(f"{PATH}:{ln}: {where}: ({t}) has no member {Y}")

    for cls in order:
        if types[cls]['kind'] == 'enum':
            continue
        for m in re.finditer(r'\b(class|struct)\s+' + re.escape(cls) + r'\b[^{]*\{', src):
            ob = src.index('{', m.end() - 1)
            cb = brace_match(src, ob)
            cbody = src[ob + 1:cb]
            depth = 0
            chunks = []
            cur = ''
            for ch in cbody:
                if ch == '{':
                    if depth == 0:
                        chunks.append(('sig', cur))
                        cur = ch
                    else:
                        cur += ch
                    depth += 1
                elif ch == '}':
                    depth -= 1
                    cur += ch
                    if depth == 0:
                        chunks.append(('body', cur))
                        cur = ''
                else:
                    cur += ch
            sig = None
            for kind2, text in chunks:
                if kind2 == 'sig':
                    sig = text
                    continue
                sigc = re.sub(r'\bwhere\s+[A-Za-z_][^;{}]*$', '', (sig or '').strip())
                mm = re.search(r'([A-Za-z_][A-Za-z0-9_]*)\s*(?:<([^;{}()]*)>)?\s*\(([^;{}]*)\)\s*$', sigc) if sig else None
                if not mm:
                    sig = None
                    continue
                mname, gparams, params = mm.group(1), mm.group(2), mm.group(3)
                if mname in KEYWORDS:
                    sig = None
                    continue
                where = f"{cls}.{mname}"
                base_line = lineno(ob + cbody.find(text))
                ltypes = {}
                if gparams:
                    for gp in gparams.split(','):
                        gp = gp.strip()
                        if re.match(r'^[A-Za-z_][A-Za-z0-9_]*$', gp):
                            ltypes[gp] = 'var'
                for p in split_top_commas(params):
                    p = p.strip()
                    if not p:
                        continue
                    p = re.sub(r'^(ref|out|params|in)\s+', '', p)
                    p = p.split('=')[0].strip()
                    parts = p.split()
                    if len(parts) >= 2 and parts[-1] not in KEYWORDS and re.match(r'^[A-Za-z_]', parts[-1]):
                        ltypes[parts[-1]] = ' '.join(parts[:-1])
                for lm in re.finditer(r'(?:^|[;{}()])\s*((?:var|bool|int|uint|long|ulong|double|float|string|char|DateTime|TimeSpan|object|dynamic|[A-Z][A-Za-z0-9_\.]*)(?:<[^;(){}]*>)?(?:\[[,\s]*\])?)\s+([A-Za-z_][A-Za-z0-9_]*)\s*(?=[=;,\)])', text):
                    t, v = lm.group(1), lm.group(2)
                    if v not in KEYWORDS and t != 'return':
                        ltypes[v] = t if t != 'var' else ltypes.get(v, 'var')
                TYPEPAT = r'(?:var|bool|int|uint|long|ulong|double|float|string|char|DateTime|TimeSpan|object|dynamic|[A-Z][A-Za-z0-9_\.]*)(?:<[^;(){}]*>)?(?:\[[,\s]*\])?'
                INIT = r'(?:[^;,(){}]+|\([^()]*\))*'  # v501-D3b: brace-free runs (brace initializers fail fast instead of 2^n backtracking)
                # v501-D3b: collapse paren groups before multi-decl parsing so
                # nested calls (Clamp(f(x),...)) and their inner commas never
                # reach the backtracking-prone INIT matcher. ltypes only; the
                # later resolution passes still run on the original text.
                stext = text
                for _ in range(10):
                    stext2 = re.sub(r'\([^()]*\)', '', stext)
                    if stext2 == stext:
                        break
                    stext = stext2
                for dm in re.finditer(TYPEPAT + r'\s+([A-Za-z_][A-Za-z0-9_]*\s*(?:=\s*' + INIT + r')?(?:\s*,\s*[A-Za-z_][A-Za-z0-9_]*\s*(?:=\s*' + INIT + r')?)*)\s*;', stext):
                    m0 = re.match(TYPEPAT + r'\s+', dm.group(0))
                    if not m0:
                        continue
                    t = m0.group(0).strip()
                    rest = dm.group(0)[len(m0.group(0)):]
                    for part in split_top_commas(rest):
                        nm = re.match(r'\s*([A-Za-z_][A-Za-z0-9_]*)', part)
                        if nm and nm.group(1) not in KEYWORDS:
                            ltypes[nm.group(1)] = t
                for lm in re.finditer(r'foreach\s*\(\s*(?:var|[A-Za-z_][A-Za-z0-9_<>,\[\]\s\?\.]+?)\s+([A-Za-z_][A-Za-z0-9_]*)\s+in\b', text):
                    ltypes.setdefault(lm.group(1), 'var')
                for lm in re.finditer(r'for\s*\(\s*(?:var|int|uint|long|double)\s+([A-Za-z_][A-Za-z0-9_]*)\s*=', text):
                    ltypes.setdefault(lm.group(1), 'int')
                for lm in re.finditer(r'catch\s*\(\s*[A-Za-z_][A-Za-z0-9_\.]*\s+([A-Za-z_][A-Za-z0-9_]*)\s*\)', text):
                    ltypes.setdefault(lm.group(1), 'Exception')
                for lm in re.finditer(r'\bout\s+(?:var|[A-Za-z_][A-Za-z0-9_<>,\[\]\?\.]+)\s+([A-Za-z_][A-Za-z0-9_]*)', text):
                    ltypes.setdefault(lm.group(1), 'var')

                members = types[cls]['members']
                mtype = types[cls]['mtype']

                def xtype(X):
                    if X in ltypes:
                        return ltypes[X]
                    if X in members:
                        return mtype.get(X, '')
                    return None

                scan = text
                # chains: X.field[..].Y
                CHAINPAT = r'(?<![\w.])([A-Za-z_][A-Za-z0-9_]*)\s*\.\s*([A-Za-z_][A-Za-z0-9_]*)\s*((?:\[[^\[\]]*\]\s*)+)\.\s*([A-Za-z_][A-Za-z0-9_]*)'
                def chain_sub(cm):
                    X, F, _br, Y = cm.group(1), cm.group(2), cm.group(3), cm.group(4)
                    ln = base_line + text.count('\n', 0, cm.start())
                    t = xtype(X)
                    if t is None:
                        if X not in KNOWN_TYPES and X not in BARE_OK and X not in KEYWORDS:
                            errors.append(f"{PATH}:{ln}: {where}: unknown name {X} in {X}.{F}[..].{Y}")
                    else:
                        bt = base_type(t)
                        if bt in types and F not in types[bt]['members']:
                            errors.append(f"{PATH}:{ln}: {where}: ({bt}) has no member {F}")
                        else:
                            ft = types[bt]['mtype'].get(F) if bt in types else None
                            e = elem_type(ft) if ft else None
                            if e is not None:
                                check_member(ln, where, e, Y)
                    return ' ' * (cm.end() - cm.start())
                scan = re.sub(CHAINPAT, chain_sub, scan)
                # indexer chains: X[..].Y (element member check)
                def idx_sub(im):
                    X, Y = im.group(1), im.group(2)
                    ln = base_line + text.count('\n', 0, im.start())
                    t = xtype(X)
                    if t is None:
                        if X not in KNOWN_TYPES and X not in BARE_OK and X not in KEYWORDS:
                            errors.append(f"{PATH}:{ln}: {where}: unknown name {X} in {X}[..].{Y}")
                    else:
                        e = elem_type(t)
                        if e is not None:
                            check_member(ln, where, e, Y)
                        elif base_type(t) in ('string', 'String'):
                            if Y not in FRAMEWORK['String']:
                                errors.append(f"{PATH}:{ln}: {where}: ({t}) has no member {Y}")
                    return ' ' * (im.end() - im.start())
                scan = re.sub(r'(?<![\w.])([A-Za-z_][A-Za-z0-9_]*)\s*(?:\[[^\[\]]*\]\s*)+\.\s*([A-Za-z_][A-Za-z0-9_]*)', idx_sub, scan)
                # X.Y accesses
                for am in re.finditer(r'([A-Za-z_][A-Za-z0-9_]*)\s*\.\s*([A-Za-z_][A-Za-z0-9_]*)', scan):
                    X, Y = am.group(1), am.group(2)
                    ln = base_line + text.count('\n', 0, am.start())
                    if X in KEYWORDS:
                        continue
                    if X in types:
                        if Y not in types[X]['members'] and Y not in KNOWN_TYPES:
                            errors.append(f"{PATH}:{ln}: {where}: unknown {X}.{Y}")
                    elif X in ltypes or X in members:
                        t = xtype(X)
                        check_member(ln, where, t, Y)
                    elif X in ('this', 'base'):
                        if Y not in members and not (cls == 'EliteLiquidityScalperProV3' and Y in CALGO['Robot']):
                            errors.append(f"{PATH}:{ln}: {where}: unknown this.{Y}")
                    elif X in KNOWN_TYPES or X in BARE_OK:
                        continue
                    else:
                        errors.append(f"{PATH}:{ln}: {where}: unknown name {X} in {X}.{Y}")
                # bare identifiers
                for bm in re.finditer(r'(?<![\w.])([A-Za-z_][A-Za-z0-9_]*)(?![\w.])', scan):
                    w = bm.group(1)
                    if w in KEYWORDS or w in ltypes or w in members \
                            or w in KNOWN_TYPES or w in BARE_OK or w == mname:
                        continue
                    ln = base_line + text.count('\n', 0, bm.start())
                    errors.append(f"{PATH}:{ln}: {where}: unresolved bare name {w}")
                sig = None

    # ---- check 4: compile-error-class regressions (user build 2026-12-23) ----
    # Operates on comment-stripped amalgam lines. Each rule mirrors a real
    # CS error from the user's cTrader build; see SR-053.
    clines = src.split('\n')
    # R1 (CS0759): partial-method impl without a defining declaration.
    decls, impls = {}, {}
    for i, l in enumerate(clines):
        for m in re.finditer(r'partial\s+void\s+(\w+)\s*\(([^)]*)\)\s*(;|\{)?', l):
            key = m.group(1) + '(' + re.sub(r'\s+', '', m.group(2)) + ')'
            term = (m.group(3) or '').strip()
            if term == '':
                j = i + 1
                while j < len(clines) and clines[j].strip() == '':
                    j += 1
                term = '{' if j < len(clines) and clines[j].strip().startswith('{') else '?'
            if term == ';':
                decls.setdefault(key, []).append(i + 1)
            elif term == '{':
                impls.setdefault(key, []).append(i + 1)
    for k, v in sorted(impls.items()):
        if k not in decls:
            errors.append(f"{PATH}:{v[0]}: CS0759: partial impl without defining declaration: {k}")
        if len(v) > 1:
            errors.append(f"{PATH}:{v[1]}: CS0759: duplicate partial impl: {k}")
    # R2 (CS0104): bare File/Directory/Path (cAlgo.API.File collides).
    for i, l in enumerate(clines):
        for m in re.finditer(r'(?<![\w.])(File|Directory|Path)\.', l):
            if 'System.IO.' not in l[max(0, m.start() - 10):m.start()]:
                errors.append(f"{PATH}:{i + 1}: CS0104: bare {m.group(1)}. - qualify System.IO.{m.group(1)}.")
    # R3 (CS0266): ErrorCode x = *.Error without ?? (Error is ErrorCode?).
    for i, l in enumerate(clines):
        if re.search(r'ErrorCode\s+\w+\s*=\s*[^;]*\.Error\s*;', l) and '??' not in l:
            errors.append(f"{PATH}:{i + 1}: CS0266: ErrorCode = .Error needs ?? (nullable)")
    # R4 (CS0029): SymCtx v = FindCtxBySymbol (returns an index).
    for i, l in enumerate(clines):
        if re.search(r'SymCtx\s+\w+\s*=\s*FindCtxBySymbol\s*\(', l):
            errors.append(f"{PATH}:{i + 1}: CS0029: FindCtxBySymbol returns int, not SymCtx")
    # R5 (CS0165): uninit local consumed via short-circuited out-assign.
    for i, l in enumerate(clines):
        m = re.search(r'&&[^;]*?\bout\s+(\w+)', l)
        if not m:
            continue
        v = m.group(1)
        for j in range(max(0, i - 4), i):
            if re.search(r'^\s*[A-Z][\w<>]*\s+' + re.escape(v) + r'\s*;\s*$', clines[j]):
                errors.append(f"{PATH}:{j + 1}: CS0165: '{v}' may be unassigned (&& skips out-assign) - init it")
    # R6 (CS0019/CS1503): enum/int mixing on verified-enum access paths.
    for i, l in enumerate(clines):
        if ('.htfBias' in l or '.structState' in l) and ('==' in l or '!=' in l) \
                and '(int)' not in l and 'ENUM_' not in l \
                and 'g.htfBias' not in l and 'SMC15_states[si].htfBias' not in l:
            errors.append(f"{PATH}:{i + 1}: CS0019: enum/int compare without (int) cast or member")
        if 'SweepClassToString(' in l and 'string SweepClassToString(ENUM_SWEEP_CLASS' not in l:
            if '(ENUM_SWEEP_CLASS)' not in l and 'ENUM_SWEEP_CLASS.' not in l:
                errors.append(f"{PATH}:{i + 1}: CS1503: SweepClassToString needs (ENUM_SWEEP_CLASS) cast")
    # R6b (SR-054, CS0019 user-build 2026-12-23): S.regime / S.regimeCand are
    # INT-stored ENUM_REGIME (Structs:841) - comparing them to a bare
    # ENUM_REGIME.* member is CS0019 (ScoreEngine:657, TradingCoreEngine:385;
    # the old R6 missed both because it only watched .htfBias/.structState and
    # blanket-excluded lines containing ENUM_). House idiom: (int)ENUM_REGIME.*.
    for i, l in enumerate(clines):
        if re.search(r'\.regime(Cand)?\s*(==|!=)\s*\(?\s*ENUM_REGIME\.', l) \
                or re.search(r'ENUM_REGIME\.\w+\s*(==|!=)\s*[\w\.\[\]()]+\.regime(Cand)?\b', l):
            if '(int)ENUM_REGIME' not in l and '(ENUM_REGIME)' not in l:
                errors.append(f"{PATH}:{i + 1}: CS0019: int-stored .regime vs bare ENUM_REGIME - add (int) cast")
    # R6c (SR-054, CS0019): S.structState is ENUM_STRUCT_DIR-typed - an RHS
    # ternary/member cast to (int) makes the comparison enum-vs-int (the
    # ScoreEngine:658 half of the same user-build error). (int)S.structState
    # on the LHS is the correct int-vs-int form and is allowed.
    for i, l in enumerate(clines):
        if re.search(r'\.structState\s*(==|!=)', l) and '(int)ENUM_STRUCT_DIR' in l \
                and '(int)S.structState' not in l and '(int)s.structState' not in l:
            errors.append(f"{PATH}:{i + 1}: CS0019: ENUM_STRUCT_DIR field vs (int) RHS - cast LHS to (int) or drop RHS casts")
    # R7 (SR-055, OnTick OverflowException user runtime 2026-12-23): integer
    # hash/signature accumulators (x = x * k) overflow under cTrader's
    # CHECKED compilation (the IFVG viz signature, BarPassEngine, threw once
    # ifvgCount reached ~13). MQL5 ulong/int wraps silently, so faithful
    # ports must wrap the accumulation in unchecked {}. Flag any
    # sig/hash/checksum/fnv self-multiply not covered by an unchecked{}
    # opened within the previous 6 lines (covers the house idiom
    # `unchecked { for (...) isig = isig * 33 + ... }`).
    hash_pat = re.compile(r'\b(\w*(?:sig|hash|checksum|fnv)\w*)\s*=\s*\1\s*\*\s*\d+', re.I)
    for i, l in enumerate(clines):
        if hash_pat.search(l):
            window = clines[max(0, i - 6):i + 1]
            if not any('unchecked' in w for w in window):
                errors.append(f"{PATH}:{i + 1}: SR-055: integer hash accumulation outside unchecked {{}} - checked OverflowException risk (wrap in unchecked for MQL5 wrap semantics)")

    seen = set()
    uniq = []
    for e in errors:
        if e not in seen:
            seen.add(e)
            uniq.append(e)
    for e in sorted(uniq)[:150]:
        print(e)
    print(f"--- {len(uniq)} issue(s) ---")
    return 1 if uniq else 0


if __name__ == '__main__':
    sys.exit(main())
