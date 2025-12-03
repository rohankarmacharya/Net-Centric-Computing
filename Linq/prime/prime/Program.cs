using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        var primeNumbers = from num in numbers
                           where IsPrime(num)   //num % 2 == 0
                           select num;

        Console.WriteLine("Prime Numbers:");
        foreach (var num in primeNumbers)
        {
            Console.WriteLine(num);
        }
    }

    static bool IsPrime(int n)
    {
        if (n <= 1) return false;     // 0 and 1 are not prime

        for (int i = 2; i < n; i++)   // check divisibility up to n-1
        {
            if (n % i == 0)
                return false;
        }
        return true;
    }
}
