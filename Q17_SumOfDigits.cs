using System;

namespace LabPractical.Unit1;

public static class Q17_SumOfDigits
{
    public static void Main()
    {
        Console.Write("Enter a number: ");
        var input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input) || !long.TryParse(input, out var number))
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        var sum = 0;
        foreach (var ch in Math.Abs(number).ToString())
        {
            sum += ch - '0';
        }

        Console.WriteLine($"Sum of digits: {sum}");
    }
}

