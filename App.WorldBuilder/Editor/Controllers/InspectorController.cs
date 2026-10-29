using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Controllers
{
    public class InspectorController
    {
        private readonly IInspectorView view;
        private int currentEntityId = -1;

        public event Action<string, string, string>? ValueChanged;
        public event Action<Type>? AddRequested;
        public event Action<string>? RemoveRequested;
        public event Action? RemoveAllRequested;

        public InspectorController(IInspectorView view)
        {
            this.view = view;

            view.ValueEdited += (component, field, text) => ValueChanged?.Invoke(component, field, text);
            view.AddComponentRequested += type => AddRequested?.Invoke(type);
            view.RemoveComponentRequested += name => RemoveRequested?.Invoke(name);
            view.RemoveAllComponentsRequested += () => RemoveAllRequested?.Invoke();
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

        public int GetSelectedEntityId() => currentEntityId;

        public void SetTitle(string title)
        {
            view.SetTitle(title);
        }

        public void SetEnabled(bool enable)
        {
            view.SetEnabled(enable);
        }

        public void ShowEntity(int entityId, IEnumerable<ComponentModel> components)
        {
            currentEntityId = entityId;
            view.SetTitle($"Entity_{entityId}:");
            view.ShowEntity(entityId, components);
            SetEnabled(true);
        }

        public void UpdateValues(IEnumerable<ComponentModel> components)
        {
            view.UpdateValues(components);
        }

        public void SetAvailableComponentTypes(IEnumerable<Type> types)
        {
            view.SetAvailableComponentTypes(types);
        }

        public void Clear()
        {
            currentEntityId = -1;
            view.Clear();
            SetEnabled(false);
        }
    }
}