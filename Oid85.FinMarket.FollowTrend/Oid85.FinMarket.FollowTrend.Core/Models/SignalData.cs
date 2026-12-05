using System.Diagnostics;

namespace Oid85.FinMarket.FollowTrend.Core.Models
{
    [DebuggerDisplay("Date: {Date}, Ticker: {Ticker}, Delta: {Delta}, Price: {Price}, PositionType: {PositionType}")]
    public class SignalData
    {
        public DateOnly Date { get; set; } = DateOnly.MinValue;
        public string Ticker { get; set; } = string.Empty;                
        public double Delta { get; set; } = 0.0;
        public double Price { get; set; } = 0.0;
        public string PositionType { get; set; } = string.Empty;
    }
}
