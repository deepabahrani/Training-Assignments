using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCommerce.Dal.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Check constraints live on the table builder (the old entity-level overload is obsolete).
        builder.ToTable("Products", table =>
        {
            table.HasCheckConstraint("CK_Products_UnitPrice_Positive", "[UnitPrice] > 0");
            table.HasCheckConstraint("CK_Products_Discount_Range", "[Discount] >= 0 AND [Discount] <= 70");
            table.HasCheckConstraint("CK_Products_Rating_Range", "[Rating] >= 0 AND [Rating] <= 5");
        });

        builder.HasKey(p => p.ProductId);

        builder.Property(p => p.ProductName).IsRequired().HasMaxLength(100);
        builder.Property(p => p.UnitPrice).HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(p => p.Description).IsRequired().HasMaxLength(500);
        builder.Property(p => p.MadeIn).IsRequired().HasMaxLength(100);
        builder.Property(p => p.ShoeType).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Gender).HasMaxLength(15);
        builder.Property(p => p.WarrantyPeriod).IsRequired().HasMaxLength(50);
        builder.Property(p => p.ReturnPolicy).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Picture).HasMaxLength(500);

        // NOTE: no HasDefaultValue(...) here on purpose. For a non-nullable property EF treats the
        // CLR default (0) as "not set" and would silently store the DB default instead - so a
        // product rated 0 would be saved as 4.5. The C# initialisers on the entity are enough.
        builder.Property(p => p.Rating).HasColumnType("decimal(2,1)");

        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.ProductName);
    }
}
