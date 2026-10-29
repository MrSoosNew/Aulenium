namespace App.WorldEditor.Editor.Views
{
    public interface IPreviewView : IUIElement
    {
        event Action<int, int>? SizeChanged;
        event Action<Keys, bool>? KeyStateChanged;
        event Action<float, float>? MouseMoved;
        event Action<float>? MouseScrolled;
        event Action<MouseButtons, bool>? MouseButtonChanged;

        bool IsVisible { get; }
        bool IsPlaceholderVisible { get; }
        IntPtr Handle { get; }
        int Width { get; }
        int Height { get; }

        void SetPlaceholderVisible(bool visible);
        void CaptureMouse();
        void ReleaseMouse();
    }
}