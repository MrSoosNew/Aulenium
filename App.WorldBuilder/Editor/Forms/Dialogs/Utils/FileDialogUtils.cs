using Vortice.Direct3D11;

namespace App.WorldEditor.Editor.Forms.Dialogs.Utils
{
    public static class FileDialogUtils
    {
        public static string? ShowOpenDialog(string title, string filter, string defaultExtension, IWin32Window? owner = null)
        {
            using var dialog = new OpenFileDialog
            {
                Title = title,
                Filter = filter,
                DefaultExt = defaultExtension
            };

            return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.FileName : null;
        }

        public static string? ShowSaveDialog(string title, string filter, string defaultExtension, string? defaultFileName = null, IWin32Window? owner = null)
        {
            using var dialog = new SaveFileDialog
            {
                Title = title,
                Filter = filter,
                DefaultExt = defaultExtension,
                FileName = defaultFileName ?? string.Empty
            };

            return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.FileName : null;
        }

        public static string? ShowInputeDialog(string title, string prompt)
        {
            using var dialog = new InputDialog { };

            (bool success, string input) = dialog.ShowDialog(title, prompt);

            return success && !string.IsNullOrWhiteSpace(input) ? input : null;
        }
    }
}