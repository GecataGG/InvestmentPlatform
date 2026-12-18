# InvestLab – учебна инвестиционна платформа с AI асистент

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-Code%20First-6DB33F)
![SQL Server](https://img.shields.io/badge/Microsoft-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)
![xUnit](https://img.shields.io/badge/tests-xUnit-5E2CA5)

**InvestLab** е уеб приложение, в което начинаещи инвеститори се учат как работят финансовите пазари **без риск**. Всеки потребител получава **виртуални $10 000**, с които купува и продава реални акции и ETF-и в симулация, следи портфейла си, създава лимитирани поръчки и задава въпроси на **AI асистент**, достъпен от всяка страница.

> ⚠️ Платформата е **образователна**. Всички сделки са симулирани, не се използват реални пари и нищо в нея не представлява инвестиционен съвет.

Дипломен проект, специалност **Компютърни системи и технологии (КСИ)**, Технически университет – София.

---

## Съдържание

- [Функционалности](#функционалности)
- [Технологии](#технологии)
- [Архитектура](#архитектура)
- [Структура на проекта](#структура-на-проекта)
- [База данни](#база-данни)
- [Как работят основните процеси](#как-работят-основните-процеси)
- [AI асистент](#ai-асистент)
- [Сигурност и консистентност на данните](#сигурност-и-консистентност-на-данните)
- [Инсталация и стартиране](#инсталация-и-стартиране)
- [Конфигурация](#конфигурация)
- [Тестове](#тестове)
- [Бъдещо развитие](#бъдещо-развитие)

---

## Функционалности

### Потребители
- Регистрация, вход и изход чрез **ASP.NET Core Identity**
- Роли **User** и **Admin**
- Автоматично създаване на виртуален портфейл с **$10 000** при първия вход

### Активи и пазарни данни
- Каталог с **35 актива** – 31 акции (Apple, Microsoft, NVIDIA, Tesla, JPMorgan, Coca-Cola…) и 4 ETF-а (SPY, VOO, QQQ, VTI)
- **Търсачка** в горното меню с подсказки при писане (по символ или име)
- Филтър „Акции / ETF“
- Страница на актив в стил Google Finance: текуща цена, промяна за деня, показатели (отваряне, макс., мин., предходно затваряне)
- **Графики от TradingView** със зелени/червени свещи и периоди 1D, 5D, 1M, 6M, YTD, 1Y, 5Y, ALL
- Автоматично обновяване на цените на всеки 30 секунди и натрупване на **дневна история** (Open/High/Low/Close)

### Симулирана търговия
- **Пазарни поръчки** (Market) – изпълняват се веднага по текущата цена
- **Лимитирани поръчки** (Limit) – чакат със статус *Pending* и се изпълняват автоматично от фонов процес, когато цената достигне лимита
- Отмяна на чакащи поръчки
- Проверка за резервирани средства и акции от други чакащи поръчки
- Пълна история на поръчките и сделките

### Портфейл
- Позиции, количество, средна покупна цена и текуща стойност
- **Нереализирана** и **реализирана** печалба/загуба
- Обща доходност спрямо началния капитал
- Кръгова графика с разпределението на портфейла (Chart.js)

### Наблюдение и известия
- **Списък за наблюдение** (Watchlist)
- **Ценови известия** – уведомяване, когато цената се покачи над или падне под зададена стойност

### AI асистент
- Плаваща икона вдясно на **всяка страница**, която отваря страничен чат панел
- Обяснява инвестиционни понятия на разбираем език
- Използва **учебни материали на платформата (RAG)** и посочва свързаните източници
- Знае кой актив разглежда потребителят и може да отговаря в негов контекст
- История на разговорите, нов разговор, изтриване
- **Демо режим** без API ключ – отговаря директно от учебните материали

---

## Технологии

| Технология | Предназначение |
|---|---|
| **C# / .NET 9** | Основен език и платформа |
| **ASP.NET Core MVC** | Уеб приложението (Controllers, Razor Views, ViewComponents) |
| **Entity Framework Core 9 (Code First)** | Достъп до данните, миграции |
| **Microsoft SQL Server** | Релационна база данни |
| **ASP.NET Core Identity** | Регистрация, вход, роли |
| **BackgroundService** | Обновяване на цени и изпълнение на лимитирани поръчки |
| **Bootstrap 5, Bootstrap Icons** | Дизайн на интерфейса |
| **JavaScript** | Търсачка, Buy/Sell форма, AI чат панел |
| **TradingView Widgets** | Финансови графики |
| **Chart.js** | Графика на разпределението на портфейла |
| **Claude API (Anthropic C# SDK)** | AI асистент |
| **Finnhub API** (по желание) | Реални пазарни цени |
| **xUnit + SQLite in-memory** | Unit и интеграционни тестове |

---

## Архитектура

Проектът е разделен на **четири проекта** в едно решение. Всеки слой има една отговорност и зависи само от слоя под него – това се гарантира от компилатора чрез Project References.

```mermaid
flowchart TD
    U["Потребител (браузър)"] --> W
    W["<b>InvestmentPlatform.Web</b><br/>Controllers · Views · ViewModels · ViewComponents"] --> C
    C["<b>InvestmentPlatform.Core</b><br/>Services · DTOs · Background Services · AI"] --> D
    D["<b>InvestmentPlatform.Data</b><br/>Models · DbContext · Repositories · Migrations"] --> DB[("Microsoft SQL Server")]
    C --> MD[["Пазарни данни<br/>Simulated / Finnhub"]]
    C --> AI[["Claude API"]]
    U -.-> TV[["TradingView Widgets"]]
    T["<b>InvestmentPlatform.Tests</b><br/>xUnit"] -.-> C
    T -.-> D
```

| Слой | Отговорност | Зависи от |
|---|---|---|
| **Data** | Entity модели, enum-и, `DbContext`, Fluent API конфигурации, Repository pattern, Unit of Work, миграции, начални данни | – |
| **Core** | Цялата бизнес логика: търговия, поръчки, портфейл, известия, пазарни данни, AI асистент, фонови процеси | Data |
| **Web** | HTTP заявки, Razor страници, ViewModels, чат панел, търсачка | Core, Data* |
| **Tests** | Unit и интеграционни тестове | Core, Data |

\* Web реферира Data само за регистрацията на `DbContext` и Identity в `Program.cs`.

### Използвани принципи и шаблони
- **Layered Architecture** с ясно разделение на отговорностите
- **Repository Pattern** + общ `IRepository<T>`
- **Unit of Work** – една бизнес операция = една SQL транзакция
- **Dependency Injection** – всички услуги се регистрират чрез интерфейси
- **DTO / ViewModel** – Entity обектите никога не стигат до изгледите
- **Options Pattern** – настройките се четат от `appsettings.json` в типизирани класове
- **Strategy (чрез интерфейс)** – `IMarketDataProvider` и `IAIProvider` позволяват смяна на доставчика без промяна в бизнес логиката
- **ServiceResult** – услугите връщат „успех/грешка + съобщение“ вместо да хвърлят изключения при нормални бизнес откази

---

## Структура на проекта

```
InvestmentPlatform.sln
│
├── InvestmentPlatform.Data/
│   ├── Common/              # валидационни константи, роли, seed данни, DbSeeder
│   ├── Configurations/      # Fluent API (връзки, OnDelete, check constraints, HasData)
│   ├── Migrations/          # EF Core миграции
│   ├── Models/              # Entity модели + Enums
│   ├── Repositories/        # IRepository<T>, IUnitOfWork и конкретните repository-та
│   └── InvestmentPlatformDbContext.cs
│
├── InvestmentPlatform.Core/
│   ├── Common/              # ServiceResult, DtoMapper, Options
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   │   ├── Providers/       # FakeMarketDataProvider, FinnhubMarketDataProvider, ClaudeAIProvider
│   │   └── Background/      # PriceUpdateBackgroundService, OrderExecutionBackgroundService
│   └── CoreServiceCollectionExtensions.cs
│
├── InvestmentPlatform.Web/
│   ├── Areas/Identity/      # вход, регистрация, профил
│   ├── Controllers/         # Home, Dashboard, Assets, Trading, Portfolio, Orders, Watchlist, Alerts, AIChat
│   ├── Infrastructure/      # помощни класове, филтър за инициализация на потребител
│   ├── ViewComponents/      # ChatSidebarViewComponent
│   ├── ViewModels/
│   ├── Views/
│   ├── wwwroot/             # css, js (search, trade, chat, portfolio)
│   └── Program.cs
│
└── InvestmentPlatform.Tests/
    ├── Common/              # SQLite in-memory база, тестови данни
    ├── Unit/
    └── Integration/
```

---

## База данни

Базата се създава изцяло чрез **EF Core Code First** – без ръчно писан SQL.

```mermaid
erDiagram
    ApplicationUser ||--|| Wallet : "има"
    ApplicationUser ||--o{ PortfolioHolding : "притежава"
    ApplicationUser ||--o{ Order : "създава"
    ApplicationUser ||--o{ Transaction : "извършва"
    ApplicationUser ||--o{ Watchlist : "има"
    ApplicationUser ||--o{ PriceAlert : "задава"
    ApplicationUser ||--o{ ChatConversation : "води"

    Asset ||--o{ PriceHistory : "има"
    Asset ||--o{ PortfolioHolding : "в"
    Asset ||--o{ Order : "за"
    Asset ||--o{ Transaction : "за"
    Asset ||--o{ WatchlistItem : "в"
    Asset ||--o{ PriceAlert : "за"

    Order ||--o| Transaction : "създава"
    Watchlist ||--o{ WatchlistItem : "съдържа"
    ChatConversation ||--o{ ChatMessage : "съдържа"
```

| Таблица | Предназначение |
|---|---|
| `AspNetUsers`, `AspNetRoles`… | Потребители и роли (Identity) |
| `Assets` | Финансови активи (акции и ETF) |
| `PriceHistories` | Дневни цени (Open, High, Low, Close) |
| `Wallets` | Виртуален баланс (1:1 с потребител) |
| `PortfolioHoldings` | Притежавани активи и средна покупна цена |
| `Orders` | Пазарни и лимитирани поръчки |
| `Transactions` | Исторически, непроменими записи за изпълнени сделки |
| `Watchlists`, `WatchlistItems` | Списъци за наблюдение |
| `PriceAlerts` | Ценови известия |
| `ChatConversations`, `ChatMessages` | Разговори с AI асистента |
| `KnowledgeArticles` | Учебни материали за AI асистента (RAG) |

**Решения в модела:**
- Парите са `decimal(18,2)`, цените и количествата – `decimal(18,4)`. Никога `double`.
- **Check constraints** в SQL Server: `Balance >= 0`, `Quantity >= 0`, лимитирана поръчка задължително има лимитна цена.
- **Уникални индекси:** символ на актив, един Wallet на потребител, една позиция на актив, една транзакция на поръчка.
- **`RowVersion`** на Wallet, PortfolioHolding и Order – оптимистичен контрол на конкурентността.
- Финансовата история (поръчки, транзакции) **не се трие каскадно** – потребителите се деактивират (`IsActive`), а не изтриват.

---

## Как работят основните процеси

### Пазарна покупка
```
TradingController → TradingService.PlaceMarketOrderAsync()
    1. Валидация: количество, активен актив, налична цена
    2. BEGIN TRANSACTION
    3. Проверка на баланса
    4. Wallet.Balance -= сума
    5. PortfolioHolding: ново количество + преизчислена средна цена
    6. Order → Filled
    7. Нов запис в Transactions
    8. SaveChanges + COMMIT   (при грешка – ROLLBACK, нищо не се записва)
```

### Лимитирана поръчка
1. Потребителят създава поръчка → записва се със статус **Pending**. Проверяват се и средствата/акциите, вече „резервирани“ от други чакащи поръчки.
2. `OrderExecutionBackgroundService` проверява чакащите поръчки на всеки 15 секунди.
3. **Limit Buy** се изпълнява, когато цената ≤ лимита; **Limit Sell** – когато цената ≥ лимита.
4. Изпълнението минава през същия `TradingService` и същата SQL транзакция.
5. Ако средствата/наличността вече не стигат, поръчката става **Rejected** с причина.

### Пазарни цени
`PriceUpdateBackgroundService` обновява цените на всички активи на всеки 30 секунди чрез `IMarketDataProvider`:
- **Simulated** (по подразбиране) – случайна промяна до ±1%; работи без интернет и без API ключ, подходящо за демонстрация на лимитирани поръчки;
- **Finnhub** – реални цени (безплатен API ключ).

При всяко обновяване се обновява и днешната дневна свещ в `PriceHistories`.

---

## AI асистент

```
Въпрос от чат панела
   → AIChatController (CSRF защита, лимит 10 въпроса/мин.)
   → AIChatService
        1. Валидация на въпроса
        2. KnowledgeService – търсене в учебните статии (RAG)
        3. AssetService – данни за актива от текущата страница
        4. Последните 10 съобщения от разговора
        5. ClaudeAIProvider → Claude API
        6. Записване на въпроса и отговора
   → JSON отговор → chat.js го показва
```

- **RAG (Retrieval-Augmented Generation):** въпросът се разбива на думи и учебните статии се оценяват по съвпадения в ключовите думи, заглавието и текста. Най-подходящите се подават на модела като контекст.
- **Системни инструкции:** асистентът обяснява просто, не дава персонални съвети „купи/продай“, не обещава доходност и посочва материала, който е използвал.
- **Изолация:** асистентът **няма достъп** до базата данни, баланса или поръчките. Получава само текст и физически не може да извърши сделка.
- **Демо режим:** без API ключ чатът отговаря директно с най-подходящата учебна статия.
- **Резервен модел:** при отказ на модела заявката автоматично се пренасочва към резервен модел (server-side fallback).

---

## Сигурност и консистентност на данните

| Защита | Как |
|---|---|
| Само собствени данни | Всяка заявка към поръчки, портфейл, известия и чат филтрира по `UserId` |
| Без отрицателен баланс | Проверка в C# + check constraint в SQL Server |
| Без продажба на повече от притежаваното | Проверка в C# + check constraint `Quantity >= 0` |
| Без двойно изпълнение на поръчка | Проверка на статуса + `RowVersion` + уникален индекс `Transactions.OrderId` |
| Атомарни сделки | Всички промени по една сделка в една SQL транзакция |
| CSRF | Глобален `AutoValidateAntiforgeryToken`, токен в хедър за AJAX заявките |
| XSS | Razor кодиране; в JavaScript текстът се вмъква с `textContent` |
| Open redirect | Пренасочване само към локални адреси (`Url.IsLocalUrl`) |
| API ключове | В **User Secrets**, никога в кода или в `appsettings.json` |
| Злоупотреба с AI API | Rate limiting – до 10 въпроса в минута на потребител |

---

## Инсталация и стартиране

### Изисквания
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server (Express, Developer или LocalDB)
- Visual Studio 2022 (17.12+) или VS Code / Rider

### 1. Клониране
```bash
git clone https://github.com/<GecataGG>/<InvestmentPlatform>.git
cd <InvestmentPlatform>
```

### 2. Връзка с базата
В `InvestmentPlatform.Web/appsettings.json` задай своя SQL Server:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=InvestmentPlatformDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

| SQL Server | `Server=` |
|---|---|
| Пълен SQL Server | `.` |
| SQL Server Express | `.\\SQLEXPRESS` или `ИМЕ-НА-КОМПЮТЪРА\\SQLEXPRESS` |
| LocalDB | `(localdb)\\MSSQLLocalDB` |

### 3. Създаване на базата
```bash
dotnet ef database update --project InvestmentPlatform.Data --startup-project InvestmentPlatform.Web
```
или в Visual Studio → **Package Manager Console** (Default project: `InvestmentPlatform.Data`):
```powershell
Update-Database
```

Миграциите създават всички таблици и зареждат 35-те актива и 14-те учебни статии.

### 4. Стартиране
```bash
dotnet run --project InvestmentPlatform.Web
```
или **F5** във Visual Studio.

При първото стартиране автоматично се създават ролите **Admin** и **User** и администраторски акаунт.

### Демо администратор (само за разработка)
Настройва се в `appsettings.Development.json`:
```json
"AdminUser": {
  "Email": "admin@investplatform.local",
  "Password": "Admin123"
}
```

---

## Конфигурация

### `appsettings.json`

| Секция | Ключ | По подразбиране | Описание |
|---|---|---|---|
| `Trading` | `InitialBalance` | `10000` | Начален виртуален баланс |
| | `Currency` | `USD` | Валута |
| | `MaxQuantityPerOrder` | `10000` | Максимално количество в една поръчка |
| | `OrderCheckIntervalSeconds` | `15` | Колко често се проверяват лимитираните поръчки |
| `MarketData` | `Provider` | `Fake` | `Fake` (симулация) или `Finnhub` (реални цени) |
| | `UpdateIntervalSeconds` | `30` | Колко често се обновяват цените |
| | `MaxSimulatedChangePercent` | `1.0` | Максимална промяна при симулация |
| `AI` | `Model` | `claude-opus-5-5` | AI модел |
| | `Effort` | `low` | Колко задълбочено мисли моделът |
| | `HistoryMessageCount` | `10` | Колко предишни съобщения се подават като контекст |
| | `KnowledgeArticlesInContext` | `3` | Колко учебни статии се подават (RAG) |

### Тайни ключове (User Secrets)

Ключовете **не се записват** в хранилището. Във Visual Studio: десен бутон на `InvestmentPlatform.Web` → **Manage User Secrets**:

```json
{
  "AI": {
    "ApiKey": "ключ от Anthropic Console"
  },
  "MarketData": {
    "ApiKey": "ключ от finnhub.io"
  }
}
```

Или от терминал:
```bash
dotnet user-secrets set "AI:ApiKey" "<ключ>" --project InvestmentPlatform.Web
```
```bash
dotnet user-secrets set "MarketData:ApiKey" "<ключ>" --project InvestmentPlatform.Web
```

Без ключове приложението работи напълно: цените са симулирани, а AI асистентът е в демо режим.

---

## Тестове

```bash
dotnet test
```

Тестовете използват **истинска SQLite база в паметта** (а не EF InMemory), за да проверяват реално транзакциите, уникалните индекси и ограниченията.

| Група | Какво проверява |
|---|---|
| **TradingServiceTests** (интеграционни) | покупка намалява баланса и създава позиция; отказ при недостатъчни средства без никакви промени; отказ при продажба на повече от притежаваното; реализирана печалба при продажба; преизчисляване на средната цена; поръчка не се изпълнява два пъти |
| **OrderExecutionLogicTests** (unit) | кога се изпълнява Limit Buy / Limit Sell; кога се задейства ценово известие |
| **KnowledgeServiceTests** (unit) | RAG търсенето намира правилната учебна статия |

---

## Бъдещо развитие

- Административен панел за управление на активи и потребители
- Пазарна капитализация, P/E, дивиденти и 52-седмични макс./мин. чрез Finnhub
- Графика на стойността на портфейла във времето (периодични снимки)
- Известия в реално време (SignalR)
- Образователни статии и курсове с напредък
- Класация между потребителите
- Мобилна версия / PWA

---

## Отказ от отговорност

InvestLab е учебен проект. Всички сделки са **симулирани** с виртуални средства. Информацията в платформата, включително отговорите на AI асистента, е с **образователна цел** и **не представлява инвестиционен съвет**. Графиките се предоставят от TradingView; цените за сделки в платформата може да се различават от реалните пазарни цени.

---

**Автор:** Георги Георгиев · Технически университет – София, ФКСТ, специалност КСИ
