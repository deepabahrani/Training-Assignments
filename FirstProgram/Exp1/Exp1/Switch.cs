using System; // Imports the System namespace

namespace Exp1
{
    internal class Switch
    {
        public static void Run()
        {
            // Store the day number
            int day = 2;

            // Check the value of day
            switch (day)
            {
                case 1:
                    // Executes when day is 1
                    Console.WriteLine("Monday");
                    break; // Exits the switch statement

                case 2:
                    // Executes when day is 2
                    Console.WriteLine("Tuesday");
                    break;

                case 3:
                    // Executes when day is 3
                    Console.WriteLine("Wednesday");
                    break;

                default:
                    // Executes when no case matches
                    Console.WriteLine("Invalid Day");
                    break;
            }
        }
    }
}