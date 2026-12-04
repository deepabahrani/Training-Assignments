using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Entities.Models;

public class Product
{
    // Primary Key
    public int ProductId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    // Product price
    [Range(0.01, 9999999)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    // Available stock
    [Range(0, 100000)]
    public int UnitsInStock { get; set; }

    // Foreign Keys
    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int SupplierId { get; set; }

    // Navigation Properties
    public Category Category { get; set; } = null!;

    public Supplier Supplier { get; set; } = null!;

    // One product can appear in multiple order details
    public ICollection<OrderDetails> OrderDetails { get; set; }
        = new List<OrderDetails>();
}