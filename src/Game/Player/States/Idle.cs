namespace Game
{
    public partial class PlayerStateIdle : StateBase
    {
        public PlayerStateIdle(Enum.StateId id) : base(id) { }

        public override void Enter(Enum.StateId previousStateId) { }

        public override void Route()
        {
            var player = Node as Player;
            if (!player.IsOnFloor())
                RequestChange(Enum.StateId.Falling);
            else if (player.IsJumping())
                RequestChange(Enum.StateId.Jumping);
            else if (player.IsMoving())
                RequestChange(Enum.StateId.Walking);
        }

        public override void PhysicsProcess(double delta) { }

        public override void Exit() { }
    }
}