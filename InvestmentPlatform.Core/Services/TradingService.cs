using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core.Services
{
    public class TradingService : ITradingService
    {
        private readonly IAssetRepository assetRepository;
        private readonly IWalletRepository walletRepository;
        private readonly IPortfolioRepository portfolioRepository;
        private readonly IOrderRepository orderRepository;
        private readonly ITransactionRepository transactionRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly TradingOptions options;
        private readonly ILogger<TradingService> logger;

        public TradingService(
            IAssetRepository assetRepository,
            IWalletRepository walletRepository,
            IPortfolioRepository portfolioRepository,
            IOrderRepository orderRepository,
            ITransactionRepository transactionRepository,
            IUnitOfWork unitOfWork,
            IOptions<TradingOptions> options,
            ILogger<TradingService> logger)
        {
            this.assetRepository = assetRepository;
            this.walletRepository = walletRepository;
            this.portfolioRepository = portfolioRepository;
            this.orderRepository = orderRepository;
            this.transactionRepository = transactionRepository;
            this.unitOfWork = unitOfWork;
            this.options = options.Value;
            this.logger = logger;
        }

        public async Task<ServiceResult<TradeResultDto>> PlaceMarketOrderAsync(string userId, int assetId, OrderSide side, decimal quantity)
        {
            if (quantity <= 0)
            {
                return Fail("Количеството трябва да е по-голямо от 0.");
            }

            if (quantity > options.MaxQuantityPerOrder)
            {
                return Fail($"Максималното количество за една поръчка е {options.MaxQuantityPerOrder:N0}.");
            }

            var asset = await assetRepository.GetByIdAsync(assetId);

            if (asset == null || !asset.IsActive)
            {
                return Fail("Активът не е намерен.");
            }

            if (asset.CurrentPrice <= 0)
            {
                return Fail("Няма налична цена за този актив.");
            }

            var order = new Order
            {
                UserId = userId,
                AssetId = asset.Id,
                Asset = asset,
                OrderType = OrderType.Market,
                OrderSide = side,
                Quantity = quantity,
                Status = OrderStatus.Pending
            };

            return await FillOrderAsync(order, asset.CurrentPrice);
        }

        public async Task<ServiceResult<TradeResultDto>> FillOrderAsync(Order order, decimal price)
        {
            if (order.Status != OrderStatus.Pending)
            {
                return Fail("Поръчката вече е обработена.");
            }

            if (price <= 0)
            {
                return Fail("Невалидна цена.");
            }

            var isNewOrder = order.Id == 0;
            var totalAmount = Math.Round(order.Quantity * price, 2, MidpointRounding.AwayFromZero);

            await using var dbTransaction = await unitOfWork.BeginTransactionAsync();

            try
            {
                var wallet = await walletRepository.GetByUserIdAsync(order.UserId);

                if (wallet == null)
                {
                    return Fail("Потребителят няма виртуален портфейл.");
                }

                var holding = await portfolioRepository.GetHoldingAsync(order.UserId, order.AssetId);
                decimal? realizedProfitLoss = null;

                // Всички проверки са ПРЕДИ промените – при отказ нищо не е променено
                if (order.OrderSide == OrderSide.Buy)
                {
                    if (wallet.Balance < totalAmount)
                    {
                        return Fail($"Недостатъчни средства. Необходими: {totalAmount:N2}, налични: {wallet.Balance:N2}.");
                    }

                    if (holding == null)
                    {
                        holding = new PortfolioHolding
                        {
                            UserId = order.UserId,
                            AssetId = order.AssetId,
                            Quantity = 0,
                            AveragePurchasePrice = 0
                        };

                        await portfolioRepository.AddAsync(holding);
                    }

                    // Нова средна цена = (стара стойност + нова покупка) / общо количество
                    var newQuantity = holding.Quantity + order.Quantity;
                    holding.AveragePurchasePrice = Math.Round(
                        (holding.Quantity * holding.AveragePurchasePrice + order.Quantity * price) / newQuantity, 4);
                    holding.Quantity = newQuantity;

                    wallet.Balance -= totalAmount;
                }
                else
                {
                    if (holding == null || holding.Quantity < order.Quantity)
                    {
                        return Fail($"Недостатъчна наличност. Притежавате {holding?.Quantity ?? 0:0.####} бр.");
                    }

                    // Реализирана печалба = (цена на продажба - средна покупна цена) * количество
                    realizedProfitLoss = Math.Round((price - holding.AveragePurchasePrice) * order.Quantity, 2);

                    holding.Quantity -= order.Quantity;
                    wallet.Balance += totalAmount;
                }

                var now = DateTime.UtcNow;
                holding.UpdatedAt = now;
                wallet.UpdatedAt = now;

                order.Status = OrderStatus.Filled;
                order.ExecutedPrice = price;
                order.ExecutedAt = now;

                if (isNewOrder)
                {
                    await orderRepository.AddAsync(order);
                }

                await transactionRepository.AddAsync(new Transaction
                {
                    UserId = order.UserId,
                    AssetId = order.AssetId,
                    Order = order,
                    TransactionType = order.OrderSide == OrderSide.Buy ? TransactionType.Buy : TransactionType.Sell,
                    Quantity = order.Quantity,
                    Price = price,
                    TotalAmount = totalAmount,
                    RealizedProfitLoss = realizedProfitLoss,
                    CreatedAt = now
                });

                await unitOfWork.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                logger.LogInformation("Изпълнена поръчка {OrderId}: {Side} {Quantity} x {Symbol} @ {Price}",
                    order.Id, order.OrderSide, order.Quantity, order.Asset?.Symbol, price);

                return ServiceResult<TradeResultDto>.Ok(new TradeResultDto
                {
                    OrderId = order.Id,
                    Symbol = order.Asset?.Symbol ?? string.Empty,
                    OrderSide = order.OrderSide,
                    Quantity = order.Quantity,
                    Price = price,
                    TotalAmount = totalAmount,
                    NewBalance = wallet.Balance,
                    RealizedProfitLoss = realizedProfitLoss
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                // Друга заявка е променила баланса/позицията/поръчката междувременно
                await dbTransaction.RollbackAsync();
                logger.LogWarning("Конфликт при едновременна промяна – поръчка {OrderId}", order.Id);
                return ServiceResult<TradeResultDto>.Conflict("Данните бяха променени междувременно. Моля, опитайте отново.");
            }
            catch (DbUpdateException ex)
            {
                // Нарушено ограничение в базата (check constraint, уникален индекс)
                await dbTransaction.RollbackAsync();
                logger.LogError(ex, "Грешка при запис на сделка – поръчка {OrderId}", order.Id);
                return ServiceResult<TradeResultDto>.Conflict("Сделката не можа да бъде записана. Моля, опитайте отново.");
            }
        }

        private static ServiceResult<TradeResultDto> Fail(string message)
            => ServiceResult<TradeResultDto>.Fail(message);
    }
}