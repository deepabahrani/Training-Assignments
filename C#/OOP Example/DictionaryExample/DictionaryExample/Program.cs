namespace DictionaryExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Strongly typed collection - dictionary example");
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            dictionary.Add(1, "one");
            dictionary.Add(2, "Two");
            dictionary.Add(3, "three");
            dictionary.Add(4, "four");

            foreach (var item in dictionary.Keys)
            {
                Console.WriteLine(dictionary[item]);
            }
        }
    }
}
