using Banking.Application.Contracts;
using Banking.Entities.Models;
using Microsoft.AspNetCore.Mvc;

namespace Banking.Mvc.Web.UI.Controllers;

[Route("customers")]
public class CustomersController(ICustomerService service) : Controller
{
    [HttpGet("")] public async Task<IActionResult> GetAll() => Ok(await service.GetAllAsync());
    [HttpGet("{id:int}")] public async Task<IActionResult> GetById(int id)
    { var customer = await service.GetByIdAsync(id); return customer is null ? NotFound(new { message = "Customer not found." }) : Ok(customer); }
    [HttpPost("")] public async Task<IActionResult> Create([FromBody] Customer customer)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (string.IsNullOrWhiteSpace(customer.FullName) || string.IsNullOrWhiteSpace(customer.Email) || string.IsNullOrWhiteSpace(customer.Phone)) return BadRequest(new { message = "FullName, Email and Phone are required." });
        try { var created = await service.CreateAsync(customer); return CreatedAtAction(nameof(GetById), new { id = created.CustomerId }, created); }
        catch (Exception ex) { return Conflict(new { message = ex.Message }); }
    }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, [FromBody] Customer customer)
    { if (string.IsNullOrWhiteSpace(customer.FullName) || string.IsNullOrWhiteSpace(customer.Email) || string.IsNullOrWhiteSpace(customer.Phone)) return BadRequest(new { message = "FullName, Email and Phone are required." }); return await service.UpdateAsync(id, customer) ? NoContent() : NotFound(new { message = "Customer not found." }); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) => await service.DeleteAsync(id) ? Ok(new { message = "Customer deactivated." }) : NotFound(new { message = "Customer not found." });
}
