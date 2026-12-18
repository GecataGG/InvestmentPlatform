using System.Text;
using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.Common.Options;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Common;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.Extensions.Options;

namespace InvestmentPlatform.Core.Services
{
    public class AIChatService : IAIChatService
    {
        private const string BaseSystemPrompt = """
            Ти си „Инвест Асистент“ – образователен помощник в учебна платформа за симулирана търговия с акции и ETF-и.
            Потребителите са предимно начинаещи и учат как работят финансовите пазари с виртуални пари (виртуален баланс от 10 000 USD).

            Как да отговаряш:
            - Отговаряй на езика, на който пише потребителят (по подразбиране български).
            - Обяснявай просто и с кратки примери. Ако потребителят покаже по-напреднали знания, можеш да навлезеш в повече детайли.
            - Дръж отговорите кратки – обикновено до 200 думи, освен ако потребителят не поиска повече. Използвай кратки абзаци или списъци, без таблици, защото чатът е тесен страничен панел.
            - Когато по-долу има откъси от учебните материали на платформата, основавай отговора си на тях и в края посочи заглавието на използвания материал, напр. „Източник: Какво е ETF?“.
            - Данните за цените идват от платформата и може да са симулирани или забавени. Кажи го, ако правиш изводи от конкретна цена.

            Какво може платформата (за въпроси как се работи с нея):
            - „Активи“ – каталог с търсачка по символ или име и филтър акции/ETF.
            - Страница на актив – дневна графика, Buy/Sell, добавяне към списъка за наблюдение и ценово известие.
            - „Портфейл“ – притежавани активи, средна покупна цена, печалба и загуба.
            - „Поръчки“ – пазарни поръчки (изпълняват се веднага) и лимитирани поръчки (чакат със статус Pending и се изпълняват автоматично, когато цената достигне лимита).
            - „Списък за наблюдение“ и „Известия“ – следене на активи и уведомяване при достигната цена.

            Граници:
            - Ти си образователен помощник, а не лицензиран финансов консултант. Не давай персонални съвети „купи“ или „продай“ и не обещавай доходност. Вместо това обясни факторите и рисковете, които човек би обмислил.
            - Нямаш достъп до сметката на потребителя и не можеш да изпълняваш сделки или да променяш баланса. Ако те помолят за това, обясни как да го направи сам в платформата.
            - Ако въпросът няма връзка с инвестиции, финанси или платформата, отговори учтиво с едно изречение и насочи разговора обратно към темата.
            """;

        private readonly IChatRepository chatRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IKnowledgeService knowledgeService;
        private readonly IAssetService assetService;
        private readonly IAIProvider aiProvider;
        private readonly AIOptions options;

        public AIChatService(
            IChatRepository chatRepository,
            IUnitOfWork unitOfWork,
            IKnowledgeService knowledgeService,
            IAssetService assetService,
            IAIProvider aiProvider,
            IOptions<AIOptions> options)
        {
            this.chatRepository = chatRepository;
            this.unitOfWork = unitOfWork;
            this.knowledgeService = knowledgeService;
            this.assetService = assetService;
            this.aiProvider = aiProvider;
            this.options = options.Value;
        }

