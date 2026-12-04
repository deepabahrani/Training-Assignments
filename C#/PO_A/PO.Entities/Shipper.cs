using System.ComponentModel.DataAnnotations;

namespace PO.Entities.Models;

public class Shipper
{
    public int ShipperId { get; set; }

    [Required]
    [StringLength(100)]
    public string ShipperName { get; set; } = string.Empty;

    [Phone]
    public string? Phone { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    public bool IsActive { get; set; } = true;

    // One shipper can handle multiple orders
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}