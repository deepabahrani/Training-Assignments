using Banking.Application.Contracts;
using Banking.DAL.Context;
using Banking.Entities.Models;
using Banking.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Banking.Application.Services;

public class AccountService(BankingContext context, ICommonRepository<Account> accountRepository) : IAccountService
{
    public Task<List<Account>> GetAllAsync() => context.Accounts.Include(x => x.Customer).AsNoTracking().ToListAsync();
    public Task<Account?> GetByIdAsync(int id) => context.Accounts.Include(x => x.Customer).AsNoTracking().FirstOrDefaultAsync(x => x.AccountId == id);
    public async Task<Account> OpenAsync(int customerId, AccountType accountType, decimal openingBalance)
    {
        if (openingBalance < 0) throw new ArgumentException("Opening balance cannot be negative.");
        var customer = await context.Customers.FirstOrDefaultAsync(x => x.CustomerId == customerId && x.IsActive);
        if (customer is null) throw new KeyNotFoundException("Active customer was not found.");
        var account = new Account { CustomerId = customerId, AccountType = accountType, Balance = openingBalance, AccountNumber = GenerateAccountNumber() };
        await accountRepository.InsertAsync(account); await accountRepository.SaveAsync(); return account;
    }
    public async Task<decimal?> GetBalanceAsync(int accountId)
    {
        var account = await context.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.AccountId == accountId && x.IsActive);
        return account?.Balance;
    }
    private static string GenerateAccountNumber() => DateTime.UtcNow.ToString("yyMMddHHmmss") + Random.Shared.Next(1000, 9999).ToString();
}
