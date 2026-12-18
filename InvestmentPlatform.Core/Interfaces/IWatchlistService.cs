using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IWatchlistService
    {
        Task<WatchlistDto> GetUserWatchlistAsync(string userId);

        Task<ServiceResult> AddAssetAsync(string userId, int assetId);

        Task<ServiceResult> RemoveAssetAsync(string userId, int assetId);

        // Добавя, ако го няма; маха, ако го има. Data = true, когато е добавен.
        Task<ServiceResult<bool>> ToggleAsync(string userId, int assetId);

        Task<bool> IsInWatchlistAsync(string userId, int assetId);
    }
}