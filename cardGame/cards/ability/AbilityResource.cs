using Godot;
using System;

[GlobalClass, Tool]
public partial class AbilityResource : Resource
{

    [Export]
    public DiceCostResource diceCostResource { get; private set; }
    [Export]
    private EffectResource effectResource;
    [Export]
    public bool isRepeatable = false;

    private CardResource cardResource;

    public void init(CardResource cardResource)
    {
        this.cardResource = cardResource;
    }

    public void doEffect(DiceObject diceObject)
    {
        effectResource.doEffect(Optional.Some(cardResource) ,Optional.Some(diceObject));
    }
    public DiceCostResource getDiceCostResource()
    {
        return diceCostResource;
    }

    public string getEffectDescription()
    {
        return effectResource.getDescription() + (isRepeatable? ". Repeatable" : "");
    }

    public string getDiceCostString()
    {
        return diceCostResource.getDiceCostString();
    }

}
