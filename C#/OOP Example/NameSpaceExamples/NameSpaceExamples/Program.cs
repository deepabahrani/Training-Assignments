
// Importing the complete namespace
//using Asia.India.Maharashtra.Mumbai;(without alias)



// Continent namespace
namespace Asia
{
    // Country namespace
    namespace India
    {
        // State namespace
        namespace Maharashtra
        {
            // City namespace
            namespace Mumbai
            {
                // Class
                public class MumbaiInfo
                {
                    public void Display()
                    {
                        Console.WriteLine("Continent: Asia");
                        Console.WriteLine("Country: India");
                        Console.WriteLine("State: Maharashtra");
                        Console.WriteLine("City: Mumbai");
                    }
                }
            }
        }
    }
}

// Main program
class Program
{
    static void Main()
    {
        // Accessing class using complete namespace
        Asia.India.Maharashtra.Mumbai.MumbaiInfo obj =
            new Asia.India.Maharashtra.Mumbai.MumbaiInfo();

        obj.Display();
    }
}
