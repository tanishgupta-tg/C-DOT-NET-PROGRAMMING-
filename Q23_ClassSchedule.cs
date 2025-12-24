using System;

namespace LabPractical.Unit1;

public static class Q23_ClassSchedule
{
    public static void Main()
    {
        var schedule = SetSchedule();
        Console.WriteLine("Weekly Schedule:");
        GetSchedule(schedule);
    }

    private static string[][] SetSchedule()
    {
        return new[]
        {
            new[] { "Monday 09-10 C#", "Monday 10-11 Python" },
            new[] { "Tuesday 09-10 Lab on C#", "Tuesday 10-11 Lab on Python", "Tuesday 11-12 Python" }
        };
    }

    private static void GetSchedule(string[][] schedule)
    {
        for (var i = 0; i < schedule.Length; i++)
        {
            Console.WriteLine($"Day {i + 1}:");
            foreach (var slot in schedule[i])
            {
                Console.WriteLine($" - {slot}");
            }
        }
    }
}

