using System;
using Godot;

namespace Game
{
    public abstract partial class StateBase : GodotObject
    {
        [Signal]
        public delegate void ChangeRequestedEventHandler(Enum.StateId id);

        public readonly Enum.StateId Id;
        public Node Node { get; set; }

        public StateBase(Enum.StateId id)
        {
            Id = id;
        }

        public void BindNode(Node node)
        {
            Node = node;
        }

        public void RequestChange(Enum.StateId id)
        {
            EmitSignal(SignalName.ChangeRequested, Variant.From(id));
        }

        public abstract void Enter(Enum.StateId previousStateId);
        public abstract void Route();
        public abstract void PhysicsProcess(double delta);
        public abstract void Exit();
    }
}