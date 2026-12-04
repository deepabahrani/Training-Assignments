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
public class EventFeedbacksController : ControllerBase
{
    private readonly EventFeedbacksService _eventFeedbacksService;

    public EventFeedbacksController(EventFeedbacksService eventFeedbacksService)
    {
        _eventFeedbacksService = eventFeedbacksService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<EventFeedback>>> GetAllEventFeedbacks()
    {
        var feedbacks = await _eventFeedbacksService.GetAllEventFeedbacksAsync();

        if (feedbacks.Count > 0)
            return Ok(feedbacks);

        return NoContent();
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventFeedback>> GetDetails(int id)
    {
        return await _eventFeedbacksService.GetEventFeedbackDetails(id);
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<EventFeedback>> PostFeedback(EventFeedback feedback)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventFeedbacksService.InsertEventFeedback(feedback);

            if (result > 0)
                return CreatedAtAction("GetDetails", new { id = feedback.FeedbackId }, feedback);
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Addition of event feedback failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<EventFeedback>> UpdateFeedback(EventFeedback feedback)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventFeedbacksService.UpdateEventFeedback(feedback);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Updation of event feedback failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<EventFeedback>> DeleteFeedback(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventFeedbacksService.DeleteEventFeedback(id);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Deletion of event feedback failed");
    }
}
