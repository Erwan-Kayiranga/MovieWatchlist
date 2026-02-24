using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using System.Linq;
using MovieWatchlist.Data.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.Use(async (context, next) =>
{
    await next();

    // only when authenticated
    if (context.User?.Identity?.IsAuthenticated != true)
        return;

    // prevent redirect loops: allow these paths
    var path = context.Request.Path.Value?.ToLower() ?? "";

    var allowed = new[]
    {
        "/identity/account/manage/changepassword",
        "/identity/account/logout",
        "/identity/account/login",
        "/identity/account/forgotpassword",
        "/identity/account/resetpassword",
        "/css/", "/js/", "/lib/", "/favicon.ico"
    };

    if (allowed.Any(a => path.StartsWith(a)))
        return;

    // load user + check flag
    var userManager = context.RequestServices.GetRequiredService<UserManager<MovieWatchlist.Data.Models.ApplicationUser>>();
    var user = await userManager.GetUserAsync(context.User);

    if (user != null && user.MustChangePassword)
    {
        context.Response.Redirect("/Identity/Account/Manage/ChangePassword");
    return;
    }
});

app.UseAuthorization();

app.MapRazorPages();

// ✅ Seed Admin role + Admin account
await SeedAdminAsync(app);

app.Run();

static async Task SeedAdminAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    const string adminRole = "Admin";

    if (!await roleManager.RoleExistsAsync(adminRole))
        await roleManager.CreateAsync(new IdentityRole(adminRole));

    // Change these if you want
    var adminEmail = "admin@moviewatchlist.local";
    var adminPassword = "Admin123!";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (!result.Succeeded) return;
    }

    if (!await userManager.IsInRoleAsync(adminUser, adminRole))
        await userManager.AddToRoleAsync(adminUser, adminRole);
}