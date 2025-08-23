using Godot;
using System;

[GlobalClass, Tool]
public partial class EnemyAttackResource : Resource
{
    [Export]
    public int numberOfAttacks;
    [Export]
    public int damage;
    [Export]
    public EnemyDamageType type;
    public int currentDamage { get; private set; }

    [Signal]
    public delegate void damageChangedEventHandler();

    public void init()
    {
        currentDamage = damage;
    }

    // public void recieveDamage(int value)
    // {
    //     if (type == EnemyDamageType.Normal)
    //     {
    //         currentDamage = Math.Max(0, currentDamage - value);
    //         EmitSignal(SignalName.damageChanged);
    //     }
    // }
}
