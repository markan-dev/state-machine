
namespace Game
{
    public partial class PlayerStateWalking : StateBase
    {
        public PlayerStateWalking(Enum.StateId id) : base(id) { }

        public override void Enter(Enum.StateId previousStateId) { }

        public override void Route()
        {
            var player = Node as Player;
            if (!player.IsOnFloor())
                RequestChange(Enum.StateId.Falling);
            else if (player.IsJumping())
                RequestChange(Enum.StateId.Jumping);
            else if (!player.IsMoving())
                RequestChange(Enum.StateId.Idle);
        }

        public override void PhysicsProcess(double delta) { }

        public override void Exit() { }
    }
}