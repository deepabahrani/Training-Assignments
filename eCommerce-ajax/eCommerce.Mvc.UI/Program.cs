using eCommerce.Application;
using eCommerce.Dal;
using eCommerce.Infrastructure;
using eCommerce.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ECommerceConStr")));

builder.Services.AddInfrastructureRegistrations();
builder.Services.AddServiceRegistrations();

var app = builder.Build();

// Development convenience: applies migrations and adds a starter catalogue to an empty database.
// Controlled by "Seed:Enabled" (true in appsettings.Development.json, false everywhere else).
if (app.Configuration.GetValue<bool>("Seed:Enabled"))
{
    await app.Services.SeedCatalogAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 404s and other bare status codes get the styled page instead of a blank browser default.
app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
