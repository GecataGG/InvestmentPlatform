using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId, OrderStatus? status = null);

        /// Поръчка само ако принадлежи на потребителя – защита от достъп до чужди поръчки.
        Task<Order?> GetUserOrderAsync(int orderId, string userId);

        /// Всички чакащи Limit поръчки – за фоновия процес.
        Task<IEnumerable<Order>> GetPendingLimitOrdersAsync();
    }
}