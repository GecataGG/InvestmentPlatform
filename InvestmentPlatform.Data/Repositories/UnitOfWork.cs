using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace InvestmentPlatform.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly InvestmentPlatformDbContext context;

        public UnitOfWork(InvestmentPlatformDbContext context)
        {
            this.context = context;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => context.SaveChangesAsync(cancellationToken);

        public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
            => context.Database.BeginTransactionAsync(cancellationToken);
    }
}