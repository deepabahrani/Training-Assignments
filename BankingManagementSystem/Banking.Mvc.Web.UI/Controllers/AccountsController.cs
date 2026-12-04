using Banking.Application.Contracts;
using Banking.Entities.Models;
using Microsoft.AspNetCore.Mvc;

namespace Banking.Mvc.Web.UI.Controllers;

[Route("accounts")]
public class AccountsController(IAccountService service) : Controller
{
    [HttpGet("")] public async Task<IActionResult> GetAll() => Ok(await service.GetAllAsync());
    [HttpGet("{id:int}")] public async Task<IActionResult> GetById(int id)
    { var account = await service.GetByIdAsync(id); return account is null ? NotFound(new { message = "Account not found." }) : Ok(account); }
    [HttpPost("")] public async Task<IActionResult> Open([FromBody] OpenAccountRequest request)
    { try { var account = await service.OpenAsync(request.CustomerId, request.AccountType, request.OpeningBalance); return CreatedAtAction(nameof(GetById), new { id = account.AccountId }, account); } catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); } catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); } }
    [HttpGet("{id:int}/balance")] public async Task<IActionResult> Balance(int id)
    { var balance = await service.GetBalanceAsync(id); return balance is null ? NotFound(new { message = "Account not found." }) : Ok(new { AccountId = id, Balance = balance }); }
}
public record OpenAccountRequest(int CustomerId, AccountType AccountType, decimal OpeningBalance = 0);
