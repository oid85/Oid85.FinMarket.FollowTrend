using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.Repositories;
using Oid85.FinMarket.FollowTrend.Core.Configuration;
using Oid85.FinMarket.FollowTrend.Core.Models;
using Oid85.FinMarket.FollowTrend.Infrastructure.Database.Entities;

namespace Oid85.FinMarket.FollowTrend.Infrastructure.Database.Repositories
{
    public class StrategyExecuteResultRepository(
        IOptions<FollowTrendSettings> options,
        IDbContextFactory<FollowTrendContext> contextFactory) 
        : IStrategyExecuteResultRepository
    {
        public async Task AddAsync(List<StrategyExecuteResult> strategyExecuteResults)
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            if (strategyExecuteResults is []) return;

            var entities = strategyExecuteResults.Select(Map);

            await context.StrategyExecuteResultEntities.AddRangeAsync(entities);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync()
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            await context.StrategyExecuteResultEntities
                .ExecuteDeleteAsync();

            await context.SaveChangesAsync();
        }

        public async Task<List<StrategyExecuteResult>> GetAsync()
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            var queryableEntities = context.StrategyExecuteResultEntities.AsQueryable();            

            var entities = await queryableEntities.AsNoTracking().ToListAsync();

            var models = entities.Select(Map).ToList();

            return models;
        }

        public async Task<List<StrategyExecuteResult>> GetFilteredAsync()
        {
            var followTrendSettings = options.Value;

            await using var context = await contextFactory.CreateDbContextAsync();

            var queryableEntities = context.StrategyExecuteResultEntities.AsQueryable();

            queryableEntities = queryableEntities.Where(x => x.RecoveryFactor >= followTrendSettings.StrategyExecuteResultFilter.MinRecoveryFactor);
            queryableEntities = queryableEntities.Where(x => x.AnnualYieldReturn >= followTrendSettings.StrategyExecuteResultFilter.MinAnnualYieldReturn);
            queryableEntities = queryableEntities.Where(x => Math.Abs(x.MaxDrawdownPercent) <= followTrendSettings.StrategyExecuteResultFilter.MaxDrawdownPercent);

            var entities = await queryableEntities.AsNoTracking().ToListAsync();

            var models = entities.Select(Map).ToList();

            return models;
        }

        private static StrategyExecuteResult Map(StrategyExecuteResultEntity entity) => 
            new()
            {

            };

        private static StrategyExecuteResultEntity Map(StrategyExecuteResult model) =>
            new()
            {

            };
    }
}
