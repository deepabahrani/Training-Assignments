namespace FileClassExamples;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("File Class Examples!");
        string path = @"C:\Users\hp\Desktop\.net\C#\Logs.txt"; // if @ is not used then we have to use double backslash \\ in the path
        FileStream fs;
        if (!File.Exists(path))
        {
            var FS = File.Create(path);
            FS.Close(); // it will give error if we do not close the file after creating it because the file is still in use

        }
        //StreamWriter SW = File.AppendText(path);
        //SW.WriteLine($"{DateTime.Now} - This is a log message for today");
        //SW.Close();

        //File.AppendAllLines(path, new string[] { $"{DateTime.Now} - This is a log message for today" }); // it will append the text to the file without opening and closing the file stream 
        File.WriteAllLines(path, ["one", "two", "three"]); // it will overwrite the existing content of the file with the new content in the array for example ["one", "two", "three"]

        foreach (var line in File.ReadAllLines(path))
        {
            Console.WriteLine(line);
        }
        //File.Copy(path, "Hello.txt"); // it will copy the file to the new location with the new name if we want to overwrite the existing file then we have to pass true as the third parameter in the method

        File.Delete(path); // it will delete the file from the location
    }
}
