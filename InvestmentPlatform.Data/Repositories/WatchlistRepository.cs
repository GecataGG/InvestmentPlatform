using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class WatchlistRepository : Repository<Watchlist>, IWatchlistRepository
    {
        public WatchlistRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Watchlist>> GetUserWatchlistsAsync(string userId)
            => await DbSet
                .AsNoTracking()
                .Include(w => w.Items)
                    .ThenInclude(i => i.Asset)
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.CreatedAt)
                .ToListAsync();

        public async Task<Watchlist?> GetByIdForUserAsync(int watchlistId, string userId)
            => await DbSet
                .Include(w => w.Items)
                .FirstOrDefaultAsync(w => w.Id == watchlistId && w.UserId == userId);

        public async Task<Watchlist?> GetFirstForUserAsync(string userId)
            => await DbSet
                .Include(w => w.Items)
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.CreatedAt)
                .FirstOrDefaultAsync();

        public async Task<bool> IsAssetInUserWatchlistsAsync(string userId, int assetId)
            => await Context.WatchlistItems
                .AnyAsync(i => i.AssetId == assetId && i.Watchlist.UserId == userId);

        public async Task<WatchlistItem?> GetItemAsync(int watchlistId, int assetId)
            => await Context.WatchlistItems
                .FirstOrDefaultAsync(i => i.WatchlistId == watchlistId && i.AssetId == assetId);

        public async Task AddItemAsync(WatchlistItem item)
            => await Context.WatchlistItems.AddAsync(item);

        public void RemoveItem(WatchlistItem item)
            => Context.WatchlistItems.Remove(item);
    }
}