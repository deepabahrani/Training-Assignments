using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Bajaj.Events.Infrastructure
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection collection)
        {
            collection.AddScoped<ICommonRepository<User>, ICommonRepository<User>>();
            collection.AddScoped<ICommonRepository<Role>, ICommonRepository<Role>>();
            return collection;
        }
    }
}