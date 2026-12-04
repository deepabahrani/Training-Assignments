
using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        // =========================================================
        // 1. BASIC CONSOLE SNIPPETS
        // =========================================================

        // SNIPPET: cw
        // KEYS: Type cw -> Press Tab twice
        // PURPOSE: Prints output on the console.
        Console.WriteLine("Hello World");


        // SNIPPET: cr
        // KEYS: Ctrl + K, Ctrl + X -> Search ReadLine
        // PURPOSE: Reads user input.
        string input = Console.ReadLine();


        // SNIPPET: ctor
        // KEYS: Type ctor -> Tab twice (inside a class)
        // PURPOSE: Generates a constructor.
        // Example is in Student class below.


        // SNIPPET: prop
        // KEYS: Type prop -> Tab twice (inside a class)
        // PURPOSE: Generates an auto-implemented property.
        // Example: public int Age { get; set; }


        // SNIPPET: propfull
        // KEYS: Type propfull -> Tab twice (inside a class)
        // PURPOSE: Generates a property with a backing field.


        // SNIPPET: propg
        // KEYS: Type propg -> Tab twice (inside a class)
        // PURPOSE: Generates a property with a private setter.


        // SNIPPET: class
        // KEYS: Type class -> Tab twice
        // PURPOSE: Creates a class.


        // SNIPPET: interface
        // KEYS: Type interface -> Tab twice
        // PURPOSE: Creates an interface.


        // SNIPPET: enum
        // KEYS: Type enum -> Tab twice
        // PURPOSE: Creates an enumeration.


        // SNIPPET: struct
        // KEYS: Type struct -> Tab twice
        // PURPOSE: Creates a structure.


        // SNIPPET: svm
        // KEYS: Type svm -> Tab twice (in a suitable context)
        // PURPOSE: Generates the Main method.
        // This program already contains Main.


        // =========================================================
        // 2. CONTROL STATEMENTS - SURROUND WITH
        // =========================================================

        // COMMON KEYS:
        // Select existing code -> Ctrl + K -> Ctrl + S
        // Select the required option -> Enter.

        int age = 22;


        // SNIPPET: if
        // KEYS: Type if -> Tab twice
        // SURROUND WITH: Ctrl + K, Ctrl + S -> if
        // PURPOSE: Executes code when a condition is true.
        if (age >= 18)
        {
            Console.WriteLine("Adult");
        }


        // SNIPPET: ifelse
        // KEYS: Ctrl + K, Ctrl + S -> if
        // PURPOSE: Executes one block if true and another if false.
        if (age >= 18)
        {
            Console.WriteLine("Eligible");
        }
        else
        {
            Console.WriteLine("Not eligible");
        }


        // SNIPPET: switch
        // KEYS: Type switch -> Tab twice
        // SURROUND WITH: Ctrl + K, Ctrl + S -> switch
        // PURPOSE: Selects an action based on a value.
        int choice = 2;

        switch (choice)
        {
            case 1:
                Console.WriteLine("One");
                break;

            case 2:
                Console.WriteLine("Two");
                break;

            default:
                Console.WriteLine("Invalid choice");
                break;
        }


        // =========================================================
        // 3. LOOPS
        // =========================================================

        // SNIPPET: for
        // KEYS: Type for -> Tab twice
        // SURROUND WITH: Ctrl + K, Ctrl + S -> for
        // PURPOSE: Repeats code a fixed number of times.
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("For: " + i);
        }


        // SNIPPET: foreach
        // KEYS: Type foreach -> Tab twice
        // SURROUND WITH: Ctrl + K, Ctrl + S -> foreach
        // PURPOSE: Iterates through each element in a collection.
        int[] numbers = { 10, 20, 30 };

        foreach (int number in numbers)
        {
            Console.WriteLine("Foreach: " + number);
        }


        // SNIPPET: while
        // KEYS: Type while -> Tab twice
        // SURROUND WITH: Ctrl + K, Ctrl + S -> while
        // PURPOSE: Repeats while a condition is true.
        int count = 1;

        while (count <= 3)
        {
            Console.WriteLine("While: " + count);
            count++;
        }


        // SNIPPET: do
        // KEYS: Type do -> Tab twice
        // SURROUND WITH: Ctrl + K, Ctrl + S -> do
        // PURPOSE: Executes at least once before checking the condition.
        int x = 1;

        do
        {
            Console.WriteLine("Do While: " + x);
            x++;
        }
        while (x <= 3);


        // SNIPPET: iter
        // KEYS: Type iter -> Tab twice (where supported)
        // PURPOSE: Generates an iteration loop for a collection.
        List<string> names = new List<string>
        {
            "Deepa", "Rahul", "Priya"
        };

        foreach (string name in names)
        {
            Console.WriteLine(name);
        }


        // =========================================================
        // 4. EXCEPTION HANDLING
        // =========================================================

        // SNIPPET: try
        // KEYS: Type try -> Tab twice
        // SURROUND WITH: Ctrl + K, Ctrl + S -> try
        // PURPOSE: Handles runtime exceptions.
        try
        {
            int a = 10;
            int b = 0;

            Console.WriteLine(a / b);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }


        // SNIPPET: tryf
        // KEYS: Type tryf -> Tab twice (if available)
        // SURROUND WITH: Ctrl + K, Ctrl + S -> try/finally
        // PURPOSE: Executes cleanup code regardless of success or failure.
        try
        {
            Console.WriteLine("Executing try block");
        }
        finally
        {
            Console.WriteLine("Finally block executed");
        }


        // =========================================================
        // 5. RESOURCE MANAGEMENT AND SYNCHRONIZATION
        // =========================================================

        // SNIPPET: using
        // KEYS: Type using -> Tab twice (where supported)
        // SURROUND WITH: Ctrl + K, Ctrl + S -> using
        // PURPOSE: Automatically disposes resources.
        using (StringReader reader = new StringReader("Hello C#"))
        {
            Console.WriteLine(reader.ReadLine());
        }


        // SNIPPET: lock
        // KEYS: Type lock -> Tab twice (where supported)
        // SURROUND WITH: Ctrl + K, Ctrl + S -> lock
        // PURPOSE: Protects shared resources between threads.
        object lockObject = new object();

        lock (lockObject)
        {
            Console.WriteLine("Inside lock block");
        }


        // SNIPPET: unchecked
        // KEYS: Type unchecked -> Tab twice (where supported)
        // SURROUND WITH: Ctrl + K, Ctrl + S -> unchecked
        // PURPOSE: Allows integer overflow without throwing an exception.
        unchecked
        {
            int max = int.MaxValue;
            max++;

            Console.WriteLine("Overflow: " + max);
        }


        // =========================================================
        // 6. COLLECTIONS AND LINQ
        // =========================================================

        // LINQ: Where
        // KEYS: Type .Where -> Ctrl + Space for IntelliSense
        // PURPOSE: Filters a collection.
        List<int> marks = new List<int> { 40, 60, 80, 90 };

        var passed = marks.Where(mark => mark >= 50);

        foreach (int mark in passed)
        {
            Console.WriteLine("Passed: " + mark);
        }


        // LINQ: Select
        // KEYS: Type .Select -> Ctrl + Space
        // PURPOSE: Transforms collection elements.
        var doubled = marks.Select(mark => mark * 2);

        foreach (int mark in doubled)
        {
            Console.WriteLine("Doubled: " + mark);
        }


        // =========================================================
        // 7. ADDITIONAL C# CODE EXAMPLES
        // =========================================================

        // STRING INTERPOLATION
        // KEYS: Type $ before a string.
        string studentName = "Deepa";
        Console.WriteLine($"Welcome {studentName}");


        // ARRAY
        // KEYS: Type new int[] and use IntelliSense.
        int[] values = { 1, 2, 3, 4 };


        // NULL CHECK
        // KEYS: Ctrl + Space for IntelliSense.
        string? city = null;

        if (city == null)
        {
            Console.WriteLine("City is empty");
        }


        // LAMBDA EXPRESSION
        // KEYS: Type => manually.
        Func<int, int> square = n => n * n;
        Console.WriteLine(square(5));


        // =========================================================
        // 8. VISUAL STUDIO KEYBOARD SHORTCUTS
        // =========================================================

        // SNIPPET AND EDITOR
        // Ctrl + K, Ctrl + X  -> Insert Snippet
        // Ctrl + K, Ctrl + S  -> Surround With
        // Ctrl + Space        -> IntelliSense
        // Ctrl + .            -> Quick Actions
        // Tab + Tab           -> Expand a recognized snippet
        // Ctrl + K, Ctrl + D  -> Format document

        // COMMENTS
        // Ctrl + K, Ctrl + C  -> Comment selected lines
        // Ctrl + K, Ctrl + U  -> Uncomment selected lines

        // BUILD AND RUN
        // Ctrl + Shift + B    -> Build Solution
        // F5                  -> Start debugging
        // Ctrl + F5           -> Run without debugging

        // DEBUGGING
        // F9                  -> Toggle breakpoint
        // F10                 -> Step over
        // F11                 -> Step into
        // Shift + F11         -> Step out
        // Ctrl + Shift + F5   -> Restart debugging
        // Shift + F5          -> Stop debugging

        // FIND AND NAVIGATION
        // Ctrl + F            -> Find
        // Ctrl + H            -> Replace
        // Ctrl + Shift + F    -> Find in files
        // Ctrl + Tab          -> Switch documents
        // F12                 -> Go to definition
        // Ctrl + -            -> Navigate backward
        // Ctrl + Shift + -    -> Navigate forward

        // GENERAL EDITING
        // Ctrl + Z            -> Undo
        // Ctrl + Y            -> Redo
        // Ctrl + S            -> Save
        // Ctrl + Shift + S    -> Save all
        // Ctrl + A            -> Select all
        // Ctrl + C            -> Copy
        // Ctrl + V            -> Paste
        // Ctrl + X            -> Cut
        // Ctrl + K, Ctrl + D  -> Format document

        Console.WriteLine("\nAll examples completed!");
        Console.ReadLine();
    }
}


