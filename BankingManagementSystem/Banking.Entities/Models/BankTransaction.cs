namespace Banking.Entities.Models;

public class BankTransaction
{
    public int TransactionId { get; set; }
    public int? FromAccountId { get; set; }
    public int? ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public string? Description { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public Account? FromAccount { get; set; }
    public Account? ToAccount { get; set; }
}
