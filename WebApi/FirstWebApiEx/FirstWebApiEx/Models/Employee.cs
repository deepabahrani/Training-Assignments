namespace FirstWebApiEx.Models;

public class Employee
{
    public int EmployeeId { get; set; }
    public string ContactName { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
