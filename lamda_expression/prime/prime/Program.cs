using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        var primeNumbers = numbers.Where(num => IsPrime(num));

        Console.WriteLine("Prime Numbers:");
        foreach (var num in primeNumbers)
        {
            Console.WriteLine(num);
        }
    }

    static bool IsPrime(int n)
    {
        if (n <= 1) return false;
        for (int i = 2; i < n; i++)
        {
            if (n % i == 0)
                return false;
        }
        return true;
    }
}
