using System;

namespace LabPractical.OtherUnit;

public static class Q44_IndexOutOfRange
{
    public static void Main()
    {
        var numbers = new[] { 1, 2, 3 };
        Console.Write("Enter an index between 0 and 2: ");
        if (!int.TryParse(Console.ReadLine(), out var index))
        {
            Console.WriteLine("Invalid index.");
            return;
        }

        try
        {
            Console.WriteLine($"Value at index {index} = {numbers[index]}");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Index out of range!");
        }
    }
}

