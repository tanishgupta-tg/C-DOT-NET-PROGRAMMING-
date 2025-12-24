using System;
using System.Collections.Generic;

namespace LabPractical.Unit2;

public class Course : IComparable<Course>
{
    public string Name { get; }
    public int DurationWeeks { get; }

    public Course(string name, int durationWeeks)
    {
        Name = name;
        DurationWeeks = durationWeeks;
    }

    public int CompareTo(Course? other)
    {
        if (other == null)
        {
            return 1;
        }

        return DurationWeeks.CompareTo(other.DurationWeeks);
    }

    public override string ToString() => $"{Name} ({DurationWeeks} weeks)";
}

public static class Q29_InterfaceImplementation
{
    public static void Main()
    {
        var courses = new List<Course>
        {
            new("C#", 8),
            new("Databases", 6),
            new("Algorithms", 10)
        };

        courses.Sort();
        Console.WriteLine("Courses sorted by duration:");
        foreach (var course in courses)
        {
            Console.WriteLine(course);
        }
    }
}

