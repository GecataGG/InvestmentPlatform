using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface ITransactionRepository : IRepository<Transaction>
    {
        Task<IEnumerable<Transaction>> GetUserTransactionsAsync(string userId, int? take = null);

        Task<decimal> GetTotalRealizedProfitLossAsync(string userId);
    }
}