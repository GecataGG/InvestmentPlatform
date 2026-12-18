using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Web.ViewModels
{
    public class OrdersViewModel
    {
        public IEnumerable<OrderDto> Pending { get; set; } = Enumerable.Empty<OrderDto>();
        public IEnumerable<OrderDto> History { get; set; } = Enumerable.Empty<OrderDto>();
        public IEnumerable<TransactionDto> Transactions { get; set; } = Enumerable.Empty<TransactionDto>();
    }
}