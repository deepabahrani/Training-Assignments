

using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Contracts;

public interface ITokenGenerator
{
    string GenerateToken(User user); // this is the payload 

}
