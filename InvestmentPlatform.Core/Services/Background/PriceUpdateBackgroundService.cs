using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core.Services.Background
{
    // Обновява цените на всички активи на всеки N секунди
    public class PriceUpdateBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory scopeFactory;
        private readonly MarketDataOptions options;
        private readonly ILogger<PriceUpdateBackgroundService> logger;

        public PriceUpdateBackgroundService(
            IServiceScopeFactory scopeFactory,
            IOptions<MarketDataOptions> options,
            ILogger<PriceUpdateBackgroundService> logger)
        {
            this.scopeFactory = scopeFactory;
            this.options = options.Value;
            this.logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var interval = TimeSpan.FromSeconds(Math.Max(5, options.UpdateIntervalSeconds));
            using var timer = new PeriodicTimer(interval);

            try
            {
                do
                {
                    try
                    {
                        using var scope = scopeFactory.CreateScope();
                        var marketDataService = scope.ServiceProvider.GetRequiredService<IMarketDataService>();

                        await marketDataService.UpdateAllPricesAsync(stoppingToken);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        // Грешка в един цикъл не трябва да спира процеса завинаги
                        logger.LogError(ex, "Грешка при обновяване на цените");
                    }
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException)
            {
                // Приложението спира – нормално прекратяване
            }
        }
    }
}