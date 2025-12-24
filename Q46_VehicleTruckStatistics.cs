using System;
using System.Collections.Generic;

namespace LabPractical.OtherUnit;

public class Vehicle
{
    public string Make { get; }
    public string Model { get; }
    public int Year { get; }
    public static int TotalVehicles { get; private set; }
    public static int TotalTrucks { get; protected set; }

    public Vehicle(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
        TotalVehicles++;
    }

    ~Vehicle()
    {
        TotalVehicles--;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"{Year} {Make} {Model}");
    }

    public static void ShowVehicleStatistics() =>
        Console.WriteLine($"Vehicles: {TotalVehicles}, Trucks: {TotalTrucks}");
}

public class Truck : Vehicle
{
    public double PayloadCapacity { get; }

    public Truck(string make, string model, int year, double payload)
        : base(make, model, year)
    {
        PayloadCapacity = payload;
        TotalTrucks++;
    }

    ~Truck()
    {
        TotalTrucks--;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Payload Capacity: {PayloadCapacity} tons");
    }
}

public static class Q46_VehicleTruckStatistics
{
    public static void Main()
    {
        var vehicles = new List<Vehicle>
        {
            new Vehicle("Toyota", "Corolla", 2020),
            new Truck("Volvo", "FH16", 2019, 30),
            new Vehicle("Honda", "Civic", 2018),
            new Truck("Tata", "Prima", 2021, 20)
        };

        foreach (var vehicle in vehicles)
        {
            vehicle.DisplayInfo();
        }

        Vehicle.ShowVehicleStatistics();
    }
}

