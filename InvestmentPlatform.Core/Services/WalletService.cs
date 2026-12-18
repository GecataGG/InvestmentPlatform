using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core.Services
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository walletRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly TradingOptions options;

        public WalletService(IWalletRepository walletRepository, IUnitOfWork unitOfWork, IOptions<TradingOptions> options)
        {
            this.walletRepository = walletRepository;
            this.unitOfWork = unitOfWork;
            this.options = options.Value;
        }

        public async Task<WalletDto> GetOrCreateWalletAsync(string userId)
        {
            var wallet = await walletRepository.GetByUserIdAsync(userId);

            if (wallet == null)
            {
                wallet = new Wallet
                {
                    UserId = userId,
                    Balance = options.InitialBalance,
                    InitialBalance = options.InitialBalance,
                    Currency = options.Currency
                };

                await walletRepository.AddAsync(wallet);

                try
                {
                    await unitOfWork.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    // Друга заявка е създала Wallet междувременно (уникален индекс по UserId)
                    wallet = await walletRepository.GetByUserIdAsync(userId)
                        ?? throw new InvalidOperationException("Неуспешно създаване на виртуален портфейл.");
                }
            }

            return new WalletDto
            {
                Balance = wallet.Balance,
                InitialBalance = wallet.InitialBalance,
                Currency = wallet.Currency
            };
        }

        public async Task<decimal> GetBalanceAsync(string userId)
            => (await GetOrCreateWalletAsync(userId)).Balance;

        public async Task<bool> HasSufficientFundsAsync(string userId, decimal amount)
            => await GetBalanceAsync(userId) >= amount;
    }
}