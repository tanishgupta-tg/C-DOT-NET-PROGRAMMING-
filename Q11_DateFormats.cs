using System;
using System.Globalization;

namespace LabPractical.Unit1;

public static class Q11_DateFormats
{
    public static void Main()
    {
        Console.Write("Enter a date (yyyy-MM-dd HH:mm): ");
        if (!DateTime.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var date))
        {
            Console.WriteLine("Invalid date.");
            return;
        }

        Console.WriteLine($"Short date: {date:d}");
        Console.WriteLine($"Long date: {date:D}");
        Console.WriteLine($"Full date/time: {date:F}");
        Console.WriteLine($"Sortable: {date:s}");
        Console.WriteLine($"RFC1123: {date:R}");
        Console.WriteLine($"Custom: {date:dddd, dd MMMM yyyy HH:mm:ss}");
    }
}

