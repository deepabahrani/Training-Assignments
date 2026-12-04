using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PO.Entities.Models;

namespace PO.DAL.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(e => e.EmployeeId);

        builder.Property(e => e.EmployeeName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(e => e.Email)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(e => e.Phone)
               .HasMaxLength(20);

        builder.Property(e => e.Designation)
               .HasMaxLength(50);

        // One Employee handles many Orders
        builder.HasMany(e => e.Orders)
               .WithOne(o => o.Employee)
               .HasForeignKey(o => o.EmployeeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}