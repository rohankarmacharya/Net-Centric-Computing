using System;

class BaseClass
{
    public BaseClass(string name)
    {
        Console.WriteLine($"Base Class Constructor: Welcome, {name}");
    }
}

class DerivedClass : BaseClass
{
    public DerivedClass(string name) : base(name) // Calling base class constructor
    {
        Console.WriteLine("Derived Class Constructor");
    }
}

class Program
{
    static void Main(string[] args)
    {
        DerivedClass obj = new DerivedClass("Rohan");
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
