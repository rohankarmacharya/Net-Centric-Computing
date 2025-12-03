using System;

class BaseClass
{
    public virtual void DisplayMessage()
    {
        Console.WriteLine("Message from Base Class");
    }
}

class DerivedClass : BaseClass
{
    public override void DisplayMessage() // Overriding the base class method
    {
        Console.WriteLine("Message from Derived Class (Overridden)");
    }
}

class Program
{
    static void Main(string[] args)
    {
        BaseClass obj = new DerivedClass(); // Base class reference, derived class object
        obj.DisplayMessage(); // Calls the overridden method in the derived class
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
