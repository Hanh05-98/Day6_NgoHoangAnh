using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Day6_NgoHoangAnh.Data;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Day6_NgoHoangAnhContext")
    ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<Day6_NgoHoangAnhContext>(o => o.UseSqlServer(connectionString));

// Đăng ký Identity (có Role)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<Day6_NgoHoangAnhContext>()
    .AddDefaultTokenProviders();

// Đường dẫn khi chưa đăng nhập / không đủ quyền
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();
var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();   // 1. xác thực – phải đặt TRƯỚC
app.UseAuthorization();    // 2. phân quyền

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    foreach (var roleName in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create role '{roleName}': {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
            }
        }
    }

    var adminEmail = builder.Configuration["Identity:AdminEmail"];
    var adminPassword = builder.Configuration["Identity:AdminPassword"];
    if (string.IsNullOrWhiteSpace(adminEmail) != string.IsNullOrWhiteSpace(adminPassword))
    {
        throw new InvalidOperationException("Configure both Identity:AdminEmail and Identity:AdminPassword to seed the Admin account.");
    }

    if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
    {
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail };
            var createResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create Admin account: {string.Join("; ", createResult.Errors.Select(error => error.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            var addToRoleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
            if (!addToRoleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not assign Admin role: {string.Join("; ", addToRoleResult.Errors.Select(error => error.Description))}");
            }
        }
    }
    else
    {
        app.Logger.LogWarning("Admin account was not seeded. Configure Identity:AdminEmail and Identity:AdminPassword in User Secrets.");
    }
}

app.Run();