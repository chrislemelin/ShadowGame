using Godot;
using System;
using System.Collections.Generic;

public partial class CardLocations : Node2D
{
    [Export] Node row1Node;
    [Export] Node row2Node;
    [Export] Hand hand;

    private List<CardLocation> row1 = new List<CardLocation>();
    private List<CardLocation> row2 = new List<CardLocation>();

    public override void _Ready()
    {
        foreach(Node cardLocation in row1Node.GetChildren()) {
            if (cardLocation is CardLocation) {
               row1.Add((CardLocation)cardLocation); 
            }
        }
        foreach(Node cardLocation in row2Node.GetChildren()) {
            if (cardLocation is CardLocation) {
               row2.Add((CardLocation)cardLocation); 
            }
        }
    }

    
    public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("1"))
		{
            CardUI firstCard = hand.getFirstCard();
            row1[0].addCard(firstCard);
            hand.removeCard(firstCard);
		}
    }
}
