using Godot;

namespace Game
{
    public partial class Player : CharacterBody2D
    {
        [Export]
        public PlayerConfig Config { get; set; }
        [Export]
        public PlayerControls Controls { get; set; }

        [ExportGroup("Children")]
        [Export]
        public AnimatedSprite2D AnimatedSprite { get; set; }
        [Export]
        public Timer JumpTimer { get; set; }

        private readonly StateMachine _stateMachine;

        public Player()
        {
            _stateMachine = new(
                this,
                new StateBase[] {
                    new PlayerStateFalling(Enum.StateId.Falling),
                    new PlayerStateFlying(Enum.StateId.Flying),
                    new PlayerStateIdle(Enum.StateId.Idle),
                    new PlayerStateJumping(Enum.StateId.Jumping),
                    new PlayerStateLanding(Enum.StateId.Landing),
                    new PlayerStateWalking(Enum.StateId.Walking),
                },
                Enum.StateId.Idle);
        }

        public override void _Ready()
        {
            JumpTimer.WaitTime = Config.MaxJumpTime;
        }

        public override void _Process(double delta)
        {
            _stateMachine.Route();
        }

        public override void _PhysicsProcess(double delta)
        {
            MoveTo(
                (Controls.MoveLeft.IsPressed() ? -1 : 0)
                + (Controls.MoveRight.IsPressed() ? 1 : 0));
            _stateMachine.PhysicsProcess(delta);
            MoveAndSlide();
        }

        private void MoveTo(int direction)
        {
            Velocity = new(
                Mathf.Lerp(
                    Velocity.X,
                    Config.MoveSpeed * direction,
                    Config.MoveAcceleration),
                Velocity.Y
            );
        }

        public override void _Input(InputEvent @event)
        {
            if (@event is InputEventKey key)
                Controls.Update(key);
        }

        public bool IsMoving()
        {
            return Controls.MoveLeft.IsPressed()
                || Controls.MoveRight.IsPressed();
        }

        public bool IsJumping()
        {
            return Controls.Jump.IsPressed();
        }

        public bool IsFlying()
        {
            return Controls.Fly.IsPressed();
        }
    }
}
