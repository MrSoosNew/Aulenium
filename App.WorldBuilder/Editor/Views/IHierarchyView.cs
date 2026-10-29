using App.WorldEditor.Editor.Models;

namespace App.WorldEditor.Editor.Views
{
    public interface IHierarchyView
    {
        event Action<List<int>>? SelectionChanged;
        event Action? CreateRequested;
        event Action? DeleteRequested;
        event Action? CopyRequested;
        event Action? PasteRequested;

        void SetEnabled(bool enabled);
        void SetTitle(string title);
        void SetItems(IEnumerable<EntityModel> entities);
        void SelectItems(List<int> ids);
        List<int> GetSelectedIds();
        void ClearItems();
        void Show();
        void Hide();
        bool IsVisible { get; }
    }
}