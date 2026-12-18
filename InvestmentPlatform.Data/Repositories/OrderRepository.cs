using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId, OrderStatus? status = null)
        {
            IQueryable<Order> query = DbSet
                .AsNoTracking()
                .Include(o => o.Asset)
                .Where(o => o.UserId == userId);

            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetUserOrderAsync(int orderId, string userId)
            => await DbSet
                .Include(o => o.Asset)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        public async Task<IEnumerable<Order>> GetPendingLimitOrdersAsync()
            => await DbSet
                .Include(o => o.Asset)
                .Where(o => o.Status == OrderStatus.Pending && o.OrderType == OrderType.Limit)
                .OrderBy(o => o.CreatedAt)
                .ToListAsync();
    }
}