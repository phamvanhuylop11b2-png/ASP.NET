using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("WebApplication2Context")
    ?? throw new InvalidOperationException("Connection string 'WebApplication2Context' not found.");

builder.Services.AddDbContext<WebApplication2Context>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<WebApplication2Context>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var context = scope.ServiceProvider.GetRequiredService<WebApplication2Context>();

    foreach (var roleName in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new IdentityRole(roleName));
    }

    var adminUser = await userManager.FindByEmailAsync("admin@example.com");
    if (adminUser == null)
    {
        adminUser = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" };
        await userManager.CreateAsync(adminUser, "Admin@123");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    if (!context.Genre.Any())
    {
        var hanhDong = new Genre { Name = "Hành động" };
        var hoatHinh = new Genre { Name = "Hoạt hình" };
        context.Genre.AddRange(hanhDong, hoatHinh);
        await context.SaveChangesAsync();

        if (!context.Movie.Any())
        {
            context.Movie.AddRange(
                new Movie
                {
                    Title = "Tom and Jerry",
                    ReleaseDate = new DateTime(2026, 1, 1),
                    Duration = 120,
                    GenreId = hoatHinh.Id
                },
                new Movie
                {
                    Title = "Doremon",
                    ReleaseDate = new DateTime(2000, 1, 1),
                    Duration = 30,
                    GenreId = hoatHinh.Id
                }
            );
            await context.SaveChangesAsync();
        }
    }
}

app.Run();
