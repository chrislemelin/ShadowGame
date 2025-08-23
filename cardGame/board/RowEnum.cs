using Godot;
using System;

public enum RowEnum
{
    Front = 0,
    Back = 1,
}

static class RowExtensions
{
    public static int toInt(this RowEnum rowEnum)
    {
        return rowEnum switch
        {
            RowEnum.Front => 0,
            RowEnum.Back => 1,
            _ => throw new NotImplementedException()
        };
    }
    
    public static RowEnum fromInt(int value)
    {
        return value switch
        {
            0 => RowEnum.Front,
            1 => RowEnum.Back,
            _ => throw new NotImplementedException()

        };
    }
    
}

