using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    public class ChatConversationDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
        public List<ChatMessageDto> Messages { get; set; } = new();
    }

    public class ChatMessageDto
    {
        public int Id { get; set; }
        public ChatRole Role { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? Sources { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}