using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(WatchlistId), nameof(AssetId), IsUnique = true)]
    public class WatchlistItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int WatchlistId { get; set; }

        [ForeignKey(nameof(WatchlistId))]
        public Watchlist Watchlist { get; set; } = null!;

        [Required]
        public int AssetId { get; set; }

        [ForeignKey(nameof(AssetId))]
        public Asset Asset { get; set; } = null!;

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}