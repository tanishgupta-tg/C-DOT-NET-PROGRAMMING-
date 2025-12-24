using System;

namespace LabPractical.OtherUnit;

public class InvalidAgeException : Exception
{
    public InvalidAgeException(string message) : base(message)
    {
    }
}

public static class Q49_InvalidAgeExceptionDemo
{
    public static void Main()
    {
        Console.Write("Enter your age: ");
        if (!int.TryParse(Console.ReadLine(), out var age))
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        try
        {
            ValidateAge(age);
            Console.WriteLine("Age accepted.");
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static void ValidateAge(int age)
    {
        if (age < 0 || age > 130)
        {
            throw new InvalidAgeException("Age must be between 0 and 130.");
        }
    }
}

