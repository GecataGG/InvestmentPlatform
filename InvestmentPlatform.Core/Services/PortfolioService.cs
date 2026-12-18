using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Repositories.Interfaces;

namespace InvestmentPlatform.Core.Services
{
    public class PortfolioService : IPortfolioService
    {
        private readonly IPortfolioRepository portfolioRepository;
        private readonly ITransactionRepository transactionRepository;
        private readonly IWalletService walletService;

        public PortfolioService(
            IPortfolioRepository portfolioRepository,
            ITransactionRepository transactionRepository,
            IWalletService walletService)
        {
            this.portfolioRepository = portfolioRepository;
            this.transactionRepository = transactionRepository;
            this.walletService = walletService;
        }

        public async Task<PortfolioSummaryDto> GetSummaryAsync(string userId)
        {
            var wallet = await walletService.GetOrCreateWalletAsync(userId);
            var holdings = (await portfolioRepository.GetUserHoldingsAsync(userId))
                .Select(h => h.ToDto())
                .ToList();

            var holdingsValue = holdings.Sum(h => h.MarketValue);
            var costBasis = holdings.Sum(h => h.CostBasis);

            foreach (var holding in holdings)
            {
                holding.AllocationPercent = holdingsValue == 0
                    ? 0
                    : Math.Round(holding.MarketValue / holdingsValue * 100, 2);
            }

            var realized = await transactionRepository.GetTotalRealizedProfitLossAsync(userId);
            var totalValue = wallet.Balance + holdingsValue;
            var unrealized = holdingsValue - costBasis;
            var totalProfitLoss = totalValue - wallet.InitialBalance;

            return new PortfolioSummaryDto
            {
                CashBalance = wallet.Balance,
                InitialBalance = wallet.InitialBalance,
                Currency = wallet.Currency,
                HoldingsValue = holdingsValue,
                TotalValue = totalValue,
                TotalCostBasis = costBasis,
                UnrealizedProfitLoss = unrealized,
                UnrealizedProfitLossPercent = costBasis == 0 ? 0 : Math.Round(unrealized / costBasis * 100, 2),
                RealizedProfitLoss = realized,
                TotalProfitLoss = totalProfitLoss,
                TotalReturnPercent = wallet.InitialBalance == 0 ? 0 : Math.Round(totalProfitLoss / wallet.InitialBalance * 100, 2),
                Holdings = holdings.OrderByDescending(h => h.MarketValue).ToList()
            };
        }

        public async Task<IEnumerable<TransactionDto>> GetTransactionsAsync(string userId, int? take = null)
        {
            var transactions = await transactionRepository.GetUserTransactionsAsync(userId, take);
            return transactions.Select(t => t.ToDto()).ToList();
        }

        public async Task<decimal> GetHoldingQuantityAsync(string userId, int assetId)
        {
            var holding = await portfolioRepository.GetHoldingAsync(userId, assetId);
            return holding?.Quantity ?? 0;
        }
    }
}