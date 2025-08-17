using Godot;
using System;

[GlobalClass, Tool]
public partial class DiceR : Resource
{
    [Export] private int rangeMin = 1;
    [Export] private int rangeMax = 4;
    [Export] private Image image;

    private int value = 0;

    public int getValue()
    {
        return value;
    }

    public int roll()
    {
        int value = Random.GetRandomNumberGenerator().RandiRange(1, 4);
        return value;
    }

}
