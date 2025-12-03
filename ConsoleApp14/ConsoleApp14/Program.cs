using System;

interface IFlyable
{
    void Fly();
}

interface ISwimmable
{
    void Swim();
}

class Bird : IFlyable, ISwimmable // Multiple inheritance using interfaces
{
    public void Fly()
    {
        Console.WriteLine("Bird is flying...");
    }

    public void Swim()
    {
        Console.WriteLine("Bird is swimming...");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Bird myBird = new Bird();
        myBird.Fly();  // Calls Fly method from IFlyable
        myBird.Swim(); // Calls Swim method from ISwimmable
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
