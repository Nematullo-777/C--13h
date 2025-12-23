using System;

namespace Tasks2;

public class Transport
{
    public string Name;
    public int MaxSpeed;
    public int Capacity;

    public Transport(string name, int maxSpeed, int capacity)
    {
        Name = name;
        MaxSpeed = maxSpeed;
        Capacity = capacity;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"Transport: {Name}");
        Console.WriteLine($"Max speed: {MaxSpeed} km/h");
        Console.WriteLine($"Capacity: {Capacity}");
    }
}
