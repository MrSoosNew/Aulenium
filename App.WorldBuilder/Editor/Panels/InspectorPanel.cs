using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Parsers;
using App.WorldEditor.Editor.Themes;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Panels
{
    public class InspectorPanel : UserControl, IInspectorView
    {
        private readonly DataGridView grid;
        private readonly ToolStripDropDownButton addButton;
        private readonly ToolStrip toolStrip;
        private readonly ContextMenuStrip addComponentMenu;
        private readonly Label headerLabel;
        private readonly UIFactory uiFactory;

        private const string NoEntity = "Нет выбора";
        private const string NoFields = "нет полей";
        private const string NoType = "-";
        private const string NoValue = "-";
        private const int ComponentBorderThickness = 2;

        public event Action<string, string, string>? ValueEdited;
        public event Action<Type>? AddComponentRequested;
        public event Action<string>? RemoveComponentRequested;
        public event Action? RemoveAllComponentsRequested;

        public void Show() => Visible = true;
        public void Hide() => Visible = false;
        public bool IsVisible => Visible;

        public InspectorPanel(EditorTheme theme)
        {
            uiFactory = new UIFactory(theme);
            grid = uiFactory.CreateDataGridView();
            headerLabel = uiFactory.CreateLabel(NoEntity, bold: true);
            addComponentMenu = uiFactory.CreateContextMenu();
            addButton = uiFactory.CreateDropDownButton("Добавить компонент", addComponentMenu);
            toolStrip = uiFactory.CreateToolStrip();

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Dock = DockStyle.Fill;

            grid.Columns.Add("Component", "Компонент");
            grid.Columns.Add("Field", "Поле");
            grid.Columns.Add("Type", "Тип");
            grid.Columns.Add("Value", "Значение");

            foreach (DataGridViewColumn column in grid.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

            grid.Columns[0].ReadOnly = true;
            grid.Columns[1].ReadOnly = true;
            grid.Columns[2].ReadOnly = true;

            grid.CellBeginEdit += OnCellBeginEdit;
            grid.CellEndEdit += OnCellEndEdit;
            grid.RowPostPaint += OnRowPostPaint;

            toolStrip.Items.Add(addButton);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Удалить компонент", OnRemoveComponent));
            toolStrip.Items.Add(uiFactory.CreateToolStripButton("Удалить все", OnAllComponentsRemove));

            Controls.Add(grid);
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

        public void ShowEntity(int entityId, IEnumerable<ComponentModel> components)
        {
            grid.Rows.Clear();

            foreach (var component in components)
            {
                if (component.Fields.Count == 0)
                {
                    var rowIndex = grid.Rows.Add(component.Name, NoFields, NoType, NoValue);
                    grid.Rows[rowIndex].Cells[3].ReadOnly = true;
                }
                else
                {
                    var firstField = component.Fields[0];
                    grid.Rows.Add(component.Name, firstField.Name, firstField.Type.Name, firstField.Value);

                    for (int i = 1; i < component.Fields.Count; i++)
                    {
                        var field = component.Fields[i];
                        grid.Rows.Add("", field.Name, field.Type.Name, field.Value);
                    }
                }
            }

            grid.Invalidate();
        }

        public void UpdateValues(IEnumerable<ComponentModel> components)
        {
            var componentList = components.ToList();
            if (componentList.Count == 0)
                return;

            int rowIndex = 0;
            foreach (var component in componentList)
            {
                if (component.Fields.Count == 0)
                {
                    rowIndex++;
                    continue;
                }

                foreach (var field in component.Fields)
                {
                    if (rowIndex >= grid.Rows.Count)
                        break;

                    var cell = grid.Rows[rowIndex].Cells[3];
                    var newValue = field.Value;

                    if (cell.Value?.ToString() != newValue && !grid.IsCurrentCellInEditMode)
                        cell.Value = newValue;

                    rowIndex++;
                }
            }
        }

        public void SetAvailableComponentTypes(IEnumerable<Type> types)
        {
            addComponentMenu.Items.Clear();

            foreach (var type in types.OrderBy(t => t.Name))
                addComponentMenu.Items.Add(uiFactory.CreateMenuItem(type.Name, () => AddComponentRequested?.Invoke(type), type));
        }

        public void Clear()
        {
            grid.Rows.Clear();
            addComponentMenu.Items.Clear();
            SetTitle(NoEntity);
        }

        private void OnRemoveComponent()
        {
            if (grid.CurrentRow == null)
                return;

            var componentName = GetComponentNameForRow(grid.CurrentRow.Index);
            if (string.IsNullOrEmpty(componentName))
                return;

            RemoveComponentRequested?.Invoke(componentName);
        }

        private void OnAllComponentsRemove()
        {
            RemoveAllComponentsRequested?.Invoke();
        }

        private void OnCellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex >= 0)
            {
                var cell = grid.Rows[e.RowIndex].Cells[3];
                cell.Tag = cell.Value?.ToString();
            }
        }

        private void OnCellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 3)
                return;

            var row = grid.Rows[e.RowIndex];
            var cell = row.Cells[3];

            if (row.Cells[1].Value?.ToString() == NoFields)
            {
                cell.Value = NoValue;
                return;
            }

            var componentName = GetComponentNameForRow(e.RowIndex);
            var fieldName = row.Cells[1].Value?.ToString();
            var newText = cell.Value?.ToString();
            var oldValue = cell.Tag?.ToString();

            if (string.IsNullOrEmpty(componentName) || string.IsNullOrEmpty(fieldName) || newText == null)
                return;

            if (newText == oldValue)
                return;

            ValueEdited?.Invoke(componentName, fieldName, newText);
        }

        private void OnRowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count)
                return;

            if (!IsLastRowOfComponent(e.RowIndex))
                return;

            using var pen = new Pen(Color.Gray, ComponentBorderThickness);
            var bottom = e.RowBounds.Bottom - (ComponentBorderThickness / 2);
            e.Graphics.DrawLine(pen, e.RowBounds.Left, bottom, e.RowBounds.Right, bottom);
        }

        private string GetComponentNameForRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
                return "";

            for (int i = rowIndex; i >= 0; i--)
            {
                var componentName = grid.Rows[i].Cells[0].Value?.ToString();
                if (!string.IsNullOrEmpty(componentName))
                    return componentName;
            }

            return "";
        }

        private bool IsLastRowOfComponent(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
                return false;

            if (rowIndex == grid.Rows.Count - 1)
                return true;

            var nextRowComponentName = grid.Rows[rowIndex + 1].Cells[0].Value?.ToString();
            return !string.IsNullOrEmpty(nextRowComponentName);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Delete:
                    if (!grid.IsCurrentCellInEditMode)
                    {
                        OnRemoveComponent();
                        return true;
                    }
                    break;

                case Keys.Control | Keys.Shift | Keys.Delete:
                    if (!grid.IsCurrentCellInEditMode)
                    {
                        OnAllComponentsRemove();
                        return true;
                    }
                    break;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}