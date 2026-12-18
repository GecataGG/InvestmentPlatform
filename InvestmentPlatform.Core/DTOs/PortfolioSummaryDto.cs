namespace InvestmentPlatform.Core.DTOs
{
    public class PortfolioSummaryDto
    {
        public decimal CashBalance { get; set; }
        public decimal InitialBalance { get; set; }
        public string Currency { get; set; } = string.Empty;

        public decimal HoldingsValue { get; set; }      // текуща стойност на всички позиции
        public decimal TotalValue { get; set; }         // свободни пари + позиции
        public decimal TotalCostBasis { get; set; }     // колко е платено за текущите позиции

        public decimal UnrealizedProfitLoss { get; set; }
        public decimal UnrealizedProfitLossPercent { get; set; }
        public decimal RealizedProfitLoss { get; set; }

        public decimal TotalProfitLoss { get; set; }    // TotalValue - InitialBalance
        public decimal TotalReturnPercent { get; set; }

        public List<HoldingDto> Holdings { get; set; } = new();
    }
}