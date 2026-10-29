using App.WorldEditor.Editor.Models;

namespace App.WorldEditor.Editor.Views
{
    public interface IConsoleView : IUIElement
    {
        event Action? ClearRequested;
        event Action? SaveRequested;
        event Action<LogLevel>? FilterChanged;

        void AppendLog(string text, Color color);
        void ClearLogs();
    }
}