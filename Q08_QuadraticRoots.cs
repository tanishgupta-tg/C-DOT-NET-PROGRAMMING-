using System;
using System.Numerics;

namespace LabPractical.Unit1;

public static class Q08_QuadraticRoots
{
    public static void Main()
    {
        Console.Write("Enter coefficient a: ");
        var isAValid = double.TryParse(Console.ReadLine(), out var a);

        Console.Write("Enter coefficient b: ");
        var isBValid = double.TryParse(Console.ReadLine(), out var b);

        Console.Write("Enter coefficient c: ");
        var isCValid = double.TryParse(Console.ReadLine(), out var c);

        if (!isAValid || !isBValid || !isCValid || Math.Abs(a) < double.Epsilon)
        {
            Console.WriteLine("Invalid coefficients (a must be non-zero).");
            return;
        }

        var discriminant = b * b - 4 * a * c;
        if (discriminant >= 0)
        {
            var sqrtDisc = Math.Sqrt(discriminant);
            var root1 = (-b + sqrtDisc) / (2 * a);
            var root2 = (-b - sqrtDisc) / (2 * a);
            Console.WriteLine($"Roots: {root1} and {root2}");
        }
        else
        {
            var sqrtDisc = Complex.Sqrt(new Complex(discriminant, 0));
            var root1 = (-b + sqrtDisc) / (2 * a);
            var root2 = (-b - sqrtDisc) / (2 * a);
            Console.WriteLine($"Complex roots: {root1} and {root2}");
        }
    }
}

