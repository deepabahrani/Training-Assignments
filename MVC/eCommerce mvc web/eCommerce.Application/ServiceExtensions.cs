using eCommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<ProductsService>();
        collection.AddScoped<CategoriesService>();
        collection.AddScoped<OrdersService>();
        return collection;
    }
}
