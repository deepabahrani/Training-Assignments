using System;
using System.Linq;
//using System.Net.Http.Headers; // Needed for LINQ methods like Where(), OrderBy(), and Average()

class Program
{
    static void Main(string[] args)
    {
        // Call the methods you want to practice.
        Strings.Run();
        Operators.Run();
        Loops.Run();
        LinqExamples.Run();
        MathExamples.Run();
        Console.ReadLine(); // Keeps the console window open.
    }
}

// ==========================================
// 1. STRING OPERATIONS
// ==========================================
class Strings
{
    public static void Run()
    {
        Console.WriteLine("\n--- STRING OPERATIONS ---");

        string firstName = "Deepa";
        string lastName = "Behrani";

        // + joins two strings. This is called concatenation.
        string fullName = firstName + " " + lastName;
        Console.WriteLine(fullName);

        // String interpolation: insert variables using $.
        Console.WriteLine($"Hello, {firstName}!");

        // Get the number of characters in a string.
        Console.WriteLine(firstName.Length);

        // Convert a string to uppercase.
        Console.WriteLine(firstName.ToUpper());

        // Convert a string to lowercase.
        Console.WriteLine(firstName.ToLower());

        // Check whether the string contains specific text.
        Console.WriteLine(firstName.Contains("ee")); // True

        // Replace part of the string.
        Console.WriteLine(firstName.Replace("Deep", "Dip")); // Dipa

        // Compare two strings.
        Console.WriteLine(firstName == "Deepa"); // True
    }
}

// ==========================================
// 2. OPERATORS
// ==========================================
class Operators
{
    public static void Run()
    {
        Console.WriteLine("\n--- OPERATORS ---");

        int a = 10;
        int b = 3;

        // Arithmetic operators.
        Console.WriteLine(a + b); // 13
        Console.WriteLine(a - b); // 7
        Console.WriteLine(a * b); // 30
        Console.WriteLine(a / b); // 3 (integer division)
        Console.WriteLine(a % b); // 1 (remainder)

        // Assignment operators.
        int x = 5;
        x += 3; // Same as x = x + 3
        Console.WriteLine(x); // 8

        x *= 2; // Same as x = x * 2
        Console.WriteLine(x); // 16

        // Comparison operators return true or false.
        Console.WriteLine(a > b);  // True
        Console.WriteLine(a == b); // False
        Console.WriteLine(a != b); // True

        // Logical operators.
        bool isAdult = true;
        bool hasId = false;

        Console.WriteLine(isAdult && hasId); // False: both must be true
        Console.WriteLine(isAdult || hasId); // True: at least one is true
        Console.WriteLine(!isAdult);         // False: reverses the value

        // Bitwise operators work on individual bits.
        int p = 5; // Binary: 0101
        int q = 3; // Binary: 0011

        Console.WriteLine(p & q); // 1: bitwise AND
        Console.WriteLine(p | q); // 7: bitwise OR
        
    }
}

// ==========================================
// 3. LOOPS
// ==========================================
class Loops
{
    public static void Run()
    {
        Console.WriteLine("\n--- LOOPS ---");

        // FOR LOOP:
        // Useful when you know how many times to repeat.
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("For loop: " + i);
        }

        // WHILE LOOP:
        // Checks the condition before each repetition.
        int j = 1;

        while (j <= 3)
        {
            Console.WriteLine("While loop: " + j);
            j++;
        }

        // DO-WHILE LOOP:
        // Executes at least once before checking the condition.
        int k = 1;

        do
        {
            Console.WriteLine("Do-while loop: " + k);
            k++;
        }
        while (k <= 3);

        // FOREACH LOOP:
        // Goes through each item in a collection.
        int[] numbers = { 10, 20, 30 };

        foreach (int number in numbers)
        {
            Console.WriteLine("Foreach: " + number);
        }
    }
}

// ==========================================
// 4. LINQ
// ==========================================
class LinqExamples
{
    public static void Run()
    {
        Console.WriteLine("\n--- LINQ ---");

        int[] marks = { 45, 80, 30, 90, 60 };

        // WHERE:
        // Select only marks greater than 50.
        var passedMarks = marks.Where(mark => mark > 50);

        foreach (int mark in passedMarks)
        {
            Console.WriteLine("Passed mark: " + mark);
        }

        // ORDERBY:
        // Sort marks in ascending order.
        var ascending = marks.OrderBy(mark => mark);

        foreach (int mark in ascending)
        {
            Console.WriteLine("Sorted mark: " + mark);
        }

        // ORDERBYDESCENDING:
        // Sort marks from largest to smallest.
        var descending = marks.OrderByDescending(mark => mark);

        foreach (int mark in descending)
        {
            Console.WriteLine("Descending mark: " + mark);
        }

        // SELECT:
        // Transform each mark into a new value.
        var doubledMarks = marks.Select(mark => mark * 2);

        foreach (int mark in doubledMarks)
        {
            Console.WriteLine("Doubled mark: " + mark);
        }

        // COUNT:
        // Count how many marks are greater than 50.
        int count = marks.Count(mark => mark > 50);
        Console.WriteLine("Passed count: " + count);

        // AVERAGE:
        // Calculate the average of all marks.
        double average = marks.Average();
        Console.WriteLine("Average: " + average);
    }
}

// ==========================================
// 5. MATH CLASS
// ==========================================
class MathExamples
{
    public static void Run()
    {
        Console.WriteLine("\n--- MATH ---");

        // Find the larger number.
        Console.WriteLine(Math.Max(10, 20)); // 20

        // Find the smaller number.
        Console.WriteLine(Math.Min(10, 20)); // 10

        // Find the absolute value.
        Console.WriteLine(Math.Abs(-15)); // 15

        // Find the square root.
        Console.WriteLine(Math.Sqrt(25)); // 5

        // Calculate power: 2 raised to 3.
        Console.WriteLine(Math.Pow(2, 3)); // 8

        // Round a decimal number.
        Console.WriteLine(Math.Round(4.6)); // 5

        // Round upward.
        Console.WriteLine(Math.Ceiling(4.2)); // 5

        // Round downward.
        Console.WriteLine(Math.Floor(4.8)); // 4
    }
}
