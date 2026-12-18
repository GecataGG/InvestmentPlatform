using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IChatRepository : IRepository<ChatConversation>
    {
        Task<IEnumerable<ChatConversation>> GetUserConversationsAsync(string userId, int take = 20);

        Task<ChatConversation?> GetConversationForUserAsync(int conversationId, string userId);

        Task<ChatConversation?> GetConversationWithMessagesAsync(int conversationId, string userId);

        /// Последните N съобщения – подават се на AI като контекст на разговора.
        Task<IEnumerable<ChatMessage>> GetRecentMessagesAsync(int conversationId, int count);

        Task AddMessageAsync(ChatMessage message);
    }
}