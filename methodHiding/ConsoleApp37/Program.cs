using System;
namespace methodHiding
{
    class parentclass
    {
        public void display()
        {
            Console.WriteLine("Super class display method");
        }
    }
    class childclass : parentclass
    {
        public new void display()
        {
            Console.WriteLine("Sub class display method");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            childclass obj = new childclass();
            obj.display();
        }
    }
}
