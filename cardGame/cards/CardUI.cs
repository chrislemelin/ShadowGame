using Godot;
using Godot.Collections;
using System;
using System.Threading.Tasks;

public partial class CardUI : Node2D
{
    [ExportGroup("Internal")]
    [Export] RichTextLabel title;
    [Export] Texture picture;
    [Export] RichTextLabel attackText;
    [Export] RichTextLabel healthText;
    [Export] public CardResource cardResource { get; private set; }
    [Export] Control control;
    [Export] Node2D highlight;
    [Export] Color hightlightColor;
    [Export] Color hoverColor;
    [Export] ColorRect disabledRect;
    [Export] Node2D shieldIcon;
    [Export] private Texture2D rangedTexture;
    [Export] private Sprite2D attackSprite;


    [ExportGroup("Card Abilities")]
    [Export]
    PackedScene abilityObjectPackedScene;
    [Export]
    Node abilityObjectParent;
    Array<AbilityObject> abilities = new Array<AbilityObject>();

    [ExportGroup("Card Dice Cost")]
    [Export]
    PackedScene cardDiceCostPackedScene;
    [Export]
    Control cardDiceCostParent;
    Array<bool> costCompleted = new Array<bool>();

    private bool highlightOn = false;
    private bool hoverOn = false;
    private bool isPlayed = false;
    private bool summoningSickness = true;

    [Signal] public delegate void CardClickedEventHandler();
    [Signal] public delegate void CardDiedEventHandler();

    public void cardPlayed(BoardPosition boardPosition)
    {
        isPlayed = true;
        foreach (AbilityObject abilityObject in abilities)
        {
            abilityObject.cardPlayed();
        }
        cardResource.cardPlayed(boardPosition);
    }

    public override void _Ready()
    {
        //loadCard(cardResource);
        //control.GuiInput += processInputEvent;

        control.MouseEntered += () => setHover(true);
        control.MouseExited += () => setHover(false);
        control.GuiInput += (@event) =>
        {
            if (@event is InputEventMouseButton mb)
            {
                if (mb.ButtonIndex == MouseButton.Left && mb.Pressed && canBePlayed())
                {
                    EmitSignal(SignalName.CardClicked);
                }
            }
        };
        GameManager.instance.TurnOver += refreshAbilities;

    }

    public void Destroy()
    {
        GameManager.instance.TurnOver -= refreshAbilities;
        QueueFree();

    }

    public void refreshAbilities()
    {
        if (isPlayed)
        {
            foreach (AbilityObject abilityObject in abilities)
            {
                abilityObject.activate();
            }
        }
    }

    public void loadCard(CardResource resource)
    {
        cardResource = resource.Duplicate() as CardResource;
        cardResource.startUp();
        updateValues();
        foreach (AbilityResource abilityResource in resource.abilities)
        {
            spawnAbility(abilityResource);
        }
        for (int a = 0; a < cardResource.playDiceCost.Count; a++)
        {
            costCompleted.Add(false);
            DiceCostResource diceCostResource = cardResource.playDiceCost[a];
            CardDiceCost cardDiceCost = cardDiceCostPackedScene.Instantiate() as CardDiceCost;
            cardDiceCost.load(diceCostResource);
            int currentCount = a;
            cardDiceCost.costPayedEvent += () =>
            {
                costCompleted[currentCount] = true;
                disabledRect.Visible = !canBePlayed();
            };
            cardDiceCostParent.AddChild(cardDiceCost);
        }
        cardResource.StateChanged += updateValues;
        disabledRect.Visible = !canBePlayed();
    }

    public int dealDamage(int value)
    {
        if (cardResource.isShielded)
        {
            cardResource.setIsShielded(false);
            spawnDamageNumber(0);
            return 0;
        }
        int leftover = cardResource.dealDamage(value);
        updateValues();
        spawnDamageNumber(value - leftover);
        if (cardResource.currentHealth == 0)
        {
            EmitSignal(SignalName.CardDied);
        }
        return leftover;
    }

    private void updateValues()
    {
        title.Text = TextHelper.centered(cardResource.name);
        attackText.Text = TextHelper.centered(cardResource.attack.ToString());
        healthText.Text = TextHelper.centered(cardResource.currentHealth.ToString());
        shieldIcon.Visible = cardResource.isShielded;
        if (cardResource.ranged)
        {
            attackSprite.Texture = rangedTexture;
        }
    }

    private void spawnAbility(AbilityResource abilityResource)
    {
        AbilityObject abilityObject = abilityObjectPackedScene.Instantiate() as AbilityObject;
        abilityObject.load(abilityResource);
        abilityObjectParent.AddChild(abilityObject);
        abilities.Add(abilityObject);
        abilityObject.abilityActivated += () => abilityActivatedAnimation();
    }

    public async Task attack()
    {
        if (summoningSickness)
        {
            summoningSickness = false;
            return;
        }
        if (cardResource.attack == 0)
        {
            return;
        }
        Enemy.instance.takeDamage(cardResource.attack);
        await abilityActivatedAnimation();
    }

    public void spawnDamageNumber(int value)
    {
        DamageNumberUtil.instance.makeDamageNumber(GlobalPosition, value.ToString());
    }

    public async Task abilityActivatedAnimation()
    {
        Tween tween = CreateTween().SetEase(Tween.EaseType.OutIn);
        tween.TweenProperty(this, "position", new Vector2(0, -20), .15f);
        tween.TweenProperty(this, "position", new Vector2(0, 0), .15f);
        await ToSignal(tween, "finished");
    }

    public bool canBePlayed()
    {
        foreach (bool costPayed in costCompleted)
        {
            if (!costPayed)
            {
                return false;
            }
        }
        return true;
    }

    public void setHighlight(bool value)
    {
        highlightOn = value;
        renderOutline();
    }

    public void setHover(bool value) {
        hoverOn = value;
        renderOutline();
    }

    private void renderOutline() {
        if(highlightOn) {
            highlight.Visible = true;
            highlight.Modulate = hightlightColor;

        } else if (hoverOn) {
            highlight.Visible = true;
            highlight.Modulate = hoverColor;
        } else {
            highlight.Visible = false;
        }
    }

	public Delegate getClickedSignal()
	{
		return control._GuiInput;
	}
	

}
