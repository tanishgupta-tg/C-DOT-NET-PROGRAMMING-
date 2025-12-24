using System;

namespace LabPractical.Unit1;

public static class Q07_CommandLineArgs
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Command line arguments processing demo");
        if (args.Length == 0)
        {
            Console.WriteLine("No arguments were supplied.");
            return;
        }

        Console.WriteLine("Arguments:");
        for (var i = 0; i < args.Length; i++)
        {
            Console.WriteLine($"#{i + 1}: {args[i]}");
        }
    }
}

