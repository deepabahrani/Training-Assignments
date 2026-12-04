using System.ComponentModel.DataAnnotations;

namespace Bajaj.Events.Domain;

public class User
{
    [Key]
    public int UserId { get; set; }

    [Required(ErrorMessage ="UserName is required")]
    [MaxLength(100,ErrorMessage ="UserName cannot exceed 100 charcters")]
    [EmailAddress(ErrorMessage ="UserName should be valid Email")]
    public string UserName { get; set; } = string.Empty;


    [Required(ErrorMessage = "UserName is required")]
    [MaxLength(100, ErrorMessage = "UserName cannot exceed 100 charcters")]

    public string Password { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public Role role { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

}
