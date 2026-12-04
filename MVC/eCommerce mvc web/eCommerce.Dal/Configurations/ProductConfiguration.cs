using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCommerce.Dal.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", t =>
        {
            t.HasCheckConstraint("CK_Products_UnitPrice_Positive", "[UnitPrice] > 0");
            t.HasCheckConstraint("CK_Products_Discount_Range", "[Discount] >= 0 AND [Discount] <= 70");
            t.HasCheckConstraint("CK_Products_Rating_Range", "[Rating] >= 0 AND [Rating] <= 5");
        });

        builder.HasKey(p => p.ProductId);

        builder.Property(p => p.ProductName).IsRequired().HasMaxLength(100);
        builder.Property(p => p.UnitPrice).HasColumnType("decimal(10,2)");
        builder.Property(p => p.Description).IsRequired().HasMaxLength(500);
        builder.Property(p => p.MadeIn).IsRequired().HasMaxLength(100);
        builder.Property(p => p.ShoeType).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Gender).HasMaxLength(15);
        builder.Property(p => p.WarrantyPeriod).IsRequired().HasMaxLength(50);
        builder.Property(p => p.ReturnPolicy).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Picture).HasMaxLength(500);

        // NOTE: no HasDefaultValue() here on purpose - a DB default on a non-nullable
        // property makes EF treat 0 as "not set" and silently replaces it.
        builder.Property(p => p.Rating).HasColumnType("decimal(2,1)");

        builder.Ignore(p => p.DiscountedPrice);
        builder.Ignore(p => p.Savings);
        builder.Ignore(p => p.InStock);

        builder.HasIndex(p => p.CategoryId);
    }
}
