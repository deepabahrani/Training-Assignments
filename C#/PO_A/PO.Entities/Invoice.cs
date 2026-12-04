using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Entities.Models;

public class Invoice
{
    public int InvoiceId { get; set; }

    [Required]
    [StringLength(30)]
    public string InvoiceNumber { get; set; } = string.Empty;

    // Foreign Key - One invoice per order
    [Required]
    public int OrderId { get; set; }

    [Required]
    public DateTime InvoiceDate { get; set; } = DateTime.Today;

    public DateTime? DueDate { get; set; }

    [Range(0, 99999999)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(30)]
    public string PaymentStatus { get; set; } = "Unpaid";

    // Navigation Property
    public Order Order { get; set; } = null!;
}