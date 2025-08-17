using Godot;
using System;
[GlobalClass, Tool]
public partial class DamageEffectResource : EffectResource
{

    public override void doEffect()
    {
        GD.Print("did + " + intValue + " damage");
    }

}
