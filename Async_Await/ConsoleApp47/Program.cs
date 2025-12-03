using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting a program...");

        await PerformTaskAsync();

        Console.WriteLine("Program has finished");


    }

    static async Task PerformTaskAsync()
    {
        Console.WriteLine("Peforming a task...");

        await Task.Delay(2000);

        Console.WriteLine("Task completed!");
    }

}