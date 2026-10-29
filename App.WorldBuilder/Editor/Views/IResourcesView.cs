using App.WorldEditor.Editor.Models;

namespace App.WorldEditor.Editor.Views
{
    public interface IResourcesView : IUIElement
    {
        event Action<ResourceModel>? ResourceSelected;
        event Action<ResourceModel>? ResourceDoubleClicked;
        event Action? RefreshRequested;

        void SetResources(IEnumerable<ResourceModel> resources);
    }
}