using Godot;
using System;
[GlobalClass, Tool]
public partial class EffectResource : Resource
{
    [Export] protected int intValue;
    [Export(PropertyHint.MultilineText)] private string description;
    public virtual void doEffect()
    {

    }

    public string getDescription()
    {
        return description.Replace("@intValue", intValue.ToString());
    }

}
