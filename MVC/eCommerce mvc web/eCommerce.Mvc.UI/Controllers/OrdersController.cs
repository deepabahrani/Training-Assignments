using System.Security.Claims;
using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Mvc.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly OrdersService _orders;
    private readonly InvoicePdfService _pdf;

    public OrdersController(OrdersService orders, InvoicePdfService pdf)
    {
        _orders = orders;
        _pdf = pdf;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index() =>
        View(await _orders.GetAllForUserAsync(UserId));

    public async Task<IActionResult> Invoice(int id, bool success = false)
    {
        var order = await _orders.GetForUserAsync(id, UserId);   // only YOUR orders
        if (order is null) return NotFound();
        if (order.Status != OrderStatus.Paid) return RedirectToAction(nameof(Index));

        ViewData["Success"] = success;
        return View(order);
    }

    public async Task<IActionResult> DownloadInvoice(int id)
    {
        var order = await _orders.GetForUserAsync(id, UserId);
        if (order is null) return NotFound();
        if (order.Status != OrderStatus.Paid) return RedirectToAction(nameof(Index));

        return File(_pdf.Generate(order), "application/pdf", $"{order.InvoiceNumber}.pdf");
    }
}
