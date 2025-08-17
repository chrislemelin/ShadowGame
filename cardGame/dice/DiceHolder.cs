using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

public partial class DiceHolder : Node
{
    [Export] private PackedScene diceObjectScene;
    [Export] private Node2D diceLocationsParent;
    private Array<Node> diceLocations = new Array<Node>();
    private Array<DiceObject> diceObjects = new Array<DiceObject>();


    [Export] private Array<DiceResource> dice = new Array<DiceResource>();
    [Export] int diceLimit = 3;

    public override void _Ready()
    {
        base._Ready();
        diceLocations = diceLocationsParent.GetChildren();

        foreach(DiceResource diceResource in dice) {
            addDice(diceResource);
        }
    }

    public void addDice(DiceResource dice)
    {
        Node nextDiceLocation = null;
        foreach (Node diceLocation in diceLocations)
        {
            if (diceLocation.GetChildCount() == 0)
            {
                nextDiceLocation = diceLocation;
                break;
            }
        }

        // cannot find a spot for the next dice
        if (nextDiceLocation == null)
        {
            return;
        }

        DiceObject diceObject = (DiceObject)diceObjectScene.Instantiate();
        nextDiceLocation.AddChild(diceObject);
        diceObject.setDice(dice);
        diceObjects.Add(diceObject);
    }

    public void removeDice(DiceObject diceObject)
    {
        diceObjects.Remove(diceObject);
        diceObject.QueueFree();
    }
    
}
