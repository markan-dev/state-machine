namespace Game
{
    public partial class PlayerStateFalling : StateBase
    {
        public PlayerStateFalling(Enum.StateId id) : base(id) { }

        public override void Enter(Enum.StateId previousStateId) { }

        public override void Route()
        {
            var player = Node as Player;
            if (player.IsOnFloor())
                RequestChange(Enum.StateId.Landing);
            else if (player.IsFlying() && player.Velocity.Y >= 0)
                RequestChange(Enum.StateId.Flying);
        }

        public override void PhysicsProcess(double delta)
        {
            var player = Node as Player;
            player.Velocity = new(
                player.Velocity.X,
                player.Velocity.Y + player.GetGravity().Y * (float)delta);
        }

        public override void Exit() { }
    }
}