// MQL5 COMPATIBILITY LAYER — parity-critical.
// Reimplements the exact MQL5 built-ins used by EliteLiquidityScalper v501 so that
// ported strategy code keeps 1:1 behavior (rounding, formatting, indexing, time).
//
// CORE CONVENTIONS (apply to every ported module):
//  1. Bar arrays are NEWEST-FIRST: index [0] = forming/current bar, [1] = last
//     closed bar. This mirrors MQL5 ArraySetAsSeries(true) and preserves every
//     [i]/[i+1]/[i+2] relationship in the original code without adaptation.
//  2. All DateTime values are UTC. MQL5 `datetime` (unix seconds) converts via
//     MqlTime.ToUnix / FromUnix. Server-time arithmetic uses Unix seconds.
//  3. Prices are rounded with MqlMath.NormalizeDouble (half away from zero),
//     NOT Math.Round's default banker's rounding.
//  4. Volumes: MQL5 lots (double) <-> cTrader units (long, 1 lot = 100'000 units
//     for FX; Symbol.VolumeInUnits conversion). See VolumeCompat.
//  5. Logging: MqlLog.Print mirrors MQL5 Print(); journal-critical lines keep
//     identical text so MT5/cTrader logs stay diffable.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    // MQL5 MqlRates equivalent (series arrays are newest-first: [0] = forming bar).
    public struct MqlRates
    {
        public DateTime Time;
        public double Open;
        public double High;
        public double Low;
        public double Close;
        public long TickVolume;
        public int Spread;
        public long RealVolume;
    }

    // MQL5 MqlTick equivalent.
    public struct MqlTick
    {
        public DateTime Time;
        public double Bid;
        public double Ask;
        public double Last;
        public long Volume;
        public long TimeMsc;
        public uint Flags;
    }

    // MQL5 MqlDateTime (TimeToStruct) equivalent.
    public struct MqlDateTimeParts
    {
        public int Year, Mon, Day, Hour, Min, Sec, DayOfWeek, DayOfYear;
    }

    public static class MqlMath
    {
        // MQL5 NormalizeDouble: round to `digits` decimals, halves AWAY from zero.
        public static double NormalizeDouble(double value, int digits)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return value;
            if (digits < 0) digits = 0;
            if (digits > 15) digits = 15;
            return Math.Round(value, digits, MidpointRounding.AwayFromZero);
        }

        // MQL5 MathRound: nearest integer, halves away from zero. Returns double in MQL5.
        public static double MathRound(double value)
        {
            return Math.Round(value, MidpointRounding.AwayFromZero);
        }

        public static double MathFloor(double value) { return Math.Floor(value); }
        public static double MathCeil(double value) { return Math.Ceiling(value); }
        public static double MathAbs(double value) { return Math.Abs(value); }
        public static int MathAbs(int value) { return Math.Abs(value); }
        public static long MathAbs(long value) { return Math.Abs(value); }
        public static double MathMax(double a, double b) { return Math.Max(a, b); }
        public static int MathMax(int a, int b) { return Math.Max(a, b); }
        public static long MathMax(long a, long b) { return Math.Max(a, b); }
        public static double MathMin(double a, double b) { return Math.Min(a, b); }
        public static int MathMin(int a, int b) { return Math.Min(a, b); }
        public static long MathMin(long a, long b) { return Math.Min(a, b); }
        public static double MathPow(double b, double e) { return Math.Pow(b, e); }
        public static double MathSqrt(double v) { return Math.Sqrt(v); }
        public static double MathLog(double v) { return Math.Log(v); }
        public static double MathExp(double v) { return Math.Exp(v); }
        public static bool MathIsValidNumber(double v)
        {
            return !double.IsNaN(v) && !double.IsInfinity(v);
        }

        // EA's own Clamp (MQL5:5434): double Clamp(const double v, const double lo, const double hi)
        public static double Clamp(double v, double lo, double hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        public static int Clamp(int v, int lo, int hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        public static long Clamp(long v, long lo, long hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }
    }

    public static class MqlString
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static int StringLen(string s) { return s == null ? 0 : s.Length; }

        // MQL5 StringToTime: parses "yyyy.mm.dd hh:mi[:ss]" (and ISO dashes).
        // Unparseable -> DateTime.MinValue (MQL5's 0); Kind Unspecified =
        // server time, matching MQL5 datetime semantics.
        public static DateTime StringToTime(string s)
        {
            if (string.IsNullOrEmpty(s)) return DateTime.MinValue;
            string[] fmts = { "yyyy.MM.dd HH:mm:ss", "yyyy.MM.dd HH:mm", "yyyy.MM.dd",
                              "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd" };
            DateTime v;
            if (DateTime.TryParseExact(s.Trim(), fmts, Inv, DateTimeStyles.None, out v)) return v;
            return DateTime.MinValue;
        }

        // MQL5 StringSubstr(string, start, length=-1). Out-of-range -> "" (no throw).
        public static string StringSubstr(string s, int start, int length = -1)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (start < 0) start = 0;
            if (start >= s.Length) return "";
            if (length < 0 || start + length > s.Length) length = s.Length - start;
            return s.Substring(start, length);
        }

        // MQL5 StringFind returns 0-based position or -1.
        public static int StringFind(string s, string sub, int startPos = 0)
        {
            if (s == null || sub == null) return -1;
            if (startPos < 0) startPos = 0;
            if (startPos > s.Length) return -1;
            return s.IndexOf(sub, startPos, StringComparison.Ordinal);
        }

        // MQL5 StringSplit(src, sep(ushort code), out[] parts) returns part count.
        // sep is a UTF-16 code; sep==0 splits into characters.
        public static int StringSplit(string src, ushort sep, List<string> parts)
        {
            parts.Clear();
            if (src == null) return 0;
            if (sep == 0)
            {
                foreach (char c in src) parts.Add(c.ToString());
                return parts.Count;
            }
            char ch = (char)sep;
            // MQL5 keeps empty tokens (StringSplit does NOT drop empties).
            foreach (string p in src.Split(new char[] { ch }, StringSplitOptions.None))
                parts.Add(p);
            return parts.Count;
        }

        public static string StringTrimLeft(string s) { return s == null ? "" : s.TrimStart(); }
        public static string StringTrimRight(string s) { return s == null ? "" : s.TrimEnd(); }
        public static string StringToUpper(string s) { return s == null ? "" : s.ToUpperInvariant(); }
        public static string StringToLower(string s) { return s == null ? "" : s.ToLowerInvariant(); }

        public static double StringToDouble(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0.0;
            double v;
            if (double.TryParse(s.Trim(), NumberStyles.Float, Inv, out v)) return v;
            return 0.0;
        }

        public static long StringToInteger(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            // MQL5 parses a leading-integer prefix ("12ab" -> 12); emulate prefix parse.
            string t = s.Trim();
            int n = 0;
            while (n < t.Length && (char.IsDigit(t[n]) || (n == 0 && (t[n] == '+' || t[n] == '-')))) n++;
            long v;
            if (n > 0 && long.TryParse(t.Substring(0, n), NumberStyles.Integer, Inv, out v)) return v;
            return 0;
        }

        public static string IntegerToString(long v) { return v.ToString(Inv); }
        public static string DoubleToString(double v, int digits = 8)
        {
            return MqlMath.NormalizeDouble(v, digits).ToString("F" + digits, Inv);
        }

        // MQL5 StringReplace(subject, search, replacement): replaces ALL, returns count.
        public static int StringReplace(ref string subject, string search, string replacement)
        {
            if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(search)) return 0;
            int count = 0, idx = 0;
            var sb = new StringBuilder();
            while (true)
            {
                int p = subject.IndexOf(search, idx, StringComparison.Ordinal);
                if (p < 0) { sb.Append(subject, idx, subject.Length - idx); break; }
                sb.Append(subject, idx, p - idx);
                sb.Append(replacement);
                count++;
                idx = p + search.Length;
            }
            subject = sb.ToString();
            return count;
        }

        // MQL5 StringGetCharacter(string, pos): UTF-16 code or -1... MQL5 returns 0 on error.
        public static ushort StringGetCharacter(string s, int pos)
        {
            if (string.IsNullOrEmpty(s) || pos < 0 || pos >= s.Length) return 0;
            return (ushort)s[pos];
        }

        // MQL5-printf subset used by v501 (census-verified): %d %i %u %s %f %%,
        // flags '-', '+', ' ', '0', width, precision. Invariant culture (MQL5 uses '.').
        public static string StringFormat(string format, params object[] args)
        {
            if (format == null) return "";
            var sb = new StringBuilder(format.Length + 32);
            int ai = 0, i = 0;
            while (i < format.Length)
            {
                char c = format[i];
                if (c != '%') { sb.Append(c); i++; continue; }
                int j = i + 1;
                if (j < format.Length && format[j] == '%') { sb.Append('%'); i += 2; continue; }
                bool left = false, plus = false, space = false, zero = false;
                while (j < format.Length && (format[j] == '-' || format[j] == '+' || format[j] == ' ' || format[j] == '0' || format[j] == '#'))
                {
                    if (format[j] == '-') left = true;
                    else if (format[j] == '+') plus = true;
                    else if (format[j] == ' ') space = true;
                    else if (format[j] == '0') zero = true;
                    j++;
                }
                int width = 0;
                while (j < format.Length && char.IsDigit(format[j])) { width = width * 10 + (format[j] - '0'); j++; }
                int prec = -1;
                if (j < format.Length && format[j] == '.')
                {
                    j++; prec = 0;
                    while (j < format.Length && char.IsDigit(format[j])) { prec = prec * 10 + (format[j] - '0'); j++; }
                }
                // length modifiers (l, ll, h, I64): skip
                if (j < format.Length && (format[j] == 'l' || format[j] == 'h' || format[j] == 'L')) j++;
                if (j < format.Length && format[j] == 'l') j++;
                if (j + 2 < format.Length && format[j] == 'I' && format[j + 1] == '6' && format[j + 2] == '4') j += 3;
                if (j >= format.Length) break;
                char spec = format[j]; j++;
                object a = ai < args.Length ? args[ai++] : null;
                string s;
                switch (spec)
                {
                    case 'd':
                    case 'i':
                    case 'u':
                        {
                            long v = ToLong(a);
                            if (spec == 'u' && v < 0) v = (long)(uint)v;
                            s = v.ToString(Inv);
                            if (v >= 0) { if (plus) s = "+" + s; else if (space) s = " " + s; }
                            s = ApplyWidth(s, width, left, zero && !left);
                            break;
                        }
                    case 's':
                        s = a == null ? "(null)" : Convert.ToString(a, Inv);
                        if (prec >= 0 && s.Length > prec) s = s.Substring(0, prec);
                        s = ApplyWidth(s, width, left, false);
                        break;
                    case 'f':
                    case 'F':
                        {
                            double v = ToDouble(a);
                            int p = prec >= 0 ? prec : 6;
                            s = v.ToString("F" + p, Inv);
                            if (v >= 0 || (v == 0.0 && !IsNegativeZero(v)))
                            { if (plus) s = "+" + s; else if (space) s = " " + s; }
                            s = ApplyWidth(s, width, left, zero && !left);
                            break;
                        }
                    case 'c':
                        s = a == null ? "" : (Convert.ToChar(a).ToString());
                        s = ApplyWidth(s, width, left, false);
                        break;
                    default:
                        // Unknown specifier: emit literally (static-review will flag new ones).
                        s = "%" + spec;
                        break;
                }
                sb.Append(s);
                i = j;
            }
            return sb.ToString();
        }

        private static string ApplyWidth(string s, int width, bool left, bool zeroPad)
        {
            if (s.Length >= width) return s;
            char pad = zeroPad ? '0' : ' ';
            // zero-pad goes after a leading sign, like printf
            if (zeroPad && s.Length > 0 && (s[0] == '+' || s[0] == '-' || s[0] == ' '))
                return s[0] + new string('0', width - s.Length) + s.Substring(1);
            string p = new string(pad, width - s.Length);
            return left ? s + p : p + s;
        }

        private static long ToLong(object a)
        {
            if (a == null) return 0;
            if (a is long) return (long)a;
            if (a is int) return (int)a;
            if (a is uint) return (uint)a;
            if (a is ulong) return unchecked((long)(ulong)a);
            if (a is short) return (short)a;
            if (a is byte) return (byte)a;
            // SR-055: saturating double->long. A bare (long) cast throws
            // OverflowException under cTrader's checked compilation for
            // NaN/+/-Inf/huge operands reaching a %d/%u format; MQL5-style
            // saturation (NaN->0) keeps the formatter total. Identical
            // result for every in-range finite input.
            if (a is double) return SaturateToLong((double)a);
            if (a is bool) return ((bool)a) ? 1 : 0;
            if (a is DateTime) return MqlTime.ToUnix((DateTime)a);
            if (a is Enum) return Convert.ToInt64(a, Inv);
            long v;
            if (long.TryParse(Convert.ToString(a, Inv), NumberStyles.Any, Inv, out v)) return v;
            return 0;
        }

        // SR-055: MQL5-saturating double->long for the %d/%u formatter path.
        private static long SaturateToLong(double v)
        {
            if (double.IsNaN(v)) return 0L;
            if (v >= 9223372036854775807.0) return long.MaxValue;
            if (v <= -9223372036854775808.0) return long.MinValue;
            return (long)v;
        }

        private static double ToDouble(object a)
        {
            if (a == null) return 0.0;
            if (a is double) return (double)a;
            if (a is float) return (float)a;
            if (a is int) return (int)a;
            if (a is long) return (long)a;
            double v;
            if (double.TryParse(Convert.ToString(a, Inv), NumberStyles.Any, Inv, out v)) return v;
            return 0.0;
        }

        private static bool IsNegativeZero(double v)
        {
            return v == 0.0 && 1.0 / v < 0;
        }
    }

    public static class MqlTime
    {
        private static readonly DateTime UnixEpoch =
            new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static long ToUnix(DateTime dt)
        {
            DateTime u = dt.Kind == DateTimeKind.Utc ? dt : dt.ToUniversalTime();
            return (long)(u - UnixEpoch).TotalSeconds;
        }

        public static DateTime FromUnix(long seconds)
        {
            return UnixEpoch.AddSeconds(seconds);
        }

        public static long ToUnixMs(DateTime dt)
        {
            DateTime u = dt.Kind == DateTimeKind.Utc ? dt : dt.ToUniversalTime();
            return (long)(u - UnixEpoch).TotalMilliseconds;
        }

        public static DateTime FromUnixMs(long ms)
        {
            return UnixEpoch.AddMilliseconds(ms);
        }

        // MQL5 TimeToStruct: Sunday=0 .. Saturday=6; DayOfYear is 0-based in MQL5? No:
        // MQL5 day_of_year is 0-based (Jan 1 = 0). .NET DayOfYear is 1-based. Adjust.
        public static MqlDateTimeParts TimeToStruct(DateTime dt)
        {
            MqlDateTimeParts p;
            p.Year = dt.Year; p.Mon = dt.Month; p.Day = dt.Day;
            p.Hour = dt.Hour; p.Min = dt.Minute; p.Sec = dt.Second;
            p.DayOfWeek = (int)dt.DayOfWeek;
            p.DayOfYear = dt.DayOfYear - 1;
            return p;
        }

        // MQL5 TimeToString(dt, TIME_DATE|TIME_MINUTES|TIME_SECONDS).
        public static string TimeToString(DateTime dt, int mode)
        {
            const int TIME_DATE = 1, TIME_MINUTES = 2, TIME_SECONDS = 4;
            string s = "";
            if ((mode & TIME_DATE) != 0) s += dt.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture);
            if ((mode & (TIME_MINUTES | TIME_SECONDS)) != 0)
            {
                if (s.Length > 0) s += " ";
                s += ((mode & TIME_SECONDS) != 0)
                    ? dt.ToString("HH:mm:ss", CultureInfo.InvariantCulture)
                    : dt.ToString("HH:mm", CultureInfo.InvariantCulture);
            }
            return s;
        }

        // MQL5 StructToTime: interpret parts as UTC (EA uses server-time parts; caller converts).
        public static DateTime StructToTime(MqlDateTimeParts p)
        {
            return new DateTime(p.Year, p.Mon, p.Day, p.Hour, p.Min, p.Sec, DateTimeKind.Utc);
        }
    }

    // Volume/lots parity: MQL5 lots (double, e.g. 0.01) <-> cTrader units (long).
    public static class VolumeCompat
    {
        public const double UnitsPerLotFx = 100000.0;

        // Lots -> units for a symbol with arbitrary VolumeInUnitsMin/Step (cTrader units).
        public static long LotsToUnits(Symbol symbol, double lots)
        {
            double units = lots * symbol.QuantityToVolumeInUnits(1.0);
            return (long)Math.Round(units, MidpointRounding.AwayFromZero);
        }

        public static double UnitsToLots(Symbol symbol, long units)
        {
            double perLot = symbol.QuantityToVolumeInUnits(1.0);
            if (perLot <= 0) return 0.0;
            return units / perLot;
        }

        // Normalize a LOTS value to the broker step/min/max (mirrors EA NormalizeLots,
        // but expressed in lots; callers convert to units at the execution boundary).
        public static double NormalizeLots(double lots, double volMin, double volMax, double volStep, bool allowMinOverride)
        {
            double step = volStep;
            if (step <= 0.0) step = volMin > 0.0 ? volMin : 0.01;
            lots = Math.Floor(lots / step + 0.000000001) * step;
            if (lots < volMin)
            {
                if (allowMinOverride) lots = volMin;
                else return 0.0;
            }
            if (volMax > 0.0 && lots > volMax) lots = volMax;
            return MqlMath.NormalizeDouble(lots, 8);
        }
    }

    // Logging parity: MQL5 Print() -> cTrader Print(); identical message text.
    public class MqlLog
    {
        private readonly Robot _robot;
        public MqlLog(Robot robot) { _robot = robot; }
        public void Print(string message) { _robot.Print(message); }
        public void PrintFormat(string format, params object[] args)
        {
            _robot.Print(MqlString.StringFormat(format, args));
        }
    }

    // MQL5 GetMicrosecondCount parity (monotonic).
    public static class MqlPerf
    {
        private static readonly Stopwatch Sw = Stopwatch.StartNew();
        public static ulong GetMicrosecondCount()
        {
            return (ulong)(Sw.ElapsedTicks * 1000000L / Stopwatch.Frequency);
        }
    }
}
