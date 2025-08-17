extends HighlightOnHover
class_name InventoryTile

var item : InventoryResource = null;
@export var image:TextureRect;


func setInventoryItem(resource:InventoryResource):
	item = resource;
	image.texture = resource.image;
	
func clearInventoryItem():
	item = null;
	image.texture = null;
	
