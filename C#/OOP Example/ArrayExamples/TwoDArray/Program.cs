

namespace TwoDArray;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("2D Array Example");

        // Creating a 2D array with 3 rows and 4 columns
        int[,] array2D = new int[3, 4]
        {
            { 1, 2, 3, 4 },
            { 4, 3, 2, 1 },
            { 1, 8, 5, 7 }
        };

        // Outer loop represents rows
        for (int i = 0; i < 3; i++)
        {
            // Inner loop represents columns
            for (int j = 0; j < 4; j++)
            {
                Console.Write(array2D[i, j] + " ");
            }

            // Move to the next line after each row
            Console.WriteLine();
        }
    }
}
