using System.ComponentModel.DataAnnotations;

namespace PO.Entities.Models;

public class Category
{
    // Primary Key
    public int CategoryId { get; set; }

    // Category name is mandatory
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string CategoryName { get; set; } = string.Empty;

    // Optional description
    [StringLength(250)]
    public string? Description { get; set; }

    // One category can have multiple products
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}