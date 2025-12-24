using System;

namespace LabPractical.Unit2;

public class Car
{
    public string Make { get; }
    public string Model { get; }
    public double FuelTankSize { get; }
    public double CurrentFuel { get; private set; }

    protected Car(string make, string model, double fuelTankSize, double currentFuel)
    {
        Make = make;
        Model = model;
        FuelTankSize = fuelTankSize;
        CurrentFuel = Math.Min(currentFuel, fuelTankSize);
    }

    public void Refuel(double liters)
    {
        CurrentFuel = Math.Min(FuelTankSize, CurrentFuel + liters);
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"{Make} {Model} - Tank: {FuelTankSize} L, Fuel: {CurrentFuel} L");
    }
}

public class Swift : Car
{
    public double AverageKmPerLiter { get; }
    public double AverageSpeedKmph { get; }

    public Swift(double fuelTankSize, double currentFuel, double average, double speed)
        : base("Maruti", "Swift", fuelTankSize, currentFuel)
    {
        AverageKmPerLiter = average;
        AverageSpeedKmph = speed;
    }

    public double RemainingRange() => CurrentFuel * AverageKmPerLiter;
    public double TimeToEmptyHours() => CurrentFuel <= 0 ? 0 : RemainingRange() / AverageSpeedKmph;

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Average: {AverageKmPerLiter} km/l, Speed: {AverageSpeedKmph} km/h");
        Console.WriteLine($"Remaining fuel: {CurrentFuel} L, Estimated range: {RemainingRange():F2} km");
    }
}

public static class Q35_CarAndSwift
{
    public static void Main()
    {
        var swift = new Swift(37, 15, 20, 60);
        swift.DisplayInfo();
        Console.WriteLine($"Estimated time until empty: {swift.TimeToEmptyHours():F2} hours");
    }
}

