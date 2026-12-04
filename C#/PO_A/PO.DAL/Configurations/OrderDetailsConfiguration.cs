using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PO.Entities.Models;

namespace PO.DAL.Configurations;

public class OrderDetailsConfiguration : IEntityTypeConfiguration<OrderDetails>
{
    public void Configure(EntityTypeBuilder<OrderDetails> builder)
    {
        builder.HasKey(od => od.OrderDetailsId);

        builder.Property(od => od.UnitPrice)
               .HasColumnType("decimal(18,2)");

        builder.Property(od => od.Discount)
               .HasColumnType("decimal(5,2)");

        // One Product can appear in many OrderDetails
        builder.HasOne(od => od.Product)
               .WithMany(p => p.OrderDetails)
               .HasForeignKey(od => od.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}