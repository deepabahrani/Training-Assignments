
using FirstWebApiEx.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstWebApiEx.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly List<Customer> _customers;

    public CustomersController()
    {
        _customers = new List<Customer>()
        {
            new() { CustomerId = 1001, ContactName = "Deepa Behrani", City = "Pune" },
            new() { CustomerId = 1002, ContactName = "Ria Behrani", City = "Mumbai" },
            new() { CustomerId = 1003, ContactName = "Divya Behrani", City = "Bengalore" },
            new() { CustomerId = 1004, ContactName = "Janvi Behrani", City = "Indore" }
        };
    }

    // GET ALL CUSTOMERS
    //[HttpGet]
    //public List<Customer> GetAll()
    //{
    //    return _customers;
    //}

    // GET CUSTOMER BY ID
    //[HttpGet("{id:int}")]
    //public Customer GetDetails(int id)
    //{
    //    return _customers.Find(c => c.CustomerId == id);
    //}

    // GET CUSTOMERS BY CITY
    //[HttpGet("city/{city}")]
    //public List<Customer> GetCity(string city)
    //{
    //    return _customers.FindAll(c => c.City == city);
    //}

    //[HttpGet("city/{city}")]
    //public IEnumerable<Customer> GetCity(string city)
    //{
    //    return _customers.Where(c => c.City == city);
    //}


    // Action Result 

    // GET ALL CUSTOMERS
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //[HttpGet]
    //public ActionResult<List<Customer>> Get()
    //{
    //    if (_customers.Count > 0)
    //    {
    //        return Ok(_customers);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}

    // GET CUSTOMER BY ID
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //[HttpGet("{id:int}")]
    //public ActionResult<Customer> GetDetails(int id)
    //{
    //    var customer = _customers.Find(c => c.CustomerId == id);
    //    if (customer != null)
    //    {
    //        return Ok(customer);
    //    }
    //    else
    //    {
    //        return NotFound();
    //    }
    //}

    // GET CUSTOMERS BY CITY
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //[HttpGet("city/{city}")]
    //public ActionResult<List<Customer>> GetCity(string city)
    //{
    //    var customers = _customers.Where(c => c.City == city).ToList();
    //    if (customers.Count > 0)
    //    {
    //        return Ok(customers);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}


    // IAction Result 

    // GET ALL CUSTOMERS
    //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<Customer>))]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //[HttpGet]
    //public IActionResult Get()
    //{
    //    if (_customers.Count > 0)
    //    {
    //        return Ok(_customers);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}

    // GET CUSTOMER BY ID
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Customer))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public IActionResult GetDetails(int id)
    {
        var customer = _customers.Find(c => c.CustomerId == id);
        if (customer != null)
        {
            return Ok(customer);
        }
        else
        {
            return NotFound();
        }
    }

    // GET CUSTOMERS BY CITY
    //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<Customer>))]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //[HttpGet("city/{city}")]
    //public IActionResult GetCity(string city)
    //{
    //    var customers = _customers.Where(c => c.City == city).ToList();
    //    if (customers.Count > 0)
    //    {
    //        return Ok(customers);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}

}
