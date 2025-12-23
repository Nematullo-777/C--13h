
using Tasks2;

class Program
{
    static void Main()
    {
        PassengerCar car = new PassengerCar("Sedan", 180, 5, "Petrol", 5);
        car.ShowInfo();

        Console.WriteLine();

        CargoPlane plane = new CargoPlane("Boeing Cargo", 850, 2, 6000, 50000);
        plane.ShowInfo();

        Console.WriteLine();

        Train train = new Train("Express", 120, 300, 10);
        train.ShowInfo();
    }
}