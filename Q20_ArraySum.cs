using System;
using System.Linq;

namespace LabPractical.Unit1;

public static class Q20_ArraySum
{
    public static void Main()
    {
        Console.Write("Enter elements separated by spaces: ");
        var input = Console.ReadLine() ?? string.Empty;
        var parts = input.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

        var numbers = parts.Select(part => int.TryParse(part, out var value)
                ? (success: true, value)
                : (success: false, value: 0))
            .ToArray();

        if (numbers.Any(pair => !pair.success))
        {
            Console.WriteLine("Invalid integer detected.");
            return;
        }

        var sum = numbers.Sum(pair => pair.value);
        Console.WriteLine($"Sum = {sum}");
    }
}

