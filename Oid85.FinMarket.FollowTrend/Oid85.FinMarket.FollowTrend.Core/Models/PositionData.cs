using System.Diagnostics;
using Oid85.FinMarket.FollowTrend.Common.Extensions;
using Oid85.FinMarket.FollowTrend.Common.KnownConstants;

namespace Oid85.FinMarket.FollowTrend.Core.Models
{
    [DebuggerDisplay("Ticker: {Ticker}, Type: {Type}, Weight: {Weight}")]
    public class PositionData
    {
        public string Ticker { get; set; } = string.Empty;
        
        public Candle Candle { get; set; } = new Candle();
        
        public int Lot { get; set; } = 1;
        
        public double Weight { get; set; } = 0.0;
        
        public double EntryPrice { get; set; } = 0.0;
        
        public double StopPrice { get; set; } = 0.0;
        
        public double ProfitPercent => PositionType switch
        {
            KnownPositionTypes.Long => Candle.Close == 0.0 || EntryPrice == 0.0 ? 0.0 : ((Candle.Close - EntryPrice) / Candle.Close * 100.0).RoundTo(2),
            KnownPositionTypes.Short => Candle.Close == 0.0 || EntryPrice == 0.0 ? 0.0 : ((EntryPrice - Candle.Close) / Candle.Close * 100.0).RoundTo(2),
            _ => 0.0
        };
            
        public string PositionType { get; set; } = string.Empty;
    }
}
