using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InvestmentPlatform.Data.Models.Enums;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ConversationId { get; set; }

        [ForeignKey(nameof(ConversationId))]
        public ChatConversation Conversation { get; set; } = null!;

        [Required]
        public ChatRole Role { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        [MaxLength(ChatConstants.SourcesMaxLength)]
        public string? Sources { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}