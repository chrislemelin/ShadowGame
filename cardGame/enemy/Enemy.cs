using Godot;
using Godot.Collections;
using System;
using System.Threading.Tasks;

public partial class Enemy : Node
{
    public static Enemy instance;

    [ExportGroup("Internal")]
    [Export]
    EnemyHealth enemyHealth;
    [Export]
    EnemyAttacks enemyAttacks;
    [Export]
    EnemyFrozenUI enemyFrozenUI;

    [ExportGroup("Variables")]
    [Export]
    int delayBeforeAttacks;
    [Export]
    Array<EnemyAttackResource> attacks = new Array<EnemyAttackResource>();


    public override void _Ready()
    {
        base._Ready();
        instance = this;
        enemyFrozenUI.setFrozenCounter(delayBeforeAttacks);
    }

    public void takeDamage(int takeDamage)
    {
        if (enemyFrozenUI.frozenCounter == 0)
        {
            enemyHealth.takeDamage(takeDamage);
        }
    }

    public void startTurn()
    {
        if (enemyFrozenUI.frozenCounter == 0)
        {
            attacks.Shuffle();
            enemyAttacks.loadAttack(attacks[0]);
        }
    }

    public void setFrozen(int value)
    {
        enemyFrozenUI.setFrozenCounter(value);
        if (value > 0)
        {
            enemyAttacks.cancelAttack();
        }
    }

    public async Task endTurn()
    {
        await enemyAttacks.endTurn();
        enemyFrozenUI.decrementCounter();
    }
}
