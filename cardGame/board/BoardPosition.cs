using Godot;
using System;

public partial class BoardPosition
{
    public LaneEnum lane;
    public RowEnum row;
    public BoardPosition(int laneInt, int rowInt)
    {
        lane = LaneExtensions.fromInt(laneInt);
        row = RowExtensions.fromInt(rowInt);
    }

    public BoardPosition(LaneEnum lane, RowEnum row)
    {
        this.lane = lane;
        this.row = row;
    }

    public override int GetHashCode()
    {
        return new Vector2(lane.toInt(), row.toInt()).GetHashCode();
    }

    public override bool Equals(object obj)
    {
        if (obj is BoardPosition) {
            BoardPosition boardPosition = (BoardPosition)obj;
            return boardPosition.lane == lane && boardPosition.row == row;
        }
        return base.Equals(obj);
    }


}
