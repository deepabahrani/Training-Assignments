using System.ComponentModel.DataAnnotations;

namespace PO.Entities.Models;

public class Order
{
    public int OrderId { get; set; }

    [Required]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    public DateTime? ShippedDate { get; set; }

    // Foreign Keys
    [Required]
    public int CustomerId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public int ShipperId { get; set; }

    [Required]
    [StringLength(30)]
    public string OrderStatus { get; set; } = "Pending";

    // Navigation Properties
    public Customer Customer { get; set; } = null!;

    public Employee Employee { get; set; } = null!;

    public Shipper Shipper { get; set; } = null!;

    // One order can contain multiple order details
    public ICollection<OrderDetails> OrderDetails { get; set; }
        = new List<OrderDetails>();

    // One order has one invoice
    public Invoice? Invoice { get; set; }
}