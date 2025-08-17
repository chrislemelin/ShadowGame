using Godot;
using System;

public partial class Random
{
    static RandomNumberGenerator randomNumberGenerator = new RandomNumberGenerator();

    public static RandomNumberGenerator GetRandomNumberGenerator()
    {
        return randomNumberGenerator;
    }
}
