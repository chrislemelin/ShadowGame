using Godot;
using System;

public partial class EnemyFrozenUI : Node2D
{
    [Export]
    public int frozenCounter { get; private set; } = 0;
    [Export] public RichTextLabel label;

    public void setFrozenCounter(int value)
    {
        frozenCounter = value;
        updateValues();
    }

    public void decrementCounter()
    {
        if (frozenCounter > 0)
        {
            frozenCounter--;
        }
        updateValues();
    }

    private void updateValues()
    {
        if (frozenCounter <= 0)
        {
            Visible = false;
        }
        else
        {
            Visible = true;
        }
        label.Text = frozenCounter + "";
    }
}
