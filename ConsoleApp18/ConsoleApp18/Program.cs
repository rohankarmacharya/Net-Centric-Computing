using System;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        // a) Non-Generic Collection: ArrayList
        ArrayList nonGenericList = new ArrayList();
        nonGenericList.Add(1);       // Adding an integer
        nonGenericList.Add("Hello"); // Adding a string
        nonGenericList.Add(3.14);    // Adding a double

        Console.WriteLine("\nNon-Generic Collection (ArrayList):");
        foreach (var item in nonGenericList)
        {
            Console.WriteLine(item);
        }

        // b) Generic Collection: List<T>
        List<int> genericList = new List<int>();
        genericList.Add(10); // Adding integers
        genericList.Add(20);
        genericList.Add(30);

        Console.WriteLine("\nGeneric Collection (List<int>):");
        foreach (int item in genericList)
        {
            Console.WriteLine(item);
        }
    }
}
