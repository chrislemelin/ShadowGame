using Godot;
using System;

public partial class DraggableDiceArea : RigidBody2D
{
    [Export] Color diceInsideColor;
    Color normalColor;
    [Export] ColorRect draggableAreaVisual;
    public bool isActive = false;
    [Signal]
    public delegate void DiceDroppedInAreaEventHandler(DiceObject diceObject);
    [Export]
    private DiceCostResource diceCostResource;

    public void load(DiceCostResource diceCostResource)
    {
        this.diceCostResource = diceCostResource;

    }
    public override void _Ready()
    {
        base._Ready();
        normalColor = draggableAreaVisual.Color;
    }

    public void activate()
    {
        isActive = true;
    }

    public void setActivate(bool value)
    {
        isActive = value;
    }

    public bool acceptsDice(DiceObject diceObject)
    {
        return isActive && diceCostResource.acceptsDice(diceObject.getDiceResource());
    }

    public void diceInside(DiceObject diceObject)
    {
        if (acceptsDice(diceObject))
        {
            draggableAreaVisual.Color = diceInsideColor;
        }
    }

    public void diceExited()
    {
        draggableAreaVisual.Color = normalColor;
    }
   
    public bool diceDroppedInArea(DiceObject diceObject)
    {
        if (acceptsDice(diceObject))
        {
            DiceHolder.instance.removeDice(diceObject);
            EmitSignal(SignalName.DiceDroppedInArea, diceObject);
            return true;
        }
        return false;
    }
    
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (isActive)
        {
            draggableAreaVisual.Visible = DraggingUtil.Instance.isDragging;
        }
        else
        {
            draggableAreaVisual.Visible = false;
        }
    }

}
