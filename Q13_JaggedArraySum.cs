using System;
using System.Linq;

namespace LabPractical.Unit1;

public static class Q13_JaggedArraySum
{
    public static void Main()
    {
        const int rows = 3;
        var jagged = new int[rows][];

        for (var i = 0; i < rows; i++)
        {
            Console.Write($"Enter number of elements for row {i + 1}: ");
            if (!int.TryParse(Console.ReadLine(), out var columns) || columns <= 0)
            {
                Console.WriteLine("Invalid size.");
                return;
            }

            jagged[i] = new int[columns];
            for (var j = 0; j < columns; j++)
            {
                Console.Write($"Element[{i}][{j}]: ");
                if (!int.TryParse(Console.ReadLine(), out jagged[i][j]))
                {
                    Console.WriteLine("Invalid integer.");
                    return;
                }
            }
        }

        var sum = jagged.Sum(row => row.Sum());
        Console.WriteLine($"Sum of all elements: {sum}");
    }
}

