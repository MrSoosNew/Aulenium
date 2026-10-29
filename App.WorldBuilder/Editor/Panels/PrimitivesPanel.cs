using App.WorldEditor.Editor.Themes;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Panels
{
    public class PrimitivesPanel : UserControl, IPrimitivesView
    {
        private readonly TableLayoutPanel container;
        private readonly UIFactory uiFactory;

        public event Action<string>? ButtonClicked;

        public PrimitivesPanel(EditorTheme theme)
        {
            uiFactory = new UIFactory(theme);
            container = uiFactory.CreateTableLayoutPanel(columnCount: 1);

            Dock = DockStyle.Fill;
            Controls.Add(container);
        }

        public void Show() => Visible = true;
        public void Hide() => Visible = false;
        public bool IsVisible => Visible;

        public void AddGroup(string name)
        {
            var header = uiFactory.CreateHeaderLabel(name);
            AddControl(header);
        }

        public void AddButton(string id, string text)
        {
            var button = uiFactory.CreateButton(text, () => ButtonClicked?.Invoke(id));
            button.Dock = DockStyle.Top;
            button.AutoSize = false;
            button.Height = 30;
            button.Tag = id;
            button.Margin = new Padding(5, 2, 5, 2);

            AddControl(button);
        }

        public void AddSeparator()
        {
            var separator = uiFactory.CreateSeparatorLabel();
            AddControl(separator);
        }

        public void Clear()
        {
            container.Controls.Clear();
            container.RowStyles.Clear();
            container.RowCount = 0;
        }

        private void AddControl(Control control)
        {
            container.RowCount++;
            container.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            container.Controls.Add(control, 0, container.RowCount - 1);
        }
    }
}