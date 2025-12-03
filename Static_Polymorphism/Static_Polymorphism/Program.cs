using System;
namespace StaticPolymorphism
{
    class PrintData
    {
        public void Print (int i)
        {
            Console.WriteLine(i);
        }
        public void Print(double f)
        {
            Console.WriteLine (f);
        }
        public void Print(string s)
            {
            Console.WriteLine(s);
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            PrintData p = new PrintData();
            p.Print(10);
            p.Print(400.253);
            p.Print("Hello Jiya");

        }
    }
}