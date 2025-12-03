using System;

public partial class Student
{
    public string Name { get; set; }
    public int RollNo { get; set; }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name:{Name}\nRollNo:{RollNo}");
    }
}

public partial class Student
{
    public void ShowMessage()
    {
        Console.WriteLine("This is a demonstration of Partial Class");
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Student s = new Student
        {
            Name = "Jiya",
            RollNo=101
        };

        s.DisplayInfo();
        s.ShowMessage();
    }
}

