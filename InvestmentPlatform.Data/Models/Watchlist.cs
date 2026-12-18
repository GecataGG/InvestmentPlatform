using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    public class Watchlist
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        [Required]
        [MaxLength(WatchlistConstants.NameMaxLength)]
        public string Name { get; set; } = "My Watchlist";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<WatchlistItem> Items { get; set; } = new HashSet<WatchlistItem>();
    }
}