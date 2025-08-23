using Godot;
using System;

public partial class DiceObject : Node2D
{
    [ExportCategory("internal")]
    [Export] DiceResource dice;
    [Export] Sprite2D backgroundImage;
    [Export] RichTextLabel valueLabel;
    [Export] AudioStreamPlayer2D audio;
    [Export] Control hitBox;
    [Export] int rollAnimationNumber = 5;
    [Export] float rollAnimationMinDelay = .1f;
    [Export] float rollAnimationMaxDelay = .2f;
    [Export] Sprite2D lockedSprite;

    [ExportCategory("draggable")]
    [Export] Area2D area2D;
    bool draggable = false;
    bool isInsideDropable = false;
    public bool isLocked { get; private set; } = false;
    private Vector2 offset;
    Optional<DraggableDiceArea> diceArea = Optional.None<DraggableDiceArea>();
    private int rollCount = 0;

    [Signal]
    public delegate void clickedEventHandler(InputEvent inputEvent);

    public DiceResource getDiceResource()
    {
        return dice;
    }

    public void lockDice(bool value)
    {
        isLocked = value;
        lockedSprite.Visible = value;
    }

    private void emitClickSignal(InputEvent inputEvent)
    {
        EmitSignal(SignalName.clicked, inputEvent);
    }

    public override void _Ready()
    {
        setDice(dice);
        lockDice(false);
        hitBox.GuiInput += emitClickSignal;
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
        area2D.BodyEntered += (Node2D body) =>
        {
            if (body is DraggableDiceArea)
            {
                DraggableDiceArea area = (DraggableDiceArea)body;
                diceArea = Optional.Some(area);
                area.diceInside(this);
            }
        };
        area2D.BodyExited += (Node2D body) =>
        {
            if (body is DraggableDiceArea)
            {
                DraggableDiceArea area = (DraggableDiceArea)body;
                if (diceArea.HasValue && diceArea.GetValue().Equals(area))
                {
                    diceArea = Optional.None<DraggableDiceArea>();
                }
                area.diceExited();
            }
        };
    }

    private void resetToNormalPosition()
    {
        draggable = false;
        hitBox.Visible = false;
        CreateTween().TweenProperty(this, "position", new Vector2(0, 0), .2f).SetEase(Tween.EaseType.Out).Finished += () =>
        {
            hitBox.Visible = true;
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
                if (diceArea.HasValue)
                {
                    bool accepted = diceArea.GetValue().diceDroppedInArea(this);
                    diceArea = Optional.None<DraggableDiceArea>();
                    if (!accepted)
                    {
                        resetToNormalPosition();
                    }
                }
                else
                {
                    resetToNormalPosition();
                }

            }
        }

    }


    public void roll()
    {
        if (!isLocked)
        {
            rollCount = 0;
            rollAnimationStep();
            audio.Play();
        }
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
        backgroundImage.Modulate = dice.imageColor;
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
