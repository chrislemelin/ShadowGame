using Godot;
using System;

public partial class CardDiceCost : Node
{
    [Export]
    public RichTextLabel costLabel;
    [Export]
    DraggableDiceArea draggableDiceArea;

    [Signal]
    public delegate void costPayedEventEventHandler();

    public void load(DiceCostResource diceCostResource)
    {
        costLabel.Text = TextHelper.centered(diceCostResource.getDiceCostString());
        draggableDiceArea.load(diceCostResource);
        draggableDiceArea.activate();
        draggableDiceArea.DiceDroppedInArea += (dice) => costPayed();
    }

    public void costPayed()
    {
        draggableDiceArea.setActivate(false);
        EmitSignal(SignalName.costPayedEvent);
    }
}
