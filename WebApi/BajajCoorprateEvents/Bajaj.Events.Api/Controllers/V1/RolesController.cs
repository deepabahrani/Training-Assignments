using Microsoft.AspNetCore.Mvc;
using Bajaj.Events.Domain;
using Asp.Versioning;
using Bajaj.Events.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;


namespace Bajaj.Events.Api.Controllers.V1;


[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("1.1")]
[EnableCors(policyName:"BajajPolicy")]
//[Authorize]
public class RolesController : ControllerBase
{
    private readonly RolesService _rolesService;

    public RolesController(RolesService rolesService)
    {
        _rolesService = rolesService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Role>>> GetAllRoles()
    {
        var roles = await _rolesService.GetAllRolesAsync();

        if (roles.Count > 0)
            return Ok(roles);

        return NoContent();
    }


    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Role>> GetRoleDetails(int id)
    {
        return await _rolesService.GetRoleDetails(id);
    }


    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Role>> PostRole(Role role)
    {
        if (ModelState.IsValid)
        {
            int result = await _rolesService.InsertRole(role);
            if (result > 0)
            {
                return CreatedAtAction("GetDetails",
               new { id = role.RoleId }, role);
            }
            else
            {
                return BadRequest("One or more validations error occur");
            }
        }
        else
        {
            return BadRequest("Addition of role failed");
        }
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<Role>> UpdateRole(Role role)
    {
        if (ModelState.IsValid)
        {
            int result = await _rolesService.UpdateRole(role);
            if (result > 0)
            {
                return NoContent();
            }
            else
            {
                return BadRequest("One or more validations error occur");
            }
        }
        else
        {
            return BadRequest("Updation of role failed");
        }
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<Role>> DeleteRole(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _rolesService.DeleteRole(id);
            if (result > 0)
            {
                return NoContent();
            }
            else
            {
                return BadRequest("One or more validations error occur");
            }
        }
        else
        {
            return BadRequest("Deletion of role failed");
        }
    }
}
