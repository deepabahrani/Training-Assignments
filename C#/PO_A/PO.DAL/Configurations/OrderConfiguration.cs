using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PO.Entities.Models;

namespace PO.DAL.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.OrderId);

        builder.Property(o => o.OrderStatus)
               .IsRequired()
               .HasMaxLength(30);

        // One Order has many OrderDetails
        builder.HasMany(o => o.OrderDetails)
               .WithOne(od => od.Order)
               .HasForeignKey(od => od.OrderId)
               .OnDelete(DeleteBehavior.Cascade);

        // One Order has one Invoice
        builder.HasOne(o => o.Invoice)
               .WithOne(i => i.Order)
               .HasForeignKey<Invoice>(i => i.OrderId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}