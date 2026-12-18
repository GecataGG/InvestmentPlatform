using Microsoft.EntityFrameworkCore.Storage;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    /// Записва всички промени наведнъж и управлява SQL транзакциите.
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}