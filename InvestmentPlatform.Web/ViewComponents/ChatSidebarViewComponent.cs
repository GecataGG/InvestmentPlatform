using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPlatform.Web.ViewComponents
{
    public class ChatSidebarViewComponent : ViewComponent
    {
        private readonly IAIProvider aiProvider;

        public ChatSidebarViewComponent(IAIProvider aiProvider)
        {
            this.aiProvider = aiProvider;
        }

        public IViewComponentResult Invoke(int? assetId, string? assetSymbol)
        {
            var model = new ChatSidebarViewModel
            {
                AssetId = assetId,
                AssetSymbol = assetSymbol,
                IsDemoMode = !aiProvider.IsAvailable
            };

            return View(model);
        }
    }
}