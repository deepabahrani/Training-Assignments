//using ApiVersioningExample.Models;
using APIVersioningExample.Models;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ApiVersioningExample.Controllers.v2;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("2.0")]
public class CustomersController : ControllerBase
{
    private readonly List<Customer> _customers;

    public CustomersController()
    {
        _customers = new List<Customer>(){
            new()
            {
                CustomerId = 1001,
                Name = "Ethan",
                City = "London",
            },

            new()
            {
                CustomerId = 1002,
                Name = "Ellen",
                City = "New York",
            },

        };
    }

    [MapToApiVersion("2.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet]
    public ActionResult<List<Customer>> Get()
    {
        return (_customers);
    }
}