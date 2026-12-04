
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Events.Domain;

public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    public int DepartmentId { get; set; }

    [Required]
    [MaxLength(50)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Designation { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public Organization Organization { get; set; } = null!;

    public Department Department { get; set; } = null!;

    public User? User { get; set; }

    public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();

    public ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

    public ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();
}
