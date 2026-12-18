using System.ComponentModel.DataAnnotations;

namespace InvestmentPlatform.Core.DTOs
{
    // Това, което чат панелът изпраща към сървъра
    public class ChatRequestDto
    {
        // null = нов разговор
        public int? ConversationId { get; set; }

        [Required(ErrorMessage = "Съобщението не може да е празно.")]
        [MaxLength(2000, ErrorMessage = "Съобщението е твърде дълго.")]
        public string Message { get; set; } = string.Empty;

        // Активът от страницата, на която е потребителят (ако има)
        public int? AssetId { get; set; }
    }
}