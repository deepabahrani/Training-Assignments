using eCommerce.Application.Services;
using eCommerce.Mvc.UI.Models;

namespace eCommerce.Mvc.UI.Services;

/// <summary>Turns the session bag ({productId: qty}) into products with current prices and stock.</summary>
public class CartBuilder
{
    public const int MaxPerItem = 10;

    private readonly ProductsService _products;

    public CartBuilder(ProductsService products) => _products = products;

    public async Task<CartViewModel> BuildAsync(ISession session)
    {
        var cart = session.GetCart();
        var products = await _products.GetByIdsAsync(cart.Keys);

        // Drop items that no longer exist / are sold out, and keep quantities within stock.
        var lines = new List<CartLine>();
        var cleaned = new Dictionary<int, int>();
        foreach (var product in products.OrderBy(p => p.ProductName))
        {
            var quantity = Math.Min(cart[product.ProductId], Math.Min(MaxPerItem, product.Quantity));
            if (quantity <= 0) continue;
            lines.Add(new CartLine { Product = product, Quantity = quantity });
            cleaned[product.ProductId] = quantity;
        }

        if (cleaned.Count != cart.Count || cleaned.Any(kv => cart[kv.Key] != kv.Value))
            session.SaveCart(cleaned);

        return new CartViewModel { Lines = lines };
    }
}
