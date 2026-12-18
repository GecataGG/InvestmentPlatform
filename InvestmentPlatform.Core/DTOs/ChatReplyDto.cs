namespace InvestmentPlatform.Core.DTOs
{
    public class ChatReplyDto
    {
        public int ConversationId { get; set; }
        public string ConversationTitle { get; set; } = string.Empty;
        public string Reply { get; set; } = string.Empty;

        // Заглавията на учебните материали, свързани с въпроса
        public List<string> Sources { get; set; } = new();

        // true, когато няма API ключ и отговорът е директно от учебните статии
        public bool IsDemoMode { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}