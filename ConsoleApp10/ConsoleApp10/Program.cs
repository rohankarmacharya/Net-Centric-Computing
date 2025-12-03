using System;

class BaseClass
{
    public void DisplayMessage()
    {
        Console.WriteLine("Message from Base Class");
    }
}

class DerivedClass : BaseClass
{
    public new void DisplayMessage() // Hides the base class method
    {
        Console.WriteLine("Message from Derived Class (Hidden/Shadowed)");
    }
}

class Program
{
    static void Main(string[] args)
    {
        BaseClass baseObj = new BaseClass();
        baseObj.DisplayMessage(); // Calls base class method

        DerivedClass derivedObj = new DerivedClass();
        derivedObj.DisplayMessage(); // Calls derived class method

        BaseClass obj = new DerivedClass();
        obj.DisplayMessage(); // Calls base class method (not the hidden one)
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
