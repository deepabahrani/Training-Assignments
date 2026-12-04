namespace ConstructorExamples;

internal class Program
{
    static void Main(string[] args)
    {
        // Calling default constructor
        Customer c1 = new Customer();

        Console.WriteLine("\n");

        // Calling parameterized constructor
        Customer c2 = new Customer(
            "Deepa", "Mumbai", "Maharashtra", 101);

        Console.WriteLine("\n");

        // Calling copy constructor
        Customer c3 = new Customer(c2);

        Console.WriteLine("\nCustomer Details:");
        Console.WriteLine(c3.ContactName);
        Console.WriteLine(c3.City);
        Console.WriteLine(c3.State);
        Console.WriteLine(c3.CustomerId);
    }
}
