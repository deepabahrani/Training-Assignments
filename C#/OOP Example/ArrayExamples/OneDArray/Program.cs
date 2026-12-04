namespace OneDArray;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("1D Array Examples!");
        int[] numbers = new int[] { 1, 2, 3, 4 };
        Console.WriteLine("Elements of array :");
        for (int i = 0; i < numbers.Length; i++) {
            Console.WriteLine(numbers[i]);
        }
        Console.WriteLine();
        string[] names = new string[] {"Deepa" , "Divya" , "Ria" , "Neha" };
        Console.WriteLine("String Array has elements : ");
        for (int i = 0; i < names.Length; i++) {
            Console.WriteLine(names[i]);
        }
        Console.WriteLine();

        // Creating a 1D array of Order objects
        Order[] orders = new Order[3];

        // Storing order objects in array
        orders[0] = new Order(101, "Deepa");
        orders[1] = new Order(102, "Divya");
        orders[2] = new Order(103, "Ria");

        // Displaying all orders
        for (int i = 0; i < orders.Length; i++)
        {
            orders[i].Display();
        }

    }
}
