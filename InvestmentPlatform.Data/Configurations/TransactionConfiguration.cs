using InvestmentPlatform.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentPlatform.Data.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasOne(t => t.User)
                   .WithMany(u => u.Transactions)
                   .HasForeignKey(t => t.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Asset)
                   .WithMany(a => a.Transactions)
                   .HasForeignKey(t => t.AssetId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 1 : 0..1 – една поръчка създава най-много една транзакция
            builder.HasOne(t => t.Order)
                   .WithOne(o => o.Transaction)
                   .HasForeignKey<Transaction>(t => t.OrderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Transactions_Quantity", "[Quantity] > 0");
                t.HasCheckConstraint("CK_Transactions_Price", "[Price] > 0");
                t.HasCheckConstraint("CK_Transactions_TotalAmount", "[TotalAmount] >= 0");
            });
        }
    }
}