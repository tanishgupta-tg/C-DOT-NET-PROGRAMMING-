using System;

namespace LabPractical.Unit1;

public static class Q01_MultiplicationTable
{
    public static void Main()
    {
        Console.Write("Enter a number: ");
        if (!int.TryParse(Console.ReadLine(), out var number))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        Console.WriteLine($"Multiplication table of {number}:");
        for (var i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{number} x {i,2} = {number * i}");
        }
    }
}

