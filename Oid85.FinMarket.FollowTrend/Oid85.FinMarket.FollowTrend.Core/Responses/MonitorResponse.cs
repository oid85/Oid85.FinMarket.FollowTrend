using Oid85.FinMarket.FollowTrend.Common.KnownConstants;
using Oid85.FinMarket.FollowTrend.Core.Models;

namespace Oid85.FinMarket.FollowTrend.Core.Responses
{
    public class MonitorResponse
    {
        public List<string> Tickers { get; set; } = [];
        public List<string> Description { get; set; } = [];
        public List<DiagramSeries> EquitySeries { get; set; } = [];
        public List<DiagramSeries> ShortEquitySeries { get; set; } = [];        
        public List<DiagramSeries> PriceSeries { get; set; } = [];       
        public List<CurrentPosition> CurrentPositions { get; set; } = [];
        public List<StrategyMessage> Messages { get; set; } = [];
        public double Yield { get; set; } = 0.0;
        public double Yield2023 { get; set; } = 0.0;
        public double Yield2024 { get; set; } = 0.0;
        public double Yield2025 { get; set; } = 0.0;
        public double Yield2026 { get; set; } = 0.0;
        public double YieldYear { get; set; } = 0.0;
        public double YieldQuarter { get; set; } = 0.0;
        public double YieldMonth { get; set; } = 0.0;
        public double YieldWeek { get; set; } = 0.0;
        public double MaxDrawdownPercent { get; set; } = 0.0;
        public double CurrentDrawdownPercent { get; set; } = 0.0;
        public double TotalSumLife { get; set; } = 0.0;
        public List<PositionWeightData> PositionWeightData { get; set; } = [];
    }

    public class PositionWeightData
    {
        public string Ticker { get; set; } = string.Empty;
        public List<PositionWeightItem> PositionWeightItems { get; set; } = [];
    }

    public class PositionWeightItem
    {
        public string Date { get; set; } = string.Empty;
        public string ColorFill { get; set; } = KnownColors.White;
        public int? Weight { get; set; } = null;
    }
}
