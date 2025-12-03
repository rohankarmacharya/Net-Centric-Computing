using System;
using System.Collections;

namespace CollectionApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            ArrayList al = new ArrayList();
            al.Add(35);
            al.Add(56);
            al.Add(33);
            al.Remove(33);
            Console.WriteLine(al.Count);
        }
    }
}