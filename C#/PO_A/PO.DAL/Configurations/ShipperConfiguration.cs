using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PO.Entities.Models;

namespace PO.DAL.Configurations;

public class ShipperConfiguration : IEntityTypeConfiguration<Shipper>
{
    public void Configure(EntityTypeBuilder<Shipper> builder)
    {
        builder.HasKey(s => s.ShipperId);

        builder.Property(s => s.ShipperName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(s => s.Phone)
               .HasMaxLength(20);

        builder.Property(s => s.Email)
               .HasMaxLength(100);

        // One Shipper has many Orders
        builder.HasMany(s => s.Orders)
               .WithOne(o => o.Shipper)
               .HasForeignKey(o => o.ShipperId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}