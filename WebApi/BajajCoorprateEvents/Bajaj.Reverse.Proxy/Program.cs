
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Rate Limiting Policies
builder.Services.AddRateLimiter(options =>
{
    // Return HTTP 429 Too Many Requests
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Fixed Window Policy
    options.AddFixedWindowLimiter("fixedPolicy", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromSeconds(10);

        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 2;
    });
});

// 2. Add YARP Reverse Proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// 3. Build Application
var app = builder.Build();

// 4. Configure Middleware
app.UseRateLimiter();

// 5. Default Endpoint
app.MapGet("/", () => "Hello World!");

// 6. Apply Rate Limiting Policy
app.MapGet("/test", () => "Rate Limiting Test Successful!")
   .RequireRateLimiting("fixedPolicy");

// 7. Map Reverse Proxy
app.MapReverseProxy();

app.Run();
