
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Events.Domain;

public class Venue
{
    [Key]
    public int VenueId { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string LocationType { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string AddressOrLink { get; set; } = string.Empty;

    public int? MaxCapacity { get; set; }

    // Navigation Properties
    public Organization Organization { get; set; } = null!;

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
