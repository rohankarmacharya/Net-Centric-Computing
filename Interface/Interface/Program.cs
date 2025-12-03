using System;

// Define an interface
interface Animal
{
    void MakeSound();  // abstract method
}

// Implement the interface in a class
class Dog : Animal
{
    public void MakeSound()
    {
        Console.WriteLine("Woof! Woof!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Dog myDog = new Dog();  // Interface reference
        myDog.MakeSound();           // Call method
    }
}
