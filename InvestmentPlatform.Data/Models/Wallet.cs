using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(UserId), IsUnique = true)]
    public class Wallet
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        [Precision(MoneyConstants.MoneyPrecision, MoneyConstants.MoneyScale)]
        [Range(0, double.MaxValue)]
        public decimal Balance { get; set; }

        [Precision(MoneyConstants.MoneyPrecision, MoneyConstants.MoneyScale)]
        public decimal InitialBalance { get; set; } = MoneyConstants.InitialBalance;

        [Required]
        [MaxLength(AssetConstants.CurrencyLength)]
        public string Currency { get; set; } = MoneyConstants.DefaultCurrency;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}