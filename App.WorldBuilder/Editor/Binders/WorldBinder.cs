using App.WorldEditor.Editor.Controllers;
using App.WorldEditor.Editor.Forms;
using App.WorldEditor.Editor.Forms.Dialogs.Utils;
using App.WorldEditor.Editor.Modules;
using Core.Resource.Utilities;

namespace App.WorldEditor.Editor.Binders
{
    public class WorldBinder : IControlBinder
    {
        private readonly WorldModule worldModule;
        private readonly EntityBinder entityBinder;
        private readonly ResourceBinder resourceBinder;
        private readonly PreviewController previewController;
        private readonly MainWindow mainWindow;

        public WorldBinder(
            WorldModule worldModule,
            EntityBinder entityBinder,
            ResourceBinder resourceBinder,
            PreviewController previewController,
            MainWindow mainWindow)
        {
            this.worldModule = worldModule ?? throw new ArgumentNullException(nameof(worldModule));
            this.entityBinder = entityBinder ?? throw new ArgumentNullException(nameof(entityBinder));
            this.resourceBinder = resourceBinder ?? throw new ArgumentNullException(nameof(resourceBinder));
            this.previewController = previewController ?? throw new ArgumentNullException(nameof(previewController));
            this.mainWindow = mainWindow ?? throw new ArgumentNullException(nameof(mainWindow));
        }

        public void BindAll()
        {

        }

        public void OnNewWorld()
        {
            previewController.SetPlaceholderVisible(true);

            string? result = FileDialogUtils.ShowInputeDialog("Создать новый мир", "Введите имя мира:");
            if (result == null)
            {
                previewController.SetPlaceholderVisible(false);
                return;
            }

            if (worldModule.TryCreateWorld(result))
            {
                entityBinder.Clear();
                entityBinder.SetTitle(result);
                entityBinder.SetEnabled(true);
                entityBinder.UpdateHierarchy();
                resourceBinder.UpdateResources();
            }

            previewController.SetPlaceholderVisible(false);
        }

        public void OnOpenWorld()
        {
            string? result = FileDialogUtils.ShowOpenDialog(
                "Открыть мир",
                "Файлы мира (*.wld)|*.wld",
                "wld",
                mainWindow);

            if (result == null)
                return;

            string fileName = PathUtils.GetFileName(result);
            TryLoadWorld(fileName);
        }

        public void TryLoadWorld(string worldKey)
        {
            previewController.SetPlaceholderVisible(true);

            if (worldModule.TryLoadWorld(worldKey))
            {
                entityBinder.Clear();
                entityBinder.SetTitle(worldKey);
                entityBinder.SetEnabled(true);
                entityBinder.UpdateHierarchy();
            }

            previewController.SetPlaceholderVisible(false);
        }

        public void OnSaveWorld()
        {
            if (worldModule.CurrentWorldKey == null)
            {
                OnSaveWorldAs();
                return;
            }

            worldModule.TrySaveWorld();
        }

        public void OnSaveWorldAs()
        {
            string? result = FileDialogUtils.ShowSaveDialog(
                "Сохранить мир как",
                "Файлы мира (*.wld)|*.wld",
                "wld",
                worldModule.CurrentWorldKey,
                mainWindow);

            if (result == null)
                return;

            var worldKey = PathUtils.GetFileName(result);
            if (worldModule.TrySaveWorldAs(worldKey))
            {
                entityBinder.SetTitle(worldKey);
                resourceBinder.UpdateResources();
            }
        }
    }
}