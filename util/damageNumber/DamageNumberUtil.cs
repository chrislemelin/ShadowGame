using Godot;
using System;

public partial class DamageNumberUtil : Node2D
{
    public static DamageNumberUtil instance;

    public override void _Ready()
    {
        base._Ready();
        instance = this;
    }


    public void makeDamageNumber(Vector2 position, String number)
    {
        DamageNumber damageNumber = ResourceLoader.Load<PackedScene>("res://util/damageNumber/DamageNumber.tscn").Instantiate() as DamageNumber;
        AddChild(damageNumber);
        damageNumber.GlobalPosition = position;
        damageNumber.init(number);
    }
}
