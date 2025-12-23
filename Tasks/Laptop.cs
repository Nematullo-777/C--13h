using System;

namespace Tasks;

public class Laptop: Computer
{
    public double Weight;

    public Laptop(int ram, int storage, string keyboard, double weight)
        : base(ram, storage, keyboard)
    {
        Weight = weight;
    }

    public void WeightCheck()
    {
        Console.WriteLine("Laptop weight: " + Weight + " kg");
    }
}
