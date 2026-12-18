using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class PriceHistoryRepository : Repository<PriceHistory>, IPriceHistoryRepository
    {
        public PriceHistoryRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PriceHistory>> GetForAssetAsync(int assetId, DateTime from, DateTime to)
        {
            var fromDate = from.Date;
            var toDate = to.Date;

            return await DbSet
                .AsNoTracking()
                .Where(p => p.AssetId == assetId && p.Date >= fromDate && p.Date <= toDate)
                .OrderBy(p => p.Date)
                .ToListAsync();
        }

        public async Task<PriceHistory?> GetLatestAsync(int assetId)
            => await DbSet
                .AsNoTracking()
                .Where(p => p.AssetId == assetId)
                .OrderByDescending(p => p.Date)
                .FirstOrDefaultAsync();

        public async Task<bool> ExistsForDateAsync(int assetId, DateTime date)
        {
            var day = date.Date;

            return await DbSet.AnyAsync(p => p.AssetId == assetId && p.Date == day);
        }
    }
}