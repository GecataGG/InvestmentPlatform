using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IPriceHistoryRepository : IRepository<PriceHistory>
    {
        Task<IEnumerable<PriceHistory>> GetForAssetAsync(int assetId, DateTime from, DateTime to);

        Task<PriceHistory?> GetLatestAsync(int assetId);

        Task<bool> ExistsForDateAsync(int assetId, DateTime date);
    }
}