using eCommerce.Application.Contracts;
using eCommerce.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<IProductRepository, ProductRepository>();
        // Anything still asking for ICommonRepository<Product> gets the same product repository.
        collection.AddScoped<ICommonRepository<Product>>(sp => sp.GetRequiredService<IProductRepository>());
        collection.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        return collection;
    }
}
