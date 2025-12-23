using System;

namespace Tasks2;

public class Car : Transport
{
    public string FuelType;

    public Car(string name, int maxSpeed, int capacity, string fuelType)
        : base(name, maxSpeed, capacity)
    {
        FuelType = fuelType;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Fuel type: {FuelType}");
    }
}
