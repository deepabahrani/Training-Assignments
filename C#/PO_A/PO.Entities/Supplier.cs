using System.ComponentModel.DataAnnotations;

namespace PO.Entities.Models;

public class Supplier
{
    public int SupplierId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string SupplierName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(50)]
    public string? City { get; set; }

    public bool IsActive { get; set; } = true;

    // One supplier can supply multiple products
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}