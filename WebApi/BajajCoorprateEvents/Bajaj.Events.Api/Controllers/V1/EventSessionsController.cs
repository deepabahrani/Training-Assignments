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
public class EventSessionsController : ControllerBase
{
    private readonly EventSessionsService _eventSessionsService;

    public EventSessionsController(EventSessionsService eventSessionsService)
    {
        _eventSessionsService = eventSessionsService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<EventSession>>> GetAllEventSessions()
    {
        var sessions = await _eventSessionsService.GetAllEventSessionsAsync();

        if (sessions.Count > 0)
            return Ok(sessions);

        return NoContent();
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventSession>> GetEventSessionDetails(int id)
    {
        return await _eventSessionsService.GetEventSessionDetails(id);
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<EventSession>> PostEventSession(EventSession session)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventSessionsService.InsertEventSession(session);

            if (result > 0)
                return CreatedAtAction("GetDetails", new { id = session.SessionId }, session);
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Addition of event session failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<EventSession>> UpdateEventSession(EventSession session)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventSessionsService.UpdateEventSession(session);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Updation of event session failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<EventSession>> DeleteEventSession(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventSessionsService.DeleteEventSession(id);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Deletion of event session failed");
    }
}
