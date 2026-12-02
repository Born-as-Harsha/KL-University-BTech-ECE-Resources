using System;
using System.Collections.Generic;
using System.Linq;

static class MyExtensions
{
    // 1. Sum of digits of an integer
    public static int SummaDigit(this int n)
    {
        n = Math.Abs(n);
        int sum = 0;

        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }

        return sum;
    }

    // 2. Sum of number and its reverse
    public static uint SummaWithReverse(this uint n)
    {
        uint original = n;
        uint reverse = 0;

        while (n > 0)
        {
            reverse = reverse * 10 + n % 10;
            n /= 10;
        }

        return original + reverse;
    }

    // 3. Count characters that are not Latin letters
    public static int CountNotLetter(this string s)
    {
        int count = 0;

        foreach (char c in s)
        {
            if (!((c >= 'A' && c <= 'Z') ||
                  (c >= 'a' && c <= 'z')))
            {
                count++;
            }
        }

        return count;
    }

    // 4. Check whether day is Saturday or Sunday
    public static bool IsDayOff(this DayOfWeek day)
    {
        return day == DayOfWeek.Saturday ||
               day == DayOfWeek.Sunday;
    }

    // 5. Return only even positive numbers
    public static IEnumerable<int> EvenPositiveElements(
        this IEnumerable<int> numbers)
    {
        return numbers.Where(x => x > 0 && x % 2 == 0);
    }
}

class Program
{
    static void Main()
    {
        // Example 1
        int n1 = 1274;
        Console.WriteLine("Sum of digits: " + n1.SummaDigit());

        // Example 2
        uint n2 = 132;
        Console.WriteLine("Sum with reverse: " + n2.SummaWithReverse());

        // Example 3
        string s = "I like C#";
        Console.WriteLine("Not Latin letters: " + s.CountNotLetter());

        // Example 4
        DayOfWeek day = DayOfWeek.Sunday;
        Console.WriteLine("Is day off: " + day.IsDayOff());

        // Example 5
        int[] mas = { 2, -2, 3, 4, 0, 6, 1, 9 };
        Console.WriteLine("Even positive elements: " +
            string.Join(", ", mas.EvenPositiveElements()));

        // Example 6
        List<int> list = new List<int> { 2, 3, -4, 8, 5, 4 };
        Console.WriteLine("List result: " +
            string.Join(", ", list.EvenPositiveElements()));
    }
}