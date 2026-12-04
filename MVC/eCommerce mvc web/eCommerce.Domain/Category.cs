using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required, MaxLength(50)]
    [MinLength(3)]
    [Display(Name = "Category Name")]
    public string CategoryName { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Picture { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
