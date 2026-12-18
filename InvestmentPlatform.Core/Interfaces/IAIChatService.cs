using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IAIChatService
    {
        Task<ServiceResult<ChatReplyDto>> SendMessageAsync(string userId, ChatRequestDto request, CancellationToken cancellationToken = default);

        Task<IEnumerable<ChatConversationDto>> GetConversationsAsync(string userId);

        Task<ChatConversationDto?> GetConversationAsync(string userId, int conversationId);

        Task<ServiceResult> DeleteConversationAsync(string userId, int conversationId);
    }
}