using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Web.ViewModels
{
    public class AssetListViewModel
    {
        public string? Search { get; set; }
        public AssetType? Type { get; set; }
        public IEnumerable<AssetDto> Assets { get; set; } = Enumerable.Empty<AssetDto>();
    }
}