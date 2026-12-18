using System.Security.Claims;

namespace InvestmentPlatform.Web.Infrastructure
{
    public static class ClaimsPrincipalExtensions
    {
        // Id-то на влезлия потребител (от cookie-то на Identity)
        public static string? GetUserId(this ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}