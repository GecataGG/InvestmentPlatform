using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Web.ViewModels
{
    public class AssetDetailsViewModel
    {
        public AssetDto Asset { get; set; } = new();
        public TradeInputModel Trade { get; set; } = new();

        // Днешната свещ (отваряне, макс., мин.) – за таблицата с показатели
        public DailyCandleDto? TodayCandle { get; set; }

        // Попълват се само за влезли потребители
        public bool IsInWatchlist { get; set; }
        public decimal CashBalance { get; set; }
        public HoldingDto? Position { get; set; }
    }
}