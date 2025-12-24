using System;

namespace LabPractical.Unit1;

public static class Q05_NumberTriangle
{
    public static void Main()
    {
        Console.Write("Enter the number to use: ");
        if (!int.TryParse(Console.ReadLine(), out var number))
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        Console.Write("Enter the width of the triangle: ");
        if (!int.TryParse(Console.ReadLine(), out var width) || width <= 0)
        {
            Console.WriteLine("Invalid width.");
            return;
        }

        for (var i = 1; i <= width; i++)
        {
            for (var j = 0; j < i; j++)
            {
                Console.Write($"{number} ");
            }

            Console.WriteLine();
        }
    }
}

