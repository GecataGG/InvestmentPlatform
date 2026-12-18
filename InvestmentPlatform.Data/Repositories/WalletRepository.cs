using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class WalletRepository : Repository<Wallet>, IWalletRepository
    {
        public WalletRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<Wallet?> GetByUserIdAsync(string userId)
            => await DbSet.FirstOrDefaultAsync(w => w.UserId == userId);

        public async Task<bool> ExistsForUserAsync(string userId)
            => await DbSet.AnyAsync(w => w.UserId == userId);
    }
}