using System; // Imports Console functionality

namespace Exp1
{
    internal class ArithmeticOperations
    {
        public static void Run()
        {
            // Declare two integer variables
            int a = 20;
            int b = 10;

            // Perform addition
            Console.WriteLine("Addition = " + (a + b));

            // Perform subtraction
            Console.WriteLine("Subtraction = " + (a - b));

            // Perform multiplication
            Console.WriteLine("Multiplication = " + (a * b));

            // Perform division
            Console.WriteLine("Division = " + (a / b));

            // Find the remainder using modulus
            Console.WriteLine("Modulus = " + (a % b));
        }
    }
}