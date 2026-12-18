using InvestmentPlatform.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentPlatform.Data.Configurations
{
    public class WatchlistItemConfiguration : IEntityTypeConfiguration<WatchlistItem>
    {
        public void Configure(EntityTypeBuilder<WatchlistItem> builder)
        {
            // Изтриеш ли списъка – изтриват се и елементите му
            builder.HasOne(i => i.Watchlist)
                   .WithMany(w => w.Items)
                   .HasForeignKey(i => i.WatchlistId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(i => i.Asset)
                   .WithMany(a => a.WatchlistItems)
                   .HasForeignKey(i => i.AssetId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}