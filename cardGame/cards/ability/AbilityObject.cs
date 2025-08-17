using Godot;
using System;

public partial class AbilityObject : Node
{
    [Export] RichTextLabel diceCostLabel;
    [Export] RichTextLabel abilityText;
    [Export] Control draggableAreaVisual;

    public bool isCardPlayed = false;

    public void cardPlayed()
    {
        isCardPlayed = true;
    }

    public void load(AbilityResource abilityResource)
    {
        diceCostLabel.Text = abilityResource.getDiceCostString();
        abilityText.Text = abilityResource.getEffectDescription();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (isCardPlayed)
        {
            draggableAreaVisual.Visible = DraggingUtil.Instance.isDragging;
        }
        else
        {
            draggableAreaVisual.Visible = false;
        }
    }


}
