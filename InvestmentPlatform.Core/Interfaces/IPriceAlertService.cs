using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface IPriceAlertService
    {
        Task<ServiceResult<int>> CreateAsync(string userId, CreatePriceAlertDto dto);

        Task<ServiceResult> DeleteAsync(string userId, int alertId);

        Task<IEnumerable<PriceAlertDto>> GetUserAlertsAsync(string userId);

        // Извиква се от фоновия процес; връща броя задействани известия
        Task<int> CheckAlertsAsync();
    }
}