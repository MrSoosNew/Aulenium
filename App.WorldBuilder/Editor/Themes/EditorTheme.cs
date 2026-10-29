namespace App.WorldEditor.Editor.Themes
{
    public class EditorTheme
    {
        // Основные цвета
        public Color BackgroundColor { get; set; } = Color.FromArgb(45, 45, 48);
        public Color PanelColor { get; set; } = Color.FromArgb(37, 37, 38);
        public Color ControlColor { get; set; } = Color.FromArgb(30, 30, 30);
        public Color ButtonColor { get; set; } = Color.FromArgb(62, 62, 64);
        public Color ButtonHoverColor { get; set; } = Color.FromArgb(80, 80, 82);
        public Color TextColor { get; set; } = Color.White;
        public Color SecondaryTextColor { get; set; } = Color.FromArgb(180, 180, 180);
        public Color BorderColor { get; set; } = Color.FromArgb(60, 60, 60);

        // Размеры
        public int ToolbarHeight { get; set; } = 30;
        public int SplitterWidth { get; set; } = 4;
        public Padding ButtonPadding { get; set; } = new Padding(8, 2, 8, 2);

        // Шрифты
        public Font DefaultFont { get; set; } = new Font("Segoe UI", 9f);
        public Font MonospaceFont { get; set; } = new Font("Consolas", 9f);
        public Font HeaderFont { get; set; } = new Font("Segoe UI", 9f, FontStyle.Bold);

        public void ApplyTo(Control control)
        {
            control.BackColor = control is Form ? BackgroundColor : PanelColor;
            control.ForeColor = TextColor;
            control.Font = DefaultFont;
        }

        public void ApplyTo(Form form)
        {
            form.BackColor = BackgroundColor;
            form.ForeColor = TextColor;
            form.Font = DefaultFont;
        }

        public void ApplyTo(DataGridView grid)
        {
            grid.BackgroundColor = ControlColor;
            grid.DefaultCellStyle.BackColor = ControlColor;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = ButtonHoverColor;
            grid.DefaultCellStyle.SelectionForeColor = TextColor;
            grid.ColumnHeadersDefaultCellStyle.BackColor = ButtonColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextColor;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = BorderColor;
            grid.Font = DefaultFont;
        }

        public void ApplyTo(ListView listView)
        {
            listView.BackColor = ControlColor;
            listView.ForeColor = TextColor;
            listView.Font = DefaultFont;
        }

        public void ApplyTo(TreeView treeView)
        {
            treeView.BackColor = ControlColor;
            treeView.ForeColor = TextColor;
            treeView.Font = DefaultFont;
        }

        public void ApplyTo(ToolStrip toolStrip)
        {
            toolStrip.BackColor = BackgroundColor;
            toolStrip.ForeColor = TextColor;
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.Font = DefaultFont;
        }

        public void ApplyTo(Label label, bool isHeader = false)
        {
            label.BackColor = Color.Transparent;
            label.ForeColor = TextColor;
            label.Font = isHeader ? HeaderFont : DefaultFont;
        }

        public void ApplyTo(TextBox textBox)
        {
            textBox.BackColor = ControlColor;
            textBox.ForeColor = TextColor;
            textBox.Font = DefaultFont;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        public void ApplyTo(RichTextBox richTextBox)
        {
            richTextBox.BackColor = ControlColor;
            richTextBox.ForeColor = TextColor;
            richTextBox.Font = MonospaceFont;
            richTextBox.BorderStyle = BorderStyle.None;
        }

        public void ApplyTo(ComboBox comboBox)
        {
            comboBox.BackColor = ControlColor;
            comboBox.ForeColor = TextColor;
            comboBox.Font = DefaultFont;
            comboBox.FlatStyle = FlatStyle.Flat;
        }

        public void ApplyTo(Button button)
        {
            button.BackColor = ButtonColor;
            button.ForeColor = TextColor;
            button.Font = DefaultFont;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = BorderColor;
            button.FlatAppearance.MouseOverBackColor = ButtonHoverColor;
        }

        public void ApplyTo(ToolStripItem item)
        {
            item.BackColor = BackgroundColor;
            item.ForeColor = TextColor;
            item.Font = DefaultFont;
        }

        public void ApplyTo(ToolStripMenuItem menuItem)
        {
            menuItem.BackColor = BackgroundColor;
            menuItem.ForeColor = TextColor;
            menuItem.Font = DefaultFont;
        }

        public void ApplyTo(ToolStripComboBox comboBox)
        {
            comboBox.BackColor = ControlColor;
            comboBox.ForeColor = TextColor;
            comboBox.Font = DefaultFont;
            comboBox.FlatStyle = FlatStyle.Flat;
        }

        public void ApplyTo(ToolStripLabel label)
        {
            label.ForeColor = TextColor;
            label.Font = DefaultFont;
        }

        public void ApplyTo(ToolStripButton button)
        {
            button.ForeColor = TextColor;
            button.BackColor = ButtonColor;
            button.Font = DefaultFont;
            button.Padding = ButtonPadding;
        }
    }
}