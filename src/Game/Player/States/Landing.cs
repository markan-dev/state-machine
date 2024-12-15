namespace Game
{
    public partial class PlayerStateLanding : StateBase
    {
        public PlayerStateLanding(Enum.StateId id) : base(id) { }

        public override void Enter(Enum.StateId previousStateId)
        {
            var player = Node as Player;
            if (player.IsJumping())
                RequestChange(Enum.StateId.Jumping);
            else if (player.IsMoving())
                RequestChange(Enum.StateId.Walking);
            else
                RequestChange(Enum.StateId.Idle);
        }

        public override void Route() { }

        public override void PhysicsProcess(double delta) { }

        public override void Exit() { }
    }
}