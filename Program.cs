using DeviceHubLite.Data;
using DeviceHubLite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite (no external DB creds needed)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();
    await db.Database.EnsureCreatedAsync(); // simple & reliable for demo
    await SeedAsync(services);
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

static async Task SeedAsync(IServiceProvider services)
{
    var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userMgr = services.GetRequiredService<UserManager<IdentityUser>>();
    var db = services.GetRequiredService<ApplicationDbContext>();

    // Roles
    foreach (var role in new[] { "Admin", "User" })
        if (!await roleMgr.RoleExistsAsync(role))
            await roleMgr.CreateAsync(new IdentityRole(role));

    // Admin
    var adminEmail = "admin@example.com";
    var admin = await userMgr.FindByEmailAsync(adminEmail);
    if (admin == null)
    {
        admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await userMgr.CreateAsync(admin, "Admin#12345");
        await userMgr.AddToRoleAsync(admin, "Admin");
    }

    // Seed lookups
    foreach (var name in new[] { "Apple", "Samsung", "Google" })
        if (!db.Brands.Any(b => b.Name == name)) db.Brands.Add(new Brand { Name = name });

    foreach (var name in new[] { "AT&T", "T-Mobile", "Boost Mobile", "Cricket" })
        if (!db.InsuranceProviders.Any(p => p.Name == name)) db.InsuranceProviders.Add(new InsuranceProvider { Name = name });

    await db.SaveChangesAsync();

    // Seed a couple devices (IMEIs are demo Luhn-valid)
    if (!db.Devices.Any())
    {
        var apple = db.Brands.First(b => b.Name == "Apple");
        var samsung = db.Brands.First(b => b.Name == "Samsung");
        var att = db.InsuranceProviders.First(p => p.Name == "AT&T");
        var tmo = db.InsuranceProviders.First(p => p.Name == "T-Mobile");

        db.Devices.AddRange(
            new Device { BrandId = apple.Id, InsuranceProviderId = att.Id, ModelName = "iPhone 15", Imei = "356938035643809" },
            new Device { BrandId = samsung.Id, InsuranceProviderId = tmo.Id, ModelName = "Galaxy S24", Imei = "490154203237518" }
        );
        await db.SaveChangesAsync();
    }
}
