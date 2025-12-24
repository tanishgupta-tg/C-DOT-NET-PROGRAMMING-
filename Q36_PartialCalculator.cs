using System;

namespace LabPractical.Unit2;

public sealed partial class Calculator
{
    public double Add(double a, double b) => a + b;
    public double Subtract(double a, double b) => a - b;
}

public sealed partial class Calculator
{
    public double Multiply(double a, double b) => a * b;
    public double Divide(double a, double b)
    {
        if (Math.Abs(b) < double.Epsilon)
        {
            throw new DivideByZeroException();
        }

        return a / b;
    }
}

public static class Q36_PartialCalculator
{
    public static void Main()
    {
        var calculator = new Calculator();
        Console.WriteLine($"Add: {calculator.Add(5, 3)}");
        Console.WriteLine($"Subtract: {calculator.Subtract(5, 3)}");
        Console.WriteLine($"Multiply: {calculator.Multiply(5, 3)}");
        Console.WriteLine($"Divide: {calculator.Divide(10, 2)}");
    }
}

