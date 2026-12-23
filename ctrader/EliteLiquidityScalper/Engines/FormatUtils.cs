// D3b — FORMAT UTILS (shared log/price formatting).
// Ports: Dtm (MQL5:5463), PriceToStr (MQL5:5468).
//
// cTrader mappings: TimeToString via MqlTime (D1); TIME_* mode flags live in
// BuiltinEnums.cs (MQL5 built-in defines, SR-029).

using System;
using System.Collections.Generic;
using cAlgo.API;

namespace EliteLiquidityScalper
{
    public partial class EliteLiquidityScalperProV3 : Robot
    {
        // MQL5:5463.
        private string Dtm(DateTime t)
        {
            return MqlTime.TimeToString(t, MqlTimeFmt.TIME_DATE | MqlTimeFmt.TIME_MINUTES | MqlTimeFmt.TIME_SECONDS);
        }

        // MQL5:5468.
        private string PriceToStr(SymCtx S, double p)
        {
            return MqlString.DoubleToString(p, S.digits);
        }
    }
}
