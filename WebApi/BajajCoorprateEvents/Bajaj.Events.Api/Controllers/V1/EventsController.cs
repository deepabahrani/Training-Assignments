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
public class EventsController : ControllerBase
{
    private readonly EventsService _eventsService;

    public EventsController(EventsService eventsService)
    {
        _eventsService = eventsService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Event>>> GetAllEvents()
    {
        var events = await _eventsService.GetAllEventsAsync();

        if (events.Count > 0)
            return Ok(events);

        return NoContent();
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Event>> GetEventDetails(int id)
    {
        return await _eventsService.GetEventDetails(id);
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Event>> PostEvent(Event eventData)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventsService.InsertEvent(eventData);

            if (result > 0)
                return CreatedAtAction("GetDetails", new { id = eventData.EventId }, eventData);
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Addition of event failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<Event>> UpdateEvent(Event eventData)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventsService.UpdateEvent(eventData);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Updation of event failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<Event>> DeleteEvent(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventsService.DeleteEvent(id);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Deletion of event failed");
    }
}
