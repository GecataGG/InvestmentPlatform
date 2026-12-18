using InvestmentPlatform.Core.Services;
using InvestmentPlatform.Data.Common.SeedData;

namespace InvestmentPlatform.Tests.Unit.Services
{
    public class KnowledgeServiceTests
    {
        [Fact]
        public void Tokenize_LowercasesAndSkipsSingleLetters()
        {
            var tokens = KnowledgeService.Tokenize("Какво е ETF?");

            Assert.Contains("какво", tokens);
            Assert.Contains("etf", tokens);
            Assert.DoesNotContain("е", tokens);
        }

        [Theory]
        [InlineData("Какво е ETF?", "Какво е ETF?")]
        [InlineData("Как работи лимитирана поръчка?", "Лимитирана поръчка (Limit Order)")]
        [InlineData("Какво е диверсификация", "Диверсификация")]
        [InlineData("какво е dca", "Усредняване на цената (DCA)")]
        public void Rank_ReturnsMostRelevantArticleFirst(string question, string expectedTitle)
        {
            var articles = KnowledgeSeedData.GetArticles();

            var best = KnowledgeService.Rank(articles, question, 1).FirstOrDefault();

            Assert.NotNull(best);
            Assert.Equal(expectedTitle, best.Title);
        }

        [Fact]
        public void Rank_UnrelatedQuestion_ReturnsNothing()
        {
            var result = KnowledgeService.Rank(KnowledgeSeedData.GetArticles(), "xyzxyz qwqw", 3);

            Assert.Empty(result);
        }
    }
}