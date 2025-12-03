using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        // Create an instance of a generic class with int
        GenericClass<int> intInstance = new GenericClass<int>();
        intInstance.Value = 100;
        intInstance.Display("Integer Instance");

        // Create an instance of a generic class with string
        GenericClass<string> stringInstance = new GenericClass<string>();
        stringInstance.Value = "Hello, Generics!";
        stringInstance.Display("String Instance");
    }
}

// Generic Class Definition
public class GenericClass<T>
{
    // Generic Field
    public T Value { get; set; }

    // Generic Method
    public void Display(string description)
    {
        Console.WriteLine($"{description}: {Value}");
    }
}
