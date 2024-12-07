class_name Weapon
extends RigidBody2D


enum ID {
    PISTOL
}

@export var id: Weapon.ID
@export var config: WeaponConfig

@export_group("Children")
@export var hitbox: CollisionPolygon2D
@export var animated_sprite: AnimatedSprite2D


var direction: Enum.DirectionH: set = _set_direction


@onready var _right_hitbox_polygon: PackedVector2Array = (
    hitbox.polygon.duplicate())
@onready var _left_hitbox_polygon: PackedVector2Array = (
    Utils.reflect_points_h(hitbox.polygon))
@onready var _direction_to_polygon: Dictionary = {
    Enum.DirectionH.LEFT: _left_hitbox_polygon,
    Enum.DirectionH.RIGHT: _right_hitbox_polygon,
}


func _ready() -> void:
    direction = config.direction


func pick_up(player_direction: Enum.DirectionH) -> void:
    process_mode = ProcessMode.PROCESS_MODE_DISABLED
    direction = player_direction
    
    
func fire() -> void:
    pass

    
func throw() -> void:
    process_mode = ProcessMode.PROCESS_MODE_INHERIT


func _set_direction(new_direction: Enum.DirectionH) -> void:
    if !is_node_ready():
        await ready
    direction = new_direction
    animated_sprite.flip_h = new_direction == Enum.DirectionH.LEFT
    hitbox.polygon = _direction_to_polygon[new_direction]
