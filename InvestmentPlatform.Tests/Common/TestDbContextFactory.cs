using InvestmentPlatform.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Tests.Common
{
    public sealed class TestDbContextFactory : IDisposable
    {
        private readonly SqliteConnection connection;

        public TestDbContextFactory()
        {
            // Базата живее, докато връзката е отворена
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var context = CreateContext();
            context.Database.EnsureCreated();   // създава таблиците + seed данните (35 актива, статии)
        }

        // Всеки път нов контекст – като отделна HTTP заявка
        public InvestmentPlatformDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<InvestmentPlatformDbContext>()
                .UseSqlite(connection)
                .Options;

            return new TestDbContext(options);
        }

        public void Dispose() => connection.Dispose();

        private sealed class TestDbContext : InvestmentPlatformDbContext
        {
            public TestDbContext(DbContextOptions<InvestmentPlatformDbContext> options)
                : base(options)
            {
            }

            protected override void OnModelCreating(ModelBuilder builder)
            {
                base.OnModelCreating(builder);

                // SQLite няма rowversion – задаваме случайна стойност при вмъкване
                foreach (var entityType in builder.Model.GetEntityTypes())
                {
                    if (entityType.FindProperty("RowVersion") != null)
                    {
                        builder.Entity(entityType.ClrType)
                            .Property("RowVersion")
                            .HasDefaultValueSql("randomblob(8)");
                    }
                }
            }
        }
    }
}