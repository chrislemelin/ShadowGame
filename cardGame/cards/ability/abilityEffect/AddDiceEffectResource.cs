using Godot;
using System;
[GlobalClass, Tool]
public partial class AddDiceEffectResource : EffectResource
{
    [Export] private int numberOfDice = 1;
    [Export] private DiceResource diceResource;
    protected override void doEffectGeneric()
    {
        for (int a = 0; a < numberOfDice; a++) {
            DiceHolder.instance.addDice(diceResource);
        }
    }
}
