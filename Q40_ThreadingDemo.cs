using System;
using System.Threading;

namespace LabPractical.OtherUnit;

public static class Q40_ThreadingDemo
{
    public static void Main()
    {
        var thread1 = new Thread(DoWork) { Name = "Worker-1" };
        var thread2 = new Thread(DoWork) { Name = "Worker-2" };

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Console.WriteLine("All threads completed.");
    }

    private static void DoWork()
    {
        for (var i = 0; i < 5; i++)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name} iteration {i + 1}");
            Thread.Sleep(300);
        }
    }
}

