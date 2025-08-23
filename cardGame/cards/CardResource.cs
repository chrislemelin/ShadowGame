using Godot;
using Godot.Collections;
using System;

[GlobalClass, Tool]
public partial class CardResource : Resource
{
    [Export] public string name;
    [Export] public int maxHealth;
    [Export] public int attack;
    [Export] public bool ranged = false;
    [Export] public bool isShielded = false;
    [Export] public Array<AbilityResource> abilities = new Array<AbilityResource>();
    [Export] public Array<EffectResource> cardPlayedEffects = new Array<EffectResource>();
    [Export] public Array<DiceCostResource> playDiceCost { get; private set; } = new Array<DiceCostResource>();
    public int currentHealth;
    public Optional<BoardPosition> BoardPosition = Optional.None<BoardPosition>();

    [Signal]
    public delegate void StateChangedEventHandler();

    public void startUp()
    {
        currentHealth = maxHealth;
    }

    public void setIsShielded(bool value)
    {
        isShielded = value;
        EmitSignal(SignalName.StateChanged);
    }

    public int dealDamage(int value)
    {
        int healthBeforeDamage = currentHealth;
        currentHealth = Math.Max(0, currentHealth - value);
        if (currentHealth == 0)
        {
            return value - healthBeforeDamage;
        }
        EmitSignal(SignalName.StateChanged);
        return 0;
    }

    public void cardPlayed(BoardPosition value)
    {
        BoardPosition = Optional.Some(value);
        foreach (EffectResource effectResource in cardPlayedEffects)
        {
            effectResource.doEffect(this);
        }
    }
}
