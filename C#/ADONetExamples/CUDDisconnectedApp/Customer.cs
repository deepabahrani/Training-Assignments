namespace CUDDisconnectedApp;

internal class Customer
{
    public int CustomerId { get; set; }
    public string ContactName { get; set; } = string.Empty; //empty string to avoid null reference exception
    public string City { get; set; } = string.Empty;
}
