using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class KnowledgeRepository : Repository<KnowledgeArticle>, IKnowledgeRepository
    {
        public KnowledgeRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<KnowledgeArticle>> GetPublishedAsync()
            => await DbSet
                .AsNoTracking()
                .Where(a => a.IsPublished)
                .ToListAsync();

        public async Task<IEnumerable<KnowledgeArticle>> GetByCategoryAsync(string category)
            => await DbSet
                .AsNoTracking()
                .Where(a => a.IsPublished && a.Category == category)
                .OrderBy(a => a.Title)
                .ToListAsync();
    }
}