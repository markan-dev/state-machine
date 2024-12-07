class_name PlayerStateWalking
extends State


func route() -> void:
    var player: Player = _node as Player
    if not player.is_on_floor():
        change_requested.emit(Player.StateID.FALLING)
    elif player.is_jumping():
        change_requested.emit(Player.StateID.JUMPING)
    elif not player.is_moving():
        change_requested.emit(Player.StateID.IDLE)
