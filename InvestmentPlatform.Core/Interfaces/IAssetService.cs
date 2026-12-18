using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetDto>> SearchAsync(string? searchTerm, AssetType? assetType = null);

        Task<IEnumerable<AssetSearchResultDto>> AutocompleteAsync(string searchTerm, int take = 8);

        Task<AssetDto?> GetByIdAsync(int id);

        Task<AssetDto?> GetBySymbolAsync(string symbol);

        Task<IEnumerable<AssetDto>> GetTopGainersAsync(int count = 5);

        Task<IEnumerable<DailyCandleDto>> GetPriceHistoryAsync(int assetId, int days = 90);
    }
}