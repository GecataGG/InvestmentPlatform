using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(UserId), nameof(AssetId), IsUnique = true)]
    public class PortfolioHolding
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

        [Precision(MoneyConstants.QuantityPrecision, MoneyConstants.QuantityScale)]
        [Range(0, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal AveragePurchasePrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}