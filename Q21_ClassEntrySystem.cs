using System;

namespace LabPractical.Unit1;

public static class Q21_ClassEntrySystem
{
    public static void Main()
    {
        var entryTime = PromptDateTime("Enter your entry time (HH:mm): ");
        var startTime = PromptDateTime("Enter class start time (HH:mm): ");

        Console.Write("Is it raining? (y/n): ");
        var isRainy = string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase);

        var allowedDelay = TimeSpan.FromMinutes(isRainy ? 25 : 15);
        var delay = entryTime - startTime;

        Console.WriteLine($"Allowed delay: {allowedDelay.TotalMinutes} minutes");
        Console.WriteLine($"Your delay: {delay.TotalMinutes} minutes");
        Console.WriteLine(delay <= allowedDelay
            ? "Entry granted."
            : "Entry denied due to excessive delay.");
    }

    private static DateTime PromptDateTime(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (DateTime.TryParse(Console.ReadLine(), out var time))
            {
                return time;
            }

            Console.WriteLine("Invalid time, try again.");
        }
    }
}

