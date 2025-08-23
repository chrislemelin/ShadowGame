using Godot;
using System;
using System.Threading.Tasks;

public partial class GameManager : Node
{
    public static GameManager instance;

    [Export]
    Board cardLocations;
    [Export]
    Enemy enemy;
    [Export] Hand hand;
    [Export] DiceHolder diceHolder;
    [Export] Deck deck;


    [Signal] public delegate void TurnOverEventHandler();

    public override void _Ready()
    {
        base._Ready();
        instance = this;
        hand.cardPlayed += (card) => nextTurn();
        deck.drawCard(5);
        enemy.startTurn();
    }

    private async Task nextTurn()
    {
        await cardLocations.endTurn();
        await enemy.endTurn();
        diceHolder.reRollAllDice();
        diceHolder.addDice();
        deck.drawCard();
        enemy.startTurn();
        EmitSignal(SignalName.TurnOver);
    }

}
