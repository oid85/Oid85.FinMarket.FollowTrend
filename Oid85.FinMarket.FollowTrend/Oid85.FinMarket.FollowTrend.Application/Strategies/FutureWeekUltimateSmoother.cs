using Oid85.FinMarket.FollowTrend.Application.Interfaces.Factories;
using Oid85.FinMarket.FollowTrend.Core.Models;

namespace Oid85.FinMarket.FollowTrend.Application.Strategies
{
    public class FutureWeekUltimateSmoother(
        IIndicatorFactory indicatorFactory)
        : Strategy
    {
        public override string StrategyName { get; set; } = nameof(FutureWeekUltimateSmoother);

        public override string StrategyDescription { get; set; } = "Фьючерсы. Недельный таймфрейм. Индикатор UltimateSmoother";

        public override List<StrategyParameter> StrategyParameters { get; set; } =
            [
                new () { Name = "Period", Def = 10, Min = 10, Max = 30, Step = 5 }
            ];

        public override void Execute()
        {
            // Получаем параметры
            int period = Parameters["Period"];

            StabilizationPeriod = period + 5;

            // Расчет индикаторов
            var us = indicatorFactory.UltimateSmoother(ClosePrices, period);

            for (int i = StabilizationPeriod; i < Candles.Count - 1; i++)
            {
                // Расчет изменения Ultimate Smoother в процентах
                var delta = (us[i] - us[i - 1]) / us[i - 1] * 100.0;

                // Расчет сигналов входа
                SignalLong = us[i] > us[i - 1];

                // Расчет сигналов выхода
                SignalCloseLong = us[i] < us[i - 1];
                
                // Задаем цену для заявки
                double orderPrice = Candles[i].Close;

                // Расчет размера позиции
                int positionSize = GetPositionSize(orderPrice);
                
                if (LastActivePosition is null)
                {
                    if (SignalLong && FilterLong)
                        BuyAtPrice(positionSize, orderPrice, i + 1);
                }
                
                else
                {
                    if (SignalCloseLong)
                        SellAtPrice(positionSize, orderPrice, i + 1);
                }

                Draw(i);
                SaveSignal(i, delta);
            }
        }
    }
}
