using System.Diagnostics;

namespace Oid85.FinMarket.FollowTrend.Core.Models
{
    [DebuggerDisplay("PositionType: {PositionType}, EntryPrice: {EntryPrice}, Price: {Price}, Profit: {Profit}, Size: {Size}, Cost: {Cost}")]
    public class Balance
    {
        public string PositionType { get; set; } = string.Empty;
        public double? EntryPrice { get; set; } = null;
        public double Profit { get; set; } = 0.0;
        public double Price { get; set; } = 0.0;
        public double Size { get; set; } = 0.0;
        public double Cost => Price * Size;
    }
}
