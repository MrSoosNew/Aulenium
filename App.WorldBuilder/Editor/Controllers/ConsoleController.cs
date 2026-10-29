using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Controllers
{
    public class ConsoleController
    {
        private readonly IConsoleView view;
        private readonly Control uiControl;
        private readonly List<LogModel> allLogs = [];
        private readonly object logLock = new();
        private LogLevel currentFilter = LogLevel.Info;

        public event Action? SaveRequested;

        public ConsoleController(IConsoleView view, Control uiControl)
        {
            this.view = view;
            this.uiControl = uiControl;

            view.ClearRequested += OnClearRequested;
            view.FilterChanged += OnFilterChanged;
            view.SaveRequested += () => SaveRequested?.Invoke();
        }

        public void Show() => view.Show();
        public void Hide() => view.Hide();
        public bool IsVisible => view.IsVisible;

        public void Toggle()
        {
            if (IsVisible)
                Hide();
            else
                Show();
        }

        public void AddLog(string message, LogLevel level)
        {
            var entry = new LogModel(DateTime.Now, level, message);

            lock (logLock)
            {
                allLogs.Add(entry);
            }

            if (ShouldDisplay(entry.Level))
            {
                var formattedText = FormatLog(entry);
                var color = GetColor(entry.Level);

                // Маршалинг в UI-поток
                if (uiControl.InvokeRequired)
                {
                    uiControl.BeginInvoke(new Action(() => view.AppendLog(formattedText, color)));
                }
                else
                {
                    view.AppendLog(formattedText, color);
                }
            }
        }

        public void AddInfoLog(string message)
        {
            AddLog(message, LogLevel.Info);
        }

        public void AddWarningLog(string message)
        {
            AddLog(message, LogLevel.Warning);
        }

        public void AddErrorLog(string message)
        {
            AddLog(message, LogLevel.Error);
        }

        public IReadOnlyList<LogModel> GetAllLogs()
        {
            lock (logLock)
            {
                return allLogs.ToList();
            }
        }

        private void OnClearRequested()
        {
            lock (logLock)
            {
                allLogs.Clear();
            }

            if (uiControl.InvokeRequired)
            {
                uiControl.BeginInvoke(new Action(() => view.ClearLogs()));
            }
            else
            {
                view.ClearLogs();
            }
        }

        private void OnFilterChanged(LogLevel level)
        {
            currentFilter = level;
            RefreshView();
        }

        private void RefreshView()
        {
            List<LogModel> logsToDisplay;
            lock (logLock)
            {
                logsToDisplay = allLogs.Where(e => ShouldDisplay(e.Level)).ToList();
            }

            if (uiControl.InvokeRequired)
            {
                uiControl.BeginInvoke(new Action(() =>
                {
                    view.ClearLogs();
                    foreach (var entry in logsToDisplay)
                        view.AppendLog(FormatLog(entry), GetColor(entry.Level));
                }));
            }
            else
            {
                view.ClearLogs();
                foreach (var entry in logsToDisplay)
                    view.AppendLog(FormatLog(entry), GetColor(entry.Level));
            }
        }

        private bool ShouldDisplay(LogLevel level)
        {
            return currentFilter == LogLevel.Info || level >= currentFilter;
        }

        private static string FormatLog(LogModel entry)
        {
            var prefix = entry.Level switch
            {
                LogLevel.Info => "[INFO]",
                LogLevel.Warning => "[WARN]",
                LogLevel.Error => "[ERROR]",
                _ => "[LOG]"
            };
            return $"{entry.Timestamp:HH:mm:ss} {prefix} {entry.Message}\n";
        }

        private static Color GetColor(LogLevel level) => level switch
        {
            LogLevel.Info => Color.LightGray,
            LogLevel.Warning => Color.Yellow,
            LogLevel.Error => Color.Red,
            _ => Color.White
        };
    }
}