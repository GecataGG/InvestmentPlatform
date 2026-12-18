using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class AssetRepository : Repository<Asset>, IAssetRepository
    {
        public AssetRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<Asset?> GetBySymbolAsync(string symbol)
        {
            var normalized = symbol.Trim().ToUpper();

            return await DbSet.FirstOrDefaultAsync(a => a.Symbol == normalized);
        }

        public async Task<IEnumerable<Asset>> SearchAsync(string? searchTerm, AssetType? assetType = null, int? take = null)
        {
            IQueryable<Asset> query = DbSet
                .AsNoTracking()
                .Where(a => a.IsActive);

            if (assetType.HasValue)
            {
                query = query.Where(a => a.AssetType == assetType.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();

                query = query
                    .Where(a => a.Symbol.Contains(term) || a.Name.Contains(term))
                    .OrderByDescending(a => a.Symbol == term)
                    .ThenByDescending(a => a.Symbol.StartsWith(term))
                    .ThenBy(a => a.Symbol);
            }
            else
            {
                query = query.OrderBy(a => a.Symbol);
            }

            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Asset>> GetActiveAsync()
            => await DbSet
                .AsNoTracking()
                .Where(a => a.IsActive)
                .OrderBy(a => a.Symbol)
                .ToListAsync();

        public async Task<IEnumerable<Asset>> GetTopGainersAsync(int count)
            => await DbSet
                .AsNoTracking()
                .Where(a => a.IsActive && a.PreviousClose > 0)
                .OrderByDescending(a => (a.CurrentPrice - a.PreviousClose) / a.PreviousClose)
                .Take(count)
                .ToListAsync();

        public async Task<bool> ExistsBySymbolAsync(string symbol)
        {
            var normalized = symbol.Trim().ToUpper();

            return await DbSet.AnyAsync(a => a.Symbol == normalized);
        }
    }
}