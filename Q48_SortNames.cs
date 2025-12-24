using System;
using System.Collections.Generic;

namespace LabPractical.OtherUnit;

public static class Q48_SortNames
{
    public static void Main()
    {
        var names = new List<string>();
        Console.WriteLine("Enter names (blank line to finish):");
        while (true)
        {
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }

            names.Add(input);
        }

        names.Sort(StringComparer.OrdinalIgnoreCase);
        Console.WriteLine("\nSorted names:");
        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
    }
}

