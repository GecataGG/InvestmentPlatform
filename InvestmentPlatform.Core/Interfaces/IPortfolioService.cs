using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IPortfolioService
    {
        Task<PortfolioSummaryDto> GetSummaryAsync(string userId);

        Task<IEnumerable<TransactionDto>> GetTransactionsAsync(string userId, int? take = null);

        Task<decimal> GetHoldingQuantityAsync(string userId, int assetId);
    }
}