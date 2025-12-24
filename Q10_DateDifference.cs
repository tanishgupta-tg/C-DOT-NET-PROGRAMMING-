using System;

namespace LabPractical.Unit1;

public static class Q10_DateDifference
{
    public static void Main()
    {
        var start = PromptDate("Enter first date (yyyy-MM-dd): ");
        var end = PromptDate("Enter second date (yyyy-MM-dd): ");

        var difference = end - start;

        Console.WriteLine($"Difference: {Math.Abs(difference.TotalDays)} days");
        Console.WriteLine($"Total Hours: {Math.Abs(difference.TotalHours)}");
        Console.WriteLine($"Total Minutes: {Math.Abs(difference.TotalMinutes)}");
    }

    private static DateTime PromptDate(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (DateTime.TryParse(Console.ReadLine(), out var date))
            {
                return date;
            }

            Console.WriteLine("Invalid date, try again.");
        }
    }
}

