using System; // Imports Console functionality

namespace Exp1
{
    internal class OddEven
    {
        public static void Run()
        {
            // Declare a number
            int num = 10;

            // Check if the remainder after division by 2 is zero
            if (num % 2 == 0)
            {
                // Executes if the number is divisible by 2
                Console.WriteLine("Even Number");
            }
            else
            {
                // Executes if the number is not divisible by 2
                Console.WriteLine("Odd Number");
            }
        }

    }
}