using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

public partial class DiceHolder : Node
{
    public static DiceHolder instance;
    [Export] private PackedScene diceObjectScene;
    [Export] private Node2D diceLocationsParent;
    private Array<Node> diceLocations = new Array<Node>();
    private Array<DiceObject> diceObjects = new Array<DiceObject>();

    [Export]
    DiceResource testDice;


    [Export] private Array<DiceResource> dice = new Array<DiceResource>();
    [Export] int diceLimit = 3;

    public override void _Ready()
    {
        base._Ready();
        instance = this;
        diceLocations = diceLocationsParent.GetChildren();

        foreach (DiceResource diceResource in dice)
        {
            addDice(diceResource);
        }
    }

    public void addDice()
    {
        addDice(testDice);
    }

    public void reRollAllDice()
    {
        foreach (DiceObject currentDiceObject in diceObjects)
        {
            currentDiceObject.roll();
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
        diceObject.clicked += (inputEvent) => diceClicked(inputEvent, diceObject);
        nextDiceLocation.AddChild(diceObject);
        diceObject.setDice(dice);
        diceObjects.Add(diceObject);
    }

    private void diceClicked(InputEvent inputEvent, DiceObject diceObject)
    {
        if (inputEvent.IsActionPressed("right click"))
        {
            if (diceObject.isLocked)
            {
                unlockDice(diceObject);
            }
            else
            {
                lockDice(diceObject);
            }
            
        }
    }

    private void lockDice(DiceObject diceObject) {
        foreach (DiceObject currentDiceObject in diceObjects)
        {
            currentDiceObject.lockDice(currentDiceObject == diceObject);
        }
    }

    private void unlockDice(DiceObject diceObject)
    {
        diceObject.lockDice(false);
    }

    public void removeDice(DiceObject diceObject)
    {
        diceObjects.Remove(diceObject);
        diceObject.GetParent().RemoveChild(diceObject);
        diceObject.QueueFree();
    }
    
    public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("1"))
		{
            addDice(testDice);
		}
    }
    
}
