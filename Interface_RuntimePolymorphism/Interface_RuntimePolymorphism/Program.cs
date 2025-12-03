using System;

// Define the interface
interface IVehicle
{
    void Start();
    void Stop();
}

// Implement IVehicle in Car class
class Car : IVehicle
{
    public void Start()
    {
        Console.WriteLine("Car started.");
    }

    public void Stop()
    {
        Console.WriteLine("Car stopped.");
    }
}

// Implement IVehicle in Bike class
class Bike : IVehicle
{
    public void Start()
    {
        Console.WriteLine("Bike started.");
    }

    public void Stop()
    {
        Console.WriteLine("Bike stopped.");
    }
}

class Program
{
    static void Main()
    {
        // Interface reference for runtime polymorphism
        //IVehicle vehicle;

        //// Car object
        //vehicle = new Car();
        //vehicle.Start();
        //vehicle.Stop();

        //Console.WriteLine();

        //// Bike object
        //vehicle = new Bike();
        //vehicle.Start();
        //vehicle.Stop();


        IVehicle vehicle = new Car();
        vehicle.Start();
        vehicle.Stop();

        IVehicle vehicle2 = new Bike();
        vehicle2.Start();
        vehicle2.Stop();


    }
}
