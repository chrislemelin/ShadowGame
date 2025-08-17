extends Control

@export var tileBase: PackedScene
@export var inventorySize:int
@export var tileHolder: Control

@export var testItem: InventoryResource

var tiles: Array[InventoryTile]


func _ready() -> void:
	for n in inventorySize:
		var tileBaseInstance:InventoryTile = tileBase.instantiate();
		tileHolder.add_child.call_deferred(tileBaseInstance);
		tiles.append(tileBaseInstance)
	addItem(testItem)
		
func addItem(item:InventoryResource):
	for tile in tiles:
		if(tile.item == null):
			tile.setInventoryItem(item);
			break;

func removeItem():
	for tile in tiles:
		if(tile.item != null):
			tile.clearInventoryItem();
			break;

func _input(event: InputEvent) -> void:
	if (event.is_action_pressed("ui_right")):
		addItem(testItem);
	if (event.is_action_pressed("ui_left")):
		removeItem();
	if (event.is_action_pressed("Inventory")):
		print("visible")
		if not visible:
			show();
			get_tree().paused = true
		else:
			get_tree().paused = false;
			hide();
