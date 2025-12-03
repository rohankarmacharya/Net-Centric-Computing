using System;

class BaseClass
{
    public void ShowMessage()
    {
        Console.WriteLine("Message from Base Class");
    }
}

class DerivedClass : BaseClass
{
    public void ShowDerivedMessage()
    {
        base.ShowMessage(); // Calling base class method
        Console.WriteLine("Message from Derived Class");
    }
}

class Program
{
    static void Main(string[] args)
    {
        DerivedClass obj = new DerivedClass();
        obj.ShowDerivedMessage();
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
