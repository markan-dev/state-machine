using Godot;

namespace Game
{
    [GlobalClass]
    public partial class PlayerConfig : Resource
    {
        [Export]
        public float MoveSpeed { get; set; }
        [Export]
        public float MoveAcceleration { get; set; }
        [Export]
        public float JumpSpeed { get; set; }
        [Export]
        public float FlyingSpeed { get; set; }
        [Export]
        public float MaxJumpTime { get; set; }
        [Export]
        public Enum.DirectionH Direction { get; set; }
        [Export]
        public Enum.WeaponId Weapon { get; set; }
    }
}

