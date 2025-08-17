using Godot;
using System;

[GlobalClass, Tool]
public partial class AbilityResource : Resource
{
    [Export]
    bool acceptAnyDice = false;
    [Export]
    OptionalIntResource minAcceptDice;
    [Export]
    OptionalIntResource maxAcceptDice;
    [Export]
    OptionalIntResource singleValueAcceptDice;
    [Export]
    bool singleValueFloor = false;
    [Export]
    bool singleValueCeil = false;

    [Export]
    private EffectResource effectResource;

    public string getEffectDescription()
    {
        return effectResource.getDescription();
    }

    public string getDiceCostString()
    {
        if (acceptAnyDice)
        {
            return "-";
        }
        if (minAcceptDice.HasValue && maxAcceptDice.HasValue)
        { 
            return minAcceptDice.GetValue().ToString() + "-" + maxAcceptDice.GetValue().ToString();
        }
        if (singleValueAcceptDice.HasValue)
        {
            int singleValue = singleValueAcceptDice.GetValue();
            string returnString = singleValue.ToString();
            if (singleValueFloor)
            {
                return "<=" + returnString;
            }
            if (singleValueCeil)
            {
                return ">=" + returnString;
            }
            return returnString;
        }
        // this thing is misconfigured :(
        return ":(";
    }

}
