class_name PlayerStateFalling
extends State


func route() -> void:
    var player: Player = _node as Player
    if player.is_on_floor():
        change_requested.emit(Player.StateID.LANDING)
    elif player.is_flying() and player.velocity.y >= 0:
        change_requested.emit(Player.StateID.FLYING)


func physics_process(delta: float) -> void:
    var player: Player = _node as Player
    player.velocity.y += player.get_gravity().y * delta
