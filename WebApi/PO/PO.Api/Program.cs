
using Microsoft.EntityFrameworkCore;
using PO.Api;
using PO.Application;
using PO.Dal;
using PO.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers
builder.Services.AddControllers();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database Connection
string connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register Repository
builder.Services.AddScoped<ICustomerRepository>(provider =>
    new CustomerRepository(connectionString));

// Register Service
builder.Services.AddScoped<CustomerService>();

var app = builder.Build();

// Swagger Configuration
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Map Controllers - DO NOT REMOVE
app.MapControllers();

app.Run();
