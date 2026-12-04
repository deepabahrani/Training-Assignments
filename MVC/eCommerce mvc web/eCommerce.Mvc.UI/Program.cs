using eCommerce.Application;
using eCommerce.Application.Contracts;
using eCommerce.Dal;
using eCommerce.Infrastructure;
using eCommerce.Mvc.UI.Middleware;
using eCommerce.Mvc.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Login/Register: 5 attempts per minute per IP address
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    // Placing orders: 10 per minute per IP address
    options.AddPolicy("checkout", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    // What the user sees when blocked
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

        await context.HttpContext.Response.WriteAsync(
            "Too many attempts. Please wait a minute and try again.", token);
    };
});

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

// Session (shopping bag). Session needs a cache to store its data.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// Database (shop tables + Identity tables live in the same database)
builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ECommerceConStr")));

// Login / sign-up (ASP.NET Core Identity)
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
    })
    .AddEntityFrameworkStores<ECommerceDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

// Razorpay (keys come from appsettings / user-secrets - never hard-code them)
var razorpay = builder.Configuration.GetSection("Razorpay").Get<RazorpaySettings>() ?? new RazorpaySettings();
builder.Services.AddSingleton(razorpay);
builder.Services.AddHttpClient<IPaymentGateway, RazorpayGateway>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddInfrastructureRegistrations();
builder.Services.AddServiceRegistrations();
builder.Services.AddScoped<CartBuilder>();
builder.Services.AddSingleton<InvoicePdfService>();

var app = builder.Build();

// Create the database + sample data.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ECommerceDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    await db.Database.EnsureCreatedAsync();

    // Development helper: if the database was created by an older version of this
    // project (missing tables/columns), rebuild it. EnsureCreated cannot upgrade a schema.
    if (app.Environment.IsDevelopment() && !await SchemaIsCurrentAsync(db))
    {
        logger.LogWarning("Database schema is out of date - dropping and recreating the development database.");
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
    }

    await DbInitializer.SeedAsync(db);
}

static async Task<bool> SchemaIsCurrentAsync(ECommerceDbContext db)
{
    try
    {
        await db.Users.AnyAsync();
        await db.Orders.AnyAsync();
        await db.OrderItems.AnyAsync();
        await db.Categories.Select(c => c.Picture).FirstOrDefaultAsync();
        await db.Products.Select(p => p.Rating).FirstOrDefaultAsync();
        return true;
    }
    catch (Exception)
    {
        return false;
    }
}

app.UseExceptionHandler("/Home/Error");                                   // catches every unhandled error
app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");     // friendly 404, 403 and so on

if (!app.Environment.IsDevelopment()) app.UseHsts();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseSession();
app.UseSession();
app.UseAuthentication();   // who is the user?
app.UseAuthorization();    // is the user allowed?

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
