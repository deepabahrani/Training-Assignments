
using FirstWebApiEx.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstWebApiEx.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly List<Employee> _employees;

    public EmployeesController()
    {
        _employees = new List<Employee>()
        {
            new() { EmployeeId = 1001, ContactName = "Deepa Behrani", City = "Pune", Country = "India", State = "Maharashtra" },
            new() { EmployeeId = 1002, ContactName = "Ria Behrani", City = "Mumbai", Country = "India", State = "Maharashtra" },
            new() { EmployeeId = 1003, ContactName = "Divya Behrani", City = "Bengalore", Country = "Maldives", State = "South India" },
            new() { EmployeeId = 1004, ContactName = "Janvi Behrani", City = "Indore", Country = "USA", State = "M.P" }
        };
    }

    // GET ALL EMPLOYEES
    //[HttpGet]
    //public List<Employee> Get()
    //{
    //    return _employees;
    //}

    // GET EMPLOYEE BY ID
    //[HttpGet("{id:int}")]
    //public Employee Get(int id)
    //{
    //    return _employees.Find(e => e.EmployeeId == id);
    //}

    // GET EMPLOYEES BY COUNTRY
    //[HttpGet("country/{country}")]
    //public List<Employee> Get(string country)
    //{
    //    return _employees.Where(e => e.Country == country).ToList();
    //}


    // Action Result 

    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]

    // GET ALL EMPLOYEES
    //[HttpGet]
    //public ActionResult<List<Employee>> Get()
    //{
    //    if (_employees.Count > 0)
    //    {
    //        return Ok(_employees);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}

    // GET EMPLOYEE BY ID
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //[HttpGet("{id:int}")]
    //public ActionResult<Employee> Get(int id)
    //{
    //    var employee = _employees.Find(e => e.EmployeeId == id);
    //    if (employee != null)
    //    {
    //        return Ok(employee);
    //    }
    //    else
    //    {
    //        return NotFound();
    //    }
    //}

    // GET EMPLOYEES BY COUNTRY
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //[HttpGet("country/{country}")]
    //public ActionResult<List<Employee>> Get(string country)
    //{
    //    var employees = _employees.Where(e => e.Country == country).ToList();
    //    if (employees.Count > 0)
    //    {
    //        return Ok(employees);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}


    // IAction Result 

    //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<Employee>))]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]

    // GET ALL EMPLOYEES
    //[HttpGet]
    //public IActionResult Get()
    //{
    //    if (_employees.Count > 0)
    //    {
    //        return Ok(_employees);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}

    // GET EMPLOYEE BY ID
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Employee))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var employee = _employees.Find(e => e.EmployeeId == id);
        if (employee != null)
        {
            return Ok(employee);
        }
        else
        {
            return NotFound();
        }
    }

    // GET EMPLOYEES BY COUNTRY
    //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<Employee>))]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //[HttpGet("country/{country}")]
    //public IActionResult Get(string country)
    //{
    //    var employees = _employees.Where(e => e.Country == country).ToList();
    //    if (employees.Count > 0)
    //    {
    //        return Ok(employees);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}

}
