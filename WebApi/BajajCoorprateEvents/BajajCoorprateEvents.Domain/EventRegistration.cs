
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Events.Domain;

public class EventRegistration
{
    [Key]
    public int RegistrationId { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Registered";

    public DateTime? CheckInTime { get; set; }

    [Required]
    [MaxLength(255)]
    public string QrCodeToken { get; set; } = string.Empty;

    // Navigation Properties
    public Event Event { get; set; } = null!;

    public Employee Employee { get; set; } = null!;
}
