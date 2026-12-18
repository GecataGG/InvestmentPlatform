using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    public interface IKnowledgeRepository : IRepository<KnowledgeArticle>
    {
        Task<IEnumerable<KnowledgeArticle>> GetPublishedAsync();

        Task<IEnumerable<KnowledgeArticle>> GetByCategoryAsync(string category);
    }
}