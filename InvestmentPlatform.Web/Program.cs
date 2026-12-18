using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using System.Globalization;
using InvestmentPlatform.Core;
using InvestmentPlatform.Data;
using InvestmentPlatform.Data.Common.SeedData;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Web.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- База данни ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<InvestmentPlatformDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();


// ---------- Identity (потребители + роли) ----------
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<InvestmentPlatformDbContext>();

// ---------- Repositories и Services ----------
builder.Services.AddRepositories();
builder.Services.AddCoreServices(builder.Configuration);

// ---------- MVC ----------
builder.Services.AddMemoryCache();

builder.Services.AddControllersWithViews(options =>
{
    // CSRF защита за всички POST заявки
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Wallet + Watchlist + роля за всеки нов потребител
    options.Filters.Add<UserInitializationFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Лимит за AI чата: до 10 въпроса в минута на потребител (пази от разходи по AI API)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("chat", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User.GetUserId() ?? httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

builder.Services.AddRazorPages(); // за Identity (Login/Register)

var app = builder.Build();

// ---------- Начални данни: роли и администратор ----------
using (var scope = app.Services.CreateScope())
{
    var adminEmail = builder.Configuration["AdminUser:Email"]
        ?? throw new InvalidOperationException("Липсва AdminUser:Email в appsettings.");
    var adminPassword = builder.Configuration["AdminUser:Password"]
        ?? throw new InvalidOperationException("Липсва AdminUser:Password в appsettings.");

    await DbSeeder.SeedAsync(scope.ServiceProvider, adminEmail, adminPassword);
}

// ---------- HTTP pipeline ----------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Десетична точка и цени в долари, независимо от езика на Windows
var culture = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = [culture],
    SupportedUICultures = [culture]
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimiter();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();