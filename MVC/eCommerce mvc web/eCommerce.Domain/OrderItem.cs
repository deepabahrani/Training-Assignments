using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerce.Domain;

public class OrderItem
{
    [Key]
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }

    /// <summary>Name copied from the product so old invoices never change.</summary>
    [Required, MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")] public decimal UnitPrice { get; set; }   // MRP
    public int DiscountPercent { get; set; }
    [Column(TypeName = "decimal(10,2)")] public decimal Price { get; set; }       // price paid per unit
    public int Quantity { get; set; }

    [NotMapped]
    public decimal LineTotal => Price * Quantity;
}
