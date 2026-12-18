namespace InvestmentPlatform.Core.DTOs
{
    // Цена, получена от доставчика на пазарни данни
    public class PriceQuoteDto
    {
        public string Symbol { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? PreviousClose { get; set; }
        public decimal? Open { get; set; }
        public decimal? High { get; set; }
        public decimal? Low { get; set; }
        public DateTime Timestamp { get; set; }
    }
}