using InvestmentPlatform.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static InvestmentPlatform.Data.Common.EntityValidationConstants;

namespace InvestmentPlatform.Data.Common.SeedData
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, string adminEmail, string adminPassword)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var context = services.GetRequiredService<InvestmentPlatformDbContext>();

            // 1. Роли
            foreach (var role in new[] { RoleConstants.Admin, RoleConstants.User })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Администратор
            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",
                    LastName = "Platform"
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Неуспешно създаване на администратор: {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(admin, RoleConstants.Admin))
            {
                await userManager.AddToRoleAsync(admin, RoleConstants.Admin);
            }

            // 3. Виртуален портфейл за администратора
            if (!await context.Wallets.AnyAsync(w => w.UserId == admin.Id))
            {
                context.Wallets.Add(new Wallet
                {
                    UserId = admin.Id,
                    Balance = MoneyConstants.InitialBalance,
                    InitialBalance = MoneyConstants.InitialBalance,
                    Currency = MoneyConstants.DefaultCurrency
                });

                await context.SaveChangesAsync();
            }
        }
    }
}