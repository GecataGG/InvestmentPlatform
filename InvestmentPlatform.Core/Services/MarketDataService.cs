using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InvestmentPlatform.Core.Services
{
    public class MarketDataService : IMarketDataService
    {
        private readonly IAssetRepository assetRepository;
        private readonly IPriceHistoryRepository priceHistoryRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMarketDataProvider provider;
        private readonly ILogger<MarketDataService> logger;

        public MarketDataService(
            IAssetRepository assetRepository,
            IPriceHistoryRepository priceHistoryRepository,
            IUnitOfWork unitOfWork,
            IMarketDataProvider provider,
            ILogger<MarketDataService> logger)
        {
            this.assetRepository = assetRepository;
            this.priceHistoryRepository = priceHistoryRepository;
            this.unitOfWork = unitOfWork;
            this.provider = provider;
            this.logger = logger;
        }

        public async Task<int> UpdateAllPricesAsync(CancellationToken cancellationToken = default)
        {
            var assets = await assetRepository.All()
                .Where(a => a.IsActive)
                .ToListAsync(cancellationToken);

            var today = DateTime.UtcNow.Date;
            var updated = 0;

            foreach (var asset in assets)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var quote = await provider.GetQuoteAsync(asset.Symbol, asset.CurrentPrice, cancellationToken);

                if (quote == null || quote.Price <= 0)
                {
                    continue;
                }

                if (quote.PreviousClose is > 0)
                {
                    asset.PreviousClose = quote.PreviousClose.Value;
                }
                else if (asset.PriceUpdatedAt == null || asset.PriceUpdatedAt.Value.Date < today)
                {
                    // Нов ден – последната цена от вчера става "предишно затваряне"
                    asset.PreviousClose = asset.CurrentPrice;
                }

                asset.CurrentPrice = quote.Price;
                asset.PriceUpdatedAt = DateTime.UtcNow;

                await UpsertDailyCandleAsync(asset, quote, today, cancellationToken);
                updated++;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Обновени цени: {Count} актива (доставчик: {Provider})", updated, provider.Name);
            return updated;
        }

        public async Task<decimal?> GetCurrentPriceAsync(int assetId)
        {
            var asset = await assetRepository.GetByIdAsync(assetId);
            return asset?.CurrentPrice;
        }

        private async Task UpsertDailyCandleAsync(Asset asset, PriceQuoteDto quote, DateTime today, CancellationToken cancellationToken)
        {
            var price = quote.Price;
            var high = Math.Max(quote.High ?? price, price);
            var low = Math.Min(quote.Low ?? price, price);

            var candle = await priceHistoryRepository.All()
                .FirstOrDefaultAsync(p => p.AssetId == asset.Id && p.Date == today, cancellationToken);

            if (candle == null)
            {
                await priceHistoryRepository.AddAsync(new Data.Models.PriceHistory
                {
                    AssetId = asset.Id,
                    Date = today,
                    Open = quote.Open ?? price,
                    High = high,
                    Low = low,
                    Close = price
                });
            }
            else
            {
                candle.High = Math.Max(candle.High, high);
                candle.Low = Math.Min(candle.Low, low);
                candle.Close = price;
            }
        }
    }
}