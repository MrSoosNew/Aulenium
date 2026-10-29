using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Themes;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Panels
{
    public class ConsolePanel : UserControl, IConsoleView
    {
        private readonly RichTextBox logBox;
        private readonly ToolStripComboBox filterCombo;
        private readonly UIFactory uiFactory;

        public event Action? ClearRequested;
        public event Action? SaveRequested;
        public event Action<LogLevel>? FilterChanged;

        public void Show() => Visible = true;
        public void Hide() => Visible = false;
        public bool IsVisible => Visible;
        
        public ConsolePanel(EditorTheme theme)
        {
            uiFactory = new UIFactory(theme);
            logBox = uiFactory.CreateReadOnlyTextBox();
            filterCombo = uiFactory.CreateCombo(["Все", "Информация", "Предупреждения", "Ошибки"]);

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Dock = DockStyle.Fill;

            var toolStrip = uiFactory.CreateToolStrip();
            toolStrip.Items.Add(new ToolStripLabel("Фильтр:"));
            toolStrip.Items.Add(filterCombo);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Очистить", () => ClearRequested?.Invoke()));
            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Сохранить...", () => SaveRequested?.Invoke()));

            filterCombo.SelectedIndexChanged += OnFilterChanged;

            Controls.Add(logBox);
            Controls.Add(toolStrip);
        }

        public void AppendLog(string text, Color color)
        {
            logBox.SelectionStart = logBox.TextLength;
            logBox.SelectionLength = 0;
            logBox.SelectionColor = color;
            logBox.AppendText(text);
            logBox.SelectionColor = logBox.ForeColor;
            logBox.ScrollToCaret();
        }

        public void ClearLogs()
        {
            logBox.Clear();
        }

        private void OnFilterChanged(object? sender, EventArgs e)
        {
            var level = filterCombo.SelectedIndex switch
            {
                1 => LogLevel.Info,
                2 => LogLevel.Warning,
                3 => LogLevel.Error,
                _ => LogLevel.Info
            };
            FilterChanged?.Invoke(level);
        }
    }
}