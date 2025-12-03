using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        try
        {
            Console.WriteLine("\nEnter a number to divide 100 by:");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number == 0)
            {
                throw new ArgumentException("Number cannot be zero.");
            }

            int result = 100 / number;
            Console.WriteLine($"Result: 100 / {number} = {result}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("\nError: Invalid input. Please enter a valid number.");
        }
    }
}
