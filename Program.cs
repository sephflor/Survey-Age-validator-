using System;
using System.Collections.Generic;
using System.Linq;


namespace Shopping_Cart_Price_Summary;

public static class Program
{
    public static void Main()
    {

        List<decimal> prices = new List<decimal>();
        decimal input;

        Console.WriteLine("Enter item prices (type -1 to stop):");

        while (true)
        {
            Console.Write("Price: ");
            if (!decimal.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }

            if (input == -1)
                break;

            if (input < 0)
            {
                Console.WriteLine("Negative prices are not allowed (except -1 to stop).");
                continue;
            }

            prices.Add(input);
        }

        if (prices.Count > 0)
        {
            Console.WriteLine($"\nTotal items: {prices.Count}");
            Console.WriteLine($"Average price: {prices.Average():F2}");
            Console.WriteLine($"Highest price: {prices.Max():F2}");
            Console.WriteLine($"Lowest price: {prices.Min():F2}");
        }
        else
        {
            Console.WriteLine("\nNo prices entered.");
        }
    }
}


