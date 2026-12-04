using Microsoft.AspNetCore.Mvc;
using Bajaj.Events.Domain;
using Asp.Versioning;
using Bajaj.Events.Application.Services;

namespace Bajaj.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("1.1")]
public class OrganizationsController : ControllerBase
{
    private readonly OrganizationsService _organizationsService;

    public OrganizationsController(OrganizationsService organizationsService)
    {
        _organizationsService = organizationsService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Organization>>> GetAllOrganizations()
    {
        var organizations = await _organizationsService.GetAllOrganizationsAsync();

        if (organizations.Count > 0)
            return Ok(organizations);

        return NoContent();
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Organization>> GetOrganizationDetails(int id)
    {
        return await _organizationsService.GetOrganizationDetails(id);
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Organization>> PostOrganization(Organization organization)
    {
        if (ModelState.IsValid)
        {
            int result = await _organizationsService.InsertOrganization(organization);

            if (result > 0)
            {
                return CreatedAtAction("GetDetails",
                    new { id = organization.OrganizationId }, organization);
            }
            else
            {
                return BadRequest("One or more validations error occur");
            }
        }
        else
        {
            return BadRequest("Addition of organization failed");
        }
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<Organization>> UpdateOrganization(Organization organization)
    {
        if (ModelState.IsValid)
        {
            int result = await _organizationsService.UpdateOrganization(organization);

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
            return BadRequest("Updation of organization failed");
        }
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<Organization>> DeleteOrganization(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _organizationsService.DeleteOrganization(id);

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
            return BadRequest("Deletion of organization failed");
        }
    }
}
