using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Data.Repositories.Interfaces;

namespace InvestmentPlatform.Core.Services
{
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository assetRepository;
        private readonly IPriceHistoryRepository priceHistoryRepository;

        public AssetService(IAssetRepository assetRepository, IPriceHistoryRepository priceHistoryRepository)
        {
            this.assetRepository = assetRepository;
            this.priceHistoryRepository = priceHistoryRepository;
        }

        public async Task<IEnumerable<AssetDto>> SearchAsync(string? searchTerm, AssetType? assetType = null)
        {
            var assets = await assetRepository.SearchAsync(searchTerm, assetType);
            return assets.Select(a => a.ToDto()).ToList();
        }

        public async Task<IEnumerable<AssetSearchResultDto>> AutocompleteAsync(string searchTerm, int take = 8)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return Enumerable.Empty<AssetSearchResultDto>();
            }

            var assets = await assetRepository.SearchAsync(searchTerm, null, take);
            return assets.Select(a => a.ToSearchResultDto()).ToList();
        }

        public async Task<AssetDto?> GetByIdAsync(int id)
        {
            var asset = await assetRepository.GetByIdAsync(id);
            return asset is { IsActive: true } ? asset.ToDto() : null;
        }

        public async Task<AssetDto?> GetBySymbolAsync(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                return null;
            }

            var asset = await assetRepository.GetBySymbolAsync(symbol);
            return asset is { IsActive: true } ? asset.ToDto() : null;
        }

        public async Task<IEnumerable<AssetDto>> GetTopGainersAsync(int count = 5)
        {
            var assets = await assetRepository.GetTopGainersAsync(count);
            return assets.Select(a => a.ToDto()).ToList();
        }

        public async Task<IEnumerable<DailyCandleDto>> GetPriceHistoryAsync(int assetId, int days = 90)
        {
            var to = DateTime.UtcNow.Date;
            var from = to.AddDays(-days);

            var history = await priceHistoryRepository.GetForAssetAsync(assetId, from, to);
            return history.Select(h => h.ToDto()).ToList();
        }
    }
}