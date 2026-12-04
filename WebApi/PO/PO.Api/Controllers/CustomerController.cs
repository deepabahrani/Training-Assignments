
using Microsoft.AspNetCore.Mvc;
using PO.Application;
using PO.Models;

namespace PO.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/customer
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public ActionResult<List<Customer>> Get()
        {
            var customers = _customerService.GetAllCustomers();

            if (customers.Count > 0)
            {
                return Ok(customers);
            }
            else
            {
                return NoContent();
            }
        }

        // GET: api/customer/1
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id:int}")]
        public ActionResult<Customer> Get(int id)
        {
            var customer = _customerService.GetCustomerById(id);

            if (customer != null)
            {
                return Ok(customer);
            }
            else
            {
                return NoContent();
            }
        }

        // POST: api/customer
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public ActionResult<Customer> Post(Customer customer)
        {
            if (ModelState.IsValid)
            {
                int result = _customerService.RegisterNewCustomer(customer);

                if (result > 0)
                {
                    return CreatedAtAction("Get",
                        new { id = customer.CustomerId }, customer);
                }
                else
                {
                    return BadRequest(new
                    {
                        Message = "Customer Registration Failed! Please retry!"
                    });
                }
            }

            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        // PUT: api/customer
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut]
        public ActionResult<Customer> Put(Customer customer)
        {
            if (ModelState.IsValid)
            {
                int result = _customerService.ModifyCustomer(customer);

                if (result > 0)
                {
                    return NoContent();
                }
                else
                {
                    return BadRequest(new
                    {
                        Message = "Customer Update Failed! Please retry!"
                    });
                }
            }

            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        // DELETE: api/customer/1
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{customerId:int}")]
        public ActionResult<Customer> Delete(int customerId)
        {
            int result = _customerService.RemoveCustomer(customerId);

            if (result > 0)
            {
                return NoContent();
            }
            else
            {
                return BadRequest(new
                {
                    Message = "Customer Delete Failed! Please retry!"
                });
            }
        }
    }
}
