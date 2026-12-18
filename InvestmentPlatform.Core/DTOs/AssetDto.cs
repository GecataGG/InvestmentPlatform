using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class AssetDto
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public AssetType AssetType { get; set; }
        public string Exchange { get; set; } = string.Empty;
        public string? Sector { get; set; }
        public string Currency { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public decimal PreviousClose { get; set; }
        public DateTime? PriceUpdatedAt { get; set; }

        public decimal ChangeAmount => CurrentPrice - PreviousClose;

        public decimal ChangePercent => PreviousClose == 0
            ? 0
            : Math.Round((CurrentPrice - PreviousClose) / PreviousClose * 100, 2);

        // Символът във формата, който TradingView очаква – напр. "NASDAQ:AAPL"
        public string TradingViewSymbol => $"{Exchange}:{Symbol}";
    }
}