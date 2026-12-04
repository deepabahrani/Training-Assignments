using Banking.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Banking.Mvc.Web.UI.Controllers;

[Route("transactions")]
public class TransactionsController(ITransactionService service) : Controller
{
    [HttpPost("deposit")] public async Task<IActionResult> Deposit([FromBody] MoneyRequest request)
    { try { return Ok(await service.DepositAsync(request.AccountId, request.Amount, request.Description)); } catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); } catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); } }
    [HttpPost("withdraw")] public async Task<IActionResult> Withdraw([FromBody] MoneyRequest request)
    { try { return Ok(await service.WithdrawAsync(request.AccountId, request.Amount, request.Description)); } catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); } catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); } catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); } }
    [HttpPost("transfer")] public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
    { try { return Ok(await service.TransferAsync(request.FromAccountId, request.ToAccountId, request.Amount, request.Description)); } catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); } catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); } catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); } }
    [HttpGet("history/{accountId:int}")] public async Task<IActionResult> History(int accountId) => Ok(await service.GetHistoryAsync(accountId));
}
public record MoneyRequest(int AccountId, decimal Amount, string? Description);
public record TransferRequest(int FromAccountId, int ToAccountId, decimal Amount, string? Description);
