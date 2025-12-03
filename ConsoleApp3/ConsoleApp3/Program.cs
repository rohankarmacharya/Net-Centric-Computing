using System;

class PropertyDemo
{
    // 1. Auto-Implemented Property
    public string Name { get; set; }

    // 2. Read-Only Property
    private int _age;
    public int Age
    {
        get { return _age; } // Only getter provided
    }

    // Constructor to initialize properties
    public PropertyDemo(string name, int age)
    {
        Name = name;
        _age = age;
    }

    // Display details
    public void DisplayDetails()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create an object of PropertyDemo
        PropertyDemo person = new PropertyDemo("Alice", 25);

        // Access Auto-Implemented Property
        person.Name = "Bob"; // Can be modified
        Console.WriteLine("After modifying Name:");

        // Access Read-Only Property
        // person.Age = 30; // This line would cause an error because Age is read-only

        // Display properties
        person.DisplayDetails();
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
