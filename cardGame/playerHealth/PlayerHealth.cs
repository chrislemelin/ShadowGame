using Godot;
using System;

public partial class PlayerHealth : Node2D
{
    public static PlayerHealth instance;
    [Export]
    RichTextLabel healthLabel;
    [Export]
    int maxHealth;
    int currentHealth;

    public override void _Ready()
    {
        base._Ready();
        instance = this;
        currentHealth = maxHealth;
    }

    private void updateLabels()
    {
        healthLabel.Text = TextHelper.centered(currentHealth.ToString());
    }

    public void takeDamage(int value)
    {
        DamageNumberUtil.instance.makeDamageNumber(GlobalPosition, value.ToString());
        currentHealth = Math.Max(0, currentHealth - value);
        updateLabels();
    }

}
