namespace App.WorldEditor.Editor.Views
{
    public interface IUIElement
    {
        public void Show();
        public void Hide();
        public bool IsVisible { get; }
    }
}