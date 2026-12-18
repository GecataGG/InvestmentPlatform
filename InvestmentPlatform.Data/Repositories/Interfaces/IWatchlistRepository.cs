using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IWatchlistRepository : IRepository<Watchlist>
    {
        Task<IEnumerable<Watchlist>> GetUserWatchlistsAsync(string userId);

        Task<Watchlist?> GetByIdForUserAsync(int watchlistId, string userId);

        Task<Watchlist?> GetFirstForUserAsync(string userId);

        Task<bool> IsAssetInUserWatchlistsAsync(string userId, int assetId);

        Task<WatchlistItem?> GetItemAsync(int watchlistId, int assetId);

        Task AddItemAsync(WatchlistItem item);

        void RemoveItem(WatchlistItem item);
    }
}