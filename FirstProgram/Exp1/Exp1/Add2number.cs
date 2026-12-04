using System;

namespace Exp1 // folder Exp1 // namespace helps to organise the class , interface and logical groups 
{
    internal class Addition // class accessed only within the assembly
    {
        public static void Run()//main method call from program.cs
        {
            Console.WriteLine("Enter first number: ");

            int n1 = Convert.ToInt32(Console.ReadLine());// readline always reads string as input even if number given so convert that to int


            Console.WriteLine("Enter second number: ");
            int n2 = Convert.ToInt32(Console.ReadLine());

            int sum = n1 + n2;

            Console.WriteLine("Addition : "+ sum);
        }
    }
}