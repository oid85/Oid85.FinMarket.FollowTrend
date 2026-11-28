using Oid85.FinMarket.FollowTrend.Core.Models;

namespace Oid85.FinMarket.FollowTrend.Application.Interfaces.Factories;

public interface IIndicatorFactory
{
    List<double> UltimateSmoother(List<double> values, int period);
}