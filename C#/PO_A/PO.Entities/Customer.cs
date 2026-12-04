using System.ComponentModel.DataAnnotations;

namespace PO.Entities.Models;

public class Customer
{
    public int CustomerId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string ContactName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(15)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(50)]
    public string? City { get; set; }

    public bool IsActive { get; set; } = true;

    // One customer can place multiple orders
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}