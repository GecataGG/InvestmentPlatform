using System.ComponentModel.DataAnnotations;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class CreatePriceAlertDto
    {
        [Required]
        public int AssetId { get; set; }

        [Range(typeof(decimal), "0.0001", "100000000", ErrorMessage = "Невалидна целева цена.")]
        public decimal TargetPrice { get; set; }

        [Required]
        public AlertCondition Condition { get; set; }
    }
}