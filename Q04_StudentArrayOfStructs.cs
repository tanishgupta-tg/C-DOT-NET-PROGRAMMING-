using System;

namespace LabPractical.Unit1;

public static class Q04_StudentArrayOfStructs
{
    private struct Student
    {
        public string Id { get; init; }
        public string Name { get; init; }
        public string Course { get; init; }
        public DateTime DateOfBirth { get; init; }

        public override string ToString()
        {
            return $"{Id,-10} {Name,-20} {Course,-15} {DateOfBirth:dd-MMM-yyyy}";
        }
    }

    public static void Main()
    {
        Console.Write("How many students? ");
        if (!int.TryParse(Console.ReadLine(), out var count) || count <= 0)
        {
            Console.WriteLine("Invalid count.");
            return;
        }

        var students = new Student[count];

        for (var i = 0; i < count; i++)
        {
            Console.WriteLine($"\nStudent #{i + 1}");
            students[i] = new Student
            {
                Id = Prompt("Student Id: "),
                Name = Prompt("Student Name: "),
                Course = Prompt("Course Name: "),
                DateOfBirth = PromptDate("Date of Birth (yyyy-MM-dd): ")
            };
        }

        Console.WriteLine("\nEntered Students:");
        Console.WriteLine("ID         Name                 Course          DOB");
        Console.WriteLine(new string('-', 60));
        foreach (var student in students)
        {
            Console.WriteLine(student);
        }
    }

    private static string Prompt(string label)
    {
        Console.Write(label);
        return Console.ReadLine() ?? string.Empty;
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

