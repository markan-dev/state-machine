class_name StateMachine
extends RefCounted


var _node: Node
var _id_to_state: Dictionary
var _cur_state: State


func _init(
        node: Node, states: Array[State], initial_state_id: Variant) -> void:
    _node = node
    states.map(_add_state)
    _cur_state = _id_to_state[initial_state_id] as State
    _cur_state.enter(null)


func _add_state(state: State) -> void:
    state.set_node(_node)
    state.change_requested.connect(_enter_state)
    _id_to_state[state.id] = state


func _enter_state(state_id: Variant) -> void:
    var previous_state_id: Variant = _cur_state.id
    _cur_state.exit()
    _cur_state = _id_to_state[state_id] as State
    _cur_state.enter(previous_state_id)


func route() -> void:
    _cur_state.route()


func physics_process(delta: float) -> void:
    _cur_state.physics_process(delta)
