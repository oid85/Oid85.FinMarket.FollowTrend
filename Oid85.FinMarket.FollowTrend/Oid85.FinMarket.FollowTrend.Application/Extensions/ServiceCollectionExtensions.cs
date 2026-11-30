using Microsoft.Extensions.DependencyInjection;
using Oid85.FinMarket.FollowTrend.Application.Factories;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.Factories;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.Services;
using Oid85.FinMarket.FollowTrend.Application.Services;
using Oid85.FinMarket.FollowTrend.Application.Strategies;
using Oid85.FinMarket.FollowTrend.Core.Models;

namespace Oid85.FinMarket.FollowTrend.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static void ConfigureApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IDataService, DataService>();
        services.AddScoped<IMonitorService, MonitorService>();
        services.AddScoped<IBacktestService, BacktestService>();

        services.AddScoped<IIndicatorFactory, IndicatorFactory>();

        services.AddKeyedTransient<Strategy, FutureWeekUltimateSmoother>(nameof(FutureWeekUltimateSmoother));
        services.AddKeyedTransient<Strategy, ShareWeekUltimateSmoother>(nameof(ShareWeekUltimateSmoother));
        services.AddKeyedTransient<Strategy, EtfWeekUltimateSmoother>(nameof(EtfWeekUltimateSmoother));
        services.AddKeyedTransient<Strategy, WeekUltimateSmoother>(nameof(WeekUltimateSmoother));
    }
}