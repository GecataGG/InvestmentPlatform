using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(UserConstants.FirstNameMaxLength)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(UserConstants.LastNameMaxLength)]
        public string LastName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        // 1 : 1 – всеки потребител има един виртуален портфейл
        public Wallet? Wallet { get; set; }

        // 1 : N връзки
        public ICollection<PortfolioHolding> PortfolioHoldings { get; set; } = new HashSet<PortfolioHolding>();
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
        public ICollection<Watchlist> Watchlists { get; set; } = new HashSet<Watchlist>();
        public ICollection<PriceAlert> PriceAlerts { get; set; } = new HashSet<PriceAlert>();
        public ICollection<ChatConversation> ChatConversations { get; set; } = new HashSet<ChatConversation>();
    }
}