using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    // Лек обект за подсказките в търсачката (autocomplete)
    public class AssetSearchResultDto
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public AssetType AssetType { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal ChangePercent { get; set; }
    }
}