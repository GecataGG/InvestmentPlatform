using System.ComponentModel.DataAnnotations;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Web.ViewModels
{
    public class TradeInputModel
    {
        [Required]
        public int AssetId { get; set; }

        [Required]
        public OrderSide OrderSide { get; set; } = OrderSide.Buy;

        [Required]
        public OrderType OrderType { get; set; } = OrderType.Market;

        [Range(typeof(decimal), "0.0001", "10000", ErrorMessage = "Количеството трябва да е между 0.0001 и 10 000.")]
        [Display(Name = "Количество")]
        public decimal Quantity { get; set; } = 1;

        [Range(typeof(decimal), "0.01", "100000000", ErrorMessage = "Невалидна лимитна цена.")]
        [Display(Name = "Лимитна цена")]
        public decimal? LimitPrice { get; set; }
    }
}