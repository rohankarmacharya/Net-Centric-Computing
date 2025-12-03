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
            Console.WriteLine("\nEnter a positive number:");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number <= 0)
            {
                throw new InvalidNumberException("The number must be positive.");
            }

            Console.WriteLine($"You entered a valid number: {number}");
        }
        catch (InvalidNumberException ex)
        {
            Console.WriteLine($"\nCustom Error: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("\nError: Invalid input. Please enter a valid number.");
        }
    }
}

// Custom Exception Class
public class InvalidNumberException : Exception
{
    public InvalidNumberException(string message) : base(message) { }
}
