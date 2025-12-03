using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Array of 12 double values
        double[] numbers = { 2.5, 7.8, 4.6, 9.1, 3.3, 5.5, 6.7, 8.9, 1.2, 4.9, 7.0, 2.8 };

        // LINQ query: values greater than 4.6 in descending order
        var result = from num in numbers
                     where num > 4.6
                     orderby num descending
                     select num;

        // Display result
        Console.WriteLine("Numbers greater than 4.6 (Descending):");
        foreach (var num in result)
        {
            Console.WriteLine(num);
        }
    }
}
