using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Data.Repositories
{
    public class ChatRepository : Repository<ChatConversation>, IChatRepository
    {
        public ChatRepository(InvestmentPlatformDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ChatConversation>> GetUserConversationsAsync(string userId, int take = 20)
            => await DbSet
                .AsNoTracking()
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.UpdatedAt)
                .Take(take)
                .ToListAsync();

        public async Task<ChatConversation?> GetConversationForUserAsync(int conversationId, string userId)
            => await DbSet.FirstOrDefaultAsync(c => c.Id == conversationId && c.UserId == userId);

        public async Task<ChatConversation?> GetConversationWithMessagesAsync(int conversationId, string userId)
            => await DbSet
                .AsNoTracking()
                .Include(c => c.Messages.OrderBy(m => m.CreatedAt))
                .FirstOrDefaultAsync(c => c.Id == conversationId && c.UserId == userId);

        public async Task<IEnumerable<ChatMessage>> GetRecentMessagesAsync(int conversationId, int count)
        {
            var messages = await Context.ChatMessages
                .AsNoTracking()
                .Where(m => m.ConversationId == conversationId)
                .OrderByDescending(m => m.CreatedAt)
                .Take(count)
                .ToListAsync();

            // връщаме ги в хронологичен ред – от най-старото към най-новото
            messages.Reverse();
            return messages;
        }

        public async Task AddMessageAsync(ChatMessage message)
            => await Context.ChatMessages.AddAsync(message);
    }
}