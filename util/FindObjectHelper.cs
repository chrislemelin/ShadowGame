using Godot;
using System;

public class FindObjectHelper 
{
    private static readonly String HAND_NAME = "Hand";


	public static Hand getHand(Node node)
	{
		return (Hand)node.GetTree().GetFirstNodeInGroup(HAND_NAME);
	}
}
