using System.Text.RegularExpressions;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;

namespace InvestmentPlatform.Core.Services
{
    public class KnowledgeService : IKnowledgeService
    {
        private readonly IKnowledgeRepository knowledgeRepository;

        public KnowledgeService(IKnowledgeRepository knowledgeRepository)
        {
            this.knowledgeRepository = knowledgeRepository;
        }

        public async Task<IEnumerable<KnowledgeArticleDto>> SearchAsync(string query, int take = 3)
        {
            var articles = await knowledgeRepository.GetPublishedAsync();
            return Rank(articles, query, take).Select(ToDto).ToList();
        }

        public async Task<IEnumerable<KnowledgeArticleDto>> GetAllAsync()
        {
            var articles = await knowledgeRepository.GetPublishedAsync();

            return articles
                .OrderBy(a => a.Category)
                .ThenBy(a => a.Title)
                .Select(ToDto)
                .ToList();
        }

        // Разбива текста на думи с малки букви; пропуска едно-буквените ("е", "и", "a")
        public static IReadOnlyCollection<string> Tokenize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return Array.Empty<string>();
            }

            return Regex.Split(text.ToLowerInvariant(), @"[^\p{L}\p{N}]+")
                .Where(t => t.Length >= 2)
                .Distinct()
                .ToList();
        }

        public static int CalculateScore(KnowledgeArticle article, IReadOnlyCollection<string> tokens)
        {
            var keywords = article.Keywords?.ToLowerInvariant() ?? string.Empty;
            var title = article.Title.ToLowerInvariant();
            var content = article.Content.ToLowerInvariant();

            var score = 0;

            foreach (var token in tokens)
            {
                if (keywords.Contains(token)) score += 3;
                if (title.Contains(token)) score += 2;
                if (content.Contains(token)) score += 1;
            }

            return score;
        }

        public static IEnumerable<KnowledgeArticle> Rank(IEnumerable<KnowledgeArticle> articles, string query, int take)
        {
            var tokens = Tokenize(query);

            if (tokens.Count == 0)
            {
                return Enumerable.Empty<KnowledgeArticle>();
            }

            return articles
                .Select(a => new { Article = a, Score = CalculateScore(a, tokens) })
                .Where(x => x.Score > 0)
                .OrderByDescending(x => x.Score)
                .ThenBy(x => x.Article.Id)
                .Take(take)
                .Select(x => x.Article)
                .ToList();
        }

        private static KnowledgeArticleDto ToDto(KnowledgeArticle article) => new()
        {
            Id = article.Id,
            Title = article.Title,
            Category = article.Category,
            Content = article.Content,
            SourceUrl = article.SourceUrl
        };
    }
}