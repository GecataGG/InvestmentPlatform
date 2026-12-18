using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InvestmentPlatform.Data.Models.Enums;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        [Required]
        public int AssetId { get; set; }

        [ForeignKey(nameof(AssetId))]
        public Asset Asset { get; set; } = null!;

        [Required]
        public OrderType OrderType { get; set; }

        [Required]
        public OrderSide OrderSide { get; set; }

        [Precision(MoneyConstants.QuantityPrecision, MoneyConstants.QuantityScale)]
        [Range(0.0001, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal? LimitPrice { get; set; }        // само при Limit

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal? ExecutedPrice { get; set; }     // попълва се при изпълнение

        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [MaxLength(OrderConstants.RejectionReasonMaxLength)]
        public string? RejectionReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ExecutedAt { get; set; }

        public DateTime? CancelledAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // 1 : 0..1 – изпълнената поръчка създава една транзакция
        public Transaction? Transaction { get; set; }
    }
}