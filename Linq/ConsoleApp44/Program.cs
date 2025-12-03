using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Example: Array of integers
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };



        // LINQ query to get even numbers
        var evenNumbers = from num in numbers
                          where num % 2 == 0    //
                          select num;

        // Display the even numbers
        Console.WriteLine("Even Numbers:");
        foreach (var num in evenNumbers)
        {
            Console.WriteLine(num);
        }
    }
}
