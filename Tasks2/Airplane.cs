using System;

namespace Tasks2;

public class Airplane : Transport
{
    public int FlightRange;

    public  Airplane(string name, int maxSpeed, int capacity, int flightRange)
        : base(name, maxSpeed, capacity)
    {
        FlightRange = flightRange;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Flight range: {FlightRange} km");
    }
}
