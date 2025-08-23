using Godot;
using System;

[GlobalClass, Tool]
public partial class DiceResource : Resource
{
    [Export] private int rangeMin = 1;
    [Export] private int rangeMax = 4;
    [Export] public Texture2D image;
    [Export] public Color imageColor;

    
    [Signal]
    public delegate void DiceRolledEventHandler();

    private int value = 0;

    public int getValue()
    {
        return value;
    }

    public int roll()
    {
        value = Random.GetRandomNumberGenerator().RandiRange(rangeMin, rangeMax);
        EmitSignal(SignalName.DiceRolled);
        return value;
    }

}
