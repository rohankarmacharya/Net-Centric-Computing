using System;

class Shape
{
    public virtual void Draw()
    {
        Console.WriteLine("Drawing a Shape");
    }
}

class Circle : Shape
{
    public override void Draw()
    {
        Console.WriteLine("Drawing a Circle");
    }
}

class Rectangle : Shape
{
    public override void Draw()
    {
        Console.WriteLine("Drawing a Rectangle");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Shape shape; // Base class reference

        shape = new Circle(); // Points to Circle object
        shape.Draw(); // Calls Circle's overridden method

        shape = new Rectangle(); // Points to Rectangle object
        shape.Draw(); // Calls Rectangle's overridden method
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
