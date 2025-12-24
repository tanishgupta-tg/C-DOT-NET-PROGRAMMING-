using System;

namespace LabPractical.OtherUnit;

public static class Q43_DivideByZero
{
    public static void Main()
    {
        try
        {
            Console.Write("Enter numerator: ");
            var numerator = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter denominator: ");
            var denominator = double.Parse(Console.ReadLine() ?? "0");

            if (Math.Abs(denominator) < double.Epsilon)
            {
                throw new DivideByZeroException();
            }

            var result = numerator / denominator;
            Console.WriteLine($"Result = {result}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid numeric input.");
        }
    }
}

