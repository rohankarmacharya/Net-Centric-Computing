using System;

sealed class Calculator
{
    public int add(int a, int b)
    {
        return a + b;
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Calculator calc = new Calculator();
        int result = calc.add(5, 3);
        Console.WriteLine("Sum:" + result);
    }
}