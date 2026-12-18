using System.Reflection;
using InvestmentPlatform.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data
{
    public class InvestmentPlatformDbContext : IdentityDbContext<ApplicationUser>
    {
        public InvestmentPlatformDbContext(DbContextOptions<InvestmentPlatformDbContext> options)
            : base(options)
        {
        }

        public DbSet<Asset> Assets { get; set; } = null!;
        public DbSet<PriceHistory> PriceHistories { get; set; } = null!;
        public DbSet<Wallet> Wallets { get; set; } = null!;
        public DbSet<PortfolioHolding> PortfolioHoldings { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;
        public DbSet<Watchlist> Watchlists { get; set; } = null!;
        public DbSet<WatchlistItem> WatchlistItems { get; set; } = null!;
        public DbSet<PriceAlert> PriceAlerts { get; set; } = null!;
        public DbSet<ChatConversation> ChatConversations { get; set; } = null!;
        public DbSet<ChatMessage> ChatMessages { get; set; } = null!;
        public DbSet<KnowledgeArticle> KnowledgeArticles { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Задължително първо – конфигурира таблиците на Identity
            base.OnModelCreating(builder);

            // Зарежда автоматично всички класове от папка Configurations
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}