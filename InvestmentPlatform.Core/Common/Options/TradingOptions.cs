namespace InvestmentPlatform.Core.Common.Options
{
    // Стойностите се четат от секция "Trading" в appsettings.json
    public class TradingOptions
    {
        public const string SectionName = "Trading";

        public decimal InitialBalance { get; set; } = 10000m;

        public string Currency { get; set; } = "USD";

        public decimal MaxQuantityPerOrder { get; set; } = 10000m;

        // През колко секунди фоновият процес проверява чакащите Limit поръчки
        public int OrderCheckIntervalSeconds { get; set; } = 15;
    }
}