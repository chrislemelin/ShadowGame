using Godot;
using System;
[GlobalClass, Tool]
public partial class ShieldSelfEffectResource : EffectResource
{

    protected override void doEffectOnCard(CardResource cardResource)
    {
        GD.Print("shielding self");
        cardResource.setIsShielded(true);
    }

}
