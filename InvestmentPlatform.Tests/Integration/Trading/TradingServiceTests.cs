using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.Services;
using InvestmentPlatform.Data;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Data.Repositories;
using InvestmentPlatform.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using static InvestmentPlatform.Tests.Common.TestDataBuilder;

namespace InvestmentPlatform.Tests.Integration.Trading
{
    public class TradingServiceTests : IDisposable
    {
        private readonly TestDbContextFactory factory = new();

        public void Dispose() => factory.Dispose();

        private static TradingService CreateService(InvestmentPlatformDbContext context) => new(
            new AssetRepository(context),
            new WalletRepository(context),
            new PortfolioRepository(context),
            new OrderRepository(context),
            new TransactionRepository(context),
            new UnitOfWork(context),
            Options.Create(new TradingOptions()),
            NullLogger<TradingService>.Instance);

        private async Task<string> CreateUserAsync(decimal balance)
        {
            using var context = factory.CreateContext();
            return await CreateUserWithWalletAsync(context, balance);
        }

        private async Task SetPriceAsync(decimal price)
        {
            using var context = factory.CreateContext();
            await SetAssetPriceAsync(context, AppleAssetId, price);
        }

        private async Task<bool> TradeAsync(string userId, OrderSide side, decimal quantity)
        {
            using var context = factory.CreateContext();
            var result = await CreateService(context).PlaceMarketOrderAsync(userId, AppleAssetId, side, quantity);
            return result.Success;
        }

        [Fact]
        public async Task Buy_WithEnoughBalance_DecreasesBalanceAndCreatesHolding()
        {
            var userId = await CreateUserAsync(10000m);

            Assert.True(await TradeAsync(userId, OrderSide.Buy, 10));   // 10 x 270 = 2700

            using var verify = factory.CreateContext();
            var wallet = await verify.Wallets.SingleAsync(w => w.UserId == userId);
            var holding = await verify.PortfolioHoldings.SingleAsync(h => h.UserId == userId);
            var order = await verify.Orders.SingleAsync(o => o.UserId == userId);

            Assert.Equal(7300m, wallet.Balance);
            Assert.Equal(10m, holding.Quantity);
            Assert.Equal(270m, holding.AveragePurchasePrice);
            Assert.Equal(OrderStatus.Filled, order.Status);
            Assert.Equal(1, await verify.Transactions.CountAsync(t => t.UserId == userId));
        }

        [Fact]
        public async Task Buy_WithInsufficientBalance_FailsAndChangesNothing()
        {
            var userId = await CreateUserAsync(100m);

            using (var context = factory.CreateContext())
            {
                var result = await CreateService(context).PlaceMarketOrderAsync(userId, AppleAssetId, OrderSide.Buy, 1);

                Assert.False(result.Success);
                Assert.Contains("Недостатъчни средства", result.ErrorMessage);
            }

            using var verify = factory.CreateContext();
            Assert.Equal(100m, (await verify.Wallets.SingleAsync(w => w.UserId == userId)).Balance);
            Assert.False(await verify.Orders.AnyAsync(o => o.UserId == userId));
            Assert.False(await verify.Transactions.AnyAsync(t => t.UserId == userId));
        }

        [Fact]
        public async Task Sell_MoreThanOwned_Fails()
        {
            var userId = await CreateUserAsync(10000m);
            await TradeAsync(userId, OrderSide.Buy, 2);

            Assert.False(await TradeAsync(userId, OrderSide.Sell, 5));

            using var verify = factory.CreateContext();
            Assert.Equal(2m, (await verify.PortfolioHoldings.SingleAsync(h => h.UserId == userId)).Quantity);
        }

        [Fact]
        public async Task Sell_CalculatesRealizedProfitAndReturnsMoney()
        {
            var userId = await CreateUserAsync(10000m);
            await TradeAsync(userId, OrderSide.Buy, 10);   // -2700 → 7300
            await SetPriceAsync(300m);

            Assert.True(await TradeAsync(userId, OrderSide.Sell, 4));   // +1200 → 8500, печалба (300-270)*4 = 120

            using var verify = factory.CreateContext();
            var sale = await verify.Transactions.SingleAsync(t => t.UserId == userId && t.TransactionType == TransactionType.Sell);

            Assert.Equal(120m, sale.RealizedProfitLoss);
            Assert.Equal(8500m, (await verify.Wallets.SingleAsync(w => w.UserId == userId)).Balance);
            Assert.Equal(6m, (await verify.PortfolioHoldings.SingleAsync(h => h.UserId == userId)).Quantity);
        }

        [Fact]
        public async Task Buy_Twice_RecalculatesAveragePrice()
        {
            var userId = await CreateUserAsync(10000m);
            await TradeAsync(userId, OrderSide.Buy, 10);   // 10 x 270
            await SetPriceAsync(300m);
            await TradeAsync(userId, OrderSide.Buy, 10);   // 10 x 300 → средна 285

            using var verify = factory.CreateContext();
            var holding = await verify.PortfolioHoldings.SingleAsync(h => h.UserId == userId);

            Assert.Equal(20m, holding.Quantity);
            Assert.Equal(285m, holding.AveragePurchasePrice);
        }

        [Fact]
        public async Task FillOrder_AlreadyFilled_IsNotExecutedTwice()
        {
            var userId = await CreateUserAsync(10000m);

            using (var context = factory.CreateContext())
            {
                var order = new Order
                {
                    UserId = userId,
                    AssetId = AppleAssetId,
                    OrderType = OrderType.Limit,
                    OrderSide = OrderSide.Buy,
                    Quantity = 1,
                    LimitPrice = 270m,
                    Status = OrderStatus.Filled
                };

                context.Orders.Add(order);
                await context.SaveChangesAsync();

                var result = await CreateService(context).FillOrderAsync(order, 270m);
                Assert.False(result.Success);
            }

            using var verify = factory.CreateContext();
            Assert.Equal(10000m, (await verify.Wallets.SingleAsync(w => w.UserId == userId)).Balance);
            Assert.False(await verify.Transactions.AnyAsync(t => t.UserId == userId));
        }
    }
}