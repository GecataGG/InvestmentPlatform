using InvestmentPlatform.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentPlatform.Data.Configurations
{
    public class ChatConversationConfiguration : IEntityTypeConfiguration<ChatConversation>
    {
        public void Configure(EntityTypeBuilder<ChatConversation> builder)
        {
            builder.HasOne(c => c.User)
                   .WithMany(u => u.ChatConversations)
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Ако активът бъде изтрит, разговорът остава, само връзката става NULL
            builder.HasOne(c => c.RelatedAsset)
                   .WithMany()
                   .HasForeignKey(c => c.RelatedAssetId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}