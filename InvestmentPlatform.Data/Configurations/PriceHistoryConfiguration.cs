using InvestmentPlatform.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentPlatform.Data.Configurations
{
    public class PriceHistoryConfiguration : IEntityTypeConfiguration<PriceHistory>
    {
        public void Configure(EntityTypeBuilder<PriceHistory> builder)
        {
            // Историята на цените принадлежи на актива
            builder.HasOne(p => p.Asset)
                   .WithMany(a => a.PriceHistory)
                   .HasForeignKey(p => p.AssetId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_PriceHistories_Prices",
                    "[Open] >= 0 AND [High] >= 0 AND [Low] >= 0 AND [Close] >= 0");
                t.HasCheckConstraint("CK_PriceHistories_HighLow", "[High] >= [Low]");
                t.HasCheckConstraint("CK_PriceHistories_Volume", "[Volume] >= 0");
            });
        }
    }
}