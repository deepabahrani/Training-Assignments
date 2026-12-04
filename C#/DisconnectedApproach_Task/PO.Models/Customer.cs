
namespace PO.Models;

public class Customer
{
    // Unique ID of every customer
    // This value is generated automatically by SQL Server
    public int CustomerId { get; set; }

    // Stores the customer's contact name
    public string ContactName { get; set; } = string.Empty;

    // Stores the customer's city
    public string City { get; set; } = string.Empty;
}
