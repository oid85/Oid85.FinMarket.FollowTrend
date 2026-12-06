using System.Diagnostics;

namespace Oid85.FinMarket.FollowTrend.Core.Models
{
    [DebuggerDisplay("Name: {Name}, Delta: {Delta}")]
    public class DiagramSeries
    {
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string ColorFill { get; set; } = string.Empty;
        public double Delta { get; set; }
        public List<DateValue<double?>> Data { get; set; } = [];
    }
}
