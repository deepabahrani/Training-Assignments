
using Bajaj.Corporate.Events.Domain;
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Events.Domain
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Role Name is required")]
        [MaxLength(50, ErrorMessage = "Role Name must not exceed 50 characters")]
        public string RoleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role Description is required")]
        [MaxLength(250, ErrorMessage = "Role Description must not exceed 250 characters")]
        public string Description { get; set; } = string.Empty;

        // One Role can have multiple Users
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
