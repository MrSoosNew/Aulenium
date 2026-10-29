using App.WorldEditor.Editor.Controllers;
using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Modules;
using Core.Resource.Utilities;

namespace App.WorldEditor.Editor.Binders
{
    public class ResourceBinder : IControlBinder
    {
        private readonly ResourceModule resourceModule;
        private readonly ResourcesController resourcesController;
        private readonly ConsoleController consoleController;

        public event Action<string>? LoadWorldRequested;

        public ResourceBinder(
            ResourceModule resourceModule,
            ResourcesController resourcesController,
            ConsoleController consoleController)
        {
            this.resourceModule = resourceModule ?? throw new ArgumentNullException(nameof(resourceModule));
            this.resourcesController = resourcesController ?? throw new ArgumentNullException(nameof(resourcesController));
            this.consoleController = consoleController ?? throw new ArgumentNullException(nameof(consoleController));
        }

        public void BindAll()
        {
            resourcesController.Selected += OnResourceSelected;
            resourcesController.DoubleClicked += OnResourceDoubleClicked;
            resourcesController.RefreshRequested += OnResourcesRefreshRequested;
        }

        public void UpdateResources()
        {
            resourceModule.RefreshResources();
            var resources = resourceModule.GetResources();
            resourcesController.SetResources(resources);
        }

        private void OnResourceSelected(ResourceModel resource)
        {
            consoleController.AddLog($"Выбран ресурс: {resource.Name} ({resource.Type})", LogLevel.Info);
        }

        private void OnResourceDoubleClicked(ResourceModel resource)
        {
            if (resource.Type != "World")
                return;

            var worldKey = PathUtils.GetFileName(resource.Path);
            LoadWorldRequested?.Invoke(worldKey);
        }

        private void OnResourcesRefreshRequested()
        {
            UpdateResources();
            consoleController.AddLog("Список ресурсов обновлён", LogLevel.Info);
        }
    }
}