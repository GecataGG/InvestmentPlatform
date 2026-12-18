using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Models
{
    [Index(nameof(Category))]
    public class KnowledgeArticle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(KnowledgeConstants.TitleMaxLength)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(KnowledgeConstants.CategoryMaxLength)]
        public string Category { get; set; } = string.Empty;    // Основи, Поръчки, Риск...

        [Required]
        public string Content { get; set; } = string.Empty;

        [MaxLength(KnowledgeConstants.KeywordsMaxLength)]
        public string? Keywords { get; set; }

        [MaxLength(KnowledgeConstants.SourceUrlMaxLength)]
        public string? SourceUrl { get; set; }

        public bool IsPublished { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}