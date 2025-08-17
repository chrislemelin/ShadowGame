extends Resource
class_name InventoryResource

enum inventoryItemType{key, consumable, normal}

@export var name : String
@export var image: Texture2D
@export var type: inventoryItemType
