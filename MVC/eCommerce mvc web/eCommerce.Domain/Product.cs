using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerce.Domain;

public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Required, MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Original / MRP price.</summary>
    [Range(typeof(decimal), "0.01", "99999999")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public DateTime ManufacturingDate { get; set; }

    [Required, MaxLength(100)]
    public string MadeIn { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string ShoeType { get; set; } = string.Empty;

    /// <summary>Men, Women or Unisex.</summary>
    [MaxLength(15)]
    public string? Gender { get; set; }

    [Required, MaxLength(50)]
    public string WarrantyPeriod { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ReturnPolicy { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    /// <summary>Discount percentage (0-70).</summary>
    [Range(0, 70)]
    public int Discount { get; set; }

    /// <summary>Path relative to wwwroot, or an absolute image URL.</summary>
    [MaxLength(500)]
    public string? Picture { get; set; }

    [Range(typeof(decimal), "0", "5")]
    [Column(TypeName = "decimal(2,1)")]
    public decimal Rating { get; set; }

    [Range(0, int.MaxValue)]
    public int ReviewCount { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [NotMapped]
    public decimal DiscountedPrice => Math.Round(UnitPrice * (100 - Discount) / 100m, 2);

    [NotMapped]
    public decimal Savings => UnitPrice - DiscountedPrice;

    [NotMapped]
    public bool InStock => Quantity > 0;
}
