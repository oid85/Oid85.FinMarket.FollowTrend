namespace Oid85.FinMarket.FollowTrend.Core.Models;

public class DiagramPoint
{
    public int Index { get; set; }
    public DateOnly Date { get; set; }
    public double? Price { get; set; } = null;
}