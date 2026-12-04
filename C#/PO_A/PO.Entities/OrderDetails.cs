using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Entities.Models;

public class OrderDetails
{
    public int OrderDetailsId { get; set; }

    // Foreign Keys
    [Required]
    public int OrderId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Range(1, 100000)]
    public int Quantity { get; set; }

    [Range(0.01, 9999999)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Range(0, 100)]
    [Column(TypeName = "decimal(5,2)")]
    public decimal Discount { get; set; } = 0;

    // Navigation Properties
    public Order Order { get; set; } = null!;

    public Product Product { get; set; } = null!;
}