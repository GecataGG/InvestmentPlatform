using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Common;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository orderRepository;
        private readonly IAssetRepository assetRepository;
        private readonly IWalletService walletService;
        private readonly IPortfolioService portfolioService;
        private readonly ITradingService tradingService;
        private readonly IUnitOfWork unitOfWork;
        private readonly TradingOptions options;
        private readonly ILogger<OrderService> logger;

        public OrderService(
            IOrderRepository orderRepository,
            IAssetRepository assetRepository,
            IWalletService walletService,
            IPortfolioService portfolioService,
            ITradingService tradingService,
            IUnitOfWork unitOfWork,
            IOptions<TradingOptions> options,
            ILogger<OrderService> logger)
        {
            this.orderRepository = orderRepository;
            this.assetRepository = assetRepository;
            this.walletService = walletService;
            this.portfolioService = portfolioService;
            this.tradingService = tradingService;
            this.unitOfWork = unitOfWork;
            this.options = options.Value;
            this.logger = logger;
        }

        // Limit Buy: изпълнява се, когато цената падне до или под лимита
        // Limit Sell: изпълнява се, когато цената се покачи до или над лимита
        public static bool ShouldExecute(OrderSide side, decimal limitPrice, decimal currentPrice)
        {
            if (currentPrice <= 0)
            {
                return false;
            }

            return side == OrderSide.Buy
                ? currentPrice <= limitPrice
                : currentPrice >= limitPrice;
        }

        public async Task<ServiceResult<int>> PlaceLimitOrderAsync(string userId, CreateOrderDto dto)
        {
            if (dto.OrderType != OrderType.Limit)
            {
                return ServiceResult<int>.Fail("Този метод приема само лимитирани поръчки.");
            }

            if (dto.Quantity <= 0 || dto.Quantity > options.MaxQuantityPerOrder)
            {
                return ServiceResult<int>.Fail("Невалидно количество.");
            }

            if (dto.LimitPrice is not > 0)
            {
                return ServiceResult<int>.Fail("Лимитната цена трябва да е по-голяма от 0.");
            }

            var asset = await assetRepository.GetByIdAsync(dto.AssetId);

            if (asset == null || !asset.IsActive)
            {
                return ServiceResult<int>.Fail("Активът не е намерен.");
            }

            var limitPrice = dto.LimitPrice.Value;

            if (dto.OrderSide == OrderSide.Buy)
            {
                var estimatedCost = Math.Round(dto.Quantity * limitPrice, 2);
                var balance = await walletService.GetBalanceAsync(userId);

                // Средства, които вече са "заети" от други чакащи Limit Buy поръчки
                var reservedFunds = await orderRepository.AllAsNoTracking()
                    .Where(o => o.UserId == userId
                             && o.Status == OrderStatus.Pending
                             && o.OrderType == OrderType.Limit
                             && o.OrderSide == OrderSide.Buy)
                    .SumAsync(o => o.Quantity * (o.LimitPrice ?? 0));

                if (balance - reservedFunds < estimatedCost)
                {
                    return ServiceResult<int>.Fail(
                        $"Недостатъчни средства. Необходими: {estimatedCost:N2}, свободни: {balance - reservedFunds:N2}.");
                }
            }
            else
            {
                var owned = await portfolioService.GetHoldingQuantityAsync(userId, asset.Id);

                // Акции, които вече са "заети" от други чакащи Limit Sell поръчки
                var reservedQuantity = await orderRepository.AllAsNoTracking()
                    .Where(o => o.UserId == userId
                             && o.AssetId == asset.Id
                             && o.Status == OrderStatus.Pending
                             && o.OrderType == OrderType.Limit
                             && o.OrderSide == OrderSide.Sell)
                    .SumAsync(o => o.Quantity);

                if (owned - reservedQuantity < dto.Quantity)
                {
                    return ServiceResult<int>.Fail(
                        $"Недостатъчна наличност. Свободни за продажба: {owned - reservedQuantity:0.####} бр.");
                }
            }

            var order = new Order
            {
                UserId = userId,
                AssetId = asset.Id,
                OrderType = OrderType.Limit,
                OrderSide = dto.OrderSide,
                Quantity = dto.Quantity,
                LimitPrice = limitPrice,
                Status = OrderStatus.Pending
            };

            await orderRepository.AddAsync(order);
            await unitOfWork.SaveChangesAsync();

            logger.LogInformation("Създадена Limit поръчка {OrderId}: {Side} {Quantity} x {Symbol} @ {Limit}",
                order.Id, order.OrderSide, order.Quantity, asset.Symbol, limitPrice);

            return ServiceResult<int>.Ok(order.Id);
        }

        public async Task<ServiceResult> CancelOrderAsync(string userId, int orderId)
        {
            // Търсим поръчката САМО сред поръчките на този потребител
            var order = await orderRepository.GetUserOrderAsync(orderId, userId);

            if (order == null)
            {
                return ServiceResult.Fail("Поръчката не е намерена.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                return ServiceResult.Fail("Само чакащи поръчки могат да бъдат отменени.");
            }

            order.Status = OrderStatus.Cancelled;
            order.CancelledAt = DateTime.UtcNow;

            try
            {
                await unitOfWork.SaveChangesAsync();
                return ServiceResult.Ok();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Фоновият процес е изпълнил поръчката точно в този момент
                return ServiceResult.Conflict("Поръчката току-що беше обработена. Обновете страницата.");
            }
        }

        public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(string userId, OrderStatus? status = null)
        {
            var orders = await orderRepository.GetUserOrdersAsync(userId, status);
            return orders.Select(o => o.ToDto()).ToList();
        }

        public async Task<IEnumerable<int>> GetPendingLimitOrderIdsAsync()
            => await orderRepository.AllAsNoTracking()
                .Where(o => o.Status == OrderStatus.Pending && o.OrderType == OrderType.Limit)
                .OrderBy(o => o.CreatedAt)
                .Select(o => o.Id)
                .ToListAsync();

        public async Task<bool> TryExecuteLimitOrderAsync(int orderId)
        {
            var order = await orderRepository.All()
                .Include(o => o.Asset)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null
                || order.Status != OrderStatus.Pending
                || order.OrderType != OrderType.Limit
                || order.LimitPrice == null)
            {
                return false;
            }

            var currentPrice = order.Asset.CurrentPrice;

            if (!ShouldExecute(order.OrderSide, order.LimitPrice.Value, currentPrice))
            {
                return false;
            }

            // Изпълняваме по текущата цена – тя е равна или по-добра от лимита
            var result = await tradingService.FillOrderAsync(order, currentPrice);

            if (result.Success)
            {
                return true;
            }

            if (result.IsConflict)
            {
                // Нищо не е записано – ще се опита отново при следващата проверка
                return false;
            }

            // Бизнес отказ (недостатъчни средства/наличност) – поръчката става Rejected
            order.Status = OrderStatus.Rejected;
            order.RejectionReason = Truncate(result.ErrorMessage, EntityValidationConstants.OrderConstants.RejectionReasonMaxLength);

            try
            {
                await unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Потребителят е отменил поръчката междувременно – нищо не правим
            }

            logger.LogInformation("Отказана Limit поръчка {OrderId}: {Reason}", order.Id, order.RejectionReason);
            return false;
        }

        private static string? Truncate(string? value, int maxLength)
            => value == null || value.Length <= maxLength ? value : value[..maxLength];
    }
}