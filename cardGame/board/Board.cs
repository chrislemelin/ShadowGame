using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class Board : Node2D
{
    public static Board instance;
    [ExportGroup("Internal")]
    [Export] Node row1Node;
    [Export] Node row2Node;
    [Export] Hand hand;

    [ExportGroup("Varaibles")]
    [Export]
    int attackDelayMs = 250;

    private List<CardLocation> row1 = new List<CardLocation>();
    private List<CardLocation> row2 = new List<CardLocation>();
    public Dictionary<BoardPosition, CardLocation> positionToCardLocation = new Dictionary<BoardPosition, CardLocation>();

    public override void _Ready()
    {
        instance = this;
        setUp();
  
    }

    private void setUp()
    {
        int colCount = 0;
        foreach (Node cardLocation in row1Node.GetChildren())
        {
            if (cardLocation is CardLocation)
            {
                CardLocation cardLocationValue = (CardLocation)cardLocation;
                BoardPosition BoardPosition = new BoardPosition(LaneExtensions.fromInt(colCount++), RowEnum.Front);
                row1.Add(cardLocationValue);
                cardLocationValue.init(BoardPosition);
                positionToCardLocation.Add(BoardPosition, cardLocationValue);
            }
        }
        colCount = 0;
        foreach (Node cardLocation in row2Node.GetChildren())
        {
            if (cardLocation is CardLocation)
            {
                CardLocation cardLocationValue = (CardLocation)cardLocation;
                BoardPosition BoardPosition = new BoardPosition(LaneExtensions.fromInt(colCount++), RowEnum.Back);
                row2.Add(cardLocationValue);
                cardLocationValue.init(BoardPosition);
                positionToCardLocation.Add(BoardPosition, cardLocationValue);
            }
        }
    }

    public async Task endTurn()
    {
        await Task.Delay(attackDelayMs);
        foreach (LaneEnum laneEnum in LaneExtensions.getInOrderList())
        {
            bool frontAttacked = false;
            CardLocation frontCardLocation = positionToCardLocation[new BoardPosition(laneEnum, RowEnum.Front)];
            CardLocation backCardLocation = positionToCardLocation[new BoardPosition(laneEnum, RowEnum.Back)];
            if (frontCardLocation.cardUI.HasValue)
            {
                await frontCardLocation.cardUI.GetValue().attack();
                await Task.Delay(attackDelayMs);
                frontAttacked = true;
            }
            if (backCardLocation.cardUI.HasValue)
            {
                if (frontAttacked && !backCardLocation.cardUI.GetValue().cardResource.ranged)
                {
                    continue;
                }
                await backCardLocation.cardUI.GetValue().attack();
                await Task.Delay(attackDelayMs);
            }
        }
    }

    public CardLocation getFrontLocation(LaneEnum lane)
    {
        return row1[lane.toInt()];
    }

    public CardLocation getBackLocation(LaneEnum lane)
    {
        return row2[lane.toInt()];
    }


    public void processEnemyAttack(int attackValue, LaneEnum lane)
    {
        Optional<CardUI> frontCard = getFrontLocation(lane).cardUI;
        if (frontCard.HasValue)
        {
            attackValue = frontCard.GetValue().dealDamage(attackValue);
        }

        if (attackValue > 0)
        {
            Optional<CardUI> backCard = getBackLocation(lane).cardUI;
            if (backCard.HasValue)
            {
                attackValue = backCard.GetValue().dealDamage(attackValue);
            }
        }

        if (attackValue > 0)
        {
            PlayerHealth.instance.takeDamage(attackValue);
        }

        // deal leftover to player;
    }
}
