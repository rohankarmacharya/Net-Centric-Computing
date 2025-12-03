using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        // Data Source: List of numbers
        List<int> numbers = new List<int> { 10, 15, 20, 25, 30, 35, 40 };

        // LINQ Query: Get numbers greater than 20
        var filteredNumbers = from num in numbers
                              where num > 20
                              select num;

        Console.WriteLine("\nNumbers greater than 20:");
        foreach (var num in filteredNumbers)
        {
            Console.WriteLine(num);
        }

        // LINQ Query with Method Syntax: Get even numbers
        var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

        Console.WriteLine("\nEven Numbers:");
        foreach (var num in evenNumbers)
        {
            Console.WriteLine(num);
        }

        // LINQ Query: Get count and sum of numbers
        int count = numbers.Count();
        int sum = numbers.Sum();

        Console.WriteLine($"\nTotal Numbers: {count}");
        Console.WriteLine($"Sum of Numbers: {sum}");
    }
}
