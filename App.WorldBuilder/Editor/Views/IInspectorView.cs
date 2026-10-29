using App.WorldEditor.Editor.Models;

namespace App.WorldEditor.Editor.Views
{
    public interface IInspectorView : IUIElement
    {
        event Action<string, string, string>? ValueEdited;
        event Action<Type>? AddComponentRequested;
        event Action<string>? RemoveComponentRequested;
        event Action? RemoveAllComponentsRequested;

        void SetEnabled(bool enabled);
        void SetTitle(string title);
        void ShowEntity(int entityId, IEnumerable<ComponentModel> components);
        void UpdateValues(IEnumerable<ComponentModel> components);
        void SetAvailableComponentTypes(IEnumerable<Type> types);
        void Clear();
    }
}