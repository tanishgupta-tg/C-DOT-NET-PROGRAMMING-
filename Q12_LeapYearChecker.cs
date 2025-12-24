using System;

namespace LabPractical.Unit1;

public static class Q12_LeapYearChecker
{
    public static void Main()
    {
        Console.Write("Enter a year: ");
        if (!int.TryParse(Console.ReadLine(), out var year))
        {
            Console.WriteLine("Invalid year.");
            return;
        }

        var isLeap = DateTime.IsLeapYear(year);
        Console.WriteLine(isLeap ? "Leap year" : "Not a leap year");
    }
}

