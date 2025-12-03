using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        double[] numbers = { 2.5, 7.8, 4.6, 9.1, 3.3, 5.5, 6.7, 8.9, 1.2, 4.9, 7.0, 2.8 };

        var result = numbers.Where(n => n > 4.6).OrderByDescending(n => n);    //OrderBy num Descending

        // Display result
        Console.WriteLine("Numbers greater than 4.6 in descending order:");
        foreach (var num in result)
        {
            Console.WriteLine(num);
        }
    }
}
