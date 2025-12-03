using System;

// Define a custom attribute
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorAttribute : Attribute
{
    public string Name { get; }
    public string Version { get; }

    public AuthorAttribute(string name, string version)
    {
        Name = name;
        Version = version;
    }
}

// Apply the custom attribute
[Author("Rohan Karmacharya", "1.0")]
class Program
{
    [Author("Rohan Karmacharya", "1.1")]
    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        // Retrieve custom attribute metadata
        Type type = typeof(Program);
        var attributes = type.GetCustomAttributes(false);

        Console.WriteLine("\nCustom Attribute Metadata:");
        foreach (var attr in attributes)
        {
            if (attr is AuthorAttribute author)
            {
                Console.WriteLine($"Author: {author.Name}, Version: {author.Version}");
            }
        }
    }
}
