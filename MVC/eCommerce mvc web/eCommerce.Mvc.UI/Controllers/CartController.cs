using eCommerce.Application.Services;
using eCommerce.Mvc.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Controllers;

[AutoValidateAntiforgeryToken]
public class CartController : Controller
{
    private readonly ProductsService _productsService;
    private readonly CartBuilder _cartBuilder;

    public CartController(ProductsService productsService, CartBuilder cartBuilder)
    {
        _productsService = productsService;
        _cartBuilder = cartBuilder;
    }

    public async Task<IActionResult> Index() =>
        View(await _cartBuilder.BuildAsync(HttpContext.Session));

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await _productsService.GetProductDetails(productId);
        if (product is null) return NotFound(new { message = "Product not found." });
        if (!product.InStock) return BadRequest(new { message = "Sorry, this item is sold out." });

        var cart = HttpContext.Session.GetCart();
        cart.TryGetValue(productId, out var current);
        var limit = Math.Min(CartBuilder.MaxPerItem, product.Quantity);
        cart[productId] = Math.Min(current + Math.Max(1, quantity), limit);
        HttpContext.Session.SaveCart(cart);

        return Json(new
        {
            count = cart.Values.Sum(),
            message = cart[productId] == limit && current + quantity > limit
                ? $"Maximum quantity of {product.ProductName} is in your bag"
                : $"{product.ProductName} added to your bag"
        });
    }

    [HttpPost]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var cart = HttpContext.Session.GetCart();
        if (cart.ContainsKey(productId))
        {
            var product = await _productsService.GetProductDetails(productId);
            if (quantity <= 0 || product is null || !product.InStock) cart.Remove(productId);
            else cart[productId] = Math.Min(quantity, Math.Min(CartBuilder.MaxPerItem, product.Quantity));
            HttpContext.Session.SaveCart(cart);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = HttpContext.Session.GetCart();
        if (cart.Remove(productId)) HttpContext.Session.SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        HttpContext.Session.SaveCart(new Dictionary<int, int>());
        return RedirectToAction(nameof(Index));
    }
}
