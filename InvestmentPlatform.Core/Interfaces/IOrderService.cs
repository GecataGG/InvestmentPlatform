using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IOrderService
    {
        Task<ServiceResult<int>> PlaceLimitOrderAsync(string userId, CreateOrderDto dto);

        Task<ServiceResult> CancelOrderAsync(string userId, int orderId);

        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(string userId, OrderStatus? status = null);

        Task<IEnumerable<int>> GetPendingLimitOrderIdsAsync();

        // Връща true, ако поръчката е изпълнена
        Task<bool> TryExecuteLimitOrderAsync(int orderId);
    }
}