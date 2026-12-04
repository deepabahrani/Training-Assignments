using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerce.Domain;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    /// <summary>Id of the logged-in user (AspNetUsers.Id) who placed the order.</summary>
    [Required, MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; } = DateTime.Now;

    // Delivery / billing details (snapshot at the time of the order)
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [Required, MaxLength(15)] public string Phone { get; set; } = string.Empty;
    [Required, MaxLength(250)] public string Address { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string City { get; set; } = string.Empty;
    [Required, MaxLength(10)] public string PostalCode { get; set; } = string.Empty;

    /// <summary>Sum of MRP x quantity.</summary>
    [Column(TypeName = "decimal(12,2)")] public decimal Subtotal { get; set; }
    /// <summary>Total discount given.</summary>
    [Column(TypeName = "decimal(12,2)")] public decimal Discount { get; set; }
    /// <summary>Amount the customer pays.</summary>
    [Column(TypeName = "decimal(12,2)")] public decimal Total { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [MaxLength(60)] public string? RazorpayOrderId { get; set; }
    [MaxLength(60)] public string? RazorpayPaymentId { get; set; }
    public DateTime? PaidOn { get; set; }

    public List<OrderItem> Items { get; set; } = new();

    [NotMapped]
    public string InvoiceNumber => $"INV-{OrderDate:yyyy}-{OrderId:D6}";
}
