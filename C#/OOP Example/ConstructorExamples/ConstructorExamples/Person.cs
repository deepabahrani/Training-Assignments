
namespace ConstructorExamples;

internal abstract class Person
{
    // Protected constructor of parent class
    protected Person()
    {
        Console.WriteLine("Default constructor of Person class.");
    }

    public string ContactName { get; set; }
    public string City { get; set; }
    public string State { get; set; }
}

internal class Customer : Person
{
    public int CustomerId { get; set; }

    // Static constructor
    static Customer()
    {
        Console.WriteLine("Static constructor");
    }

    // Default constructor
    public Customer()
    {
        Console.WriteLine("Default constructor of Customer class.");
    }

    // Parameterized constructor
    public Customer(string contactName, string city,
                    string state, int customerId) : this()
    {
        Console.WriteLine("Parameterized constructor of Customer class.");

        ContactName = contactName;
        City = city;
        State = state;
        CustomerId = customerId;
    }

    // Copy constructor
    public Customer(Customer customer) : this()
    {
        Console.WriteLine("Copy constructor of Customer class.");

        ContactName = customer.ContactName;
        City = customer.City;
        State = customer.State;
        CustomerId = customer.CustomerId;
    }
}


