extends Node2D
class_name Door

@export var collisionObject : CollisionObject2D
@export var sceneString : String
@export var doorDirection : DoorDirection
@export var doorDirectionOffset : float

enum DoorDirection{left,right,up,down}

func _on_area_2d_body_entered(body: Node2D) -> void:
	if (body is CharacterBody2D):
		SceneLoader.goto_scene(sceneString)
		#get_tree().change_scene_to_file(sceneString)

func get_output_position() -> Vector2:
	var direction:Vector2 = Vector2.ZERO
	match doorDirection:
		DoorDirection.up:
			direction = Vector2.UP
		DoorDirection.down:
			direction = Vector2.DOWN
		DoorDirection.left:
			direction = Vector2.LEFT
		DoorDirection.right:
			direction = Vector2.RIGHT
	return direction * doorDirectionOffset + global_position;
