using Godot;
using System;
[GlobalClass, Tool]
public partial class EffectResource : Resource
{
    [Export] protected int intValue;
    [Export(PropertyHint.MultilineText)] private string description;


    public void doEffect()
    {
        doEffect(Optional.None<CardResource>(), Optional.None<DiceObject>());
    }

    public void doEffect(CardResource cardResource)
    {
        doEffect(Optional.Some(cardResource), Optional.None<DiceObject>());
    }

    public void doEffect(DiceObject diceObject)
    {
        doEffect(Optional.None<CardResource>(), Optional.Some(diceObject));
    }

    public void doEffect(Optional<CardResource> card, Optional<DiceObject> diceObject)
    {
        doEffectGeneric();
        if (card.HasValue)
        {
            doEffectOnCard(card.GetValue());
        }
        if (diceObject.HasValue && card.HasValue)
        {
            doEffectAbility(diceObject.GetValue(), card.GetValue());
        }
    }

    protected virtual void doEffectAbility(DiceObject diceObject, CardResource cardResource)
    {

    }

    protected virtual void doEffectOnCard(CardResource cardResource)
    {

    }

    protected virtual void doEffectGeneric()
    {

    }

    public string getDescription()
    {
        return description.Replace("@intValue", intValue.ToString());
    }

}
