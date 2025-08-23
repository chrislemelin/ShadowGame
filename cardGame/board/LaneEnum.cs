using Godot;
using System;
using System.Collections.Generic;

public enum LaneEnum
{
    First = 0,
    Second = 1,
    Third = 2,
    Fourth = 3,
}
static class LaneExtensions
{
    public static int toInt(this LaneEnum laneEnum)
    {
        return laneEnum switch
        {
            LaneEnum.First => 0,
            LaneEnum.Second => 1,
            LaneEnum.Third => 2,
            LaneEnum.Fourth => 3,
            _ => throw new NotImplementedException()

        };
    }

    public static LaneEnum fromInt(int value)
    {
        return value switch
        {
            0 => LaneEnum.First,
            1 => LaneEnum.Second,
            2 => LaneEnum.Third,
            3 => LaneEnum.Fourth,
            _ => throw new NotImplementedException()
        };
    }

    public static List<LaneEnum> getInOrderList()
    {
        return new List<LaneEnum>() {LaneEnum.First, LaneEnum.Second,LaneEnum.Third, LaneEnum.Fourth};
    }
}
