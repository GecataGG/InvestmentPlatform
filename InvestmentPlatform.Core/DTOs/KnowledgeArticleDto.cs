namespace InvestmentPlatform.Core.DTOs
{
    public class KnowledgeArticleDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? SourceUrl { get; set; }
    }
}