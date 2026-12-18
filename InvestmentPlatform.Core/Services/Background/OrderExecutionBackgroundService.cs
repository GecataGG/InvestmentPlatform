using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core.Services.Background
{
    // Проверява чакащите Limit поръчки и ги изпълнява при достигнато условие
    public class OrderExecutionBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory scopeFactory;
        private readonly TradingOptions options;
        private readonly ILogger<OrderExecutionBackgroundService> logger;

        public OrderExecutionBackgroundService(
            IServiceScopeFactory scopeFactory,
            IOptions<TradingOptions> options,
            ILogger<OrderExecutionBackgroundService> logger)
        {
            this.scopeFactory = scopeFactory;
            this.options = options.Value;
            this.logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var interval = TimeSpan.FromSeconds(Math.Max(5, options.OrderCheckIntervalSeconds));
            using var timer = new PeriodicTimer(interval);

            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    try
                    {
                        await ProcessPendingOrdersAsync(stoppingToken);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        logger.LogError(ex, "Грешка при обработка на чакащите поръчки");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Приложението спира – нормално прекратяване
            }
        }

        private async Task ProcessPendingOrdersAsync(CancellationToken stoppingToken)
        {
            List<int> orderIds;

            // Отделен scope само за да вземем списъка с чакащи поръчки
            using (var scope = scopeFactory.CreateScope())
            {
                var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
                orderIds = (await orderService.GetPendingLimitOrderIdsAsync()).ToList();
            }

            var executed = 0;

            foreach (var orderId in orderIds)
            {
                stoppingToken.ThrowIfCancellationRequested();

                try
                {
                    // Всяка поръчка се обработва в собствен scope (нов DbContext),
                    // за да не влияе грешка в една поръчка на останалите
                    using var scope = scopeFactory.CreateScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

                    if (await orderService.TryExecuteLimitOrderAsync(orderId))
                    {
                        executed++;
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Грешка при обработка на поръчка {OrderId}", orderId);
                }
            }

            if (executed > 0)
            {
                logger.LogInformation("Изпълнени Limit поръчки: {Count} от {Total}", executed, orderIds.Count);
            }
        }
    }
}