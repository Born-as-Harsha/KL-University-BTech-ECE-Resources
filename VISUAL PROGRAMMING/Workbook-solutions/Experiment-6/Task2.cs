using System;

static class MyExtensions
{
    public static int SummaDigit(this int n)
    {
        int sum = 0;

        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }

        return sum;
    }
}

class Program
{
    static void Main()
    {
        int n = 1274;

        Console.WriteLine(n.SummaDigit());
    }
}