using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Web.Infrastructure;
using InvestmentPlatform.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPlatform.Web.Controllers
{
    [Authorize]
    public class TradingController : Controller
    {
        private readonly ITradingService tradingService;
        private readonly IOrderService orderService;

        public TradingController(ITradingService tradingService, IOrderService orderService)
        {
            this.tradingService = tradingService;
            this.orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> Place([Bind(Prefix = "Trade")] TradeInputModel input)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Невалидни данни.";

                return RedirectToAction("Details", "Assets", new { id = input.AssetId });
            }

            var userId = User.GetUserId()!;

            if (input.OrderType == OrderType.Market)
            {
                var result = await tradingService.PlaceMarketOrderAsync(userId, input.AssetId, input.OrderSide, input.Quantity);

                if (result.Success)
                {
                    var trade = result.Data!;
                    var action = trade.OrderSide == OrderSide.Buy ? "покупка" : "продажба";
                    var message = $"Успешна {action}: {DisplayHelpers.Quantity(trade.Quantity)} бр. {trade.Symbol} " +
                                  $"по {DisplayHelpers.Money(trade.Price)} (общо {DisplayHelpers.Money(trade.TotalAmount)}).";

                    if (trade.RealizedProfitLoss.HasValue)
                    {
                        message += $" Реализиран резултат: {DisplayHelpers.SignedMoney(trade.RealizedProfitLoss.Value)}.";
                    }

                    TempData["Success"] = message;
                }
                else
                {
                    TempData["Error"] = result.ErrorMessage;
                }
            }
            else
            {
                if (input.LimitPrice is not > 0)
                {
                    TempData["Error"] = "Въведете лимитна цена.";
                    return RedirectToAction("Details", "Assets", new { id = input.AssetId });
                }

                var result = await orderService.PlaceLimitOrderAsync(userId, new CreateOrderDto
                {
                    AssetId = input.AssetId,
                    OrderType = OrderType.Limit,
                    OrderSide = input.OrderSide,
                    Quantity = input.Quantity,
                    LimitPrice = input.LimitPrice
                });

                if (result.Success)
                {
                    TempData["Success"] = "Лимитираната поръчка е създадена. Тя ще се изпълни автоматично, когато цената достигне " +
                                          $"{DisplayHelpers.Money(input.LimitPrice.Value)}.";
                }
                else
                {
                    TempData["Error"] = result.ErrorMessage;
                }
            }

            return RedirectToAction("Details", "Assets", new { id = input.AssetId });
        }
    }
}