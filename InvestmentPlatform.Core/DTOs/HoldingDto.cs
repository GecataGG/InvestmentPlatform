using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class HoldingDto
    {
        public int AssetId { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public AssetType AssetType { get; set; }
        public decimal Quantity { get; set; }
        public decimal AveragePurchasePrice { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal PreviousClose { get; set; }

        // Каква част от стойността на всички позиции заема тази (в %)
        public decimal AllocationPercent { get; set; }

        public decimal CostBasis => Math.Round(Quantity * AveragePurchasePrice, 2);

        public decimal MarketValue => Math.Round(Quantity * CurrentPrice, 2);

        public decimal UnrealizedProfitLoss => MarketValue - CostBasis;

        public decimal UnrealizedProfitLossPercent => CostBasis == 0
            ? 0
            : Math.Round(UnrealizedProfitLoss / CostBasis * 100, 2);

        public decimal DayChangePercent => PreviousClose == 0
            ? 0
            : Math.Round((CurrentPrice - PreviousClose) / PreviousClose * 100, 2);
    }
}