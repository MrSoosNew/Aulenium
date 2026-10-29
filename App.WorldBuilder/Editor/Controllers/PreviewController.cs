using App.WorldEditor.Editor.Forms;

namespace App.WorldEditor.Editor.Controllers
{
    public class PreviewController
    {
        public event Action<int, int>? SizeChanged;
        public event Action<Keys, bool>? KeyStateChanged;
        public event Action<float, float>? MouseMoved;
        public event Action<float>? MouseScrolled;
        public event Action<MouseButtons, bool>? MouseButtonChanged;

        private readonly PreviewForm form;

        public PreviewController(PreviewForm form)
        {
            this.form = form;

            form.SizeChanged += (w, h) => SizeChanged?.Invoke(w, h);
            form.KeyStateChanged += (k, p) => KeyStateChanged?.Invoke(k, p);
            form.MouseMoved += (dx, dy) => MouseMoved?.Invoke(dx, dy);
            form.MouseScrolled += d => MouseScrolled?.Invoke(d);
            form.MouseButtonChanged += (b, p) => MouseButtonChanged?.Invoke(b, p);
        }

        public void Show()
        {
            form.Show();
        }

        public void Hide()
        {
            form.Hide();
        }

        public bool IsVisible => form.IsVisible && form.WindowState != FormWindowState.Minimized;
        public bool IsPlaceholderVisible => form.IsPlaceholderVisible;
        public bool IsPreviewVisible => IsVisible && !IsPlaceholderVisible;

        public void Toggle()
        {
            if (!form.Visible || form.WindowState == FormWindowState.Minimized)
                Show();
            else
                Hide();
        }

        public (IntPtr Handle, int Width, int Height) GetRenderInfo()
        {
            return (form.Handle, form.Width, form.Height);
        }

        public void SetPlaceholderVisible(bool visible) => form.SetPlaceholderVisible(visible);

        public void CaptureMouse() => form.CaptureMouse();
        public void ReleaseMouse() => form.ReleaseMouse();
    }
}