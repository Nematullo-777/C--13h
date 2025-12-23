using System;

namespace Tasks;

public class Computer
{
    public int Ram;
    public int Storage;
    public string Keyboard;

    public Computer(int ram, int storage, string keyboard)
    {
        Ram = ram;
        Storage = storage;
        Keyboard = keyboard;
    }

    public void AddRam(int amount)
    {
        Ram += amount;
    }

    public void AddStorage(int amount)
    {
        Storage += amount;
    }
}

