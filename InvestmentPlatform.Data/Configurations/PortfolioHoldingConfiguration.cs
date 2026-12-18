using InvestmentPlatform.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentPlatform.Data.Configurations
{
    public class PortfolioHoldingConfiguration : IEntityTypeConfiguration<PortfolioHolding>
    {
        public void Configure(EntityTypeBuilder<PortfolioHolding> builder)
        {
            builder.HasOne(h => h.User)
                   .WithMany(u => u.PortfolioHoldings)
                   .HasForeignKey(h => h.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Asset)
                   .WithMany(a => a.PortfolioHoldings)
                   .HasForeignKey(h => h.AssetId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                // Не може да се продаде повече, отколкото притежаваш
                t.HasCheckConstraint("CK_PortfolioHoldings_Quantity", "[Quantity] >= 0");
                t.HasCheckConstraint("CK_PortfolioHoldings_AvgPrice", "[AveragePurchasePrice] >= 0");
            });
        }
    }
}