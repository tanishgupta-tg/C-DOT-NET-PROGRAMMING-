using System;
using System.IO;

namespace LabPractical.OtherUnit;

public static class Q51_FileHandling
{
    public static void Main()
    {
        const string fileName = "sample.txt";
        Console.Write("Enter text to save: ");
        var text = Console.ReadLine() ?? string.Empty;

        File.WriteAllText(fileName, text);
        Console.WriteLine($"Text written to {fileName}.");

        var content = File.ReadAllText(fileName);
        Console.WriteLine("File content:");
        Console.WriteLine(content);
    }
}

