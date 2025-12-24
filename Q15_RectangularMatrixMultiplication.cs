using System;

namespace LabPractical.Unit1;

public static class Q15_RectangularMatrixMultiplication
{
    public static void Main()
    {
        var first = ReadMatrix("first");
        if (first == null)
        {
            return;
        }

        var second = ReadMatrix("second");
        if (second == null)
        {
            return;
        }

        if (first.GetLength(1) != second.GetLength(0))
        {
            Console.WriteLine("Invalid dimensions: columns of first must equal rows of second.");
            return;
        }

        var result = Multiply(first, second);
        Console.WriteLine("Product matrix:");
        PrintMatrix(result);
    }

    private static int[,]? ReadMatrix(string name)
    {
        Console.Write($"Enter rows for {name} matrix: ");
        if (!int.TryParse(Console.ReadLine(), out var rows) || rows <= 0)
        {
            Console.WriteLine("Invalid row count.");
            return null;
        }

        Console.Write($"Enter columns for {name} matrix: ");
        if (!int.TryParse(Console.ReadLine(), out var columns) || columns <= 0)
        {
            Console.WriteLine("Invalid column count.");
            return null;
        }

        var matrix = new int[rows, columns];
        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < columns; j++)
            {
                Console.Write($"{name}[{i},{j}]: ");
                if (!int.TryParse(Console.ReadLine(), out matrix[i, j]))
                {
                    Console.WriteLine("Invalid integer.");
                    return null;
                }
            }
        }

        return matrix;
    }

    private static int[,] Multiply(int[,] a, int[,] b)
    {
        var rows = a.GetLength(0);
        var columns = b.GetLength(1);
        var shared = a.GetLength(1);
        var result = new int[rows, columns];

        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < columns; j++)
            {
                for (var k = 0; k < shared; k++)
                {
                    result[i, j] += a[i, k] * b[k, j];
                }
            }
        }

        return result;
    }

    private static void PrintMatrix(int[,] matrix)
    {
        for (var i = 0; i < matrix.GetLength(0); i++)
        {
            for (var j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j],5}");
            }

            Console.WriteLine();
        }
    }
}

