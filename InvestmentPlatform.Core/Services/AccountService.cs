using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Common;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace InvestmentPlatform.Core.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IWalletService walletService;
        private readonly IWatchlistRepository watchlistRepository;
        private readonly IUnitOfWork unitOfWork;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            IWalletService walletService,
            IWatchlistRepository watchlistRepository,
            IUnitOfWork unitOfWork)
        {
            this.userManager = userManager;
            this.walletService = walletService;
            this.watchlistRepository = watchlistRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task InitializeUserAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return;
            }

            if (!await userManager.IsInRoleAsync(user, RoleConstants.User))
            {
                await userManager.AddToRoleAsync(user, RoleConstants.User);
            }

            // Създава Wallet с начален баланс, ако още няма
            await walletService.GetOrCreateWalletAsync(userId);

            if (await watchlistRepository.GetFirstForUserAsync(userId) == null)
            {
                await watchlistRepository.AddAsync(new Watchlist
                {
                    UserId = userId,
                    Name = "Моят списък"
                });

                await unitOfWork.SaveChangesAsync();
            }
        }
    }
}