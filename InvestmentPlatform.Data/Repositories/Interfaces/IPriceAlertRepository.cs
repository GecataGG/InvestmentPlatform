using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IPriceAlertRepository : IRepository<PriceAlert>
    {
        Task<IEnumerable<PriceAlert>> GetUserAlertsAsync(string userId);

        Task<PriceAlert?> GetByIdForUserAsync(int alertId, string userId);

        /// Всички незадействани известия – за фоновия процес.
        Task<IEnumerable<PriceAlert>> GetActiveAlertsAsync();
    }
}