using System;

namespace Tasks2;

public class CargoPlane : Airplane
{
    public int CargoWeight;

    public CargoPlane(string name, int maxSpeed, int capacity, int flightRange, int cargoWeight)
        : base(name, maxSpeed, capacity, flightRange)
    {
        CargoWeight = cargoWeight;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Cargo weight: {CargoWeight} kg");
    }
}
