using System;

namespace Tasks2;

public class PassengerCar : Car
{
    public int NumberOfSeats;

    public PassengerCar(string name, int maxSpeed, int capacity, string fuelType, int seats)
        : base(name, maxSpeed, capacity, fuelType)
    {
        NumberOfSeats = seats;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Seats: {NumberOfSeats}");
    }
}
