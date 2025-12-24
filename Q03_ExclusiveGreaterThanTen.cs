using System;

namespace LabPractical.Unit1;

public static class Q03_ExclusiveGreaterThanTen
{
    public static void Main()
    {
        Console.Write("Enter var1: ");
        var isVar1Valid = int.TryParse(Console.ReadLine(), out var var1);

        Console.Write("Enter var2: ");
        var isVar2Valid = int.TryParse(Console.ReadLine(), out var var2);

        if (!isVar1Valid || !isVar2Valid)
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        var result = (var1 > 10) ^ (var2 > 10);
        Console.WriteLine($"Exactly one value greater than 10? {result}");
    }
}

