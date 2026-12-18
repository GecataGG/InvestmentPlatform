using InvestmentPlatform.Data;
using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Tests.Common
{
    public static class TestDataBuilder
    {
        // AAPL от seed данните – начална цена 270
        public const int AppleAssetId = 1;

        public static async Task<string> CreateUserWithWalletAsync(InvestmentPlatformDbContext context, decimal balance)
        {
            var userId = Guid.NewGuid().ToString();
            var email = $"{userId}@test.local";

            context.Users.Add(new ApplicationUser
            {
                Id = userId,
                UserName = email,
                NormalizedUserName = email.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                FirstName = "Test",
                LastName = "User"
            });

            context.Wallets.Add(new Wallet
            {
                UserId = userId,
                Balance = balance,
                InitialBalance = balance,
                Currency = "USD"
            });

            await context.SaveChangesAsync();
            return userId;
        }

        public static async Task SetAssetPriceAsync(InvestmentPlatformDbContext context, int assetId, decimal price)
        {
            var asset = await context.Assets.FindAsync(assetId);
            asset!.CurrentPrice = price;
            await context.SaveChangesAsync();
        }
    }
}