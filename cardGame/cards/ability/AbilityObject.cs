using Godot;
using System;

public partial class AbilityObject : Node
{
    [Export] RichTextLabel diceCostLabel;
    [Export] RichTextLabel abilityText;
    [Export] DraggableDiceArea draggableDiceArea;
    private AbilityResource abilityResource;
    [Signal]
    public delegate void abilityActivatedEventHandler();
    public bool isCardPlayed = false;

    public override void _Ready()
    {
        base._Ready();
        draggableDiceArea.DiceDroppedInArea += executeEffect;
    }

    public void executeEffect(DiceObject diceObject)
    {
        EmitSignal(SignalName.abilityActivated);
        abilityResource.doEffect(diceObject);
        if (!abilityResource.isRepeatable)
        {
            draggableDiceArea.setActivate(false);
        }
    }


    public void cardPlayed()
    {
        isCardPlayed = true;
        draggableDiceArea.activate();
    }

    public void activate()
    {
        draggableDiceArea.activate();
    }

    public void load(AbilityResource abilityResource)
    {
        this.abilityResource = abilityResource;
        diceCostLabel.Text = TextHelper.centered(abilityResource.getDiceCostString());
        abilityText.Text = abilityResource.getEffectDescription();
        draggableDiceArea.load(abilityResource.getDiceCostResource());
    }


}
