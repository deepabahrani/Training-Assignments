using Microsoft.Extensions.DependencyInjection;
using Bajaj.Events.Application.Services;

namespace Bajaj.Events.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<UsersService>();
        collection.AddScoped<RolesService>();

        return collection;
    }
}