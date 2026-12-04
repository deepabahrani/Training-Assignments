using Asp.Versioning;
using Bajaj.Corporate.Events.Domain;
using Bajaj.Events.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Events.Api.Controllers.V1
{

    [Route("api/v{version:apiVersion}/[controller]")]
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("1.1")]
    public class UsersController : ControllerBase
    {
        private readonly UsersService _usersService;

        public UsersController(UsersService userService)
        {
            _usersService = userService;
        }

        [MapToApiVersion("1.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAllUsers()
        {
            var roles = await _usersService.GetAllUsersAsync();

            if (roles.Count > 0)
                return Ok(roles);

            return NoContent();
        }


        [MapToApiVersion("1.1")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<User>> GetDetails(int id)
        {
            return await _usersService.GetUserDetails(id);
        }
    }

}