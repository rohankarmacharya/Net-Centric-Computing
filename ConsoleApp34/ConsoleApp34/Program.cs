using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        Console.WriteLine("\nStarting Main Method...");

        // Call an asynchronous method
        await PerformTasksAsync();

        Console.WriteLine("\nMain Method Completed.");
    }

    // Asynchronous method
    static async Task PerformTasksAsync()
    {
        Console.WriteLine("\nStarting Task 1...");
        await Task.Delay(2000); // Simulating a delay (2 seconds)
        Console.WriteLine("Task 1 Completed.");

        Console.WriteLine("\nStarting Task 2...");
        await Task.Delay(3000); // Simulating a delay (3 seconds)
        Console.WriteLine("Task 2 Completed.");
    }
}
