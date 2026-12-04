using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PO.Entities.Models;

namespace PO.DAL.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(i => i.InvoiceId);

        builder.Property(i => i.InvoiceNumber)
               .IsRequired()
               .HasMaxLength(30);

        builder.HasIndex(i => i.InvoiceNumber)
               .IsUnique();

        builder.Property(i => i.TotalAmount)
               .HasColumnType("decimal(18,2)");

        builder.Property(i => i.PaymentStatus)
               .IsRequired()
               .HasMaxLength(30);

        // OrderId must be unique for one-to-one relationship.
        // This relationship is configured in OrderConfiguration.
    }
}