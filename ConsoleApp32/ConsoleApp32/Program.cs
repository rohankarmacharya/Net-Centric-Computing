using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        // Demonstrating Obsolete Attribute
        Console.WriteLine("\nCalling the OldMethod...");
        OldMethod(); // This will display a warning due to the [Obsolete] attribute.
    }

    [Obsolete("This method is obsolete. Use NewMethod instead.")]
    static void OldMethod()
    {
        Console.WriteLine("OldMethod is being executed.");
    }
}
