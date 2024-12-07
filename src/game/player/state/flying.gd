class_name PlayerStateFlying
extends State


func route() -> void:
    var player: Player = _node as Player
    if player.is_on_floor():
        change_requested.emit(Player.StateID.LANDING)
    elif not player.is_flying():
        change_requested.emit(Player.StateID.FALLING)


func physics_process(_delta: float) -> void:
    var player: Player = _node as Player
    player.velocity.y = lerp(
        player.velocity.y, player.config.flying_speed, 0.2)
