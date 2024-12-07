class_name PlayerStateLanding
extends State


func enter(_previous_state_id: Variant) -> void:
    var player: Player = _node as Player
    if player.is_jumping():
        change_requested.emit(Player.StateID.JUMPING)
    elif player.is_moving():
        change_requested.emit(Player.StateID.WALKING)
    else:
        change_requested.emit(Player.StateID.IDLE)
