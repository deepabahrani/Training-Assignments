using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;
using Bajaj.Events.Domain.Vms;

namespace Bajaj.Events.Application.Services;

public class SecurityService(ISecurityRepository _securityRepository, ITokenGenerator _tokenGenerate)
{
    
    public async Task<AuthenticationResponse> AuthenticateCredentials(User user)
    {
        var existingUser = await _securityRepository.AuthenticateCredentials(user.UserName);
        if (existingUser != null)
        {
            bool isUser = BCrypt.Net.BCrypt.Verify(user.Password, existingUser.Password);
            if (isUser == true)
            {
                return new AuthenticationResponse()
                {
                    IsAuthenciated = true,
                    UserName = existingUser.UserName,
                    AuthToken = "dummy-token",
                    Role = existingUser.role.RoleName,
                    Message = "You have logged in successfully!"
                };
            }
        }
        return new AuthenticationResponse()
        {
            IsAuthenciated = false,
            Message = "Login Failed! Please check your credentials!"
        };
    }
}
