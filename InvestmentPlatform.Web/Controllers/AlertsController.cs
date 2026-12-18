using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Web.Infrastructure;
using InvestmentPlatform.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPlatform.Web.Controllers
{
    [Authorize]
    public class AlertsController : Controller
    {
        private readonly IPriceAlertService priceAlertService;
        private readonly IAssetService assetService;

        public AlertsController(IPriceAlertService priceAlertService, IAssetService assetService)
        {
            this.priceAlertService = priceAlertService;
            this.assetService = assetService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AlertsViewModel
            {
                Alerts = await priceAlertService.GetUserAlertsAsync(User.GetUserId()!),
                Assets = await assetService.SearchAsync(null)
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind(Prefix = "NewAlert")] CreatePriceAlertDto input, string? returnUrl)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Невалидни данни.";
            }
            else
            {
                var result = await priceAlertService.CreateAsync(User.GetUserId()!, input);

                if (result.Success)
                {
                    TempData["Success"] = "Ценовото известие е създадено.";
                }
                else
                {
                    TempData["Error"] = result.ErrorMessage;
                }
            }

            // Само локални адреси – защита от пренасочване към чужд сайт
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await priceAlertService.DeleteAsync(User.GetUserId()!, id);

            if (!result.Success)
            {
                TempData["Error"] = result.ErrorMessage;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}