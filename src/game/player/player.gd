class_name Player
extends CharacterBody2D


enum StateID {
    IDLE,
    WALKING,
    JUMPING,
    FALLING,
    FLYING,
    LANDING,
}


@export var config: PlayerConfig
@export var controls: PlayerControls


@export_group("Children")
@export var animated_sprite: AnimatedSprite2D
@export var jump_timer: Timer


var _state_machine: StateMachine


var _states: Array[State] = [
    PlayerStateIdle.new(StateID.IDLE),
    PlayerStateWalking.new(StateID.WALKING),
    PlayerStateJumping.new(StateID.JUMPING),
    PlayerStateFalling.new(StateID.FALLING),
    PlayerStateFlying.new(StateID.FLYING),
    PlayerStateLanding.new(StateID.LANDING),
]


func _init() -> void:
    _state_machine = StateMachine.new(self, _states, StateID.IDLE)


func _ready() -> void:
    jump_timer.wait_time = config.max_jump_time


func _process(_delta: float) -> void:
    _state_machine.route()


func _physics_process(delta: float) -> void:
    _move_to(controls.move_left.is_pressed() as int * -1
        + (controls.move_right.is_pressed() as int))
    _state_machine.physics_process(delta)
    move_and_slide()


func _move_to(direction: int) -> void:
    velocity.x = lerp(
        velocity.x, config.move_speed * direction, config.move_acceleration)


func _input(event: InputEvent) -> void:
    if event is InputEventKey:
        controls.update(event as InputEventKey)


func is_moving() -> bool:
    return controls.move_left.is_pressed() or controls.move_right.is_pressed()


func is_jumping() -> bool:
    return controls.jump.is_pressed()


func is_flying() -> bool:
    return controls.fly.is_pressed()
