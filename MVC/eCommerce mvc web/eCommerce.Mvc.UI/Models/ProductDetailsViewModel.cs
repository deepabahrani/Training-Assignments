using eCommerce.Domain;

namespace eCommerce.Mvc.UI.Models;

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public List<Product> Related { get; set; } = new();
}
