using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.ApiClients;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.Repositories;
using Oid85.FinMarket.FollowTrend.Application.Interfaces.Services;
using Oid85.FinMarket.FollowTrend.Common.Extensions;
using Oid85.FinMarket.FollowTrend.Common.KnownConstants;
using Oid85.FinMarket.FollowTrend.Common.Utils;
using Oid85.FinMarket.FollowTrend.Core.Models;
using Oid85.FinMarket.FollowTrend.Core.Requests;
using Oid85.FinMarket.FollowTrend.Core.Responses;
using static Oid85.FinMarket.FollowTrend.Application.Mapping.ApplicationMapper;
using static Oid85.FinMarket.FollowTrend.Application.Mapping.TerminalMapper;
using static Oid85.FinMarket.FollowTrend.Common.KnownConstants.KnownTickers;

namespace Oid85.FinMarket.FollowTrend.Application.Services
{
    public class MonitorService(
        IDataService dataService,        
        IPortfolioSettingRepository portfolioSettingRepository,
        ITraderFinamApiClient traderFinamApiClient,
        IServiceProvider serviceProvider)
        : IMonitorService
    {
        public async Task<MonitorResponse> MonitorVersionAsync(MonitorRequest request)
        {
            var portfolioSettings = await portfolioSettingRepository.GetAsync(request.FollowTrendVersion);
            
            var tickers = portfolioSettings!.Tickers;
            var candleData = await dataService.GetWeekCandleDataAsync(tickers);
            var ultimateSmootherData = await dataService.GetWeekUltimateSmootherDataAsync(tickers, portfolioSettings.StrategyParams["Period"]);
            var instrumentData = await dataService.GetInstrumentDataAsync(tickers);

            var strategy = serviceProvider.GetRequiredKeyedService<Strategy>($"{request.FollowTrendVersion}");

            strategy.CandleData = candleData;
                        
            var strategyExecuteResultData = tickers.ToDictionary(k => k, v => new StrategyExecuteResult());

            foreach (var ticker in tickers)
            {
                strategy.Ticker = ticker;
                strategy.Init(portfolioSettings.StrategyParams, portfolioSettings.MoneySum);
                strategy.Execute();
                strategyExecuteResultData[ticker] = ToStrategyExecuteResult(strategy);
            }

            var from = DateOnly.FromDateTime(DateTime.Today.AddYears(-3));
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
                StartMoneySum = portfolioSettings.MoneySum,                
                Leverage = portfolioSettings.Leverage
            };

            processor.Reset();

            List<DateValue<double?>> totalSumValues = [];
            List<DateValue<double?>> moneyValues = [];

            foreach (var (date, _) in weeks)
            {
                var positionData = positionListData.ToDictionary(k => k.Key, v => v.Value.FindLast(x => x.Date <= date)!);
                positionData[MON].Weight = positionData.Count - positionData.Values.Where(x => x.Weight > 0.0).Sum(x => x.Weight) - 1;

                processor.SyncPositions(positionData);

                totalSumValues.Add(new () { Date = date, Value = processor.TotalSum });
                moneyValues.Add(new () { Date = date, Value = processor.Money });
            }

            var drawdownValues = GetDrawdownSeries(totalSumValues);

            double totalSumValuesMax = totalSumValues.Max(x => x.Value ?? 0);
            double totalSumValuesLast = totalSumValues.Last().Value ?? 0;
            double maxDrawdown = drawdownValues.Count == 0 ? 0 : drawdownValues.Min(x => x.Value ?? 0);            
            double maxDrawdownPercent = totalSumValues.Count == 0 ? 0.0 : maxDrawdown / totalSumValuesMax * 100.0;
            double currentDrawdownPercent = totalSumValues.Count == 0 ? 0.0 : (totalSumValuesLast - totalSumValuesMax) / totalSumValuesMax * 100.0;
            double yieldWeek = totalSumValues.Count < 2 ? 0.0 : (totalSumValues[^1].Value ?? 0 - totalSumValues[^2].Value ?? 0) / totalSumValues[^2].Value ?? 0 * 100.0;

            var response = new MonitorResponse
            {
                Tickers = tickers,
                Description = ToDescription(request.FollowTrendVersion, portfolioSettings.StrategyParams["Period"], portfolioSettings.Leverage, tickers, portfolioSettings.MoneySum),
                EquitySeries = ToEquitySeries(totalSumValues, moneyValues, drawdownValues),
                PriceSeries = ToPriceSeries(tickers, positionListData, candleData, ultimateSmootherData),
                PositionWeightData = ToPositionWeightData(positionListData),
                CurrentPositions = ToCurrentPositions(positionListData, portfolioSettings.MoneySum, portfolioSettings.Leverage),
                Messages = processor.Messages,
                TotalSumLife = portfolioSettings.MoneySum,
                Yield = GetYearPercentageYield(totalSumValues, [2024, 2025, 2026]),
                Yield2024 = GetYearPercentageYield(totalSumValues, 2024),
                Yield2025 = GetYearPercentageYield(totalSumValues, 2025),
                Yield2026 = GetYearPercentageYield(totalSumValues, 2026),
                YieldYear = GetPercentageYield(totalSumValues, 365),
                YieldQuarter = GetPercentageYield(totalSumValues, 90),
                YieldMonth = GetPercentageYield(totalSumValues, 30),
                YieldWeek = yieldWeek.RoundTo(2),
                MaxDrawdownPercent = maxDrawdownPercent.RoundTo(2),
                CurrentDrawdownPercent = currentDrawdownPercent.RoundTo(2)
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
            string accountName = request.FollowTrendVersion switch
            {
                "ShareWeekUltimateSmoother" => "OLEG_176683RN85G",
                _ => string.Empty
            };

            var portfolioInfoResult = (await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = accountName })).Result;            

            double totalSumLife = Convert.ToDouble(portfolioInfoResult.TotalSum);

            await portfolioSettingRepository.EditMoneySumAsync(request.FollowTrendVersion, totalSumLife);

            var monitorResponse = await MonitorVersionAsync(new MonitorRequest { FollowTrendVersion = request.FollowTrendVersion });

            if (monitorResponse.CurrentPositions.Select(x => x.Ticker).Contains(MON))
                monitorResponse.CurrentPositions.Find(x => x.Ticker == MON)!.Ticker = FMMM;

            return ToTerminalResponse(monitorResponse, portfolioInfoResult);
        }
    }
}
