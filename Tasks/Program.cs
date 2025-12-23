
using Tasks;

class Program
{
    static void Main(string[] args)
    {
        Laptop laptop = new Laptop(8, 512, "QWERTY", 2.3);
        laptop.AddRam(8);
        laptop.AddStorage(256);
        laptop.WeightCheck();

        Console.WriteLine();

        Smartphone phone = new Smartphone(6, 128, "Touch", 0);
        phone.TakeSelfie();
        phone.TakeSelfie();

        Console.WriteLine();
        Console.WriteLine("Phone RAM: " + phone.Ram);
        Console.WriteLine("Phone Storage: " + phone.Storage);
    }
}