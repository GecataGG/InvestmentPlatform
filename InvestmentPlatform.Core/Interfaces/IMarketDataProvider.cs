using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IMarketDataProvider
    {
        string Name { get; }

        // lastKnownPrice се използва само от симулирания доставчик;
        // реалните доставчици го игнорират
        Task<PriceQuoteDto?> GetQuoteAsync(string symbol, decimal lastKnownPrice, CancellationToken cancellationToken = default);
    }
}