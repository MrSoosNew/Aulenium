using App.WorldEditor.Editor;

namespace App.WorldEditor
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var app = new EditorApp();
            app.Run();
        }
    }
}