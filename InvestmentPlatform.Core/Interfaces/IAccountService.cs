namespace InvestmentPlatform.Core.Interfaces
{
    public interface IAccountService
    {
        // Подготвя нов потребител: роля User, Wallet с начален баланс и празен Watchlist
        Task InitializeUserAsync(string userId);
    }
}