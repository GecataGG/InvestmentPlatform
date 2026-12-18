using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly InvestmentPlatformDbContext Context;
        protected readonly DbSet<T> DbSet;

        public Repository(InvestmentPlatformDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public IQueryable<T> All() => DbSet;

        public IQueryable<T> AllAsNoTracking() => DbSet.AsNoTracking();

        public async Task<T?> GetByIdAsync(int id) => await DbSet.FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await DbSet.AsNoTracking().ToListAsync();

        public async Task AddAsync(T entity) => await DbSet.AddAsync(entity);

        public async Task AddRangeAsync(IEnumerable<T> entities) => await DbSet.AddRangeAsync(entities);

        public void Update(T entity) => DbSet.Update(entity);

        public void Delete(T entity) => DbSet.Remove(entity);
    }
}