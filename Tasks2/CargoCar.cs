using System;

namespace Tasks2;

public class CargoCar : Car
{
    public int LoadCapacity;

    public CargoCar(string name, int maxSpeed, int capacity, string fuelType, int loadCapacity)
        : base(name, maxSpeed, capacity, fuelType)
    {
        LoadCapacity = loadCapacity;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Load capacity: {LoadCapacity} kg");
    }
}
