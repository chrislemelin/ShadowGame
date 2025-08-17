using Godot;
using Godot.Collections;
using System;

[GlobalClass, Tool]
public partial class CardResource : Resource
{
    [Export] public string name;
    [Export] public int maxHealth;
    [Export] public int attack;
    [Export] public Array<AbilityResource> abilities = new Array<AbilityResource>();
    public int currentHealth;

    public void startUp() {
        currentHealth = maxHealth;
    }

}
