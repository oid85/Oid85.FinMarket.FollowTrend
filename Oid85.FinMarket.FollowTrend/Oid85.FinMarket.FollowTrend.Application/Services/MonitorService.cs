using System.Timers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.ApiClients;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.Repositories;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.Services;
using Oid85.FinMarket.FollowTrend.Application.Mapping;
using Oid85.FinMarket.FollowTrend.Common.KnownConstants;
using Oid85.FinMarket.FollowTrend.Common.Utils;
using Oid85.FinMarket.FollowTrend.Core.Models;
using Oid85.FinMarket.FollowTrend.Core.Requests;
using Oid85.FinMarket.FollowTrend.Core.Responses;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Oid85.FinMarket.FollowTrend.Application.Mapping.ApplicationMapper;
using static Oid85.FinMarket.FollowTrend.Application.Mapping.TerminalMapper;
using static Oid85.FinMarket.FollowTrend.Common.KnownConstants.KnownTickers;

namespace Oid85.FinMarket.FollowTrend.Application.Services
{
    public class MonitorService(
        IDataService dataService,
        IParameterRepository parameterRepository,
        IPortfolioSettingRepository portfolioSettingRepository,
        ITraderFinamApiClient traderFinamApiClient,
        IServiceProvider serviceProvider)
        : IMonitorService
    {
        public async Task<MonitorResponse> MonitorVersionAsync(MonitorRequest request)
        {
            request.FollowTrendVersion = "FutureWeekUltimateSmoother";

            var portfolioSettings = await portfolioSettingRepository.GetAsync(request.FollowTrendVersion);
            var tickers = portfolioSettings!.Tickers;
            var candleData = await dataService.GetWeekCandleDataAsync(tickers);
            var instrumentData = await dataService.GetInstrumentDataAsync(tickers);

            var strategy = serviceProvider.GetRequiredKeyedService<Strategy>($"{request.FollowTrendVersion}");

            strategy.CandleData = candleData;
            var parameterSet = new Dictionary<string, int> { { "Period", 10 } };

            var strategyExecuteResultData = tickers.ToDictionary(k => k, v => new StrategyExecuteResult());

            foreach (var ticker in tickers)
            {
                strategy.Ticker = ticker;
                strategy.Init(parameterSet, portfolioSettings!.MoneySum);
                strategy.Execute();

                strategyExecuteResultData[ticker] = ToStrategyExecuteResult(strategy);
            }

            var from = DateOnly.FromDateTime(DateTime.Today.AddYears(-5));
            var to = DateOnly.FromDateTime(DateTime.Today);
            var weeks = DateUtils.GetWeeks(from, to);            
            
            tickers.Add(MON);
            
            var positionListData = tickers.ToDictionary(k => k, v => new List<PositionData>());

            foreach (var ticker in tickers.Where(x => x != MON))
            {
                foreach (var (date, _) in weeks)
                {                    
                    var signal = strategyExecuteResultData[ticker].Signals.FindLast(x => x.Date <= date);

                    positionListData[ticker].Add(
                        new PositionData
                        {
                            Ticker = ticker,
                            Date = date,
                            Lot = signal is null ? 0 : instrumentData[ticker].Lot ?? 1,
                            Weight = signal is null ? 0.0 : string.IsNullOrEmpty(signal.Value.PositionType) ? 0.0 : 1.0,
                            Price = signal is null ? 0.0 : string.IsNullOrEmpty(signal.Value.PositionType) ? 0.0 : signal.Value.Price,
                            PositionType = signal is null ? string.Empty : signal.Value.PositionType
                        });
                }
            }

            foreach (var (date, _) in weeks)
            {
                positionListData[MON].Add(
                    new PositionData
                    {
                        Ticker = MON,
                        Date = date,
                        Lot = 1,
                        Weight = 0.0,
                        Price = candleData[MON].FindLast(x => x.Date <= date)?.Close ?? 0.0,
                        PositionType = KnownPositionTypes.Long
                    });
            }

            var processor = new PositionProcessor
            {
                CandleData = candleData,
                InstrumentData = instrumentData,
                Tickers = tickers,
                StartMoneySum = portfolioSettings!.MoneySum,                
                Leverage = 3.0
            };

            processor.Reset();

            List<DateValue<double?>> totalSumValues = [];
            List<DateValue<double?>> moneyValues = [];

            foreach (var (date, _) in weeks)
            {
                var positionData = positionListData.ToDictionary(k => k.Key, v => v.Value.FindLast(x => x.Date <= date)!);
                positionData[MON].Weight = positionData.Count - positionData.Values.Where(x => x.Weight > 0.0).Sum(x => x.Weight) - 1;

                processor.CurrentDate = date;
                processor.SyncPositions(positionData);

                totalSumValues.Add(new () { Date = date, Value = processor.TotalSum });
                moneyValues.Add(new () { Date = date, Value = processor.Money });
            }

            var response = new MonitorResponse
            {
                Tickers = tickers,
                Description = ToDescription(request.FollowTrendVersion, parameterSet["Period"]),
                EquitySeries = ToEquitySeries(totalSumValues, moneyValues),
                ShortEquitySeries = ToShortEquitySeries(totalSumValues, moneyValues),
                PositionWeightData = ToPositionWeightData(positionListData),
                TotalSumLife = portfolioSettings!.MoneySum
            };

            return response;
        }

        public async Task<EditPortfolioTotalSumResponse> EditPortfolioTotalSumAsync(EditPortfolioTotalSumRequest request)
        {            
            await portfolioSettingRepository.EditMoneySumAsync(request.PortfolioName, request.TotalSum);
            return new();
        }

        public async Task<TerminalResponse> TerminalAsync(TerminalRequest request)
        {
            var portfolioInfoResult = (await traderFinamApiClient.GetPortfolioInfoAsync(new())).Result;
            var outboxTaskListResult = (await traderFinamApiClient.GetOutboxTaskListAsync(new())).Result;

            double totalSumLife = Convert.ToDouble(portfolioInfoResult.TotalSum);

            await portfolioSettingRepository.EditMoneySumAsync(request.FollowTrendVersion, totalSumLife);

            var monitorResponse = await MonitorVersionAsync(new MonitorRequest { FollowTrendVersion = request.FollowTrendVersion });

            if (monitorResponse.CurrentPositions.Select(x => x.Ticker).Contains(MON))
                monitorResponse.CurrentPositions.Find(x => x.Ticker == MON)!.Ticker = FMMM;

            return ToTerminalResponse(monitorResponse, portfolioInfoResult, outboxTaskListResult);
        }
    }
}
