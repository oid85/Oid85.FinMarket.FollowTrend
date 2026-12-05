using System.Text.Json;
using Oid85.FinMarket.FollowTrend.Common.Extensions;
using Oid85.FinMarket.FollowTrend.Common.KnownConstants;
using Oid85.FinMarket.FollowTrend.Common.Utils;
using Oid85.FinMarket.FollowTrend.Core.Models;
using Oid85.FinMarket.FollowTrend.Core.Responses;

namespace Oid85.FinMarket.FollowTrend.Application.Mapping;

public static class ApplicationMapper
{
    public static List<DiagramSeries> ToEquitySeries(
        List<DateValue<double?>> totalSumValues,
        List<DateValue<double?>> moneyValues,
        List<DateValue<double?>> drawdownValues) =>
        [
            new DiagramSeries { Name = "Капитал", Color = KnownColors.Green, ColorFill = KnownColors.Green, Data = totalSumValues },
            new DiagramSeries { Name = "Фонд ликвидности", Color = KnownColors.LightBlue, ColorFill = KnownColors.LightBlue, Data = moneyValues },
            new DiagramSeries { Name = "Просадка", Color = KnownColors.Red, ColorFill = KnownColors.Red, Data = drawdownValues }
        ];

    public static List<string> ToDescription(
        string strategyName,
        int period,
        double leverage,
        List<string> tickers,
        double moneySum)
    {
        double unitSize = moneySum / tickers.Count(x => x != KnownTickers.MON);
        double leverageUnitSize = unitSize * leverage;

        return [
            $"{strategyName}",
            $"Период: {period} недель",
            $"Плечо: {leverage}",
            $"Размер юнита: {unitSize:N2} руб.",
            $"Размер юнита с учетом плеча: {leverageUnitSize:N2} руб."
        ];
    }

    public static List<PositionWeightData> ToPositionWeightData(Dictionary<string, List<PositionData>> positionDataList) =>
        [.. positionDataList            
            .Select(positionDataListItem =>
            new PositionWeightData
            {
                Ticker = positionDataListItem.Key,
                PositionWeightItems = [.. positionDataListItem.Value                    
                    .Where(x => 
                        x.Date >= DateOnly.FromDateTime(DateTime.Today.AddYears(-3)) && 
                        x.Date <= DateOnly.FromDateTime(DateTime.Today))
                    .Select(positionData =>
                    new PositionWeightItem
                    {
                        Date = positionData.Date.ToLongDateString(),
                        Weight = Convert.ToInt32(positionData.Weight),
                        Delta = positionData.Delta.RoundTo(2),
                        ColorFill = positionDataListItem.Key == "MON" ? KnownColors.GreenScale4 : ToColorFill(positionData.Delta)
                    })]
            })];

    public static string ToColorFill(double delta)
    {
        double d = 0.75;

        double Limit1 = 0.0;
        double Limit2 = d;
        double Limit3 = d * 2.0;
        double Limit4 = d * 3.0;
        double Limit5 = d * 4.0;

        if (delta > 0.0)
        {
            if (delta > Limit5) return KnownColors.GreenScale5;
            if (delta > Limit4) return KnownColors.GreenScale4;
            if (delta > Limit3) return KnownColors.GreenScale3;
            if (delta > Limit2) return KnownColors.GreenScale2;
            if (delta > Limit1) return KnownColors.GreenScale1;
        }

        if (delta < 0.0)
        {
            if (Math.Abs(delta) > Limit5) return KnownColors.RedScale5;
            if (Math.Abs(delta) > Limit4) return KnownColors.RedScale4;
            if (Math.Abs(delta) > Limit3) return KnownColors.RedScale3;
            if (Math.Abs(delta) > Limit2) return KnownColors.RedScale2;
            if (Math.Abs(delta) > Limit1) return KnownColors.RedScale1;
        }

        return KnownColors.White;
    }

    public static PositionData ToPositionData(DateOnly date, SignalData? signalData, Instrument instrument) => 
        new ()
        {
            Date = date,
            Ticker = instrument.Ticker,
            Lot = signalData is null ? 0 : instrument.Lot ?? 1,
            Weight = signalData is null ? 0.0 : string.IsNullOrEmpty(signalData.PositionType) ? 0.0 : 1.0,
            Price = signalData is null ? 0.0 : signalData.Price,
            Delta = signalData is null ? 0.0 : signalData.Delta,
            PositionType = signalData is null ? string.Empty : signalData.PositionType
        };

    public static List<CurrentPosition> ToCurrentPositions(Dictionary<string, List<PositionData>> positionListData, double totalSum, double leverage)
    {
        var positionWeightDataLast = positionListData.ToDictionary(k => k.Key, v => v.Value[^1]);

        List<CurrentPosition> positions = [];

        int number = 0;

        foreach (var (ticker, _) in positionWeightDataLast.Where(x => x.Value.Weight > 0))
        {
            number++;

            var price = positionWeightDataLast[ticker].Price;
            var weight = positionWeightDataLast[ticker].Weight;
            var lot = positionWeightDataLast[ticker].Lot;
            var cost = totalSum * positionWeightDataLast[ticker].Weight / (positionWeightDataLast.Count - 1);
            var size = Convert.ToInt32(Math.Truncate(cost / price / lot) * lot);

            if (ticker != KnownTickers.MON)
            {
                cost *= leverage;
                size = Convert.ToInt32(Math.Truncate(Convert.ToDouble(size) * leverage));
            }

            var position = new CurrentPosition
            {
                Number = number,
                Ticker = ticker,
                Weight = weight,
                Lot = lot,
                Size = size,
                Cost = cost.RoundTo(2)
            };

            positions.Add(position);
        }

        return positions;
    }

