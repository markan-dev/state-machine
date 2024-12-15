using System;
using System.Collections.Generic;
using Godot;

namespace Game
{
    public class StateMachine
    {
        private readonly Dictionary<Enum.StateId, StateBase> _states;
        private StateBase _currentState;

        public StateMachine(
            Node node, StateBase[] states, Enum.StateId initialStateId)
        {
            _states = new();
            Array.ForEach(states, state => AddState(state, node));
            _currentState = _states[initialStateId];
            _currentState.Enter(initialStateId);
        }

        public void Route()
        {
            _currentState.Route();
        }

        public void PhysicsProcess(double delta)
        {
            _currentState.PhysicsProcess(delta);
        }

        private void AddState(StateBase state, Node node)
        {
            state.BindNode(node);
            state.Connect(
                StateBase.SignalName.ChangeRequested,
                Callable.From<Enum.StateId>(EnterState));
            _states.Add(state.Id, state);
        }

        private void EnterState(Enum.StateId id)
        {
            var previousStateId = _currentState.Id;
            _currentState.Exit();
            _currentState = _states[id];
            _currentState.Enter(previousStateId);
        }
    }
}