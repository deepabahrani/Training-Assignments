using Banking.Entities.Models;

namespace Banking.Application.Contracts;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer> CreateAsync(Customer customer);
    Task<bool> UpdateAsync(int id, Customer customer);
    Task<bool> DeleteAsync(int id);
}

public interface IAccountService
{
    Task<List<Account>> GetAllAsync();
    Task<Account?> GetByIdAsync(int id);
    Task<Account> OpenAsync(int customerId, AccountType accountType, decimal openingBalance);
    Task<decimal?> GetBalanceAsync(int accountId);
}

public interface ITransactionService
{
    Task<BankTransaction> DepositAsync(int accountId, decimal amount, string? description);
    Task<BankTransaction> WithdrawAsync(int accountId, decimal amount, string? description);
    Task<BankTransaction> TransferAsync(int fromAccountId, int toAccountId, decimal amount, string? description);
    Task<List<BankTransaction>> GetHistoryAsync(int accountId);
}
