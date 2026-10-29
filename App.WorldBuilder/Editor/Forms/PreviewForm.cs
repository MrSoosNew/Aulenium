using App.WorldEditor.Editor.Themes;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Forms
{
    public class PreviewForm : Form, IPreviewView
    {
        public new event Action<int, int>? SizeChanged;
        public event Action<Keys, bool>? KeyStateChanged;
        public event Action<float, float>? MouseMoved;
        public event Action<float>? MouseScrolled;
        public event Action<MouseButtons, bool>? MouseButtonChanged;

        private readonly Label placeholderLabel;
        private readonly EditorTheme theme;
        private Point lastMousePosition;

        public PreviewForm(EditorTheme theme)
        {
            this.theme = theme;
            placeholderLabel = CreatePlaceholderLabel(theme);

            InitializeForm();
        }

        public new bool IsVisible => Visible;
        public bool IsPlaceholderVisible => placeholderLabel.Visible;
        public new IntPtr Handle => base.Handle;
        public new int Width => ClientSize.Width;
        public new int Height => ClientSize.Height;

        private void InitializeForm()
        {
            Text = "Превью сцены";
            FormBorderStyle = FormBorderStyle.Sizable;
            ShowInTaskbar = true;
            BackColor = theme.ControlColor;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(400, 300);

            Controls.Add(placeholderLabel);

            base.Resize += OnResized;

            FormClosing += OnFormClosing;

            MouseEnter += (s, e) => Focus();
            MouseDown += OnMouseDown;
            MouseUp += OnMouseUp;
            MouseMove += OnMouseMove;
            MouseWheel += OnMouseWheel;

            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;

            SetStyle(ControlStyles.Selectable, true);
            SetStyle(ControlStyles.UserPaint, false);
            SetStyle(ControlStyles.AllPaintingInWmPaint, false);
            SetStyle(ControlStyles.DoubleBuffer, false);
        }

        private void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        public new void Show()
        {
            base.Show();
            WindowState = FormWindowState.Normal;
        }

        public new void Hide()
        {
            WindowState = FormWindowState.Minimized;
        }

        public void SetPlaceholderVisible(bool visible)
        {
            placeholderLabel.Visible = visible;

            if (!visible)
                placeholderLabel.SendToBack();
            else
                placeholderLabel.BringToFront();
        }

        public void CaptureMouse() => Capture = true;
        public void ReleaseMouse() => Capture = false;

        private void OnResized(object? sender, EventArgs e)
        {
            SizeChanged?.Invoke(ClientSize.Width, ClientSize.Height);
        }

        private static Label CreatePlaceholderLabel(EditorTheme theme)
        {
            return new Label
            {
                Text = "Превью недоступно",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = theme.SecondaryTextColor,
                BackColor = Color.Transparent,
            };
        }

        private void OnMouseDown(object? sender, MouseEventArgs e)
        {
            Focus();
            MouseButtonChanged?.Invoke(e.Button, true);

            if (e.Button == MouseButtons.Right)
                CaptureMouse();
        }

        private void OnMouseUp(object? sender, MouseEventArgs e)
        {
            MouseButtonChanged?.Invoke(e.Button, false);

            if (e.Button == MouseButtons.Right)
                ReleaseMouse();
        }

        private void OnMouseMove(object? sender, MouseEventArgs e)
        {
            var dx = e.X - lastMousePosition.X;
            var dy = e.Y - lastMousePosition.Y;
            lastMousePosition = e.Location;

            if (dx != 0 || dy != 0)
                MouseMoved?.Invoke(dx, dy);
        }

        private void OnMouseWheel(object? sender, MouseEventArgs e)
        {
            MouseScrolled?.Invoke(e.Delta / 120f);
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            KeyStateChanged?.Invoke(e.KeyCode, true);
        }

        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            KeyStateChanged?.Invoke(e.KeyCode, false);
        }
    }
}