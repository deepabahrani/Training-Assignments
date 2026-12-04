
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;
using Microsoft.Extensions.Configuration;

namespace Bajaj.Events.Application.Services;

public class TokenGeneratorService : ITokenGenerator
{
    private readonly SymmetricSecurityKey _key;

    // Constructor
    public TokenGeneratorService(IConfiguration config)
    {
        _key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(config["BajajJwt:Secret"]!)
        );
    }

    public string GenerateToken(User user)
    {
        var claims = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Email, user.UserName),
            new Claim(ClaimTypes.Role, user.role.RoleName)
        };

        var credentials = new SigningCredentials(
            _key,
            SecurityAlgorithms.HmacSha512Signature
        );

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(60),
            SigningCredentials = credentials,
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }
}
