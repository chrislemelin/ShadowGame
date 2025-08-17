using Godot;
using Godot.Collections;
using System;

public partial class CardUI : Node2D
{
    [Export] RichTextLabel title;
    [Export] Texture picture;
    [Export] RichTextLabel attackText;
    [Export] RichTextLabel healthText;
    [Export] CardResource cardResource;
    [Export] Control control;
    [Export] Node2D highlight;
    [Export] Color hightlightColor;
    [Export] Color hoverColor;

    [ExportGroup("Card Abilities")]
    [Export]
    PackedScene abilityObjectPackedScene;
    [Export]
    Node abilityObjectParent;
    Array<AbilityObject> abilities = new Array<AbilityObject>();

    private bool highlightOn = false;
    private bool hoverOn = false;
    private bool isPlayed = false;

    [Signal] public delegate void CardClickedEventHandler();

    public void cardPlayed()
    {
        foreach (AbilityObject abilityObject in abilities)
        {
            abilityObject.cardPlayed();
        }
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
                if (mb.ButtonIndex == MouseButton.Left && mb.Pressed)
                {
				    EmitSignal(SignalName.CardClicked);
                }
            }
		};
    }
    public void loadCard(CardResource cardResource)
    {
        this.cardResource = cardResource.Duplicate() as CardResource;
        cardResource.startUp();
        updateValues();
        foreach (AbilityResource abilityResource in cardResource.abilities)
        {
            spawnAbility(abilityResource);
        }
    }

    private void updateValues()
    {
        title.Text = TextHelper.centered(cardResource.name);
        attackText.Text = cardResource.attack.ToString();
        healthText.Text = TextHelper.right(cardResource.currentHealth.ToString());
    }

    private void spawnAbility(AbilityResource abilityResource)
    {
        AbilityObject abilityObject = abilityObjectPackedScene.Instantiate() as AbilityObject;
        abilityObject.load(abilityResource);
        abilityObjectParent.AddChild(abilityObject);
        abilities.Add(abilityObject);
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
