using eCommerce.Application.Contracts;
using eCommerce.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class InfrastructreExtensions
{
    public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<IProductRepository, ProductRepository>();
        collection.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        collection.AddScoped<IOrderRepository, OrderRepository>();
        return collection;
    }
}
