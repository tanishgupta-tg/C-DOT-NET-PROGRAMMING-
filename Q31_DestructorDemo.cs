using System;

namespace LabPractical.Unit2;

public class ResourceHolder
{
    private static int _instances;
    private readonly int _id;

    public ResourceHolder()
    {
        _id = ++_instances;
        Console.WriteLine($"ResourceHolder {_id} created.");
    }

    ~ResourceHolder()
    {
        Console.WriteLine($"ResourceHolder {_id} finalized.");
    }
}

public static class Q31_DestructorDemo
{
    public static void Main()
    {
        CreateObjects();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Console.WriteLine("Garbage collection forced.");
    }

    private static void CreateObjects()
    {
        for (var i = 0; i < 3; i++)
        {
            _ = new ResourceHolder();
        }
    }
}

