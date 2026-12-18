using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(UserId), nameof(UpdatedAt))]
    public class ChatConversation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        [Required]
        [MaxLength(ChatConstants.TitleMaxLength)]
        public string Title { get; set; } = "Нов разговор";

        public int? RelatedAssetId { get; set; }

        [ForeignKey(nameof(RelatedAssetId))]
        public Asset? RelatedAsset { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ChatMessage> Messages { get; set; } = new HashSet<ChatMessage>();
    }
}