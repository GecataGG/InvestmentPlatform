using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public TransactionType TransactionType { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? RealizedProfitLoss { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}