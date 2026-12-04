
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Events.Domain
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Foreign Key
        public int RoleId { get; set; }

        // Navigation Property
        public Role Role { get; set; } = null!;
    }
}
