using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Web.Infrastructure;
using InvestmentPlatform.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPlatform.Web.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IOrderService orderService;
        private readonly IPortfolioService portfolioService;

        public OrdersController(IOrderService orderService, IPortfolioService portfolioService)
        {
            this.orderService = orderService;
            this.portfolioService = portfolioService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.GetUserId()!;
            var orders = (await orderService.GetUserOrdersAsync(userId)).ToList();

            var model = new OrdersViewModel
            {
                Pending = orders.Where(o => o.Status == OrderStatus.Pending).ToList(),
                History = orders.Where(o => o.Status != OrderStatus.Pending).ToList(),
                Transactions = await portfolioService.GetTransactionsAsync(userId)
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await orderService.CancelOrderAsync(User.GetUserId()!, id);

            if (result.Success)
            {
                TempData["Success"] = "Поръчката е отменена.";
            }
            else
            {
                TempData["Error"] = result.ErrorMessage;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}