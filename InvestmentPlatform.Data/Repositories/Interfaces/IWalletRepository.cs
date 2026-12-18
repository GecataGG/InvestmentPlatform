using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IWalletRepository : IRepository<Wallet>
    {
        Task<Wallet?> GetByUserIdAsync(string userId);

        Task<bool> ExistsForUserAsync(string userId);
    }
}