using App.WorldEditor.Editor.Models;

namespace App.WorldEditor.Editor.Modules
{
    public abstract class ModuleBase
    {
        protected readonly EditorContext Context;
        protected readonly Action<string, LogLevel>? Logger;

        protected ModuleBase(EditorContext context, Action<string, LogLevel>? logger)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            Logger = logger;
        }

        protected void Log(string message, LogLevel level)
        {
            Logger?.Invoke(message, level);
        }

        protected void LogInfo(string message) => Log(message, LogLevel.Info);
        protected void LogWarning(string message) => Log(message, LogLevel.Warning);
        protected void LogError(string message) => Log(message, LogLevel.Error);
    }
}