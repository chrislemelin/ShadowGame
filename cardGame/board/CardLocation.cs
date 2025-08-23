using Godot;
using System;

public partial class CardLocation : Node
{
    [Export] Node2D cardHolder;
    [Export] private Control control;
    public Optional<CardUI> cardUI { get; private set; } = Optional.None<CardUI>();

    public BoardPosition boardPosition;

    public void init(BoardPosition boardPosition)
    {
        this.boardPosition = boardPosition;
    }

    public override void _Ready()
    {
        control.GuiInput += (@event) =>
            {
                if (@event is InputEventMouseButton mb)
                {
                    if (mb.ButtonIndex == MouseButton.Left && mb.Pressed)
                    {
                        Optional<CardUI> selectedCard = FindObjectHelper.getHand(this).getSelectedCard();
                        if (selectedCard.HasValue && canAddCard())
                        {
                            CardUI card = selectedCard.GetValue();
                            addCard(selectedCard.GetValue());
                            FindObjectHelper.getHand(this).playCard(card, boardPosition);
                        }
                    }
                }
            };
    }


    public bool canAddCard()
    {
        return !cardUI.HasValue;
    }

    public void removeCard()
    {
        if (cardUI.HasValue)
        {
            cardUI.GetValue().Destroy();
        }
        // add some death effects or something
        cardUI = Optional.None<CardUI>();
    }

    public void addCard(CardUI cardToAdd)
    {
        if (canAddCard())
        {
            cardUI = Optional.Some(cardToAdd);
        }

        cardToAdd.Reparent(cardHolder);
        cardToAdd.Position = new Vector2(0, 0);
        cardToAdd.CardDied += removeCard;
    }

}
