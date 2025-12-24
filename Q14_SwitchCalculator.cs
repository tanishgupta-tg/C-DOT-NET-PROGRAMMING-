using System;

namespace LabPractical.Unit1;

public static class Q14_SwitchCalculator
{
    public static void Main()
    {
        Console.Write("Enter first number: ");
        var firstValid = double.TryParse(Console.ReadLine(), out var first);

        Console.Write("Enter operator (+, -, *, /): ");
        var op = Console.ReadLine();

        Console.Write("Enter second number: ");
        var secondValid = double.TryParse(Console.ReadLine(), out var second);

        if (!firstValid || !secondValid || string.IsNullOrWhiteSpace(op))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        double result;
        switch (op.Trim())
        {
            case "+":
                result = first + second;
                break;
            case "-":
                result = first - second;
                break;
            case "*":
                result = first * second;
                break;
            case "/":
                result = Math.Abs(second) < double.Epsilon
                    ? double.NaN
                    : first / second;
                break;
            default:
                Console.WriteLine("Unsupported operator.");
                return;
        }

        if (double.IsNaN(result))
        {
            Console.WriteLine("Division by zero is not allowed.");
        }
        else
        {
            Console.WriteLine($"Result: {result}");
        }
    }
}

