using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Transaction>> GetUserTransactionsAsync(string userId, int? take = null)
        {
            IQueryable<Transaction> query = DbSet
                .AsNoTracking()
                .Include(t => t.Asset)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt);

            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<decimal> GetTotalRealizedProfitLossAsync(string userId)
            => await DbSet
                .Where(t => t.UserId == userId && t.RealizedProfitLoss != null)
                .SumAsync(t => t.RealizedProfitLoss ?? 0m);
    }
}