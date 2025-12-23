using System;
using Microsoft.VisualBasic;

namespace Tasks;

public class Smartphone : Computer
{
    public int NumberOfSelfies;

    public Smartphone(int ram, int storage, string keyboard, int selfies)
        : base(ram, storage, keyboard)
    {
        NumberOfSelfies = selfies;
    }

    public void TakeSelfie()
    {
        NumberOfSelfies++;
        Console.WriteLine("Selfie taken. Total selfies: " + NumberOfSelfies);
    }
}
