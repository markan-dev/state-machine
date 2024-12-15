using Godot;
using Godot.Collections;

namespace Game
{
    public partial class WeaponBase : RigidBody2D
    {
        [Export]
        public Enum.WeaponId Id { get; set; }
        [Export]
        public WeaponConfig Config { get; set; }

        [ExportGroup("Children")]

        [Export]
        public CollisionPolygon2D Hitbox { get; set; }
        [Export]
        public AnimatedSprite2D AnimatedSprite { get; set; }

        public Enum.DirectionH Direction
        {
            get { return Direction; }
            set { SetDirection(value); }
        }

        private Dictionary<Enum.DirectionH, Vector2[]> _directionToPolygon;

        private void SetDirection(Enum.DirectionH newDirection)
        {
            Direction = newDirection;
            AnimatedSprite.FlipH = newDirection == Enum.DirectionH.Left;
            Hitbox.Polygon = _directionToPolygon[newDirection];
        }

        public override void _Ready()
        {
            _directionToPolygon = new()
            {
                {Enum.DirectionH.Left, Utils.GetTransformedPoints(
                    Hitbox.Polygon, Vector2.Left)},
                {Enum.DirectionH.Right, (Vector2[])Hitbox.Polygon.Clone()},
            };
            Direction = Config.Direction;
        }

        public void PickUp(Enum.DirectionH playerDirection)
        {
            ProcessMode = ProcessModeEnum.Disabled;
            Direction = playerDirection;
        }

        public void Fire() { }

        public void Throw()
        {
            ProcessMode = ProcessModeEnum.Inherit;
        }
    }
}