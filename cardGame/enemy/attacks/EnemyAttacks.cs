using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public partial class EnemyAttacks : Node
{
    [Export]
    Node2D attacksParent;
    Array<EnemyAttackObject> attacks = new Array<EnemyAttackObject>();
    int attackDelayMs = 250;


    public override void _Ready()
    {
        base._Ready();
        foreach (Node cardLocation in attacksParent.GetChildren())
        {
            if (cardLocation is EnemyAttackObject)
            {
                attacks.Add((EnemyAttackObject)cardLocation);
            }
        }
        foreach (EnemyAttackObject enemyAttackObject in attacks)
        {
            enemyAttackObject.Visible = false;
        }
    }

    public void loadAttack(EnemyAttackResource enemyAttackResource)
    {
        int numberOfLanes = attacks.Count;
        List<EnemyAttackObject> enemyAttackObjects = attacks.OrderBy(x => Random.GetRandomNumberGenerator().Randf()).Take(enemyAttackResource.numberOfAttacks).ToList();
        foreach (EnemyAttackObject enemyAttackObject in enemyAttackObjects)
        {
            enemyAttackObject.load(enemyAttackResource);
        }
    }

    public void cancelAttack()
    {
        foreach (EnemyAttackObject enemyAttackObject in attacks)
        {
            enemyAttackObject.clear();
        }
    }

    public async Task endTurn()
    {
        foreach (EnemyAttackObject attackObject in attacks)
        {
            if (attackObject.enemyAttackResource.HasValue)
            {
                await attackObject.attack();
                await Task.Delay(attackDelayMs);
            }
            attackObject.clear();
        }
    }
}
