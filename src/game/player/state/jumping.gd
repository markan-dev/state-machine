class_name PlayerStateJumping
extends State


func enter(_previous_state_id: Variant) -> void:
    var player: Player = _node as Player
    player.jump_timer.start()
    player.velocity.y = -player.config.jump_speed


func route() -> void:
    var player: Player = _node as Player
    if (player.is_on_ceiling()
            or not player.is_jumping()
            or player.jump_timer.is_stopped()):
        change_requested.emit(Player.StateID.FALLING)
