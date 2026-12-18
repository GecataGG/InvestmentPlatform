using InvestmentPlatform.Core.DTOs;

namespace InvestmentPlatform.Web.ViewModels
{
    public class AlertsViewModel
    {
        public IEnumerable<PriceAlertDto> Alerts { get; set; } = Enumerable.Empty<PriceAlertDto>();
        public IEnumerable<AssetDto> Assets { get; set; } = Enumerable.Empty<AssetDto>();
        public CreatePriceAlertDto NewAlert { get; set; } = new();
    }
}