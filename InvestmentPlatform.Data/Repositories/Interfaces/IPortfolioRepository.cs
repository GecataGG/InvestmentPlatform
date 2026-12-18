using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IPortfolioRepository : IRepository<PortfolioHolding>
    {
        /// Всички позиции на потребителя (с Quantity > 0), заедно с актива.
        Task<IEnumerable<PortfolioHolding>> GetUserHoldingsAsync(string userId);

        /// Една позиция – за промяна при покупка/продажба.
        Task<PortfolioHolding?> GetHoldingAsync(string userId, int assetId);
    }
}