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
            int result = 100 / number;
            Console.WriteLine($"Result: 100 / {number} = {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("\nError: Cannot divide by zero.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("\nError: Invalid input. Please enter a valid number.");
        }
        finally
        {
            Console.WriteLine("\nFinally block: Program execution completed.");
        }
    }
}
