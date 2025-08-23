using Godot;
using System;
[GlobalClass, Tool]
public partial class DamageEffectResource : EffectResource
{

    protected override void doEffectGeneric()
    {
        Enemy.instance.takeDamage(intValue);
    }

}
