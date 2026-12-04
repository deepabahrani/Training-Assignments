//using ApiVersioningExample.Models;
using APIVersioningExample.Models;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace APIVersioningExample.Controllers.v1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("1.1")]
public class CustomersController : ControllerBase
{
    private readonly List<Customer> _customers;

    public CustomersController()
    {
        _customers = new List<Customer>(){
            new()
            {
                CustomerId = 1,
                Name = "Yash",
                City = "Delhi",
            },

            new()
            {
                CustomerId = 2,
                Name = "Preeti",
                City = "Pune",
            }

        };
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet]
    public ActionResult<List<Customer>> Get()
    {
        var query = HttpContext.Request.Query;
        return (_customers);
    }


    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{city:alpha}")]
    public ActionResult<List<Customer>> Get(string city)
    {
        return _customers.Where(x => x.City == city).ToList();
    }
}