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
public class EventCategoriesController : ControllerBase
{
    private readonly EventCategoriesService _eventCategoriesService;

    public EventCategoriesController(EventCategoriesService eventCategoriesService)
    {
        _eventCategoriesService = eventCategoriesService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<EventCategory>>> GetAllEventCategories()
    {
        var categories = await _eventCategoriesService.GetAllEventCategoriesAsync();

        if (categories.Count > 0)
            return Ok(categories);

        return NoContent();
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventCategory>> GetDetails(int id)
    {
        return await _eventCategoriesService.GetEventCategoryDetails(id);
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<EventCategory>> PostCategory(EventCategory category)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventCategoriesService.InsertEventCategory(category);

            if (result > 0)
                return CreatedAtAction("GetDetails", new { id = category.CategoryId }, category);
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Addition of event category failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<EventCategory>> UpdateCategoy(EventCategory category)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventCategoriesService.UpdateEventCategory(category);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Updation of event category failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<EventCategory>> DeleteCategory(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _eventCategoriesService.DeleteEventCategory(id);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Deletion of event category failed");
    }
}
