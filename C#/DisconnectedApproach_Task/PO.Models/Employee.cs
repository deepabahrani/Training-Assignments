namespace PO.Models;

public class Employee
{
    // Stores the unique ID of the employee.
    public int EmployeeId { get; set; }

    // Stores the employee's name.
    public string EmployeeName { get; set; } = string.Empty;

    // Stores the employee's department.
    public string Department { get; set; } = string.Empty;

    // Stores the employee's salary.
    public decimal Salary { get; set; }
}