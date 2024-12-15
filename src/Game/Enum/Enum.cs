using Godot;

namespace Game
{
    [GlobalClass]
    public partial class Enum : RefCounted
    {
        public enum DirectionH
        {
            Left,
            Right,
        }

        public enum WeaponId
        {
            Pistol,
        }

        public enum StateId
        {
            Idle,
            Walking,
            Jumping,
            Falling,
            Flying,
            Landing,
        }
    }
}