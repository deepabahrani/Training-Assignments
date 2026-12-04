using eCommerce.Application.Services;
using eCommerce.Mvc.UI.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Controllers;

/// <summary>
/// The bag itself lives in the browser (localStorage: product id + quantity). This controller only
/// renders the page and answers "what are these product ids?" so prices always come from the database.
/// </summary>
public class BagController : Controller
{
    private readonly ProductsService _productsService;

    public BagController(ProductsService productsService)
    {
        _productsService = productsService;
    }

    public IActionResult Index() => View();

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Items(string? ids)
    {
        var requested = (ids ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => int.TryParse(part, out var id) ? id : 0);

        var products = await _productsService.GetProductsByIdsAsync(requested);

        var items = products.Select(p => new
        {
            id = p.ProductId,
            name = p.ProductName,
            category = p.Category?.CategoryName,
            unitPrice = p.UnitPrice,
            price = p.DiscountedPrice,
            discount = p.Discount,
            stock = p.Quantity,
            image = Url.ImageUrl(p.Picture),
            url = Url.Action("Details", "Home", new { area = "Products", id = p.ProductId })
        });

        return Json(items);
    }
}
