using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IAIProvider
    {
        // false, когато няма конфигуриран API ключ
        bool IsAvailable { get; }

        Task<ServiceResult<string>> GenerateAsync(
            string systemPrompt,
            IReadOnlyList<AIMessageDto> messages,
            CancellationToken cancellationToken = default);
    }
}