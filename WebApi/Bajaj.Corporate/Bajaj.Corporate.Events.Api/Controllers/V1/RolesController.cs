
using Asp.Versioning;
using Bajaj.Events.Application.Services;
using Bajaj.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Events.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("1.1")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly RolesService _rolesService;

        public RolesController(RolesService rolesService)
        {
            _rolesService = rolesService;
        }

        // GET: api/v1/Roles
        [HttpGet]
        [MapToApiVersion("1.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<Role>>> GetAllRoles()
        {
            var roles = await _rolesService.GetAllRolesAsync();

            if (roles != null && roles.Count > 0)
            {
                return Ok(roles);
            }

            return NoContent();
        }

        // GET: api/v1.1/Roles/1
        [HttpGet("{id:int}")]
        [MapToApiVersion("1.1")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Role>> GetDetails(int id)
        {
            var role = await _rolesService.GetRoleDetails(id);

            if (role == null)
            {
                return NotFound();
            }

            return Ok(role);
        }
    }
}
