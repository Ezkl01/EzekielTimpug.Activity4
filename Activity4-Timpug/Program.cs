using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("\n=== Number Checker (Negative/Positive) ===\n");

        Console.Write("Enter a number : ");
        double Num = double.Parse(Console.ReadLine());

        string isPositiveOrNegative = helper.Checker(Num);

        Console.WriteLine(isPositiveOrNegative);

        


    }
}

