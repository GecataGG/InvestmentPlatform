using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class WatchlistDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<WatchlistItemDto> Items { get; set; } = new();
    }

    public class WatchlistItemDto
    {
        public int AssetId { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public AssetType AssetType { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal ChangePercent { get; set; }
        public DateTime AddedAt { get; set; }
    }
}