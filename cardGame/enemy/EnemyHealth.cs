using Godot;
using System;

public partial class EnemyHealth : Node2D
{
    [Export]
    int health;
    [Export]
    RichTextLabel healthLabel;

    public void takeDamage(int value)
    {
        DamageNumberUtil.instance.makeDamageNumber(GlobalPosition, value.ToString());
        health = Math.Clamp(health - value, 0, 99);
        updateHealthDisplay();
    }

    private void updateHealthDisplay()
    {
        healthLabel.Text = TextHelper.centered(health.ToString());
    }
}
