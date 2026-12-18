using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Web.Infrastructure;
using InvestmentPlatform.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPlatform.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IPortfolioService portfolioService;
        private readonly IAssetService assetService;
        private readonly IWatchlistService watchlistService;
        private readonly IOrderService orderService;

        public DashboardController(
            IPortfolioService portfolioService,
            IAssetService assetService,
            IWatchlistService watchlistService,
            IOrderService orderService)
        {
            this.portfolioService = portfolioService;
            this.assetService = assetService;
            this.watchlistService = watchlistService;
            this.orderService = orderService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.GetUserId()!;

            var model = new DashboardViewModel
            {
                Summary = await portfolioService.GetSummaryAsync(userId),
                RecentTransactions = await portfolioService.GetTransactionsAsync(userId, 5),
                TopGainers = await assetService.GetTopGainersAsync(5),
                Watchlist = await watchlistService.GetUserWatchlistAsync(userId),
                PendingOrdersCount = (await orderService.GetUserOrdersAsync(userId, OrderStatus.Pending)).Count()
            };

            return View(model);
        }
    }
}