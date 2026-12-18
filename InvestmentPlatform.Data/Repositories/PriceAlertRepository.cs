using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class PriceAlertRepository : Repository<PriceAlert>, IPriceAlertRepository
    {
        public PriceAlertRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PriceAlert>> GetUserAlertsAsync(string userId)
            => await DbSet
                .AsNoTracking()
                .Include(p => p.Asset)
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.IsTriggered)
                .ThenByDescending(p => p.CreatedAt)
                .ToListAsync();

        public async Task<PriceAlert?> GetByIdForUserAsync(int alertId, string userId)
            => await DbSet.FirstOrDefaultAsync(p => p.Id == alertId && p.UserId == userId);

        public async Task<IEnumerable<PriceAlert>> GetActiveAlertsAsync()
            => await DbSet
                .Include(p => p.Asset)
                .Where(p => !p.IsTriggered)
                .ToListAsync();
    }
}