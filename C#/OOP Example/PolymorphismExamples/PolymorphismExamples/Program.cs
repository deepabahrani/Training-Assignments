namespace PolymorphismExamples;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("overloading Examples");
        BajajIndiaSales indiaSales = new();
        Console.WriteLine($"Bajaj Sales Net Profit without GST in INR {indiaSales.SalesNetProfit(12000, 13000, 1500000)}/-");
        Console.WriteLine($"Bajaj Sales Net Profit with 18% GST in INR {indiaSales.SalesNetProfit(1200000, 300, 1000000000, 5)}/-");
        Console.WriteLine($" Bajaj NRI Sales Net profit is INR {BajajNriSales.SalesNetProfit(12000,130000,155000,9)}");
    }
}