using Asp.Versioning;
using Bajaj.Events.Application.Services;
using Bajaj.Events.Domain;
using Bajaj.Events.Domain.Vms;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class SecurityController(SecurityService _securityService) : ControllerBase
{

    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthenticationResponse>> Post(User user)
    {
        
        var result = await _securityService.AuthenticateCredentials(user);
        if (result.IsAuthenciated)
        {
            return Ok(result);
        }
        else
        {
            return NotFound(result);
        }
    }
}
