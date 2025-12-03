using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Divide(10, 0);   //al.Add   al.Remove al.Count
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: " + ex.Message);  // Handles the exception
        }
        finally
        {
            Console.WriteLine("This will always execute."); // Runs no matter what
        }
    }

    static void Divide(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("Cannot divide by zero!"); // throw keyword
        Console.WriteLine(a / b);
    }
}
