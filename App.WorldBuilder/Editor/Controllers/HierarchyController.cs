using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Controllers
{
    public class HierarchyController
    {
        private readonly IHierarchyView view;
        private List<int> selectedIds = [];

        private const string NoWorld = "Нет выбора";

        public event Action<List<int>>? SelectionChanged;
        public event Action? CreateRequested;
        public event Action? DeleteRequested;
        public event Action? CopyRequested;
        public event Action? PasteRequested;

        public HierarchyController(IHierarchyView view)
        {
            this.view = view;

            view.SelectionChanged += OnSelectionChanged;
            view.CreateRequested += () => CreateRequested?.Invoke();
            view.DeleteRequested += () => DeleteRequested?.Invoke();
            view.CopyRequested += () => CopyRequested?.Invoke();
            view.PasteRequested += () => PasteRequested?.Invoke();
        }

        public void Show() => view.Show();
        public void Hide() => view.Hide();
        public bool IsVisible => view.IsVisible;

        public void Toggle()
        {
            if (IsVisible)
                Hide();
            else
                Show();
        }

        public List<int> GetSelectedIds() => selectedIds;

        public void SetTitle(string title)
        {
            view.SetTitle(title);
        }

        public void SetEnabled(bool enable)
        {
            view.SetEnabled(enable);
        }

        public void SetItems(IEnumerable<EntityModel> entities)
        {
            view.SetItems(entities);
            SetEnabled(true);
        }

        public void Clear()
        {
            selectedIds.Clear();
            view.ClearItems();
            view.SetTitle(NoWorld);
            SetEnabled(false);
        }

        private void OnSelectionChanged(List<int> ids)
        {
            selectedIds = ids;
            SelectionChanged?.Invoke(ids);
        }
    }
}