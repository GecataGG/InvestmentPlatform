using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InvestmentPlatform.Data.Models.Enums;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(OrderId), IsUnique = true)]
    [Index(nameof(UserId), nameof(CreatedAt))]
    public class Transaction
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

        public int? OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order? Order { get; set; }

        [Required]
        public TransactionType TransactionType { get; set; }

        [Precision(MoneyConstants.QuantityPrecision, MoneyConstants.QuantityScale)]
        public decimal Quantity { get; set; }

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal Price { get; set; }

        [Precision(MoneyConstants.MoneyPrecision, MoneyConstants.MoneyScale)]
        public decimal TotalAmount { get; set; }        // Quantity * Price

        [Precision(MoneyConstants.MoneyPrecision, MoneyConstants.MoneyScale)]
        public decimal? RealizedProfitLoss { get; set; }  // само при Sell

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}