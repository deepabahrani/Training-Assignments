using eCommerce.Application.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection services)
    {
        // Register the DbContext with the dependency injection container
        services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();

        return services;
    }
}
