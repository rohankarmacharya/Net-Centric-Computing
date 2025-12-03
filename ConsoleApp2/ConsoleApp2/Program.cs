using System;

class ConstructorDemo
{
    // Fields
    private int value;

    // 1. Default Constructor
    public ConstructorDemo()
    {
        value = 0;
        Console.WriteLine("Default Constructor called: Value = " + value);
    }

    // 2. Parameterized Constructor
    public ConstructorDemo(int val)
    {
        value = val;
        Console.WriteLine("Parameterized Constructor called: Value = " + value);
    }

    // 3. Copy Constructor
    public ConstructorDemo(ConstructorDemo obj)
    {
        value = obj.value;
        Console.WriteLine("Copy Constructor called: Value = " + value);
    }

    // 4. Static Constructor
    static ConstructorDemo()
    {
        Console.WriteLine("Static Constructor called (only once)");
    }

    // 5. Private Constructor
    private ConstructorDemo(string message)
    {
        Console.WriteLine("Private Constructor called: " + message);
    }

    // Method to demonstrate Private Constructor usage
    public static ConstructorDemo CreateInstance()
    {
        return new ConstructorDemo("Created via Private Constructor");
    }

    // Main Method
    static void Main(string[] args)
    {
        // Default Constructor
        ConstructorDemo obj1 = new ConstructorDemo();

        // Parameterized Constructor
        ConstructorDemo obj2 = new ConstructorDemo(42);

        // Copy Constructor
        ConstructorDemo obj3 = new ConstructorDemo(obj2);

        // Private Constructor (using a factory method)
        ConstructorDemo obj4 = ConstructorDemo.CreateInstance();

        // Static Constructor runs automatically before any object is created
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
