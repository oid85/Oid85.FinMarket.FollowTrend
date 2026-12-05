using System.Diagnostics;

namespace Oid85.FinMarket.FollowTrend.Core.Models
{
    [DebuggerDisplay("Date: {Date}, Ticker: {Ticker}, PositionType: {PositionType}, Weight: {Weight}, Price: {Price}")]
    public class PositionData
    {
        public DateOnly Date { get; set; } = DateOnly.MinValue;
        public string Ticker { get; set; } = string.Empty;        
        public int Lot { get; set; } = 1;
        public double Weight { get; set; } = 0.0;
        public double Price { get; set; } = 0.0;
        public double Delta { get; set; } = 0.0;
        public string PositionType { get; set; } = string.Empty;
    }
}
