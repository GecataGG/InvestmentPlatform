using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.DTOs
{
    // Едно съобщение, което се изпраща към AI модела
    public record AIMessageDto(ChatRole Role, string Content);
}