using System;

namespace LabPractical.OtherUnit;

public static class Q47_FactorialRecursion
{
    public static void Main()
    {
        Console.Write("Enter a non-negative integer: ");
        if (!int.TryParse(Console.ReadLine(), out var number) || number < 0)
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        Console.WriteLine($"Factorial of {number} = {Factorial(number)}");
    }

    private static long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
}

