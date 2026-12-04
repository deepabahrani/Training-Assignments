using Microsoft.Extensions.DependencyInjection;
using Bajaj.Events.Application.Services;
using Bajaj.Events.Application.Contracts;

namespace Bajaj.Events.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<UsersService>();
        collection.AddScoped<RolesService>();
        collection.AddScoped<DepartmentsService>();
        collection.AddScoped<EmployeesService>();
        collection.AddScoped<EventCategoriesService>();
        collection.AddScoped<EventFeedbacksService>();
        collection.AddScoped<EventRegistrationsService>();
        collection.AddScoped<EventSessionsService>();
        collection.AddScoped<EventsService>();
        collection.AddScoped<EventSessionsService>();
        collection.AddScoped<OrganizationsService>();
        collection.AddScoped<VenuesService>();
        collection.AddScoped<SecurityService>();

        collection.AddScoped<ITokenGenerator, TokenGeneratorService>();
      
        return collection;
    }
}
