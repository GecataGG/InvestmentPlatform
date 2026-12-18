using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public OrderType OrderType { get; set; }
        public OrderSide OrderSide { get; set; }
        public decimal Quantity { get; set; }
        public decimal? LimitPrice { get; set; }
        public decimal? ExecutedPrice { get; set; }
        public OrderStatus Status { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExecutedAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        public decimal EstimatedTotal => Math.Round(Quantity * (ExecutedPrice ?? LimitPrice ?? 0), 2);
    }
}