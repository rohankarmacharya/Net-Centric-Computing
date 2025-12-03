using System;

public delegate void SimpleDelegate();

public class DelegateTest
{
    public static void myFunc()
    {
        Console.WriteLine("I was called by a delegate");
    }
    public static void Main(string[] args)
    {
        SimpleDelegate d = new SimpleDelegate(myFunc);
        d();
    }
}