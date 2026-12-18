using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InvestmentPlatform.Data.Models.Enums;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(IsTriggered), nameof(AssetId))]
    public class PriceAlert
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

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        [Range(0.0001, double.MaxValue)]
        public decimal TargetPrice { get; set; }

        [Required]
        public AlertCondition Condition { get; set; }

        public bool IsTriggered { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? TriggeredAt { get; set; }
    }
}