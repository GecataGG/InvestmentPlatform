using InvestmentPlatform.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentPlatform.Data.Configurations
{
    public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            // 1 : 1 – User има един Wallet
            builder.HasOne(w => w.User)
                   .WithOne(u => u.Wallet)
                   .HasForeignKey<Wallet>(w => w.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t =>
            {
                // Балансът никога не може да стане отрицателен – защита на ниво база
                t.HasCheckConstraint("CK_Wallets_Balance", "[Balance] >= 0");
                t.HasCheckConstraint("CK_Wallets_InitialBalance", "[InitialBalance] >= 0");
            });
        }
    }
}