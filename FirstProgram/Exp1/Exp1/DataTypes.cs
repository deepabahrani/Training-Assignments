using System; // Imports the System namespace

namespace Exp1
{
    internal class DataTypes
    {
        public static void Run()
        {
            // Stores a whole number
            int age = 22;

            // Stores text
            string name = "Deepa";

            // Stores a decimal number
            double salary = 25000.50;

            // Stores a decimal number; f represents float
            float percentage = 85.5f;

            // Stores a decimal number; m represents decimal
            decimal price = 100.50m;

            // Stores a single character
            char grade = 'A';

            // Stores true or false
            bool isPassed = true;

            // Display all variable values
            Console.WriteLine("Name = " + name);
            Console.WriteLine("Age = " + age);
            Console.WriteLine("Salary = " + salary);
            Console.WriteLine("Percentage = " + percentage);
            Console.WriteLine("Price = " + price);
            Console.WriteLine("Grade = " + grade);
            Console.WriteLine("Passed = " + isPassed);
        }
    }
}