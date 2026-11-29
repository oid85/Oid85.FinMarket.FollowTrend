using Oid85.FinMarket.FollowTrend.Common.KnownConstants;
using static Oid85.FinMarket.FollowTrend.Common.KnownConstants.KnownTickers;

namespace Oid85.FinMarket.FollowTrend.Core.Models
{
    public class PositionProcessor
    {
        public double Leverage { get; set; } = 1.0;
        
        public double StartMoneySum { get; set; } = 0.0;

        public Dictionary<string, Balance> BalanceData { get; set; } = [];

        public Dictionary<string, List<Candle>> CandleData { get; set; } = [];

        public Dictionary<string, Instrument> InstrumentData { get; set; } = [];

        public List<string> Tickers { get; set; } = [];

        public double TotalSum => BalanceData.Sum(x => x.Value.Cost);

        public double Money => BalanceData.Where(x => x.Key is RUB or MON).Sum(x => x.Value.Cost);

        public List<StrategyMessage> Messages { get; set; } = [];

        public void Reset()
        {
            BalanceData = Tickers.ToDictionary(k => k, v => new Balance());
            BalanceData.TryAdd(MON, new Balance());
            BalanceData.TryAdd(RUB, new Balance { Price = 1.0, Size = StartMoneySum });
        }

        /// <summary>
        /// Синхронизировать позиции в портфеле по заданным весам активов
        /// </summary>        
        public void SyncPositions(Dictionary<string, PositionData> positionData, bool openPositionMon = true)
        {
            // Обновляем данные
            foreach (var (ticker, _) in positionData)
            {
                BalanceData[ticker].Price = positionData[ticker].Price;
                BalanceData[ticker].PositionType = positionData[ticker].PositionType;
            }

            // Закрываем все позиции
            ClosePositions();

            // Открываем позиции по заданным весам активов
            OpenPositionsByWeight(positionData);

            // Закупаем на остатки фонд ликвидности
            if (openPositionMon)
                OpenPositionMon();
        }

        /// <summary>
        /// Открыть позиции по весам
        /// </summary>
        public void OpenPositionsByWeight(Dictionary<string, PositionData> positionData)
        {
            double weightSum = positionData.Sum(x => x.Value.Weight);

            foreach (var (ticker, _) in positionData.Where(x => x.Key != MON).Where(x => x.Value.Weight > 0.0).ToDictionary())
            {
                double share = positionData[ticker].Weight / weightSum;
                string positionType = positionData[ticker].PositionType;
                int lot = positionData[ticker].Lot;

                OpenPositionByShare(ticker, share, positionType, lot);
            }            
        }

        /// <summary>
        /// Открыть позицию по тикеру на долю портфеля
        /// </summary>
        public void OpenPositionByShare(string ticker, double share, string positionType, int lot)
        {
            // Расчет позиции
            double cost = TotalSum * share;
            double price = BalanceData[ticker].Price;            
            double size = Math.Truncate(cost / price / lot) * lot;
            double realCost = size * price;

            // Запоминаем тип позиции
            BalanceData[ticker].PositionType = positionType;

            // Запоминаем цену входа в позицию
            BalanceData[ticker].EntryPrice = price;

            // Увеличиваем позицию актива
            BalanceData[ticker].Size += size;

            // Списываем деньги
            BalanceData[RUB].Size -= realCost;
        }

        /// <summary>
        /// Закрыть позиции по активам
        /// </summary>
        public void ClosePositions()
        {
            foreach (var (ticker, _) in BalanceData.Where(x => x.Key != RUB).ToDictionary())
            {
                // Расчет профита позиции
                BalanceData[ticker].Profit = BalanceData[ticker].PositionType switch
                {
                    KnownPositionTypes.Long => BalanceData[ticker].EntryPrice.HasValue ? (BalanceData[ticker].Price - BalanceData[ticker].EntryPrice!.Value) * BalanceData[ticker].Size : 0.0,
                    KnownPositionTypes.Short => BalanceData[ticker].EntryPrice.HasValue ? (BalanceData[ticker].EntryPrice!.Value - BalanceData[ticker].Price) * BalanceData[ticker].Size : 0.0,
                    _ => 0.0
                };
                    
                if (ticker != MON) 
                    BalanceData[ticker].Profit *= Leverage;

                // Расчет стоимости входа в позицию
                double entryCost = BalanceData[ticker].EntryPrice.HasValue ? BalanceData[ticker].EntryPrice!.Value * BalanceData[ticker].Size : 0.0;

                // Расчет результирующей стоимости
                double cost = entryCost + BalanceData[ticker].Profit;

                // Обнуляем цену входа в позицию
                BalanceData[ticker].EntryPrice = null;

                // Переводим деньги от продажи актива в рубли
                BalanceData[RUB].Size += cost;

                // Обнуляем позицию по активу
                BalanceData[ticker].Size = 0.0;
            }
        }

        /// <summary>
        /// Закупить на остаток фонд ликвидности
        /// </summary>       
        public void OpenPositionMon()
        {
            // Закупаем на остатки фонд ликвидности
            double cost = BalanceData[RUB].Cost;
            double price = BalanceData[MON].Price;
            double size = Math.Truncate(cost / price);
            double realCost = size * price;

            // Запоминаем цену входа в позицию
            BalanceData[MON].EntryPrice = price;

            // Увеличиваем позицию актива
            BalanceData[MON].Size += size;

            // Списываем деньги
            BalanceData[RUB].Size -= realCost;
        }
    }
}
