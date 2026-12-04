using Banking.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Banking.DAL.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<BankTransaction>
{
    public void Configure(EntityTypeBuilder<BankTransaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(x => x.TransactionId);
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.TransactionType).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Description).HasMaxLength(250);
        builder.HasOne(x => x.FromAccount).WithMany().HasForeignKey(x => x.FromAccountId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ToAccount).WithMany(x => x.Transactions).HasForeignKey(x => x.ToAccountId).OnDelete(DeleteBehavior.Restrict);
    }
}
