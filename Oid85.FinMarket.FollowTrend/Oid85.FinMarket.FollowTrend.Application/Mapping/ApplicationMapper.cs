using System.Text.Json;
using Oid85.FinMarket.FollowTrend.Common.KnownConstants;
using Oid85.FinMarket.FollowTrend.Common.Utils;
using Oid85.FinMarket.FollowTrend.Core.Models;
using Oid85.FinMarket.FollowTrend.Core.Responses;
using Skender.Stock.Indicators;

namespace Oid85.FinMarket.FollowTrend.Application.Mapping;

public static class ApplicationMapper
{
    public static List<DiagramSeries> ToEquitySeries(
        List<DateValue<double?>> totalSumValues,
        List<DateValue<double?>> moneyValues) =>
        [
            new DiagramSeries { Name = "Капитал", Color = KnownColors.Green, ColorFill = KnownColors.Green, Data = totalSumValues },
            new DiagramSeries { Name = "Фонд ликвидности", Color = KnownColors.LightBlue, ColorFill = KnownColors.LightBlue, Data = moneyValues }
        ];

    public static List<DiagramSeries> ToShortEquitySeries(
        List<DateValue<double?>> totalSumValues,
        List<DateValue<double?>> moneyValues) =>
        [
            new DiagramSeries { Name = "Капитал", Color = KnownColors.Green, ColorFill = KnownColors.Green, Data = [.. totalSumValues.Where(x => x.Date >= DateOnly.FromDateTime(DateTime.Today.AddMonths(-3)) && x.Date <= DateOnly.FromDateTime(DateTime.Today))] },
            new DiagramSeries { Name = "Фонд ликвидности", Color = KnownColors.LightBlue, ColorFill = KnownColors.LightBlue, Data = [.. moneyValues.Where(x => x.Date >= DateOnly.FromDateTime(DateTime.Today.AddMonths(-3)) && x.Date <= DateOnly.FromDateTime(DateTime.Today))] }
        ];

    public static List<string> ToDescription(
        string strategyName,
        int period) =>
        [
            $"{strategyName}",
            $"Период: {period} недель"
        ];

    public static List<PositionWeightData> ToPositionWeightData(Dictionary<string, List<PositionData>> positionWeightData) =>
        [.. positionWeightData            
            .Select(x =>
            new PositionWeightData
            {
                Ticker = x.Key,
                PositionWeightItems = [.. x.Value
                    //.TakeLast(14)
                    .Where(x => x.Date >= DateOnly.FromDateTime(DateTime.Today.AddYears(-3)) && x.Date <= DateOnly.FromDateTime(DateTime.Today))
                    .Select(xx =>
                    new PositionWeightItem
                    {
                        Date = xx.Date.ToLongDateString(),
                        Weight = Convert.ToInt32(xx.Weight),
                        ColorFill = xx.Weight switch
                        {
                            > 0.0 => KnownColors.Green,
                            < 0.0 => KnownColors.Red,
                            0.0 => KnownColors.White,
                            _ => KnownColors.White
                        }
                    })]
            })];

    public static List<CurrentPosition> ToCurrentPositions(Dictionary<string, List<PositionData>> positionWeightData) => [];

    public static StrategyExecuteResult ToStrategyExecuteResult(Strategy strategy)
    {
        var json = JsonSerializer.Serialize(strategy.Parameters);

        var result = new StrategyExecuteResult
        {
            StartDate = strategy.StartDate,
            EndDate = strategy.EndDate,
            Ticker = strategy.Ticker,
            StrategyDescription = strategy.StrategyDescription,
            PortfolioName = strategy.PortfolioName,
            ProcessName = strategy.ProcessName,
            StrategyName = strategy.StrategyName,
            StrategyParams = json,
            StrategyParamsHash = StringUtils.GetMd5(json),
            NumberPositions = strategy.NumberPositions,
            CurrentPosition = strategy.CurrentPosition,
            LastActivePosition = strategy.LastActivePosition,
            LastPosition = strategy.LastPosition,
            CurrentPositionCost = strategy.CurrentPositionCost,
            ProfitFactor = strategy.ProfitFactor,
            RecoveryFactor = strategy.RecoveryFactor,
            TotalNetProfit = strategy.TotalNetProfit,
            AverageNetProfit = strategy.AverageNetProfit,
            AverageNetProfitPercent = strategy.AverageNetProfitPercent,
            Drawdown = strategy.Drawdown,
            MaxDrawdown = strategy.MaxDrawdown,
            MaxDrawdownPercent = strategy.MaxDrawdownPercent,
            WinningPositions = strategy.WinningPositions,
            WinningTradesPercent = strategy.WinningTradesPercent,
            StartMoney = strategy.StartMoney,
            EndMoney = strategy.EndMoney,
            TotalReturn = strategy.TotalReturn,
            AnnualYieldReturn = strategy.AnnualYieldReturn,
            Positions = new Dictionary<DateOnly, Position>(strategy.Positions),
            EqiutyCurve = new Dictionary<DateOnly, double>(strategy.EqiutyCurve),
            DrawdownCurve = new Dictionary<DateOnly, double>(strategy.DrawdownCurve),
            DiagramPoints = [.. strategy.DiagramPoints],
            Signals = [.. strategy.Signals]
        };

        return result;
    }

    public static Quote Map(Candle model) =>
        new()
        {
            Open = Convert.ToDecimal(model.Open),
            Close = Convert.ToDecimal(model.Close),
            High = Convert.ToDecimal(model.High),
            Low = Convert.ToDecimal(model.Low),
            Date = model.Date.ToDateTime(TimeOnly.MinValue)
        };
}