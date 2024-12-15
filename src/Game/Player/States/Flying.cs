using Godot;

namespace Game
{
    public partial class PlayerStateFlying : StateBase
    {
        public PlayerStateFlying(Enum.StateId id) : base(id) { }

        public override void Enter(Enum.StateId previousStateId) { }

        public override void Route()
        {
            var player = Node as Player;
            if (player.IsOnFloor())
                RequestChange(Enum.StateId.Landing);
            else if (!player.IsFlying())
                RequestChange(Enum.StateId.Falling);
        }

        public override void PhysicsProcess(double delta)
        {
            var player = Node as Player;
            player.Velocity = new(
                player.Velocity.X,
                Mathf.Lerp(player.Velocity.Y, player.Config.FlyingSpeed, 0.2f));
        }

        public override void Exit() { }
    }
}
