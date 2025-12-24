using System;
using System.Collections.Generic;

namespace LabPractical.Unit2;

public class CourseCatalog
{
    private readonly Dictionary<int, string> _courses = new();

    public string Name { get; set; } = "Default Catalog";

    public string this[int code]
    {
        get => _courses.TryGetValue(code, out var title) ? title : "Unknown";
        set => _courses[code] = value;
    }
}

public static class Q33_PropertiesAndIndexers
{
    public static void Main()
    {
        var catalog = new CourseCatalog { Name = "Computer Science" };
        catalog[101] = "C# Fundamentals";
        catalog[102] = "Data Structures";

        Console.WriteLine($"Catalog: {catalog.Name}");
        Console.WriteLine($"101 -> {catalog[101]}");
        Console.WriteLine($"103 -> {catalog[103]}");
    }
}

