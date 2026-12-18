using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Core.Interfaces
{
    public interface ITradingService
    {
        // Пазарна поръчка – изпълнява се веднага по текущата цена
        Task<ServiceResult<TradeResultDto>> PlaceMarketOrderAsync(string userId, int assetId, OrderSide side, decimal quantity);

        // Изпълнява поръчка на дадена цена – използва се и за Market, и за Limit поръчки
        Task<ServiceResult<TradeResultDto>> FillOrderAsync(Order order, decimal price);
    }
}