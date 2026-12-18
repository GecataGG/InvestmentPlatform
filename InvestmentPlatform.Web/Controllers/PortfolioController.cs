using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPlatform.Web.Controllers
{
    [Authorize]
    public class PortfolioController : Controller
    {
        private readonly IPortfolioService portfolioService;

        public PortfolioController(IPortfolioService portfolioService)
        {
            this.portfolioService = portfolioService;
        }

        public async Task<IActionResult> Index()
        {
            var summary = await portfolioService.GetSummaryAsync(User.GetUserId()!);
            return View(summary);
        }
    }
}