using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class PortfolioRepository : Repository<PortfolioHolding>, IPortfolioRepository
    {
        public PortfolioRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PortfolioHolding>> GetUserHoldingsAsync(string userId)
            => await DbSet
                .AsNoTracking()
                .Include(h => h.Asset)
                .Where(h => h.UserId == userId && h.Quantity > 0)
                .OrderBy(h => h.Asset.Symbol)
                .ToListAsync();

        public async Task<PortfolioHolding?> GetHoldingAsync(string userId, int assetId)
            => await DbSet.FirstOrDefaultAsync(h => h.UserId == userId && h.AssetId == assetId);
    }
}