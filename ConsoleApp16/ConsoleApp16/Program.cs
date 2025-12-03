using System;

// Structure (struct) definition
struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Display()
    {
        Console.WriteLine($"Point Coordinates: ({X}, {Y})");
    }
}

// Enumeration (enum) definition
enum DaysOfWeek
{
    Sunday,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday
}

// Partial Class - File 1
public partial class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public void DisplayFullName()
    {
        Console.WriteLine($"Full Name: {FirstName} {LastName}");
    }
}

// Partial Class - File 2
public partial class Person
{
    public int Age { get; set; }

    public void DisplayAge()
    {
        Console.WriteLine($"Age: {Age}");
    }
}

// Main Program
class Program
{
    static void Main(string[] args)
    {
        // Demonstrate Struct
        Point p = new Point(10, 20);
        p.Display();

        // Demonstrate Enum
        DaysOfWeek today = DaysOfWeek.Monday;
        Console.WriteLine($"Today is: {today}");
        Console.WriteLine($"Day number: {(int)today}");

        // Demonstrate Partial Class
        Person person = new Person
        {
            FirstName = "Rohan",
            LastName = "Karmacharya",
            Age = 10
        };
        person.DisplayFullName();
        person.DisplayAge();
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
