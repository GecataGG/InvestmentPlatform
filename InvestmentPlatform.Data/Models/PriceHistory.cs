using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(AssetId), nameof(Date), IsUnique = true)]
    public class PriceHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AssetId { get; set; }

        [ForeignKey(nameof(AssetId))]
        public Asset Asset { get; set; } = null!;

        [Column(TypeName = "date")]
        public DateTime Date { get; set; }

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal Open { get; set; }

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal High { get; set; }

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal Low { get; set; }

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal Close { get; set; }

        public long Volume { get; set; }
    }
}