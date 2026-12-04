using eCommerce.Domain;

namespace eCommerce.Mvc.UI.Models;

public class StoreHomeViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> Featured { get; set; } = new();
}
