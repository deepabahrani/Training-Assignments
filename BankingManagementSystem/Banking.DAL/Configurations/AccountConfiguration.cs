using Banking.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Banking.DAL.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");
        builder.HasKey(x => x.AccountId);
        builder.Property(x => x.AccountNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.AccountNumber).IsUnique();
        builder.Property(x => x.AccountType).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Balance).HasPrecision(18, 2);
        builder.HasOne(x => x.Customer).WithMany(x => x.Accounts).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
    }
}
