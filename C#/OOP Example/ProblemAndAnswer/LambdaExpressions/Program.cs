namespace LambdaExpressions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lambda Expressions !");
            // single line lambda expression
            var message = () => Console.WriteLine("Single line lambda expression - void function!");
            message();

            var square = (int num) => num * num; //return function 
            Console.WriteLine("Square of 5 is: " + square(5));


            var SalesNetProfit = (double cogs, double expense, double actualSales, double gstPercent) =>
            {
                double gstAmount = (actualSales * gstPercent) / 100;
                double netProfit = actualSales - (cogs + expense + gstAmount);
                return netProfit;// return is explicitly required in multi-line lambda expression
            };
            Console.WriteLine($"Net Profit: {SalesNetProfit(100, 50, 200, 18)}");

        }
        int square(int num) { return num* num; }// usual function
    }
}
