using System.ComponentModel.DataAnnotations;

namespace Bajaj.Events.Domain
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required(ErrorMessage ="Role Name is required")]
        [MaxLength(50, ErrorMessage ="Role Name must not exceed 50 charcters")]
        public string RoleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role Description is required")]
        [MaxLength(250, ErrorMessage = "Role Description must not exceed 250 charcters")]
        public string Description { get; set; } = string.Empty;

        public ICollection<User>? Users { get; set; }
    }
}
