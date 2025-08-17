extends Control
class_name HighlightOnHover

@export var highlightColor: Color
@export var target:Control

var normalColor: Color

func _ready() -> void:
	if (target == null):
		target = self;
	normalColor = target.modulate;
	mouse_entered.connect(_on_mouse_entered)
	mouse_exited.connect(_on_mouse_exited)


func _on_mouse_entered():
	target.modulate = highlightColor

func _on_mouse_exited():
	target.modulate = normalColor;
