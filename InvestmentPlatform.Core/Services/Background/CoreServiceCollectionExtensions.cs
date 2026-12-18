using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Core.Services;
using InvestmentPlatform.Core.Services.Background;
using InvestmentPlatform.Core.Services.Providers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core
{
    public static class CoreServiceCollectionExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Настройки от appsettings.json
            services.Configure<TradingOptions>(configuration.GetSection(TradingOptions.SectionName));
            services.Configure<MarketDataOptions>(configuration.GetSection(MarketDataOptions.SectionName));
            services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));

            // Бизнес услуги
            services.AddScoped<IAssetService, AssetService>();
            services.AddScoped<IMarketDataService, MarketDataService>();
            services.AddScoped<IWalletService, WalletService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IPortfolioService, PortfolioService>();
            services.AddScoped<ITradingService, TradingService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IWatchlistService, WatchlistService>();
            services.AddScoped<IPriceAlertService, PriceAlertService>();

            // AI асистент
            services.AddScoped<IKnowledgeService, KnowledgeService>();
            services.AddScoped<IAIChatService, AIChatService>();
            services.AddSingleton<IAIProvider, ClaudeAIProvider>();

            // Доставчик на пазарни данни – избира се от настройката MarketData:Provider
            var provider = configuration[$"{MarketDataOptions.SectionName}:Provider"];

            if (string.Equals(provider, "Finnhub", StringComparison.OrdinalIgnoreCase))
            {
                services.AddHttpClient<IMarketDataProvider, FinnhubMarketDataProvider>((serviceProvider, client) =>
                {
                    var options = serviceProvider.GetRequiredService<IOptions<MarketDataOptions>>().Value;

                    client.BaseAddress = new Uri(options.BaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(10);
                    client.DefaultRequestHeaders.Add("X-Finnhub-Token", options.ApiKey ?? string.Empty);
                });
            }
            else
            {
                services.AddSingleton<IMarketDataProvider, FakeMarketDataProvider>();
            }

            // Фонови процеси
            services.AddHostedService<PriceUpdateBackgroundService>();
            services.AddHostedService<OrderExecutionBackgroundService>();

            return services;
        }
    }
}