using InvestmentPlatform.Data.Repositories;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace InvestmentPlatform.Data
{
    public static class DataServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IAssetRepository, AssetRepository>();
            services.AddScoped<IPriceHistoryRepository, PriceHistoryRepository>();
            services.AddScoped<IWalletRepository, WalletRepository>();
            services.AddScoped<IPortfolioRepository, PortfolioRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<IWatchlistRepository, WatchlistRepository>();
            services.AddScoped<IPriceAlertRepository, PriceAlertRepository>();
            services.AddScoped<IChatRepository, ChatRepository>();
            services.AddScoped<IKnowledgeRepository, KnowledgeRepository>();

            return services;
        }
    }
}