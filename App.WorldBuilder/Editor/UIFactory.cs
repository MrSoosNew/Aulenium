using App.WorldEditor.Editor.Themes;

namespace App.WorldEditor.Editor
{
    public class UIFactory(EditorTheme theme)
    {
        public ToolStrip CreateToolStrip()
        {
            var strip = new ToolStrip { Dock = DockStyle.Top };
            theme.ApplyTo(strip);
            return strip;
        }

        public ToolStripButton CreateToolStripButton(string text, Action onClick)
        {
            var button = new ToolStripButton(text) { AutoSize = true };
            theme.ApplyTo(button);
            button.Click += (s, e) => onClick();
            return button;
        }

        public ToolStripDropDownButton CreateDropDownButton(string text, ContextMenuStrip menu)
        {
            var button = new ToolStripDropDownButton(text)
            {
                AutoSize = true,
                DropDown = menu
            };
            theme.ApplyTo(button);
            return button;
        }

        public ToolStripComboBox CreateCombo(string[] items, int defaultIndex = 0)
        {
            var combo = new ToolStripComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            combo.Items.AddRange(items);
            combo.SelectedIndex = defaultIndex;
            return combo;
        }

        public ComboBox CreateFilterCombo(string[] items, int defaultIndex = 0)
        {
            var combo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 150
            };
            combo.Items.AddRange(items);
            combo.SelectedIndex = defaultIndex;
            return combo;
        }

        public ListView CreateListView(bool multiSelect = true)
        {
            var listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = multiSelect,
                HideSelection = false,
                GridLines = false
            };
            theme.ApplyTo(listView);
            return listView;
        }

        public DataGridView CreateDataGridView()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                RowHeadersVisible = false,
                EditMode = DataGridViewEditMode.EditOnEnter,
                AllowUserToOrderColumns = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = theme.PanelColor,
            };
            theme.ApplyTo(grid);
            return grid;
        }

        public RichTextBox CreateReadOnlyTextBox()
        {
            var textBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = theme.ControlColor,
                ForeColor = theme.TextColor,
                Font = theme.MonospaceFont,
                WordWrap = false,
            };
            return textBox;
        }

        public Label CreateLabel(string text, bool bold = false)
        {
            var label = new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = theme.PanelColor,
                ForeColor = theme.TextColor,
                Padding = new Padding(5, 0, 0, 0),
                Font = new Font(theme.DefaultFont, bold ? FontStyle.Bold : FontStyle.Regular),
            };
            return label;
        }

        public Panel CreatePanel(Color? backColor = null)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backColor ?? theme.ControlColor,
            };
            return panel;
        }

        public Button CreateButton(string text, Action onClick)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                BackColor = theme.ControlColor,
                ForeColor = theme.TextColor,
                Font = theme.DefaultFont
            };
            button.FlatAppearance.BorderColor = theme.BorderColor;
            button.Click += (s, e) => onClick();
            return button;
        }

        public ContextMenuStrip CreateContextMenu()
        {
            var menu = new ContextMenuStrip();
            theme.ApplyTo(menu);
            return menu;
        }

        public ToolStripMenuItem CreateMenuItem(string text, Action onClick, object? tag = null)
        {
            var item = new ToolStripMenuItem(text) { Tag = tag };
            item.Click += (s, e) => onClick();
            return item;
        }

        public TableLayoutPanel CreateTableLayoutPanel(int columnCount = 1)
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columnCount,
                RowCount = 0,
                AutoScroll = true,
                Padding = new Padding(5),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
                BackColor = theme.PanelColor
            };

            for (int i = 0; i < columnCount; i++)
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columnCount));

            return panel;
        }

        public Label CreateHeaderLabel(string text)
        {
            var header = new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 25,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                ForeColor = theme.TextColor,
                Font = new Font(theme.DefaultFont, FontStyle.Bold),
                Padding = new Padding(5, 0, 0, 0),
                Margin = new Padding(0, 10, 0, 5)
            };
            return header;
        }

        public Label CreateSeparatorLabel()
        {
            var separator = new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 2,
                Margin = new Padding(0, 5, 0, 5)
            };
            return separator;
        }
    }
}