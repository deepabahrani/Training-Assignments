namespace PO.Models;

// Product inherits the properties of Category.
public class Product : Category
{
    // Stores the unique ID of the product.
    public int ProductId { get; set; }

    // Stores the product name.
    public string ProductName { get; set; } = string.Empty;

    // Stores the product price.
    public decimal Price { get; set; }
}