        public async Task<ServiceResult<ChatReplyDto>> SendMessageAsync(string userId, ChatRequestDto request, CancellationToken cancellationToken = default)
        {
            var question = request.Message?.Trim();

            if (string.IsNullOrEmpty(question))
            {
                return Fail("Съобщението не може да е празно.");
            }

            if (question.Length > options.MaxQuestionLength)
            {
                return Fail($"Съобщението е твърде дълго (максимум {options.MaxQuestionLength} символа).");
            }

            // Съществуващ разговор – само ако е на този потребител
            ChatConversation? conversation = null;

            if (request.ConversationId.HasValue)
            {
                conversation = await chatRepository.GetConversationForUserAsync(request.ConversationId.Value, userId);

                if (conversation == null)
                {
                    return Fail("Разговорът не е намерен.");
                }
            }

            // RAG: най-подходящите учебни статии за въпроса
            var articles = (await knowledgeService.SearchAsync(question, options.KnowledgeArticlesInContext)).ToList();

            // Контекст от страницата, на която е потребителят
            var asset = request.AssetId.HasValue
                ? await assetService.GetByIdAsync(request.AssetId.Value)
                : null;

            var isDemoMode = !aiProvider.IsAvailable;
            string reply;

            if (isDemoMode)
            {
                reply = BuildDemoReply(articles);
            }
            else
            {
                var history = await BuildHistoryAsync(conversation);
                history.Add(new AIMessageDto(ChatRole.User, question));

                var result = await aiProvider.GenerateAsync(BuildSystemPrompt(articles, asset), history, cancellationToken);

                if (!result.Success)
                {
                    return Fail(result.ErrorMessage ?? "AI асистентът не успя да отговори.");
                }

                reply = result.Data!;
            }

            var now = DateTime.UtcNow;

            if (conversation == null)
            {
                conversation = new ChatConversation
                {
                    UserId = userId,
                    Title = MakeTitle(question),
                    RelatedAssetId = asset?.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                await chatRepository.AddAsync(conversation);
            }
            else
            {
                conversation.UpdatedAt = now;
            }

            var sources = articles.Select(a => a.Title).ToList();

            await chatRepository.AddMessageAsync(new ChatMessage
            {
                Conversation = conversation,
                Role = ChatRole.User,
                Content = question,
                CreatedAt = now
            });

            await chatRepository.AddMessageAsync(new ChatMessage
            {
                Conversation = conversation,
                Role = ChatRole.Assistant,
                Content = reply,
                Sources = sources.Count > 0
                    ? Truncate(string.Join("; ", sources), EntityValidationConstants.ChatConstants.SourcesMaxLength)
                    : null,
                // +1 ms, за да е гарантирано след въпроса при сортиране
                CreatedAt = now.AddMilliseconds(1)
            });

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<ChatReplyDto>.Ok(new ChatReplyDto
            {
                ConversationId = conversation.Id,
                ConversationTitle = conversation.Title,
                Reply = reply,
                Sources = sources,
                IsDemoMode = isDemoMode,
                CreatedAt = now
            });
        }

        public async Task<IEnumerable<ChatConversationDto>> GetConversationsAsync(string userId)
        {
            var conversations = await chatRepository.GetUserConversationsAsync(userId);

            return conversations.Select(c => new ChatConversationDto
            {
                Id = c.Id,
                Title = c.Title,
                UpdatedAt = c.UpdatedAt
            }).ToList();
        }

        public async Task<ChatConversationDto?> GetConversationAsync(string userId, int conversationId)
        {
            var conversation = await chatRepository.GetConversationWithMessagesAsync(conversationId, userId);

            if (conversation == null)
            {
                return null;
            }

            return new ChatConversationDto
            {
                Id = conversation.Id,
                Title = conversation.Title,
                UpdatedAt = conversation.UpdatedAt,
                Messages = conversation.Messages
                    .Where(m => m.Role != ChatRole.System)
                    .Select(m => new ChatMessageDto
                    {
                        Id = m.Id,
                        Role = m.Role,
                        Content = m.Content,
                        Sources = m.Sources,
                        CreatedAt = m.CreatedAt
                    })
                    .ToList()
            };
        }

        public async Task<ServiceResult> DeleteConversationAsync(string userId, int conversationId)
        {
            var conversation = await chatRepository.GetConversationForUserAsync(conversationId, userId);

            if (conversation == null)
            {
                return ServiceResult.Fail("Разговорът не е намерен.");
            }

            // Съобщенията се изтриват каскадно
            chatRepository.Delete(conversation);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Ok();
        }

        private async Task<List<AIMessageDto>> BuildHistoryAsync(ChatConversation? conversation)
        {
            if (conversation == null)
            {
                return new List<AIMessageDto>();
            }

            var messages = await chatRepository.GetRecentMessagesAsync(conversation.Id, options.HistoryMessageCount);

            // Историята към AI трябва да започва със съобщение от потребителя
            return messages
                .Where(m => m.Role != ChatRole.System)
                .Select(m => new AIMessageDto(m.Role, m.Content))
                .SkipWhile(m => m.Role != ChatRole.User)
                .ToList();
        }

        private static string BuildSystemPrompt(IReadOnlyList<KnowledgeArticleDto> articles, AssetDto? asset)
        {
            var prompt = new StringBuilder(BaseSystemPrompt);

            if (articles.Count > 0)
            {
                prompt.AppendLine();
                prompt.AppendLine("Учебни материали на платформата, свързани с въпроса:");

                foreach (var article in articles)
                {
                    prompt.AppendLine();
                    prompt.AppendLine($"### {article.Title} ({article.Category})");
                    prompt.AppendLine(article.Content);
                }
            }

            if (asset != null)
            {
                prompt.AppendLine();
                prompt.AppendLine("Потребителят в момента разглежда този актив в платформата:");
                prompt.AppendLine($"- {asset.Symbol} – {asset.Name} ({asset.AssetType}, {asset.Sector}, борса {asset.Exchange})");
                prompt.AppendLine($"- Описание: {asset.Description}");
                prompt.AppendLine($"- Текуща цена: {asset.CurrentPrice:N2} {asset.Currency}, промяна за деня: {asset.ChangePercent:N2}%");
                prompt.AppendLine($"- Обновена: {asset.PriceUpdatedAt:yyyy-MM-dd HH:mm} UTC");
            }

            return prompt.ToString();
        }

        private static string BuildDemoReply(IReadOnlyList<KnowledgeArticleDto> articles)
        {
            const string demoNote = "AI асистентът работи в демо режим, затова отговорът е от учебните материали на платформата.";

            if (articles.Count == 0)
            {
                return demoNote + "\n\nНе намерих материал по този въпрос. Опитайте с тема като акции, ETF, дивиденти, пазарни и лимитирани поръчки, диверсификация или риск.";
            }

            var best = articles[0];
            var reply = new StringBuilder();
            reply.AppendLine(demoNote);
            reply.AppendLine();
            reply.AppendLine(best.Title);
            reply.AppendLine(best.Content);

            if (articles.Count > 1)
            {
                reply.AppendLine();
                reply.Append("Вижте също: ");
                reply.Append(string.Join(", ", articles.Skip(1).Select(a => a.Title)));
            }

            return reply.ToString().Trim();
        }

        private static string MakeTitle(string question)
        {
            var title = question.ReplaceLineEndings(" ");
            return title.Length <= 60 ? title : title[..60].TrimEnd() + "…";
        }

        private static string Truncate(string value, int maxLength)
            => value.Length <= maxLength ? value : value[..maxLength];

        private static ServiceResult<ChatReplyDto> Fail(string message)
            => ServiceResult<ChatReplyDto>.Fail(message);
    }
}