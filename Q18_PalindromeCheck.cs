using System;

namespace LabPractical.Unit1;

public static class Q18_PalindromeCheck
{
    public static void Main()
    {
        Console.Write("Enter a number: ");
        var input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        var reversed = Reverse(input);
        Console.WriteLine($"Original: {input}");
        Console.WriteLine($"Reversed: {reversed}");
        Console.WriteLine(input == reversed ? "Palindrome" : "Not a palindrome");
    }

    private static string Reverse(string value)
    {
        var chars = value.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }
}

