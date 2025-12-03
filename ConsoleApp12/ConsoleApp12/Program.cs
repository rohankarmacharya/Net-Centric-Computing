using System;

abstract class Animal
{
    public abstract void MakeSound(); // Abstract method (no implementation)

    public void Sleep() // Non-abstract method (with implementation)
    {
        Console.WriteLine("Sleeping...");
    }
}

class Dog : Animal
{
    public override void MakeSound() // Implementing abstract method
    {
        Console.WriteLine("Dog says: Woof Woof!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Dog myDog = new Dog();
        myDog.MakeSound(); // Calls overridden method
        myDog.Sleep();     // Calls non-abstract method
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
