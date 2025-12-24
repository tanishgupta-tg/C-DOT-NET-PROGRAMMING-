using System;

namespace LabPractical.Unit1;

public static class Q06_EvenOddChecker
{
    public static void Main()
    {
        Console.Write("Enter an integer: ");
        if (!int.TryParse(Console.ReadLine(), out var number))
        {
            Console.WriteLine("Invalid integer.");
            return;
        }

        Console.WriteLine(number % 2 == 0 ? "Even" : "Odd");
    }
}

