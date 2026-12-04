using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PO.Entities.Models;

namespace PO.DAL.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(s => s.SupplierId);

        builder.Property(s => s.SupplierName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(s => s.Email)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(s => s.Phone)
               .HasMaxLength(20);

        builder.Property(s => s.Address)
               .HasMaxLength(200);

        builder.Property(s => s.City)
               .HasMaxLength(50);
    }
}