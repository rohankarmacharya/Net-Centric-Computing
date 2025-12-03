using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        // Lambda Expression Example
        // Defining a lambda expression to calculate the square of a number
        Func<int, int> square = x => x * x;
        Console.WriteLine("\nSquare of 5 using Lambda Expression:");
        Console.WriteLine(square(5));  // Output: 25
    }
}
