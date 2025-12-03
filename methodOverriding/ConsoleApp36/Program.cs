using System;
namespace methodOverriding
{
    class parentclass
    {
        public virtual void display()
        {
            Console.WriteLine("Super class display method");
        }
    }

    class childclass : parentclass
    {
        public override void display()
        {
            Console.WriteLine("Sub class display method");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            parentclass obj = new childclass();
            obj.display();
        }
    }
}