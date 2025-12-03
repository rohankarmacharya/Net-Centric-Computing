using System;

class BaseClass
{
    protected string message = "Hello from Base Class!";
}

class DerivedClass : BaseClass
{
    public void DisplayMessage()
    {
        Console.WriteLine(base.message); // Accessing base class field
    }
}

class Program
{
    static void Main(string[] args)
    {
        DerivedClass obj = new DerivedClass();
        obj.DisplayMessage();
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }

}
