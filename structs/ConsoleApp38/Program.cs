using System;

struct Books
{
    public string title;
    public string subject;
    public int id;
}

public class testStructure
{
    public static void Main(string[] args)
    {
        Books Book1 = new Books(); // Initializes the struct fields to their default values.
        Book1.title = "Net Centric";
        Book1.subject = "Computing";
        Book1.id = 9843;

        Console.WriteLine("Title: " + Book1.title);
        Console.WriteLine("Subject: " + Book1.subject);
        Console.WriteLine("ID: " + Book1.id);
    }
}
