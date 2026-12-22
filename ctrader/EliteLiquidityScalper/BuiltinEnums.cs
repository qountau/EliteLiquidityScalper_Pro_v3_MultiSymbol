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
}
