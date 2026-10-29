namespace App.WorldEditor.Editor.Extensions
{
    public static class HotkeyExtensions
    {
        public static T AddHotkey<T>(this T control, Keys key, Action action) where T : Control
        {
            control.KeyDown += (s, e) =>
            {
                if (e.KeyData == key)
                {
                    action();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            return control;
        }

        public static T AddHotkey<T>(this T control, Keys key, Action action, Func<bool> canExecute) where T : Control
        {
            control.KeyDown += (s, e) =>
            {
                if (e.KeyData == key && canExecute())
                {
                    action();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            return control;
        }

        public static T AddPreviewHotkey<T>(this T control, Keys key, Action action) where T : Control
        {
            control.PreviewKeyDown += (s, e) =>
            {
                if (e.KeyData == key)
                    e.IsInputKey = true;
            };

            control.KeyDown += (s, e) =>
            {
                if (e.KeyData == key)
                {
                    action();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            return control;
        }
    }
}