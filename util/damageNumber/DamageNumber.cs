using Godot;
using System;

public partial class DamageNumber : Node2D
{
    [Export]
    public RichTextLabel textLabel;

    public void init(string text)
    {
        textLabel.Text = text;
        CreateTween().TweenProperty(this, "position", Position + (Vector2.Up*200), 3f).Finished += () => QueueFree();
    }
}
