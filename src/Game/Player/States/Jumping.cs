namespace Game
{
    public partial class PlayerStateJumping : StateBase
    {
        public PlayerStateJumping(Enum.StateId id) : base(id) { }

        public override void Enter(Enum.StateId previousStateId)
        {
            var player = Node as Player;
            player.JumpTimer.Start();
            player.Velocity = new(player.Velocity.X, -player.Config.JumpSpeed);
        }

        public override void Route()
        {
            var player = Node as Player;
            if (player.IsOnCeiling() || !player.IsJumping()
                    || player.JumpTimer.IsStopped())
                RequestChange(Enum.StateId.Falling);
        }

        public override void PhysicsProcess(double delta) { }

        public override void Exit() { }
    }
}