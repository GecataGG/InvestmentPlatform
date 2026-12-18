using InvestmentPlatform.Core.Interfaces;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace InvestmentPlatform.Web.Infrastructure
{
    public class UserInitializationFilter : IAsyncActionFilter
    {
        private readonly IAccountService accountService;
        private readonly IMemoryCache cache;

        public UserInitializationFilter(IAccountService accountService, IMemoryCache cache)
        {
            this.accountService = accountService;
            this.cache = cache;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var userId = context.HttpContext.User.GetUserId();

            if (userId != null)
            {
                var cacheKey = $"user-initialized:{userId}";

                if (!cache.TryGetValue(cacheKey, out _))
                {
                    await accountService.InitializeUserAsync(userId);
                    cache.Set(cacheKey, true, TimeSpan.FromHours(12));
                }
            }

            await next();
        }
    }
}