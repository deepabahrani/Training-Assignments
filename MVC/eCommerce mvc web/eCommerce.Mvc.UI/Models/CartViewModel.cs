using eCommerce.Domain;

namespace eCommerce.Mvc.UI.Models;

public class CartLine
{
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal LineTotal => Product.DiscountedPrice * Quantity;
    public decimal LineSavings => Product.Savings * Quantity;
}

public class CartViewModel
{
    public List<CartLine> Lines { get; set; } = new();
    public int ItemCount => Lines.Sum(l => l.Quantity);
    public decimal Subtotal => Lines.Sum(l => l.LineTotal);
    public decimal Savings => Lines.Sum(l => l.LineSavings);
}
