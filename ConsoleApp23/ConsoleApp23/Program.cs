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

        // a) Lambda Expression Example
        // Defining a lambda expression to calculate the square of a number
        Func<int, int> square = x => x * x;
        Console.WriteLine("\nSquare of 5 using Lambda Expression:");
        Console.WriteLine(square(5));  // Output: 25

        // b) LINQ with Lambda Expression
        // LINQ with Lambda to get numbers greater than 20
        var filteredNumbers = numbers.Where(num => num > 20).ToList();

        Console.WriteLine("\nNumbers greater than 20 using LINQ with Lambda:");
        foreach (var num in filteredNumbers)
        {
            Console.WriteLine(num);
        }

        // LINQ with Lambda to get even numbers
        var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

        Console.WriteLine("\nEven Numbers using LINQ with Lambda:");
        foreach (var num in evenNumbers)
        {
            Console.WriteLine(num);
        }

        // LINQ with Lambda for Sum of Numbers
        int sum = numbers.Sum(n => n);
        Console.WriteLine($"\nSum of Numbers using LINQ with Lambda: {sum}");
    }
}
