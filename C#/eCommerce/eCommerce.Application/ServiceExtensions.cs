using eCommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Application
{
    public static  class ServiceExtensions
    {
        public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
        {
            // Register your services here
            services.AddScoped<ProductsService>();

            return services;
        }
    }
}
