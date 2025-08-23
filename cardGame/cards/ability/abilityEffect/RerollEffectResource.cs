using Godot;
using System;
[GlobalClass, Tool]
public partial class RerollEffectResource : EffectResource
{

    protected override void doEffectAbility(DiceObject diceObject, CardResource cardResource)
    {
        DiceHolder.instance.addDice(diceObject.getDiceResource());
    }

}
