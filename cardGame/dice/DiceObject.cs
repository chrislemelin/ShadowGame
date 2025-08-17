using Godot;
using System;

public partial class DiceObject : Node2D
{
    [Export] DiceResource dice;
    [Export] Sprite2D backgroundImage;
    [Export] RichTextLabel valueLabel;
    [Export] AudioStreamPlayer2D audio;
    [Export] Control hitBox;
    [Export] int rollAnimationNumber = 5;
    [Export] float rollAnimationMinDelay = .1f;
    [Export] float rollAnimationMaxDelay = .2f;

    [ExportCategory("draggable")]
    [Export] Area2D area2D;
    bool draggable = false;
    bool isInsideDropable = false;
    private Vector2 offset;
    AbilityObject abilityObjectInside;

    private int rollCount = 0;


    public override void _Ready()
    {
        setDice(dice);
        hitBox.GuiInput += (@event) =>
        {
            if (@event.IsActionPressed("click"))
            {
                //roll();
            }
        };
        hitBox.MouseEntered += () =>
        {
            if (!DraggingUtil.Instance.isDragging)
            {
                draggable = true;
            }
        };
        hitBox.MouseExited += () =>
        {
            if (!DraggingUtil.Instance.isDragging)
            {
                draggable = false;
            }
        };
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (draggable)
        {
            if (Input.IsActionJustPressed("click"))
            {
                DraggingUtil.Instance.isDragging = true;
                offset = GetGlobalMousePosition() - GlobalPosition;
            }
            if (Input.IsActionPressed("click"))
            {
                GlobalPosition = GetGlobalMousePosition() - offset;
            }
            if (Input.IsActionJustReleased("click"))
            {
                DraggingUtil.Instance.isDragging = false;
                CreateTween().TweenProperty(this, "position", new Vector2(0, 0), .2f).SetEase(Tween.EaseType.Out);
            }
        }

    }


    public void roll()
    {
        rollCount = 0;
        rollAnimationStep();
        audio.Play();
    }

    private void rollAnimationStep()
    {
        dice.roll();
        rollCount++;
        if (rollCount < rollAnimationNumber)
        {
            GetTree().CreateTimer(Random.GetRandomNumberGenerator().RandfRange(rollAnimationMinDelay, rollAnimationMaxDelay)).Timeout += () => rollAnimationStep();
        }
        else
        {
            audio.Stop();
        }
    }

    public void setDice(DiceResource diceResource)
    {
        if (dice != null)
        {
            dice.DiceRolled -= updateDiceFace;
        }

        dice = (DiceResource)diceResource.Duplicate();
        dice.DiceRolled += updateDiceFace;
        backgroundImage.Texture = dice.image;
        roll();
    }

    public void updateDiceFace()
    {
        valueLabel.Text = TextHelper.centered(dice.getValue().ToString());
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        if (dice != null)
        {
            dice.DiceRolled -= updateDiceFace;
        }
    }



    

}
