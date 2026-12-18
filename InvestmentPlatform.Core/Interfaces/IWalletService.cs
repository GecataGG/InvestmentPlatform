using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IWalletService
    {
        Task<WalletDto> GetOrCreateWalletAsync(string userId);

        Task<decimal> GetBalanceAsync(string userId);

        Task<bool> HasSufficientFundsAsync(string userId, decimal amount);
    }
}