class_name State
extends RefCounted


signal change_requested(id: Variant)


var id: Variant
var _node: Node


func _init(id_: Variant) -> void:
    id = id_


func set_node(node: Node) -> void:
    _node = node


func enter(_previous_state_id: Variant) -> void:
    pass


func route() -> void:
    pass


func physics_process(_delta: float) -> void:
    pass


func exit() -> void:
    pass
