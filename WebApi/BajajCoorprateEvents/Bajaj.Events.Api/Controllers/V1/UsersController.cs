using Asp.Versioning;
using Bajaj.Events.Application.Services;
using Bajaj.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Events.Api.Controllers.V1;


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


    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Role>> PostUser(User user)
    {
        if (ModelState.IsValid)
        {
            int result = await _usersService.InsertUser(user);
            if (result > 0)
            {
                return CreatedAtAction("GetDetails",
               new { id = user.UserId }, user);
            }
            else
            {
                return BadRequest("One or more validations error occur");
            }
        }
        else
        {
            return BadRequest("Addition of user failed");
        }
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<User>> UpdateUser(User user)
    {
        if (ModelState.IsValid)
        {
            int result = await _usersService.UpdateUser(user);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Updation of user failed");
    }


    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<User>> DeleteUser(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _usersService.DeleteUser(id);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Deletion of user failed");
    }
}
