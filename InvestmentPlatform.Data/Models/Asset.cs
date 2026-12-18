using System.ComponentModel.DataAnnotations;
using InvestmentPlatform.Data.Models.Enums;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(Symbol), IsUnique = true)]
    [Index(nameof(Name))]
    public class Asset
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(AssetConstants.SymbolMaxLength)]
        public string Symbol { get; set; } = string.Empty;          // AAPL

        [Required]
        [MaxLength(AssetConstants.NameMaxLength)]
        public string Name { get; set; } = string.Empty;            // Apple Inc.

        [MaxLength(AssetConstants.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public AssetType AssetType { get; set; }                    // Stock / ETF

        [Required]
        [MaxLength(AssetConstants.ExchangeMaxLength)]
        public string Exchange { get; set; } = string.Empty;        // NASDAQ / NYSE / AMEX

        [MaxLength(AssetConstants.SectorMaxLength)]
        public string? Sector { get; set; }                         // Technology

        [Required]
        [MaxLength(AssetConstants.CurrencyLength)]
        public string Currency { get; set; } = MoneyConstants.DefaultCurrency;

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal CurrentPrice { get; set; }

        [Precision(MoneyConstants.PricePrecision, MoneyConstants.PriceScale)]
        public decimal PreviousClose { get; set; }                  // за % промяна за деня

        public DateTime? PriceUpdatedAt { get; set; }

        [MaxLength(AssetConstants.LogoUrlMaxLength)]
        public string? LogoUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<PriceHistory> PriceHistory { get; set; } = new HashSet<PriceHistory>();
        public ICollection<PortfolioHolding> PortfolioHoldings { get; set; } = new HashSet<PortfolioHolding>();
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
        public ICollection<WatchlistItem> WatchlistItems { get; set; } = new HashSet<WatchlistItem>();
        public ICollection<PriceAlert> PriceAlerts { get; set; } = new HashSet<PriceAlert>();
    }
}