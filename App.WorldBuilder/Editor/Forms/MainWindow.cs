using App.WorldEditor.Editor.Panels;
using App.WorldEditor.Editor.Themes;

namespace App.WorldEditor.Editor.Forms
{
    public class MainWindow : Form
    {
        private readonly EditorTheme theme;

        private SplitContainer? mainSplit;
        private SplitContainer? leftSplit;
        private SplitContainer? leftBottomSplit;
        private SplitContainer? rightSplit;

        public MainWindow(
            EditorTheme theme,
            HierarchyPanel hierarchy,
            PrimitivesPanel primitives,
            InspectorPanel inspector,
            ResourcesPanel resources,
            ConsolePanel console)
        {
            this.theme = theme;

            InitializeForm();
            InitializeLayout(hierarchy, primitives, inspector, resources, console);
        }

        private void InitializeForm()
        {
            Text = "Aulenium World Editor";
            Size = new Size(1920, 1080);
            MinimumSize = new Size(1200, 700);
            StartPosition = FormStartPosition.CenterScreen;
            theme.ApplyTo(this);
        }

        private void InitializeLayout(
            HierarchyPanel hierarchy,
            PrimitivesPanel primitives,
            InspectorPanel inspector,
            ResourcesPanel resources,
            ConsolePanel console)
        {
            leftBottomSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterWidth = theme.SplitterWidth,
                BackColor = theme.PanelColor,
            };
            leftBottomSplit.Panel1.Controls.Add(primitives);
            leftBottomSplit.Panel2.Controls.Add(resources);

            leftSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterWidth = theme.SplitterWidth,
                BackColor = theme.PanelColor,
            };
            leftSplit.Panel1.Controls.Add(hierarchy);
            leftSplit.Panel2.Controls.Add(leftBottomSplit);

            rightSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterWidth = theme.SplitterWidth,
                BackColor = theme.PanelColor,
            };
            rightSplit.Panel1.Controls.Add(inspector);
            rightSplit.Panel2.Controls.Add(console);

            mainSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = theme.SplitterWidth,
                BackColor = theme.PanelColor,
            };
            mainSplit.Panel1.Controls.Add(leftSplit);
            mainSplit.Panel2.Controls.Add(rightSplit);

            Controls.Add(mainSplit);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (mainSplit != null &&
                leftSplit != null &&
                leftBottomSplit != null &&
                rightSplit != null)
            {
                mainSplit.SplitterDistance = (int)(mainSplit.Width * 0.20);
                rightSplit.SplitterDistance = (int)(rightSplit.Height * 0.65);

                this.PerformLayout();

                leftSplit.SplitterDistance = (int)(leftSplit.Height * 0.50);

                this.PerformLayout();

                leftBottomSplit.SplitterDistance = (int)(leftBottomSplit.Height * 0.40);
            }
        }
    }
}