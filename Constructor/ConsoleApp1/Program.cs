using System;
namespace ConsoleApp1;
class ConstructorDemo
{
    private int value;

    //Default Constructor
    public ConstructorDemo()
    {
        value = 0;
        Console.WriteLine("Default constructor called: Value=" + value);
    }

    //Paramerterized Constructor
    public ConstructorDemo(int val)
    {
        value = val;
        Console.WriteLine("Paramerterized constrcutor called:Value=" + value);
    } //42

    //Copy Constructor
    public ConstructorDemo(ConstructorDemo obj)
    {
        value = obj.value;
        Console.WriteLine("Copy Copnstructor called: Value=" + value);
    }

    //Static Constructor
    static ConstructorDemo()
    {
        Console.WriteLine("Static Constructor called only once");
    }

    //Private Constructor

    private ConstructorDemo(string message)
    {
        Console.WriteLine("Private Constructor called:" + message);
    }

    public static ConstructorDemo CreateInstance()
    {
        return new ConstructorDemo("Created via Private Constructor");
    }


    static void Main(string[] args)
    {
        ConstructorDemo obj1 = new ConstructorDemo(); //default 
        ConstructorDemo obj2 = new ConstructorDemo(42);  //
        ConstructorDemo obj3 = new ConstructorDemo(obj2);
        ConstructorDemo obj4 = ConstructorDemo.CreateInstance();
    }
}