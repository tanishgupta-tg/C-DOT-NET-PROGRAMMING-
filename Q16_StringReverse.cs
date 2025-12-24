using System;
using System.Linq;

namespace LabPractical.Unit1;

public static class Q16_StringReverse
{
    public static void Main()
    {
        Console.Write("Enter a string to reverse: ");
        var input = Console.ReadLine() ?? string.Empty;
        var reversed = new string(input.Reverse().ToArray());
        Console.WriteLine($"Reversed: {reversed}");
    }
}

