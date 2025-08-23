using Godot;
using System;
using System.Threading.Tasks;

public partial class EnemyAttackObject : Node2D
{
    [Export]
    RichTextLabel valueLabel;
    [Export]
    LaneEnum lane;
    public Optional<EnemyAttackResource> enemyAttackResource;

    public void load(EnemyAttackResource resource)
    {
        Visible = true;
        enemyAttackResource = Optional.Some(resource.Duplicate() as EnemyAttackResource);
        enemyAttackResource.GetValue().init();
        enemyAttackResource.GetValue().damageChanged += update;
        update();
    }

    private void update()
    {
        if (enemyAttackResource.HasValue)
        {
            valueLabel.Text = TextHelper.centered(enemyAttackResource.GetValue().currentDamage.ToString());
        }
    }

    public async Task attackAnimation()
    {
        Vector2 currentPosition = Position;
        Tween tween = CreateTween().SetEase(Tween.EaseType.OutIn);
        tween.TweenProperty(this, "position", currentPosition + new Vector2(0, 20), .15f);
        tween.TweenProperty(this, "position", currentPosition, .15f);
        await ToSignal(tween, "finished");
    }

    public async Task attack()
    {
        await attackAnimation();
        if (enemyAttackResource.HasValue)
        {
            if (enemyAttackResource.GetValue().currentDamage > 0)
            {
                Board.instance.processEnemyAttack(enemyAttackResource.GetValue().currentDamage, lane);
            }
        }
    }
    public void clear()
    {
        enemyAttackResource = Optional.None<EnemyAttackResource>();
        Visible = false;
    }
}
