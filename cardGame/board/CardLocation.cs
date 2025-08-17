using Godot;
using System;

public partial class CardLocation : Node
{
    [Export] Node2D cardHolder;
    [Export]private Control control;


    private Optional<CardUI> cardUI = Optional.None<CardUI>();

    public override void _Ready()
    {
    control.GuiInput += (@event) =>
		{
            if (@event is InputEventMouseButton mb)
            {
                if (mb.ButtonIndex == MouseButton.Left && mb.Pressed)
                {
				    Optional<CardUI> selectedCard = FindObjectHelper.getHand(this).getSelectedCard();
                    if (selectedCard.HasValue && canAddCard()) {
                        CardUI card = selectedCard.GetValue();
                        card.cardPlayed();
                        addCard(selectedCard.GetValue());
                        FindObjectHelper.getHand(this).removeCard(selectedCard.GetValue());
                    }
                }
            }
		};
    }

    public bool canAddCard() {
        return !cardUI.HasValue;
    }

    public void addCard(CardUI cardToAdd) {
        if(canAddCard()) {
            cardUI = Optional.Some(cardToAdd);
        }
        cardToAdd.GetParent().RemoveChild(cardToAdd);
        cardHolder.AddChild(cardToAdd);
        cardToAdd.Position = new Vector2(0,0);
    }


}
