using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    // Резултат от успешна сделка – показва се на потребителя след покупка/продажба
    public class TradeResultDto
    {
        public int OrderId { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public OrderSide OrderSide { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal NewBalance { get; set; }
        public decimal? RealizedProfitLoss { get; set; }
    }
}