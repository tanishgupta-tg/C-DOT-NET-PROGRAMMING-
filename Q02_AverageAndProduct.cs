using System;
using System.Linq;

namespace LabPractical.Unit1;

public static class Q02_AverageAndProduct
{
    public static void Main()
    {
        const int count = 4;
        var numbers = new double[count];

        for (var i = 0; i < count; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            if (!double.TryParse(Console.ReadLine(), out numbers[i]))
            {
                Console.WriteLine("Invalid input.");
                return;
            }
        }

        var average = numbers.Average();
        var product = numbers.Aggregate(1.0, (acc, value) => acc * value);

        Console.WriteLine($"Average: {average}");
        Console.WriteLine($"Product: {product}");
    }
}

