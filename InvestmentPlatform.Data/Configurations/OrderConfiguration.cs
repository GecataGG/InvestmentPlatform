using InvestmentPlatform.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentPlatform.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasOne(o => o.User)
                   .WithMany(u => u.Orders)
                   .HasForeignKey(o => o.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Asset)
                   .WithMany(a => a.Orders)
                   .HasForeignKey(o => o.AssetId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Orders_Quantity", "[Quantity] > 0");

                // OrderType = 2 е Limit → LimitPrice е задължителна и > 0
                t.HasCheckConstraint("CK_Orders_LimitPrice",
                    "[OrderType] <> 2 OR ([LimitPrice] IS NOT NULL AND [LimitPrice] > 0)");
            });
        }
    }
}