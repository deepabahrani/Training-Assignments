namespace FileClassExample;


internal class Program
{
    static void Main(string[] args)
    {
        // File location
        string path = @"E:\Demo.txt";

        // 1. CREATE FILE
        File.Create(path).Close();
        Console.WriteLine("File created!");

        // 2. WRITE INTO FILE
        File.WriteAllText(path, "Hello Deepa!\nWelcome to C# File Handling.");
        Console.WriteLine("Data written!");

        // 3. READ FILE
        string data = File.ReadAllText(path);
        Console.WriteLine("\nFile Content:");
        Console.WriteLine(data);

        // 4. APPEND DATA
        File.AppendAllText(path, "\nLearning System.IO namespace.");
        Console.WriteLine("\nData appended!");

        // 5. READ ALL LINES
        string[] lines = File.ReadAllLines(path);

        Console.WriteLine("\nReading Line By Line:");

        foreach (string line in lines)
        {
            Console.WriteLine(line);
        }

        // 6. CHECK FILE EXISTS
        if (File.Exists(path))
        {
            Console.WriteLine("\nFile exists!");
        }

        // 7. COPY FILE
        string copyPath = @"E:\DemoCopy.txt";

        File.Copy(path, copyPath, true);
        Console.WriteLine("File copied!");

        // 8. MOVE / RENAME FILE
        string movePath = @"E:\DemoMoved.txt";

        File.Move(copyPath, movePath, true);
        Console.WriteLine("File moved!");

        // 9. DELETE FILE
        // Uncomment to delete the original file
        // File.Delete(path);

        Console.ReadLine();
    }
}
