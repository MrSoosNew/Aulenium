using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Controllers
{
    public class ResourcesController
    {
        private readonly IResourcesView view;

        public event Action<ResourceModel>? Selected;
        public event Action<ResourceModel>? DoubleClicked;
        public event Action? RefreshRequested;

        public ResourcesController(IResourcesView view)
        {
            this.view = view;

            view.ResourceSelected += r => Selected?.Invoke(r);
            view.ResourceDoubleClicked += r => DoubleClicked?.Invoke(r);
            view.RefreshRequested += () => RefreshRequested?.Invoke();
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

        public void SetResources(IEnumerable<ResourceModel> resources)
        {
            view.SetResources(resources);
        }
    }
}