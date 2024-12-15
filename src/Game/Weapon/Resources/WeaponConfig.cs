using Godot;

namespace Game
{
    [GlobalClass]
    public partial class WeaponConfig : Resource
    {
        [Export]
        public Enum.DirectionH Direction { get; set; }
    }
}