    public static double GetYearPercentageYield(List<DateValue<double?>> totalSumValues, List<int> years)
    {
        var dataValues = totalSumValues.Where(x => years.Contains(x.Date.Year)).OrderBy(x => x.Date).ToList();

        if (dataValues is null or []) return 0.0;

        double firstValue = dataValues.First().Value ?? 0.0;
        double lastValue = dataValues.Last().Value ?? 0.0;

        if (firstValue == 0.0) return 0.0;

        var countYears = (dataValues.Last().Date.ToDateTime(TimeOnly.MinValue) - dataValues.First().Date.ToDateTime(TimeOnly.MinValue)).TotalDays / 365.0;

        return ((lastValue - firstValue) / firstValue * 100.0 / countYears).RoundTo(2);
    }

    public static double GetYearPercentageYield(List<DateValue<double?>> totalSumValues, int year)
    {
        var dataValues = totalSumValues.Where(x => x.Date.Year == year).ToList();

        if (dataValues is null or []) return 0.0;

        double firstValue = dataValues.First().Value ?? 0.0;
        double lastValue = dataValues.Last().Value ?? 0.0;

        if (firstValue == 0.0) return 0.0;

        return ((lastValue - firstValue) / firstValue * 100.0).RoundTo(2);
    }

    public static double GetPercentageYield(List<DateValue<double?>> totalSumValues, int days)
    {
        var from = DateOnly.FromDateTime(DateTime.Today).AddDays(-1 * days);
        var to = DateOnly.FromDateTime(DateTime.Today);

        var dataValues = totalSumValues.Where(x => x.Date >= from && x.Date <= to).ToList();

        if (dataValues is null or []) return 0.0;

        double firstValue = dataValues.First().Value ?? 0.0;
        double lastValue = dataValues.Last().Value ?? 0.0;

        if (firstValue == 0.0) return 0.0;

        return ((lastValue - firstValue) / firstValue * 100.0).RoundTo(2);
    }

    public static List<DateValue<double?>> GetDrawdownSeries(List<DateValue<double?>> totalSumValues, bool inPercent = false)
    {
        List<DateValue<double?>> drawdownValues = [];

        for (int i = 0; i < totalSumValues.Count; i++)
        {
            if (i == 0)
                drawdownValues.Add(
                    new DateValue<double?>
                    {
                        Date = totalSumValues[i].Date,
                        Value = 0.0
                    });

            else
            {
                var maxEquity = totalSumValues.Take(i).Max(x => x.Value);

                var dateValue = new DateValue<double?>
                {
                    Date = totalSumValues[i].Date,
                    Value = 0.0
                };

                if (totalSumValues[i].Value <= maxEquity)
                    dateValue.Value = inPercent
                        ? ((totalSumValues[i].Value - maxEquity) / maxEquity * 100.0).RoundTo(2)
                        : (totalSumValues[i].Value - maxEquity).RoundTo(2);

                drawdownValues.Add(dateValue);
            }
        }

        return drawdownValues;
    }

    public static List<List<DiagramSeries>> ToPriceSeries(
        List<string> portfolioTickers,
        Dictionary<string, List<PositionData>> positionListData,
        Dictionary<string, List<Candle>> candleData,
        Dictionary<string, List<DateValue<double>>> ultimateSmootherData)
    {
        var currentPositionTickers = positionListData.Where(x => x.Value[^1].Weight > 0).ToDictionary().Keys.ToList();

        var result = new List<List<DiagramSeries>>();        

        List<string> tickers = [
                .. portfolioTickers.Where(x => x != KnownTickers.MON).Where(x => currentPositionTickers.Contains(x)).OrderBy(x => x),
                .. portfolioTickers.Where(x => x != KnownTickers.MON).Where(x => !currentPositionTickers.Contains(x)).OrderBy(x => x)
            ];

        var from = DateOnly.FromDateTime(DateTime.Today).AddMonths(-6);
        var to = DateOnly.FromDateTime(DateTime.Today);

        foreach (var ticker in tickers)
        {
            var candles = candleData[ticker].Where(x => x.Date >= from && x.Date <= to).ToList();
            var ultimateSmootherValues = ultimateSmootherData[ticker].Where(x => x.Date >= from && x.Date <= to).ToList();

            var priceSeries = new DiagramSeries
            {
                Name = $"{ticker} Price",
                Color = KnownColors.Blue,
                ColorFill = KnownColors.LightBlue,
                Data = [.. candles.Select(x => new DateValue<double?> { Date = x.Date, Value = x.Close.RoundTo(4) })]
            };

            var ultimateSmootherSeries = new DiagramSeries
            {
                Name = $"{ticker}",
                Color = KnownColors.DarkGreen,
                ColorFill = KnownColors.DarkGreen,
                Data = [.. ultimateSmootherValues.Select(x => new DateValue<double?> { Date = x.Date, Value = x.Value.RoundTo(4) })]
            };

            result.Add([priceSeries, ultimateSmootherSeries]);
        }

        return result;
    }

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
}