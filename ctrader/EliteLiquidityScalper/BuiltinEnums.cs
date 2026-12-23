// MQL5 BUILT-IN enums referenced by the EA, ported 1:1 (member names + values).
// The EA's own 47 enums live in Enums.Generated.cs; MQL5 built-ins used by
// inputs/code are defined here so the port compiles without MT5 headers.
// Standing rule: every MQL5 built-in enum member used anywhere in the port
// must resolve here (checked by tools/check_port.py).

namespace EliteLiquidityScalper
{
    // MQL5 ENUM_BASE_CORNER (chart corner for objects/panel placement).
    public enum ENUM_BASE_CORNER
    {
        CORNER_LEFT_LOWER = 0,
        CORNER_LEFT_UPPER = 1,
        CORNER_RIGHT_LOWER = 2,
        CORNER_RIGHT_UPPER = 3
    }

    // MQL5 ENUM_TIMEFRAMES (chart/time-series periods). D3b: TfCloses switch.
    public enum ENUM_TIMEFRAMES
    {
        PERIOD_CURRENT = 0,
        PERIOD_M1 = 1,
        PERIOD_M2 = 2,
        PERIOD_M3 = 3,
        PERIOD_M4 = 4,
        PERIOD_M5 = 5,
        PERIOD_M6 = 6,
        PERIOD_M10 = 10,
        PERIOD_M12 = 12,
        PERIOD_M15 = 15,
        PERIOD_M20 = 20,
        PERIOD_M30 = 30,
        PERIOD_H1 = 16385,
        PERIOD_H2 = 16386,
        PERIOD_H3 = 16387,
        PERIOD_H4 = 16388,
        PERIOD_H6 = 16390,
        PERIOD_H8 = 16392,
        PERIOD_H12 = 16396,
        PERIOD_D1 = 16408,
        PERIOD_W1 = 32769,
        PERIOD_MN1 = 49153
    }

    // MQL5 TimeToString mode flags (int constants in MQL5). D3b: Dtm.
    public static class MqlTimeFmt
    {
        public const int TIME_DATE = 1;
        public const int TIME_MINUTES = 2;
        public const int TIME_SECONDS = 4;
    }
}
