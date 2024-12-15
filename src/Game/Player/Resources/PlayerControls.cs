using System.Reflection;
using Godot;

namespace Game
{
    [GlobalClass]
    public partial class PlayerControls : Resource
    {
        [Export]
        public InputEventKey MoveLeft { get; set; }
        [Export]
        public InputEventKey MoveRight { get; set; }
        [Export]
        public InputEventKey Jump { get; set; }
        [Export]
        public InputEventKey Fly { get; set; }
        [Export]
        public InputEventKey Fall { get; set; }
        [Export]
        public InputEventKey Grab { get; set; }
        [Export]
        public InputEventKey Use { get; set; }

        public void Update(InputEventKey inputKey)
        {
            PropertyInfo[] properties = typeof(PlayerControls).GetProperties();
            foreach (var property in properties)
            {
                if (property.GetValue(this) is InputEventKey key
                        && key.Keycode == inputKey.Keycode)
                    key.Pressed = inputKey.IsPressed();
            }
        }
    }
}