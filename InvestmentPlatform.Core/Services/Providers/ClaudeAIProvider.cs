using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages;
using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core.Services.Providers
{
    public class ClaudeAIProvider : IAIProvider
    {
        private readonly AIOptions options;
        private readonly AnthropicClient? client;
        private readonly ILogger<ClaudeAIProvider> logger;

        public ClaudeAIProvider(IOptions<AIOptions> options, ILogger<ClaudeAIProvider> logger)
        {
            this.options = options.Value;
            this.logger = logger;

            // Без ключ клиентът не се създава и чатботът работи в демо режим
            if (!string.IsNullOrWhiteSpace(this.options.ApiKey))
            {
                client = new AnthropicClient { ApiKey = this.options.ApiKey };
            }
        }

        public bool IsAvailable => client != null;

        public async Task<ServiceResult<string>> GenerateAsync(
            string systemPrompt,
            IReadOnlyList<AIMessageDto> messages,
            CancellationToken cancellationToken = default)
        {
            if (client == null)
            {
                return ServiceResult<string>.Fail("AI асистентът не е конфигуриран.");
            }

            var apiMessages = new List<BetaMessageParam>();

            foreach (var message in messages)
            {
                if (message.Role == ChatRole.User)
                {
                    apiMessages.Add(new BetaUserMessageParam { Content = message.Content });
                }
                else if (message.Role == ChatRole.Assistant)
                {
                    apiMessages.Add(new BetaAssistantMessageParam { Content = message.Content });
                }
            }

            var parameters = new MessageCreateParams
            {
                Model = options.Model,
                MaxTokens = options.MaxTokens,
                System = systemPrompt,
                Messages = apiMessages,
                OutputConfig = new BetaOutputConfig { Effort = ParseEffort(options.Effort) },

                // При отказ по съображения за безопасност заявката автоматично
                // се пренасочва към подходящ резервен модел
                Betas = [AnthropicBeta.ServerSideFallback2026_07_01],
                Fallbacks = new Default()
            };

            try
            {
                var response = await client.Beta.Messages.Create(parameters, cancellationToken);

                if (response.StopReason is { } stopReason && stopReason.Raw() == "refusal")
                {
                    return ServiceResult<string>.Fail("Не мога да отговоря на този въпрос. Опитайте да го формулирате по друг начин.");
                }

                var text = string.Join("\n", response.Content
                    .Select(block => block.TryPickText(out var textBlock) ? textBlock.Text : null)
                    .Where(t => !string.IsNullOrWhiteSpace(t)));

                if (string.IsNullOrWhiteSpace(text))
                {
                    return ServiceResult<string>.Fail("AI асистентът не върна отговор. Опитайте отново.");
                }

                return ServiceResult<string>.Ok(text.Trim());
            }
            catch (AnthropicRateLimitException ex)
            {
                logger.LogWarning(ex, "Лимит на заявките към AI API");
                return ServiceResult<string>.Fail("Твърде много заявки към AI асистента. Опитайте след малко.");
            }
            catch (AnthropicApiException ex)
            {
                logger.LogError(ex, "Грешка от AI API");
                return ServiceResult<string>.Fail("AI асистентът временно не е достъпен. Опитайте по-късно.");
            }
            catch (AnthropicIOException ex)
            {
                logger.LogError(ex, "Няма връзка с AI API");
                return ServiceResult<string>.Fail("Няма връзка с AI услугата. Проверете интернет връзката.");
            }
        }

        private static Effort ParseEffort(string? value) => value?.ToLowerInvariant() switch
        {
            "medium" => Effort.Medium,
            "high" => Effort.High,
            _ => Effort.Low
        };
    }
}