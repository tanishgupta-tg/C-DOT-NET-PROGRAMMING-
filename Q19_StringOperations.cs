using System;

namespace LabPractical.Unit1;

public static class Q19_StringOperations
{
    public static void Main()
    {
        Console.Write("Enter first string: ");
        var first = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter second string: ");
        var second = Console.ReadLine() ?? string.Empty;

        var concatenated = string.Concat(first, second);
        Console.WriteLine($"Concatenated: {concatenated}");

        Console.Write("Enter substring to find: ");
        var sub = Console.ReadLine() ?? string.Empty;
        var index = concatenated.IndexOf(sub, StringComparison.OrdinalIgnoreCase);
        Console.WriteLine(index >= 0 ? $"Substring found at position {index}" : "Substring not found");

        Console.Write("Enter substring to replace: ");
        var replaceTarget = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter replacement text: ");
        var replacement = Console.ReadLine() ?? string.Empty;

        var replaced = ReplaceIgnoreCase(concatenated, replaceTarget, replacement);
        Console.WriteLine($"After replace: {replaced}");
    }

    private static string ReplaceIgnoreCase(string source, string target, string replacement)
    {
        if (string.IsNullOrEmpty(target))
        {
            return source;
        }

        var comparison = StringComparison.OrdinalIgnoreCase;
        var result = source;
        var index = result.IndexOf(target, comparison);
        while (index >= 0)
        {
            result = result.Remove(index, target.Length).Insert(index, replacement);
            var nextIndex = index + replacement.Length;
            if (nextIndex >= result.Length)
            {
                break;
            }

            index = result.IndexOf(target, nextIndex, comparison);
        }

        return result;
    }
}

