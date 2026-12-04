using System.ComponentModel.DataAnnotations;

namespace PO.Entities.Models;

public class Employee
{
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(100)]
    public string EmployeeName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    public string? Phone { get; set; }

    [StringLength(50)]
    public string? Designation { get; set; }

    public DateTime JoiningDate { get; set; } = DateTime.Today;

    public bool IsActive { get; set; } = true;

    // One employee can manage multiple orders
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}