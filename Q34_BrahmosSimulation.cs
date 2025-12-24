using System;
using System.Threading.Tasks;

namespace LabPractical.Unit2;

public class Brahmos
{
    private (double lat, double lon) _coordinate;

    public void GetCoordinate(double latitude, double longitude)
    {
        _coordinate = (latitude, longitude);
        Console.WriteLine($"Target coordinates locked at ({latitude}, {longitude}).");
    }

    public void Launch(bool hitTarget)
    {
        Console.WriteLine("Missile launched...");
        if (hitTarget)
        {
            Console.WriteLine("Target hit. Scheduling destruction after 15 seconds.");
            _ = ScheduleDestructionAsync(TimeSpan.FromSeconds(15));
        }
        else
        {
            Console.WriteLine("Target missed. Initiating immediate destruction.");
            TriggerDestruction();
        }
    }

    private async Task ScheduleDestructionAsync(TimeSpan delay)
    {
        await Task.Delay(delay);
        TriggerDestruction();
    }

    private void TriggerDestruction()
    {
        Console.WriteLine("Self destruction sequence started.");
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    ~Brahmos()
    {
        Console.WriteLine("Brahmos object destructed and resources released.");
    }
}

public static class Q34_BrahmosSimulation
{
    public static void Main()
    {
        var brahmos = new Brahmos();
        brahmos.GetCoordinate(19.076, 72.8777);

        Console.Write("Did the missile hit the target? (y/n): ");
        var hitTarget = string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase);
        brahmos.Launch(hitTarget);

        Console.WriteLine("Press Enter to exit after destruction.");
        Console.ReadLine();
    }
}

