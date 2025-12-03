using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        // File path
        string filePath = @"C:\Users\rohan\Documents\output.txt"; // Correctly define the file path

        Console.WriteLine("Enter text to write to the file (type 'exit' to stop):");

        // Create or overwrite the file using StreamWriter
        using (StreamWriter writer = new StreamWriter(filePath)) // Use the correct variable
        {
            while (true)
            {
                Console.Write("Input: ");
                string input = Console.ReadLine();

                // Exit condition
                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                // Write input to file
                writer.WriteLine(input);
            }
        }

        // Correct string interpolation
        Console.WriteLine($"\nData written to file: {filePath}");
    }
}
