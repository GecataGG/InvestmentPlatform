using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core.Services.Providers
{
    public class FakeMarketDataProvider : IMarketDataProvider
    {
        private readonly decimal maxChangePercent;

        public FakeMarketDataProvider(IOptions<MarketDataOptions> options)
        {
            maxChangePercent = options.Value.MaxSimulatedChangePercent;
        }

        public string Name => "Simulated";

        public Task<PriceQuoteDto?> GetQuoteAsync(string symbol, decimal lastKnownPrice, CancellationToken cancellationToken = default)
        {
            if (lastKnownPrice <= 0)
            {
                return Task.FromResult<PriceQuoteDto?>(null);
            }

            // Случайна промяна между -max% и +max%
            var changePercent = (decimal)(Random.Shared.NextDouble() * 2 - 1) * maxChangePercent;
            var newPrice = Math.Round(lastKnownPrice * (1 + changePercent / 100m), 2);

            if (newPrice < 0.01m)
            {
                newPrice = 0.01m;
            }

            var quote = new PriceQuoteDto
            {
                Symbol = symbol,
                Price = newPrice,
                Timestamp = DateTime.UtcNow
            };

            return Task.FromResult<PriceQuoteDto?>(quote);
        }
    }
}