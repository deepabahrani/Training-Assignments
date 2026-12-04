using Banking.Application.Contracts;
using Banking.DAL.Context;
using Banking.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Banking.Application.Services;

public class TransactionService(BankingContext context) : ITransactionService
{
    public Task<List<BankTransaction>> GetHistoryAsync(int accountId) => context.Transactions.AsNoTracking()
        .Where(x => x.FromAccountId == accountId || x.ToAccountId == accountId)
        .OrderByDescending(x => x.TransactionDate).ToListAsync();

    public Task<BankTransaction> DepositAsync(int accountId, decimal amount, string? description) => ExecuteAsync(async () =>
    {
        ValidateAmount(amount);
        var account = await GetAccountAsync(accountId);
        account.Balance += amount;
        var transaction = new BankTransaction { ToAccountId = accountId, Amount = amount, TransactionType = TransactionType.Deposit, Description = description };
        context.Transactions.Add(transaction); return transaction;
    });

    public Task<BankTransaction> WithdrawAsync(int accountId, decimal amount, string? description) => ExecuteAsync(async () =>
    {
        ValidateAmount(amount);
        var account = await GetAccountAsync(accountId);
        if (account.Balance < amount) throw new InvalidOperationException("Insufficient balance.");
        account.Balance -= amount;
        var transaction = new BankTransaction { FromAccountId = accountId, Amount = amount, TransactionType = TransactionType.Withdrawal, Description = description };
        context.Transactions.Add(transaction); return transaction;
    });

    public Task<BankTransaction> TransferAsync(int fromAccountId, int toAccountId, decimal amount, string? description) => ExecuteAsync(async () =>
    {
        ValidateAmount(amount);
        if (fromAccountId == toAccountId) throw new ArgumentException("Source and destination accounts must be different.");
        var from = await GetAccountAsync(fromAccountId); var to = await GetAccountAsync(toAccountId);
        if (from.Balance < amount) throw new InvalidOperationException("Insufficient balance.");
        from.Balance -= amount; to.Balance += amount;
        var transaction = new BankTransaction { FromAccountId = fromAccountId, ToAccountId = toAccountId, Amount = amount, TransactionType = TransactionType.Transfer, Description = description };
        context.Transactions.Add(transaction); return transaction;
    });

    private async Task<BankTransaction> ExecuteAsync(Func<Task<BankTransaction>> action)
    {
        await using var dbTransaction = await context.Database.BeginTransactionAsync();
        try { var result = await action(); await context.SaveChangesAsync(); await dbTransaction.CommitAsync(); return result; }
        catch { await dbTransaction.RollbackAsync(); throw; }
    }
    private async Task<Account> GetAccountAsync(int id)
    {
        var account = await context.Accounts.FirstOrDefaultAsync(x => x.AccountId == id && x.IsActive);
        return account ?? throw new KeyNotFoundException($"Active account {id} was not found.");
    }
    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
        if (decimal.Round(amount, 2) != amount) throw new ArgumentException("Amount can have at most two decimal places.");
    }
}
