namespace InvestmentPlatform.Core.Common.Options
{
    // Стойностите се четат от секция "MarketData" в appsettings.json
    public class MarketDataOptions
    {
        public const string SectionName = "MarketData";

        // "Fake" – симулирани цени; "Finnhub" – реални цени от finnhub.io
        public string Provider { get; set; } = "Fake";

        public int UpdateIntervalSeconds { get; set; } = 30;

        public string BaseUrl { get; set; } = "https://finnhub.io/api/v1/";

        // Ключът НЕ се пише в appsettings.json, а в User Secrets
        public string? ApiKey { get; set; }

        // Максимална промяна на цената при едно обновяване в симулирания режим
        public decimal MaxSimulatedChangePercent { get; set; } = 1.0m;
    }
}