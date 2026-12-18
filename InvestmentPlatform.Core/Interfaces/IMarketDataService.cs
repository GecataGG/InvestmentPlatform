namespace InvestmentPlatform.Core.Interfaces
{
    public interface IMarketDataService
    {
        // Обновява цените на всички активни активи; връща броя обновени
        Task<int> UpdateAllPricesAsync(CancellationToken cancellationToken = default);

        Task<decimal?> GetCurrentPriceAsync(int assetId);
    }
}