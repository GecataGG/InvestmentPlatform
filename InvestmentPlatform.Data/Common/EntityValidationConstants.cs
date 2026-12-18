namespace InvestmentPlatform.Data.Common
{
    public static class EntityValidationConstants
    {
        public static class UserConstants
        {
            public const int FirstNameMaxLength = 50;
            public const int LastNameMaxLength = 50;
        }

        public static class AssetConstants
        {
            public const int SymbolMaxLength = 10;
            public const int NameMaxLength = 100;
            public const int DescriptionMaxLength = 2000;
            public const int ExchangeMaxLength = 20;
            public const int SectorMaxLength = 50;
            public const int CurrencyLength = 3;
            public const int LogoUrlMaxLength = 500;
        }

        public static class MoneyConstants
        {
            // Парични суми: decimal(18,2)
            public const int MoneyPrecision = 18;
            public const int MoneyScale = 2;

            // Цени на акции: decimal(18,4)
            public const int PricePrecision = 18;
            public const int PriceScale = 4;

            // Количество: decimal(18,4), позволява дробни акции (0.5 акции)
            public const int QuantityPrecision = 18;
            public const int QuantityScale = 4;

            public const string DefaultCurrency = "USD";
            public const decimal InitialBalance = 10000m;
        }

        public static class OrderConstants
        {
            public const int RejectionReasonMaxLength = 250;
        }

        public static class WatchlistConstants
        {
            public const int NameMaxLength = 50;
        }

        public static class ChatConstants
        {
            public const int TitleMaxLength = 100;
            public const int SourcesMaxLength = 1000;
        }

        public static class KnowledgeConstants
        {
            public const int TitleMaxLength = 150;
            public const int CategoryMaxLength = 50;
            public const int KeywordsMaxLength = 500;
            public const int SourceUrlMaxLength = 500;
        }
    }
}