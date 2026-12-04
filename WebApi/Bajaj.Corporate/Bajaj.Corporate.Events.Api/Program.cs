
using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Bajaj.Corporate.Events.Domain;
using Bajaj.Corporate.Events.Application;
using Bajaj.Corporate.Events.Dal;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Controllers
builder.Services.AddControllers();

// 2. Add Swagger and OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// 3. Database Connection
builder.Services.AddDbContext<BajajCorporateEventsDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("BajajEventsConStr"));
});

// 4. Dependency Injection
builder.Services.AddInfrastructureRegistrations();
builder.Services.AddServiceRegistrations();

// 5. API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);

    options.AssumeDefaultVersionWhenUnspecified = true;

    options.ReportApiVersions = true;

    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("X-Api-Version")
    );

}).AddMvc();

var app = builder.Build();

// 6. Configure HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
