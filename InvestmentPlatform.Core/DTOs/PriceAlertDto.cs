using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class PriceAlertDto
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public decimal TargetPrice { get; set; }
        public AlertCondition Condition { get; set; }
        public bool IsTriggered { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? TriggeredAt { get; set; }
    }
}