using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Views;
using App.WorldEditor.Editor.Themes;
using App.WorldEditor.Editor.Extensions;

namespace App.WorldEditor.Editor.Panels
{
    public class HierarchyPanel : UserControl, IHierarchyView
    {
        private readonly ListView listView;
        private readonly Label headerLabel;
        private readonly ToolStrip toolStrip;
        private readonly UIFactory uiFactory;

        private const int IdColumnWidth = 80;
        private const int ComponentsColumnWidth = 250;
        private const int MaxComponentsToShow = 4;
        private const string NoWorld = "Нет выбора";

        public event Action<List<int>>? SelectionChanged;
        public event Action? CreateRequested;
        public event Action? DeleteRequested;
        public event Action? CopyRequested;
        public event Action? PasteRequested;

        public void Show() => Visible = true;
        public void Hide() => Visible = false;
        public bool IsVisible => Visible;

        public HierarchyPanel(EditorTheme theme)
        {
            uiFactory = new UIFactory(theme);
            listView = uiFactory.CreateListView(multiSelect: true);
            headerLabel = uiFactory.CreateLabel(NoWorld, bold: true);
            toolStrip = uiFactory.CreateToolStrip();

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Dock = DockStyle.Fill;

            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Создать", () => CreateRequested?.Invoke()));
            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Удалить", () => DeleteRequested?.Invoke()));
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Копировать", () => CopyRequested?.Invoke()));
            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Вставить", () => PasteRequested?.Invoke()));

            listView.Columns.Add("ID", IdColumnWidth);
            listView.Columns.Add("Компоненты", ComponentsColumnWidth);
            listView.SelectedIndexChanged += (s, e) => SelectionChanged?.Invoke(GetSelectedIds());

            listView
                .AddHotkey(Keys.Control | Keys.C, () => CopyRequested?.Invoke())
                .AddHotkey(Keys.Control | Keys.V, () => PasteRequested?.Invoke())
                .AddHotkey(Keys.Control | Keys.A, SelectAll)
                .AddHotkey(Keys.Delete, () => DeleteRequested?.Invoke());

            Controls.Add(listView);
            Controls.Add(toolStrip);
            Controls.Add(headerLabel);

            SetEnabled(false);
        }

        public void SetEnabled(bool enabled)
        {
            toolStrip.Enabled = enabled;
        }

        public void SetTitle(string title)
        {
            headerLabel.Text = title;
        }

        public void SetItems(IEnumerable<EntityModel> entities)
        {
            listView.Items.Clear();
            foreach (var entity in entities)
            {
                var item = new ListViewItem([entity.Id.ToString(), FormatComponents(entity.Components)])
                {
                    Tag = entity.Id
                };
                listView.Items.Add(item);
            }

            SetEnabled(true);
        }

        public void SelectItems(List<int> ids)
        {
            listView.SelectedItems.Clear();
            foreach (ListViewItem item in listView.Items)
            {
                if (item.Tag is int id && ids.Contains(id))
                    item.Selected = true;
            }
        }

        public List<int> GetSelectedIds()
        {
            return [.. listView.SelectedItems
                .Cast<ListViewItem>()
                .Where(i => i.Tag is int)
                .Select(i => (int)i.Tag!)];
        }

        public void ClearItems()
        {
            listView.Items.Clear();
            SetTitle(NoWorld);
        }

        private void SelectAll()
        {
            foreach (ListViewItem item in listView.Items)
                item.Selected = true;
        }

        private static string FormatComponents(List<string> components)
        {
            if (components.Count == 0)
                return "(нет)";

            var text = string.Join(", ", components.Take(MaxComponentsToShow));
            if (components.Count > MaxComponentsToShow)
                text += $" (+{components.Count - MaxComponentsToShow})";
            return text;
        }
    }
}