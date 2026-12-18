using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Web.Infrastructure;
using InvestmentPlatform.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPlatform.Web.Controllers
{
    public class AssetsController : Controller
    {
        private readonly IAssetService assetService;
        private readonly IPortfolioService portfolioService;
        private readonly IWatchlistService watchlistService;

        public AssetsController(
            IAssetService assetService,
            IPortfolioService portfolioService,
            IWatchlistService watchlistService)
        {
            this.assetService = assetService;
            this.portfolioService = portfolioService;
            this.watchlistService = watchlistService;
        }

        // /Assets?search=apple&type=Stock
        public async Task<IActionResult> Index(string? search, AssetType? type)
        {
            var model = new AssetListViewModel
            {
                Search = search,
                Type = type,
                Assets = await assetService.SearchAsync(search, type)
            };

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var asset = await assetService.GetByIdAsync(id);

            if (asset == null)
            {
                return NotFound();
            }

            var model = new AssetDetailsViewModel
            {
                Asset = asset,
                TodayCandle = (await assetService.GetPriceHistoryAsync(asset.Id, 1)).LastOrDefault(),
                Trade = new TradeInputModel
                {
                    AssetId = asset.Id,
                    Quantity = 1,
                    LimitPrice = Math.Round(asset.CurrentPrice, 2)
                }
            };

            var userId = User.GetUserId();

            if (userId != null)
            {
                var summary = await portfolioService.GetSummaryAsync(userId);

                model.CashBalance = summary.CashBalance;
                model.Position = summary.Holdings.FirstOrDefault(h => h.AssetId == asset.Id);
                model.IsInWatchlist = await watchlistService.IsInWatchlistAsync(userId, asset.Id);
            }

            return View(model);
        }

        // JSON за подсказките в търсачката: /Assets/Search?term=app
        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            var results = await assetService.AutocompleteAsync(term);
            return Json(results);
        }
    }
}