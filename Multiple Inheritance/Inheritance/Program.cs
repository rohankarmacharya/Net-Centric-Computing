using System;

namespace Inheritance
{
    class Program //main class
    {
        public class ParentClass   //nested class
        {
            protected int num = 10; // Changed to protected so ChildClass can access it

            public void Print1()   //base method
            {
                Console.WriteLine("I'm a Parent class");
            }
        }
        public interface ParentInterface
        {
            void Print2();
        }


        public class ChildClass : ParentClass, ParentInterface
        {
            public new void Print1() // Use 'new' to hide the base method
            {
                Console.WriteLine(num); // Now accessible because 'num' is protected
                Console.WriteLine("I'm a Child class");
            }
            public void Print2()
            {
                Console.WriteLine("I'm Parent Interface");
            }
        }

        static void Main(string[] args)
        { 
            ChildClass child = new ChildClass();
            child.Print1();
            child.Print2();
        }
    }
}
