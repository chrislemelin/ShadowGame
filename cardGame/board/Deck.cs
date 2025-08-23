using Godot;
using Godot.Collections;
using System;

public partial class Deck : Node
{
    [Export]
    RichTextLabel cardCountLabel;
    [Export]
    Array<CardResource> cards = new Array<CardResource>();

    public override void _Ready()
    {
        base._Ready();
        cards.Shuffle();
        updateLabels();
    }

    private void updateLabels()
    {
        cardCountLabel.Text = TextHelper.centered(cards.Count.ToString());
    }
    public void drawCard(int value)
    {
        for (int a = 0; a < value; a++) {
            drawCard();
        }
    }

    public void drawCard()
    {
        if (cards.Count > 0)
        {
            Hand.instance.addCard(cards[0]);
            cards.RemoveAt(0);
            updateLabels();
        }
    }

}
