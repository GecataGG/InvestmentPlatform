using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Common.SeedData
{
    public static class AssetSeedData
    {
        private const string Tech = "Технологии";
        private const string Communication = "Комуникации";
        private const string Consumer = "Потребителски стоки";
        private const string Finance = "Финанси";
        private const string Health = "Здравеопазване";
        private const string Energy = "Енергетика";
        private const string Industry = "Индустрия";
        private const string Auto = "Автомобилостроене";
        private const string IndexFund = "Индексен фонд";

        public static Asset[] GetAssets() => new[]
        {
            // ---------- Технологии и комуникации ----------
            Create(1,  "AAPL",  "Apple Inc.",                       AssetType.Stock, "NASDAQ", Tech,          270m, "Производител на iPhone, Mac и iPad и доставчик на дигитални услуги."),
            Create(2,  "MSFT",  "Microsoft Corporation",            AssetType.Stock, "NASDAQ", Tech,          500m, "Софтуер (Windows, Office), облачната платформа Azure и AI решения."),
            Create(3,  "NVDA",  "NVIDIA Corporation",               AssetType.Stock, "NASDAQ", Tech,          190m, "Графични процесори и чипове за изкуствен интелект и центрове за данни."),
            Create(4,  "GOOGL", "Alphabet Inc. (Class A)",          AssetType.Stock, "NASDAQ", Communication, 280m, "Компанията майка на Google, YouTube и Google Cloud."),
            Create(5,  "AMZN",  "Amazon.com Inc.",                  AssetType.Stock, "NASDAQ", Consumer,      230m, "Онлайн търговия и облачната платформа AWS."),
            Create(6,  "META",  "Meta Platforms Inc.",              AssetType.Stock, "NASDAQ", Communication, 620m, "Facebook, Instagram, WhatsApp и разработки във виртуалната реалност."),
            Create(7,  "TSLA",  "Tesla Inc.",                       AssetType.Stock, "NASDAQ", Auto,          430m, "Електрически автомобили, батерии и соларна енергия."),
            Create(8,  "AVGO",  "Broadcom Inc.",                    AssetType.Stock, "NASDAQ", Tech,          350m, "Полупроводници и инфраструктурен софтуер."),
            Create(9,  "AMD",   "Advanced Micro Devices Inc.",      AssetType.Stock, "NASDAQ", Tech,          240m, "Процесори и графични карти за компютри, сървъри и AI."),
            Create(10, "INTC",  "Intel Corporation",                AssetType.Stock, "NASDAQ", Tech,           38m, "Производител на процесори и полупроводници."),
            Create(11, "NFLX",  "Netflix Inc.",                     AssetType.Stock, "NASDAQ", Communication, 110m, "Стрийминг платформа за филми и сериали."),
            Create(12, "ADBE",  "Adobe Inc.",                       AssetType.Stock, "NASDAQ", Tech,          330m, "Софтуер за дизайн и документи – Photoshop, Acrobat."),
            Create(13, "CRM",   "Salesforce Inc.",                  AssetType.Stock, "NYSE",   Tech,          240m, "Облачен софтуер за управление на взаимоотношенията с клиенти (CRM)."),
            Create(14, "ORCL",  "Oracle Corporation",               AssetType.Stock, "NYSE",   Tech,          230m, "Бази данни, бизнес софтуер и облачна инфраструктура."),
            Create(15, "IBM",   "International Business Machines",  AssetType.Stock, "NYSE",   Tech,          300m, "Хибриден облак, консултантски услуги и AI решения."),

            // ---------- Финанси ----------
            Create(16, "JPM",   "JPMorgan Chase & Co.",             AssetType.Stock, "NYSE",   Finance,       310m, "Най-голямата банка в САЩ."),
            Create(17, "BAC",   "Bank of America Corporation",      AssetType.Stock, "NYSE",   Finance,        52m, "Банкови и инвестиционни услуги за граждани и бизнеса."),
            Create(18, "V",     "Visa Inc.",                        AssetType.Stock, "NYSE",   Finance,       340m, "Глобална мрежа за електронни плащания."),
            Create(19, "MA",    "Mastercard Inc.",                  AssetType.Stock, "NYSE",   Finance,       560m, "Глобална мрежа за картови плащания."),

            // ---------- Потребителски стоки ----------
            Create(20, "KO",    "The Coca-Cola Company",            AssetType.Stock, "NYSE",   Consumer,       70m, "Безалкохолни напитки; известна с редовните си дивиденти."),
            Create(21, "PEP",   "PepsiCo Inc.",                     AssetType.Stock, "NASDAQ", Consumer,      150m, "Напитки и храни – Pepsi, Lay's, Doritos."),
            Create(22, "MCD",   "McDonald's Corporation",           AssetType.Stock, "NYSE",   Consumer,      300m, "Най-голямата верига за бързо хранене в света."),
            Create(23, "NKE",   "Nike Inc.",                        AssetType.Stock, "NYSE",   Consumer,       65m, "Спортни обувки, облекло и аксесоари."),
            Create(24, "DIS",   "The Walt Disney Company",          AssetType.Stock, "NYSE",   Communication, 110m, "Филмови студиа, тематични паркове и стрийминг платформата Disney+."),
            Create(25, "WMT",   "Walmart Inc.",                     AssetType.Stock, "NASDAQ", Consumer,      105m, "Най-голямата верига магазини за търговия на дребно."),
            Create(26, "COST",  "Costco Wholesale Corporation",     AssetType.Stock, "NASDAQ", Consumer,      920m, "Складови магазини, работещи с членство."),

            // ---------- Здравеопазване ----------
            Create(27, "JNJ",   "Johnson & Johnson",                AssetType.Stock, "NYSE",   Health,        195m, "Лекарства и медицински изделия."),
            Create(28, "PFE",   "Pfizer Inc.",                      AssetType.Stock, "NYSE",   Health,         25m, "Фармацевтична компания – лекарства и ваксини."),

            // ---------- Енергетика и индустрия ----------
            Create(29, "XOM",   "Exxon Mobil Corporation",          AssetType.Stock, "NYSE",   Energy,        117m, "Добив и преработка на нефт и природен газ."),
            Create(30, "CVX",   "Chevron Corporation",              AssetType.Stock, "NYSE",   Energy,        155m, "Интегрирана енергийна компания – нефт и газ."),
            Create(31, "BA",    "The Boeing Company",               AssetType.Stock, "NYSE",   Industry,      200m, "Производител на пътнически самолети и отбранителни системи."),

            // ---------- ETF ----------
            Create(32, "SPY",   "SPDR S&P 500 ETF Trust",           AssetType.ETF,   "AMEX",   IndexFund,     670m, "Следи индекса S&P 500 – 500-те най-големи американски компании."),
            Create(33, "VOO",   "Vanguard S&P 500 ETF",             AssetType.ETF,   "AMEX",   IndexFund,     615m, "Нискоразходен фонд, който следи индекса S&P 500."),
            Create(34, "QQQ",   "Invesco QQQ Trust",                AssetType.ETF,   "NASDAQ", IndexFund,     610m, "Следи индекса Nasdaq-100 – най-големите нефинансови компании на Nasdaq."),
            Create(35, "VTI",   "Vanguard Total Stock Market ETF",  AssetType.ETF,   "AMEX",   IndexFund,     330m, "Целият американски фондов пазар в един фонд."),
        };

        private static Asset Create(
            int id, string symbol, string name, AssetType type,
            string exchange, string sector, decimal price, string description)
            => new Asset
            {
                Id = id,
                Symbol = symbol,
                Name = name,
                AssetType = type,
                Exchange = exchange,
                Sector = sector,
                Description = description,
                Currency = MoneyConstants.DefaultCurrency,
                CurrentPrice = price,
                PreviousClose = price,
                PriceUpdatedAt = null,
                IsActive = true
            };
    }
}