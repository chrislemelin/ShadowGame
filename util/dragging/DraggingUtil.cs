using Godot;
using System;

public partial class DraggingUtil : Node
{
    public static DraggingUtil Instance;

    public bool isDragging = false;
    public override void _Ready()
    {
        base._Ready();
        DraggingUtil.Instance = this;
    }

}
