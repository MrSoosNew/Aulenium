using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Themes;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Panels
{
    public class ResourcesPanel : UserControl, IResourcesView
    {
        private readonly ListView resourcesList;
        private readonly ComboBox typeFilter;
        private readonly UIFactory uiFactory;

        private List<ResourceModel> displayedResources = [];

        public event Action<ResourceModel>? ResourceSelected;
        public event Action<ResourceModel>? ResourceDoubleClicked;
        public event Action? RefreshRequested;
        public event Action<string>? FilterChanged;

        public void Show() => Visible = true;
        public void Hide() => Visible = false;
        public bool IsVisible => Visible;

        public ResourcesPanel(EditorTheme theme)
        {
            uiFactory = new UIFactory(theme);
            resourcesList = uiFactory.CreateListView(multiSelect: false);
            typeFilter = uiFactory.CreateFilterCombo(["Все типы"]);

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Dock = DockStyle.Fill;

            var toolStrip = uiFactory.CreateToolStrip();
            toolStrip.Items.Add(new ToolStripLabel("Фильтр:"));
            toolStrip.Items.Add(new ToolStripControlHost(typeFilter));
            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Обновить", () => RefreshRequested?.Invoke()));

            resourcesList.Columns.Add("Имя", 200);
            resourcesList.Columns.Add("Тип", 100);
            resourcesList.Columns.Add("Путь", 350);
            resourcesList.SelectedIndexChanged += OnResourceSelected;
            resourcesList.MouseDoubleClick += OnResourceDoubleClicked;

            typeFilter.SelectedIndexChanged += OnFilterChanged;

            Controls.Add(resourcesList);
            Controls.Add(toolStrip);
        }

        public void SetResources(IEnumerable<ResourceModel> resources)
        {
            displayedResources = [.. resources];
            RenderResources(displayedResources);
        }

        public void SetFilterOptions(IEnumerable<string> types)
        {
            var selected = typeFilter.SelectedItem?.ToString();
            typeFilter.Items.Clear();
            typeFilter.Items.Add("Все типы");

            foreach (var type in types.OrderBy(t => t))
                typeFilter.Items.Add(type);

            if (selected != null && typeFilter.Items.Contains(selected))
                typeFilter.SelectedItem = selected;
            else
                typeFilter.SelectedIndex = 0;
        }

        private void RenderResources(IEnumerable<ResourceModel> resources)
        {
            resourcesList.Items.Clear();
            foreach (var resource in resources)
            {
                var item = new ListViewItem([resource.Name, resource.Type, resource.Path])
                {
                    Tag = resource
                };
                resourcesList.Items.Add(item);
            }
        }

        private void OnFilterChanged(object? sender, EventArgs e)
        {
            var selectedType = typeFilter.SelectedItem?.ToString() ?? "Все типы";
            FilterChanged?.Invoke(selectedType);
        }

        private void OnResourceSelected(object? sender, EventArgs e)
        {
            if (resourcesList.SelectedItems.Count > 0 &&
                resourcesList.SelectedItems[0].Tag is ResourceModel resource)
            {
                ResourceSelected?.Invoke(resource);
            }
        }

        private void OnResourceDoubleClicked(object? sender, EventArgs e)
        {
            if (resourcesList.SelectedItems.Count > 0 &&
                resourcesList.SelectedItems[0].Tag is ResourceModel resource)
            {
                ResourceDoubleClicked?.Invoke(resource);
            }
        }
    }
}