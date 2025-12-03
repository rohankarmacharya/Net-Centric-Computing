using System;

namespace baseKeyword
{
    class Program
    {
        public class ParentClass
        { 
            public int num = 10;   //data declaration

            public ParentClass()  //constructor
            {
                Console.WriteLine("Parent Constructor");
            }

            public void Print()  //method
            {
                Console.WriteLine("Parent Class");
            }
        }

        public class ChildClass : ParentClass
        {
            public ChildClass() : base()
            {
                Console.WriteLine("Child Constructor");
                base.Print();
                Console.WriteLine(base.num);
            }
        }

        static void Main(string[] args)
        {
            ChildClass child = new ChildClass();

        }
    }
}
