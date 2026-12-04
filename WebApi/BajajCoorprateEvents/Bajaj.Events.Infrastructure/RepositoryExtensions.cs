using Bajaj.Events.Application.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Infrastructure
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection collection)
        {

            collection.AddScoped<ICommonRepository<Organization>, CommonRepository<Organization>>();
            collection.AddScoped<ICommonRepository<Department>, CommonRepository<Department>>();
            collection.AddScoped<ICommonRepository<Employee>, CommonRepository<Employee>>();
            collection.AddScoped<ICommonRepository<User>, CommonRepository<User>>();
            collection.AddScoped<ICommonRepository<Role>, CommonRepository<Role>>();
            collection.AddScoped<ICommonRepository<EventCategory>, CommonRepository<EventCategory>>();
            collection.AddScoped<ICommonRepository<Venue>, CommonRepository<Venue>>();
            collection.AddScoped<ICommonRepository<Event>, CommonRepository<Event>>();
            collection.AddScoped<ICommonRepository<EventSession>, CommonRepository<EventSession>>();
            collection.AddScoped<ICommonRepository<EventRegistration>, CommonRepository<EventRegistration>>();
            collection.AddScoped<ICommonRepository<EventFeedback>, CommonRepository<EventFeedback>>();
            collection.AddScoped<ISecurityRepository, SecurityRepository>();
            return collection;
        }
    }
}
