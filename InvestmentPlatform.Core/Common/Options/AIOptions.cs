namespace InvestmentPlatform.Core.Common.Options
{
    // Стойностите се четат от секция "AI" в appsettings.json
    public class AIOptions
    {
        public const string SectionName = "AI";

        // Ключът НЕ се пише в appsettings.json, а в User Secrets.
        // Без ключ чатботът работи в демо режим (отговаря от учебните статии).
        public string? ApiKey { get; set; }

        public string Model { get; set; } = "claude-opus-5-5";

        public int MaxTokens { get; set; } = 8000;

        // low / medium / high – колко "задълбочено" мисли моделът; за чат low е достатъчно
        public string Effort { get; set; } = "low";

        // Колко предишни съобщения от разговора се изпращат като контекст
        public int HistoryMessageCount { get; set; } = 10;

        public int MaxQuestionLength { get; set; } = 2000;

        // Колко учебни статии (RAG) се подават към модела
        public int KnowledgeArticlesInContext { get; set; } = 3;
    }
}