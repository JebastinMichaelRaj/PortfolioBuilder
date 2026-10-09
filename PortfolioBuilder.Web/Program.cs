using PortfolioBuilder.Infrastructure.Data;
using PortfolioBuilder.Infrastructure.Interfaces;
using PortfolioBuilder.Infrastructure.Repositories;
using PortfolioBuilder.Security.Encryption;
using PortfolioBuilder.Services.Implementation;
using PortfolioBuilder.Services.Interfaces;
using PortfolioBuilder.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSession(o => {
    o.IdleTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue("AppSettings:SessionTimeout", 480));
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Cookie.Name = ".PortfolioBuilder.Session";
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(
    o => o.MultipartBodyLengthLimit = 10 * 1024 * 1024);

// Infrastructure
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

// Security
builder.Services.AddSingleton<IEncryptionService>(_ => {
    var c = builder.Configuration.GetSection("AppSettings");
    return new EncryptionService(
        c["EncryptionKey"] ?? "PB@2024#SecureKey!!PortfolioApp",
        c["EncryptionIV"] ?? "PB@IV#2024!!Encry");
});

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IPortfolioService, PortfolioService>();
builder.Services.AddScoped<IPortfolioExportService, PortfolioExportService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();
else
{
    app.UseGlobalExceptionHandler();
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Ensure uploads folder exists
Directory.CreateDirectory(
    Path.Combine(app.Environment.WebRootPath, "uploads", "profiles"));

// ── Routes ──────────────────────────────────────────────────

// Root "/" → redirect to Login
app.MapGet("/", context => {
    context.Response.Redirect("/Account/Login");
    return Task.CompletedTask;
});

// Public portfolio page (no auth): /portfolio/{slug}
app.MapControllerRoute(
    name: "public-portfolio",
    pattern: "portfolio/{slug}",
    defaults: new { controller = "Portfolio", action = "Public" });

// Master management pages
app.MapControllerRoute(
    name: "master",
    pattern: "Master/{action=Roles}/{id?}",
    defaults: new { controller = "Master" });

// Default: /Controller/Action → Account/Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// ── Startup seed ─────────────────────────────────────────────
await SeedDefaultAdminAsync(app);
app.Run();

// ─────────────────────────────────────────────────────────────
static async Task SeedDefaultAdminAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var ur = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    var en = scope.ServiceProvider.GetRequiredService<IEncryptionService>();
    try
    {
        var a = await ur.GetByUsernameAsync("superadmin");
        if (a != null && a.PasswordHash == "PLACEHOLDER_HASH")
        {
            a.PasswordHash = en.HashPassword("Admin@123", out var salt);
            a.PasswordSalt = salt;
            await ur.UpdateAsync(a);
            app.Logger.LogInformation("✓ Default admin seeded. Login: superadmin / Admin@123");
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Seed failed — check your SQL connection string in appsettings.json.");
    }
}
