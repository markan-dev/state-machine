class_name PlayerControls
extends Resource


@export var move_left: InputEventKey
@export var move_right: InputEventKey
@export var jump: InputEventKey
@export var fly: InputEventKey
@export var fall: InputEventKey
@export var grab: InputEventKey
@export var use: InputEventKey


func update(event: InputEventKey) -> void:
    for input_event_key: InputEventKey in [
        move_left,
        move_right,
        jump,
        fly,
        fall,
        grab,
        use,
    ]:
        if input_event_key.keycode == event.keycode:
            input_event_key.pressed = event.is_pressed()
