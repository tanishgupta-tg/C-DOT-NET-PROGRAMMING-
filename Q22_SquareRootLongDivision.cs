using System;
using System.Collections.Generic;
using System.Text;

namespace LabPractical.Unit1;

public static class Q22_SquareRootLongDivision
{
    public static void Main()
    {
        Console.Write("Enter a non-negative number: ");
        if (!decimal.TryParse(Console.ReadLine(), out var number) || number < 0)
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        var result = ComputeSquareRoot(number, 5);
        Console.WriteLine($"Square root (long division method): {result}");
    }

    private static string ComputeSquareRoot(decimal number, int precision)
    {
        var integerPart = (long)Math.Truncate(number);
        var fractionalPart = number - integerPart;

        var integerPairs = SplitIntoPairs(integerPart.ToString());
        var fractionalPairs = SplitFractionalPairs(fractionalPart, precision);

        var allPairs = new Queue<int>(integerPairs);
        foreach (var pair in fractionalPairs)
        {
            allPairs.Enqueue(pair);
        }

        var result = new StringBuilder();
        var remainder = 0m;
        var divisor = 0m;
        var digitsProcessed = 0;
        var decimalInserted = false;

        while (allPairs.Count > 0 && digitsProcessed < integerPairs.Count + precision)
        {
            remainder = remainder * 100 + allPairs.Dequeue();
            var candidate = 0;

            while ((divisor * 10 + candidate) * candidate <= remainder)
            {
                candidate++;
            }

            candidate--;
            var subtrahend = (divisor * 10 + candidate) * candidate;
            remainder -= subtrahend;
            divisor = divisor * 10 + candidate * 2;
            result.Append(candidate);
            digitsProcessed++;

            if (!decimalInserted && digitsProcessed >= integerPairs.Count && fractionalPairs.Count > 0)
            {
                result.Append('.');
                decimalInserted = true;
            }
        }

        return result.ToString();
    }

    private static List<int> SplitIntoPairs(string digits)
    {
        var result = new List<int>();
        var index = digits.Length % 2 == 0 ? 2 : 1;
        if (digits.Length == 1)
        {
            index = 1;
        }

        var start = 0;
        if (index == 1)
        {
            result.Add(int.Parse(digits[0].ToString()));
            start = 1;
        }

        for (var i = start; i < digits.Length; i += 2)
        {
            result.Add(int.Parse(digits.Substring(i, 2)));
        }

        if (result.Count == 0)
        {
            result.Add(0);
        }

        return result;
    }

    private static List<int> SplitFractionalPairs(decimal fractionalPart, int precision)
    {
        var pairs = new List<int>();
        for (var i = 0; i < precision; i++)
        {
            fractionalPart *= 100;
            var pair = (int)Math.Truncate(fractionalPart);
            pairs.Add(pair);
            fractionalPart -= pair;
        }

        return pairs;
    }
}

