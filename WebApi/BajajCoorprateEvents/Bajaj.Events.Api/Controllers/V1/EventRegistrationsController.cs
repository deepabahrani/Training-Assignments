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
public class EventRegistrationsController : ControllerBase
{
    private readonly EventRegistrationsService _eventRegistrationsService;

    public EventRegistrationsController(EventRegistrationsService eventRegistrationsService)
    {
        _eventRegistrationsService = eventRegistrationsService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<EventRegistration>>> GetAllEventRegistrations()
    {
        var registrations = await _eventRegistrationsService.GetAllEventRegistrationsAsync();

        if (registrations.Count > 0)
            return Ok(registrations);

        return NoContent();
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventRegistration>> GetDetails(int id)
    {
        return await _eventRegistrationsService.GetEventRegistrationDetails(id);
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<EventRegistration>> PostEventRegistration(EventRegistration registration)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventRegistrationsService.InsertEventRegistration(registration);

            if (result > 0)
                return CreatedAtAction("GetDetails", new { id = registration.RegistrationId }, registration);
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Addition of event registration failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<EventRegistration>> UpdateEventRegistration(EventRegistration registration)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventRegistrationsService.UpdateEventRegistration(registration);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Updation of event registration failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<EventRegistration>> DeleteEventRegistration(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventRegistrationsService.DeleteEventRegistration(id);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Deletion of event registration failed");
    }
}
