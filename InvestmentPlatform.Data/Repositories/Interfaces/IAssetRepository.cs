using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IAssetRepository : IRepository<Asset>
    {
        Task<Asset?> GetBySymbolAsync(string symbol);

        /// Търсачката – по символ или име, с филтър Stock/ETF.
        Task<IEnumerable<Asset>> SearchAsync(string? searchTerm, AssetType? assetType = null, int? take = null);

        Task<IEnumerable<Asset>> GetActiveAsync();

        /// Активите с най-голямо покачване за деня – за Dashboard.
        Task<IEnumerable<Asset>> GetTopGainersAsync(int count);

        Task<bool> ExistsBySymbolAsync(string symbol);
    }
}