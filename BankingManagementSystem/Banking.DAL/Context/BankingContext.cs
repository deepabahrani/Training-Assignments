using Banking.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Banking.DAL.Context;

public class BankingContext(DbContextOptions<BankingContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<BankTransaction> Transactions => Set<BankTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankingContext).Assembly);
    }
}