// =============================================================
// 9. CLASS
// =============================================================

// SNIPPET: class
// KEYS: Type class -> Tab twice
class Student
{
    // SNIPPET: prop
    // KEYS: Type prop -> Tab twice
    public string Name { get; set; }

    public int Age { get; set; }


    // SNIPPET: propfull
    // KEYS: Type propfull -> Tab twice
    private string city = "";

    public string City
    {
        get { return city; }
        set { city = value; }
    }


    // SNIPPET: ctor
    // KEYS: Type ctor -> Tab twice
    public Student()
    {
        Name = "Deepa";
        Age = 22;
        City = "Pune";
    }


    // METHOD
    // Public method example
    public void Display()
    {
        Console.WriteLine(Name);
        Console.WriteLine(Age);
        Console.WriteLine(City);
    }
}


// =============================================================
// 10. INTERFACE
// =============================================================

// SNIPPET: interface
// KEYS: Type interface -> Tab twice
interface IPerson
{
    void Display();
}


// =============================================================
// 11. ENUM
// =============================================================

// SNIPPET: enum
// KEYS: Type enum -> Tab twice
enum Days
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday
}


// =============================================================
// 12. STRUCT
// =============================================================

// SNIPPET: struct
// KEYS: Type struct -> Tab twice
struct Point
{
    public int X;
    public int Y;
}
