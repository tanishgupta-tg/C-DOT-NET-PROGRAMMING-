using System;

namespace LabPractical.Unit1;

public static class Q09_BoxingUnboxing
{
    public static void Main()
    {
        int valueTypeNumber = 42;
        object boxed = valueTypeNumber; // boxing

        Console.WriteLine($"Boxed value stored as object: {boxed}");

        if (boxed is int unboxed)
        {
            Console.WriteLine($"Unboxed back to int: {unboxed}");
        }

        try
        {
            double wrongUnbox = (double)boxed;
            Console.WriteLine(wrongUnbox);
        }
        catch (InvalidCastException ex)
        {
            Console.WriteLine($"Invalid unboxing attempt: {ex.Message}");
        }
    }
}

