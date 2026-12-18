using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InvestmentPlatform.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedAssets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Assets_CurrentPrice",
                table: "Assets");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Assets_PreviousClose",
                table: "Assets");

            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "Id", "AssetType", "Currency", "CurrentPrice", "Description", "Exchange", "IsActive", "LogoUrl", "Name", "PreviousClose", "PriceUpdatedAt", "Sector", "Symbol" },
                values: new object[,]
                {
                    { 1, 1, "USD", 270m, "Производител на iPhone, Mac и iPad и доставчик на дигитални услуги.", "NASDAQ", true, null, "Apple Inc.", 270m, null, "Технологии", "AAPL" },
                    { 2, 1, "USD", 500m, "Софтуер (Windows, Office), облачната платформа Azure и AI решения.", "NASDAQ", true, null, "Microsoft Corporation", 500m, null, "Технологии", "MSFT" },
                    { 3, 1, "USD", 190m, "Графични процесори и чипове за изкуствен интелект и центрове за данни.", "NASDAQ", true, null, "NVIDIA Corporation", 190m, null, "Технологии", "NVDA" },
                    { 4, 1, "USD", 280m, "Компанията майка на Google, YouTube и Google Cloud.", "NASDAQ", true, null, "Alphabet Inc. (Class A)", 280m, null, "Комуникации", "GOOGL" },
                    { 5, 1, "USD", 230m, "Онлайн търговия и облачната платформа AWS.", "NASDAQ", true, null, "Amazon.com Inc.", 230m, null, "Потребителски стоки", "AMZN" },
                    { 6, 1, "USD", 620m, "Facebook, Instagram, WhatsApp и разработки във виртуалната реалност.", "NASDAQ", true, null, "Meta Platforms Inc.", 620m, null, "Комуникации", "META" },
                    { 7, 1, "USD", 430m, "Електрически автомобили, батерии и соларна енергия.", "NASDAQ", true, null, "Tesla Inc.", 430m, null, "Автомобилостроене", "TSLA" },
                    { 8, 1, "USD", 350m, "Полупроводници и инфраструктурен софтуер.", "NASDAQ", true, null, "Broadcom Inc.", 350m, null, "Технологии", "AVGO" },
                    { 9, 1, "USD", 240m, "Процесори и графични карти за компютри, сървъри и AI.", "NASDAQ", true, null, "Advanced Micro Devices Inc.", 240m, null, "Технологии", "AMD" },
                    { 10, 1, "USD", 38m, "Производител на процесори и полупроводници.", "NASDAQ", true, null, "Intel Corporation", 38m, null, "Технологии", "INTC" },
                    { 11, 1, "USD", 110m, "Стрийминг платформа за филми и сериали.", "NASDAQ", true, null, "Netflix Inc.", 110m, null, "Комуникации", "NFLX" },
                    { 12, 1, "USD", 330m, "Софтуер за дизайн и документи – Photoshop, Acrobat.", "NASDAQ", true, null, "Adobe Inc.", 330m, null, "Технологии", "ADBE" },
                    { 13, 1, "USD", 240m, "Облачен софтуер за управление на взаимоотношенията с клиенти (CRM).", "NYSE", true, null, "Salesforce Inc.", 240m, null, "Технологии", "CRM" },
                    { 14, 1, "USD", 230m, "Бази данни, бизнес софтуер и облачна инфраструктура.", "NYSE", true, null, "Oracle Corporation", 230m, null, "Технологии", "ORCL" },
                    { 15, 1, "USD", 300m, "Хибриден облак, консултантски услуги и AI решения.", "NYSE", true, null, "International Business Machines", 300m, null, "Технологии", "IBM" },
                    { 16, 1, "USD", 310m, "Най-голямата банка в САЩ.", "NYSE", true, null, "JPMorgan Chase & Co.", 310m, null, "Финанси", "JPM" },
                    { 17, 1, "USD", 52m, "Банкови и инвестиционни услуги за граждани и бизнеса.", "NYSE", true, null, "Bank of America Corporation", 52m, null, "Финанси", "BAC" },
                    { 18, 1, "USD", 340m, "Глобална мрежа за електронни плащания.", "NYSE", true, null, "Visa Inc.", 340m, null, "Финанси", "V" },
                    { 19, 1, "USD", 560m, "Глобална мрежа за картови плащания.", "NYSE", true, null, "Mastercard Inc.", 560m, null, "Финанси", "MA" },
                    { 20, 1, "USD", 70m, "Безалкохолни напитки; известна с редовните си дивиденти.", "NYSE", true, null, "The Coca-Cola Company", 70m, null, "Потребителски стоки", "KO" },
                    { 21, 1, "USD", 150m, "Напитки и храни – Pepsi, Lay's, Doritos.", "NASDAQ", true, null, "PepsiCo Inc.", 150m, null, "Потребителски стоки", "PEP" },
                    { 22, 1, "USD", 300m, "Най-голямата верига за бързо хранене в света.", "NYSE", true, null, "McDonald's Corporation", 300m, null, "Потребителски стоки", "MCD" },
                    { 23, 1, "USD", 65m, "Спортни обувки, облекло и аксесоари.", "NYSE", true, null, "Nike Inc.", 65m, null, "Потребителски стоки", "NKE" },
                    { 24, 1, "USD", 110m, "Филмови студиа, тематични паркове и стрийминг платформата Disney+.", "NYSE", true, null, "The Walt Disney Company", 110m, null, "Комуникации", "DIS" },
                    { 25, 1, "USD", 105m, "Най-голямата верига магазини за търговия на дребно.", "NASDAQ", true, null, "Walmart Inc.", 105m, null, "Потребителски стоки", "WMT" },
                    { 26, 1, "USD", 920m, "Складови магазини, работещи с членство.", "NASDAQ", true, null, "Costco Wholesale Corporation", 920m, null, "Потребителски стоки", "COST" },
                    { 27, 1, "USD", 195m, "Лекарства и медицински изделия.", "NYSE", true, null, "Johnson & Johnson", 195m, null, "Здравеопазване", "JNJ" },
                    { 28, 1, "USD", 25m, "Фармацевтична компания – лекарства и ваксини.", "NYSE", true, null, "Pfizer Inc.", 25m, null, "Здравеопазване", "PFE" },
                    { 29, 1, "USD", 117m, "Добив и преработка на нефт и природен газ.", "NYSE", true, null, "Exxon Mobil Corporation", 117m, null, "Енергетика", "XOM" },
                    { 30, 1, "USD", 155m, "Интегрирана енергийна компания – нефт и газ.", "NYSE", true, null, "Chevron Corporation", 155m, null, "Енергетика", "CVX" },
                    { 31, 1, "USD", 200m, "Производител на пътнически самолети и отбранителни системи.", "NYSE", true, null, "The Boeing Company", 200m, null, "Индустрия", "BA" },
                    { 32, 2, "USD", 670m, "Следи индекса S&P 500 – 500-те най-големи американски компании.", "AMEX", true, null, "SPDR S&P 500 ETF Trust", 670m, null, "Индексен фонд", "SPY" },
                    { 33, 2, "USD", 615m, "Нискоразходен фонд, който следи индекса S&P 500.", "AMEX", true, null, "Vanguard S&P 500 ETF", 615m, null, "Индексен фонд", "VOO" },
                    { 34, 2, "USD", 610m, "Следи индекса Nasdaq-100 – най-големите нефинансови компании на Nasdaq.", "NASDAQ", true, null, "Invesco QQQ Trust", 610m, null, "Индексен фонд", "QQQ" },
                    { 35, 2, "USD", 330m, "Целият американски фондов пазар в един фонд.", "AMEX", true, null, "Vanguard Total Stock Market ETF", 330m, null, "Индексен фонд", "VTI" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Assets_CurrentPrice",
                table: "Assets",
                sql: "[CurrentPrice] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Assets_PreviousClose",
                table: "Assets",
                sql: "[PreviousClose] >= 0");
        }
    }
}
