using Oid85.FinMarket.FollowTrend.Application.Models;
using Oid85.FinMarket.FollowTrend.Common.KnownConstants;
using Oid85.FinMarket.FollowTrend.Core.Models;
using static Oid85.FinMarket.FollowTrend.Common.KnownConstants.KnownTickers;

namespace Oid85.FinMarket.FollowTrend.Application.Strategies
{
    public class FutureWeekUltimateSmootherLongShortStrategy : Strategy
    {
        public override List<string> GetDescription()
        {
            return [
                "FutureWeekUltimateSmootherLongShortStrategy",
                $"Период: {Period} недель",
                $"Плечо: {Leverage}"
            ];
        }

        public override void InitParameters()
        {
            Timeframe = KnownTimeframes.Week;
            Period = 10;
            Leverage = 3.0;
        }

        public override void SetSignalTickers()
        {
            LongSignalTickers = [.. GetLongSignalTickers(CurrentDate.AddDays(-7)), MON];
            ShortSignalTickers = [.. GetShortSignalTickers(CurrentDate.AddDays(-7)), MON];
        }

        public override void Execute()
        {
            foreach (var week in Weeks)
            {
                CurrentDate = week.StartDate;
                TradingProcessor.CurrentDate = week.StartDate;

                UpdateWeekPrices();
                UpdateWeekCandles();

                ClearMessages();
                SetSignalTickers();             
                SetWeights();
                SyncPositions();

                UpdateEquity();
                UpdateMoney();
            }
        }

        public List<string> GetLongSignalTickers(DateOnly date)
        {            
            if (WeekUltimateSmootherData is null) return [];

            DateOnly from = date.AddMonths(-2);
            DateOnly to = date;

            var tickers = WeekUltimateSmootherData
                .Where(x => x.Key != MON)
                .ToDictionary(
                    k => k.Key,
                    v => GetLongSignal([.. v.Value.Where(x => x.Date >= from && x.Date <= to)]))
                .Where(x => x.Value == true)
                .Select(x => x.Key)
                .ToList();

            return tickers ?? [];
        }

        public List<string> GetShortSignalTickers(DateOnly date)
        {
            if (WeekUltimateSmootherData is null) return [];

            DateOnly from = date.AddMonths(-2);
            DateOnly to = date;

            var tickers = WeekUltimateSmootherData
                .Where(x => x.Key != MON)
                .ToDictionary(
                    k => k.Key,
                    v => GetShortSignal([.. v.Value.Where(x => x.Date >= from && x.Date <= to)]))
                .Where(x => x.Value == true)
                .Select(x => x.Key)
                .ToList();

            return tickers ?? [];
        }

        public static bool GetLongSignal(List<DateValue<double>> values) => 
            values.Count >= 5 &&
            values[^2].Value < values[^1].Value &&
            values[^3].Value < values[^2].Value;

        public static bool GetShortSignal(List<DateValue<double>> values) =>
            values.Count >= 5 &&
            values[^2].Value > values[^1].Value &&
            values[^3].Value > values[^2].Value;
    }
}
