namespace App.WorldEditor.Editor.Views
{
    public interface IPrimitivesView : IUIElement
    {
        event Action<string>? ButtonClicked;

        void AddGroup(string name);
        void AddButton(string id, string text);
        void AddSeparator();
        void Clear();
    }
}