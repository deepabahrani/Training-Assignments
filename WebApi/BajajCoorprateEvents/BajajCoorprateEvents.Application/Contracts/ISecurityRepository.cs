using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Contracts;

public interface ISecurityRepository
{
    Task<User> AuthenticateCredentials(string userName);

}
