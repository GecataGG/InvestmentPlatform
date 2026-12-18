using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPlatform.Web.Controllers
{
    [Authorize]
    public class WatchlistController : Controller
    {
        private readonly IWatchlistService watchlistService;

        public WatchlistController(IWatchlistService watchlistService)
        {
            this.watchlistService = watchlistService;
        }

        public async Task<IActionResult> Index()
        {
            var model = await watchlistService.GetUserWatchlistAsync(User.GetUserId()!);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Toggle(int assetId, string? returnUrl)
        {
            var result = await watchlistService.ToggleAsync(User.GetUserId()!, assetId);

            if (result.Success)
            {
                TempData["Success"] = result.Data
                    ? "Активът е добавен в списъка за наблюдение."
                    : "Активът е премахнат от списъка за наблюдение.";
            }
            else
            {
                TempData["Error"] = result.ErrorMessage;
            }

            return RedirectBack(returnUrl, assetId);
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int assetId)
        {
            var result = await watchlistService.RemoveAssetAsync(User.GetUserId()!, assetId);

            if (!result.Success)
            {
                TempData["Error"] = result.ErrorMessage;
            }

            return RedirectToAction(nameof(Index));
        }

        private IActionResult RedirectBack(string? returnUrl, int assetId)
        {
            // Само локални адреси – защита от пренасочване към чужд сайт
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Details", "Assets", new { id = assetId });
        }
    }
}