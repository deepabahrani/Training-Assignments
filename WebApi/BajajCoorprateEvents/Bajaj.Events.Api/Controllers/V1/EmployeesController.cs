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
public class EmployeesController : ControllerBase
{
    private readonly EmployeesService _employeesService;

    public EmployeesController(EmployeesService employeesService)
    {
        _employeesService = employeesService;
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Employee>>> GetAllEmployees()
    {
        var employees = await _employeesService.GetAllEmployeesAsync();

        if (employees.Count > 0)
            return Ok(employees);

        return NoContent();
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Employee>> GetDetails(int id)
    {
        return await _employeesService.GetEmployeeDetails(id);
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Employee>> PostEmployee(Employee employee)
    {
        if (ModelState.IsValid)
        {
            int result = await _employeesService.InsertEmployee(employee);

            if (result > 0)
                return CreatedAtAction("GetDetails", new { id = employee.EmployeeId }, employee);
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Addition of employee failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult<Employee>> UpdateEmployee(Employee employee)
    {
        if (ModelState.IsValid)
        {
            int result = await _employeesService.UpdateEmployee(employee);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Updation of employee failed");
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpDelete]
    public async Task<ActionResult<Employee>> DeleteEmployee(int id)
    {
        if (ModelState.IsValid)
        {
            int result = await _employeesService.DeleteEmployee(id);

            if (result > 0)
                return NoContent();
            else
                return BadRequest("One or more validations error occur");
        }
        else
            return BadRequest("Deletion of employee failed");
    }
}
