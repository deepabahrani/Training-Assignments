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
public class DepartmentsController : ControllerBase
{
    private readonly DepartmentsService _departmentsService;

    public DepartmentsController(DepartmentsService departmentsService)
    {
        _departmentsService = departmentsService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Department>>> GetAllDepartments()
    {
        var departments = await _departmentsService.GetAllDepartmentsAsync();

        if (departments.Count > 0)
            return Ok(departments);

        return NoContent();
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Department>> GetDetails(int id)
    {
        return await _departmentsService.GetDepartmentDetails(id);
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Department>> PostDepartment(Department department)
    {
        if (ModelState.IsValid)
        {
            int result = await _departmentsService.InsertDepartment(department);

            if (result > 0)
                return CreatedAtAction("GetDetails", new { id = department.DepartmentId }, department);
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Addition of department failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<Department>> UpdateDepartment(Department department)
    {
        if (ModelState.IsValid)
        {
            int result = await _departmentsService.UpdateDepartment(department);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Updation of department failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<Department>> DeleteDepartment(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _departmentsService.DeleteDepartment(id);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Deletion of department failed");
    }
}
