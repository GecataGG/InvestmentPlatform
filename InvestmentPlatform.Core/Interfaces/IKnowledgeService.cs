using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IKnowledgeService
    {
        // RAG търсене – най-подходящите учебни статии за даден въпрос
        Task<IEnumerable<KnowledgeArticleDto>> SearchAsync(string query, int take = 3);

        Task<IEnumerable<KnowledgeArticleDto>> GetAllAsync();
    }
}