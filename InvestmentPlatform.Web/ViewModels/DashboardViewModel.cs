using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Web.ViewModels
{
    public class DashboardViewModel
    {
        public PortfolioSummaryDto Summary { get; set; } = new();
        public IEnumerable<TransactionDto> RecentTransactions { get; set; } = Enumerable.Empty<TransactionDto>();
        public IEnumerable<AssetDto> TopGainers { get; set; } = Enumerable.Empty<AssetDto>();
        public WatchlistDto Watchlist { get; set; } = new();
        public int PendingOrdersCount { get; set; }
    }
}