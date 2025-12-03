using System;

interface IVehicle
{
    void Start(); // Interface method (no implementation)
    void Stop();
}

class Car : IVehicle
{
    public void Start() // Implementing interface method
    {
        Console.WriteLine("Car is starting...");
    }

    public void Stop() // Implementing interface method
    {
        Console.WriteLine("Car is stopping...");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Car myCar = new Car();
        myCar.Start(); // Calls implemented method
        myCar.Stop();  // Calls implemented method
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
