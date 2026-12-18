using System.ComponentModel.DataAnnotations;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class CreateOrderDto
    {
        [Required]
        public int AssetId { get; set; }

        [Required]
        public OrderType OrderType { get; set; }

        [Required]
        public OrderSide OrderSide { get; set; }

        [Range(typeof(decimal), "0.0001", "1000000", ErrorMessage = "Невалидно количество.")]
        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0.0001", "100000000", ErrorMessage = "Невалидна лимитна цена.")]
        public decimal? LimitPrice { get; set; }
    }
}