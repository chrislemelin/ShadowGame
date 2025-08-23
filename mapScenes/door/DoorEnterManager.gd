extends Node
class_name DoorEnterManager

var lastScene:String

func saveLastScene():
	lastScene = get_tree().current_scene.scene_file_path;

func getEntryPoint() -> Vector2:
	#var doors:Array[Node] = get_tree().get_nodes_in_group("door")
	#for door:Door in doors:
		#if (door.sceneString == lastScene):
			#return door.get_output_position();
	return Vector2(0,0);
