using System;

// Custom Exception
class InvalidSubjectException : Exception
{
    public InvalidSubjectException(string message) : base(message)
    {
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter subject name: ");
        string subject = Console.ReadLine();

        try
        {
            if (subject != "C#")
            {
                throw new InvalidSubjectException("Invalid subject! Only 'C#' is allowed.");
            }
            else
            {
                Console.WriteLine("Welcome to C# class!");
            }
        }
        catch (InvalidSubjectException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
 