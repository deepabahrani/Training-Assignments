
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Events.Domain;

public class EventFeedback
{
    [Key]
    public int FeedbackId { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Comments { get; set; }

    [Required]
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Event Event { get; set; } = null!;

    public Employee Employee { get; set; } = null!;
}
