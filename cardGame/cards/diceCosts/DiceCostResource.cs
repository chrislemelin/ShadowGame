using Godot;
using System;

[GlobalClass, Tool]
public partial class DiceCostResource : Resource
{
    [Export]
    bool acceptAnyDice = false;
    [Export]
    OptionalIntResource minAcceptDice = new OptionalIntResource();
    [Export]
    OptionalIntResource maxAcceptDice = new OptionalIntResource();
    [Export]
    OptionalIntResource singleValueAcceptDice = new OptionalIntResource();
    [Export]
    bool singleValueFloor = false;
    [Export]
    bool singleValueCeil = false;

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
                return "-" + returnString;
            }
            if (singleValueCeil)
            {
                return "+" + returnString;
            }
            return returnString;
        }
        // this thing is misconfigured :(
        return ":(";
    }

    public bool acceptsDice(DiceResource diceResource)
    {
        if (acceptAnyDice)
        {
            return true;
        }
        if (minAcceptDice.HasValue && maxAcceptDice.HasValue)
        {
            int min = minAcceptDice.GetValue();
            int max = maxAcceptDice.GetValue();
            return diceResource.getValue() >= min &&
                diceResource.getValue() <= max;
        }
        if (singleValueAcceptDice.HasValue)
        {
            int singleValue = singleValueAcceptDice.GetValue();
            if (singleValueFloor)
            {
                return diceResource.getValue() <= singleValue;
            }
            if (singleValueCeil)
            {
                return diceResource.getValue() >= singleValue; ;
            }
            return diceResource.getValue() == singleValue;
        }
        GD.PrintErr("misconfigured dice cost");
        return false;
    }
}
