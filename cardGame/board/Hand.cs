using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Hand : Node
{
    public static Hand instance;
    [Export] Node2D cardHolder;
    [Export] PackedScene cardUITemplate;
    [Export] int cardWidth = 100;
    [Export] CardResource cardResource;

    private List<CardUI> cards = new List<CardUI>();
    Optional<CardUI> selectedCard;

    [Signal]
    public delegate void cardPlayedEventHandler(CardUI cardUI);

    public override void _Ready()
    {
        base._Ready();
        instance = this;
    }


    public void addCard(CardResource cardResource)
    {
        CardUI newcard = cardUITemplate.Instantiate() as CardUI;
        newcard.loadCard(cardResource);
        cards.Add(newcard);
        newcard.CardClicked += () => cardClicked(newcard);
        cardHolder.AddChild(newcard);
        repositionCards();
    }

    private void repositionCards() {
        float startingX = cards.Count * cardWidth* -.5f;
        foreach(CardUI card in cards) {
            card.Position = new Vector2(startingX, 0);
            startingX += cardWidth;
        }
    }

    public void removeCard(CardUI cardUI) {
        cards = cards.Where(currentCard => !cardUI.Equals(currentCard)).ToList();
        repositionCards();
        if (selectedCard.Equals(Optional.Some(cardUI))) {
            cardUI.CardClicked -= () => cardClicked(cardUI);
            cardUI.setHighlight(false);
            selectedCard = Optional.None<CardUI>();
        }
    }

    public void playCard(CardUI cardUI, BoardPosition BoardPosition)
    {
        removeCard(cardUI);
        cardUI.cardPlayed(BoardPosition);
        EmitSignal(SignalName.cardPlayed, cardUI);
    }

    public CardUI getFirstCard()
    {
        return cards[0];
    }

    public Optional<CardUI> getSelectedCard() {
        return selectedCard;
    }

    public void cardClicked(CardUI card) {
        if (cards.Contains(card)) {
            cards.ForEach(card => card.setHighlight(false));
            card.setHighlight(true);
            selectedCard = Optional.Some(card);
        }
    }

    public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("space"))
		{
            addCard(cardResource);
		}
        if (@event.IsActionPressed("2"))
		{
            CardUI card = getFirstCard();
            removeCard(card);
            card.QueueFree();
		}
    }

}
