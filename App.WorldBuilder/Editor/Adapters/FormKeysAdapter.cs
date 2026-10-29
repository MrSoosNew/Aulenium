using App.WorldEditor.Inputs;

namespace App.WorldEditor.Editor.Adapters
{
    public static class FormKeysAdapter
    {
        public static EngineKey? MapKey(Keys key)
        {
            return key switch
            {
                Keys.W => EngineKey.W,
                Keys.S => EngineKey.S,
                Keys.A => EngineKey.A,
                Keys.D => EngineKey.D,
                Keys.Space => EngineKey.Space,
                Keys.ControlKey => EngineKey.LeftControl,
                Keys.ShiftKey => EngineKey.LeftShift,
                Keys.E => EngineKey.E,
                _ => null
            };
        }

        public static EngineKey? MapMouseButton(MouseButtons button)
        {
            return button switch
            {
                MouseButtons.Left => EngineKey.LMB,
                MouseButtons.Right => EngineKey.RMB,
                MouseButtons.Middle => EngineKey.CMB,
                _ => null
            };
        }
    }
}