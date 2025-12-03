using System;
using System.Collections.Generic;
public class GenericClass<T>    //strongly typed                      
{
    private T field; // Generic field    //T -> type

    public GenericClass(T value) // Generic constructor
    {
        field = value;
    }

    public T Property { get; set; } // Generic property

    public void Method(T value) // Generic method
    {
        Console.WriteLine("Method Value: " + value);
    }

    public void DisplayField() // Display field value
    {
        Console.WriteLine("Field Value: " + field);
    }
}


class Program
{
    static void Main(string[] args)
    {
        // Integer example
        GenericClass<int> jiya = new GenericClass<int>(10);
        jiya.DisplayField();
        jiya.Property = 20;
        Console.WriteLine("Property Value: " + jiya.Property);
        jiya.Method(30);




        //// String example
        GenericClass<string> stringClass = new GenericClass<string>("Hello");
        stringClass.DisplayField();
        stringClass.Property = "World";
        Console.WriteLine("Property Value: " {stringClass});
        stringClass.Method("C# Generics");
    }
}
