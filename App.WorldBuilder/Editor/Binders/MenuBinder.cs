using App.WorldEditor.Editor.Controllers;
using App.WorldEditor.Editor.Forms;

namespace App.WorldEditor.Editor.Binders
{
    public class MenuBinder : IControlBinder
    {
        private readonly WorldBinder worldBinder;
        private readonly EntityBinder entityBinder;
        private readonly MainWindow mainWindow;

        private readonly ConsoleController consoleController;
        private readonly HierarchyController hierarchyController;
        private readonly PrimitivesController primitivesController;
        private readonly ResourcesController resourcesController;
        private readonly InspectorController inspectorController;
        private readonly PreviewController previewController;

        public MenuBinder(
            WorldBinder worldBinder,
            EntityBinder entityBinder,
            MainWindow mainWindow,
            ConsoleController consoleController,
            HierarchyController hierarchyController,
            PrimitivesController primitivesController,
            ResourcesController resourcesController,
            InspectorController inspectorController,
            PreviewController previewController)
        {
            this.worldBinder = worldBinder ?? throw new ArgumentNullException(nameof(worldBinder));
            this.entityBinder = entityBinder ?? throw new ArgumentNullException(nameof(entityBinder));
            this.mainWindow = mainWindow ?? throw new ArgumentNullException(nameof(mainWindow));
            this.consoleController = consoleController ?? throw new ArgumentNullException(nameof(consoleController));
            this.hierarchyController = hierarchyController ?? throw new ArgumentNullException(nameof(hierarchyController));
            this.primitivesController = primitivesController ?? throw new ArgumentNullException(nameof(primitivesController));
            this.resourcesController = resourcesController ?? throw new ArgumentNullException(nameof(resourcesController));
            this.inspectorController = inspectorController ?? throw new ArgumentNullException(nameof(inspectorController));
            this.previewController = previewController ?? throw new ArgumentNullException(nameof(previewController));
        }

        public void BindAll()
        {
            SetupMenu();
        }

        private void SetupMenu()
        {
            var menuStrip = new MenuStrip();

            SetupFileMenu(menuStrip);
            SetupEditMenu(menuStrip);
            SetupViewMenu(menuStrip);

            mainWindow.MainMenuStrip = menuStrip;
            mainWindow.Controls.Add(menuStrip);
        }

        private void SetupFileMenu(MenuStrip menuStrip)
        {
            var fileMenu = new ToolStripMenuItem("Файл");

            fileMenu.DropDownItems.Add("Новый мир...", null, (s, e) => worldBinder.OnNewWorld());
            fileMenu.DropDownItems.Add("Открыть мир...", null, (s, e) => worldBinder.OnOpenWorld());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Сохранить мир", null, (s, e) => worldBinder.OnSaveWorld());
            fileMenu.DropDownItems.Add("Сохранить как...", null, (s, e) => worldBinder.OnSaveWorldAs());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => mainWindow.Close());

            menuStrip.Items.Add(fileMenu);
        }

        private void SetupEditMenu(MenuStrip menuStrip)
        {
            var editMenu = new ToolStripMenuItem("Редактирование");

            editMenu.DropDownItems.Add("Создать сущность", null, (s, e) => entityBinder.OnCreateEntity());
            editMenu.DropDownItems.Add("Удалить сущность", null, (s, e) => entityBinder.OnDeleteEntity());
            editMenu.DropDownItems.Add(new ToolStripSeparator());
            editMenu.DropDownItems.Add("Копировать", null, (s, e) => entityBinder.OnCopyEntity());
            editMenu.DropDownItems.Add("Вставить", null, (s, e) => entityBinder.OnPasteEntity());

            menuStrip.Items.Add(editMenu);
        }

        private void SetupViewMenu(MenuStrip menuStrip)
        {
            var viewMenu = new ToolStripMenuItem("Вид");

            viewMenu.DropDownItems.Add("Консоль", null, (s, e) => consoleController.Toggle());
            viewMenu.DropDownItems.Add("Иерархия", null, (s, e) => hierarchyController.Toggle());
            viewMenu.DropDownItems.Add("Примитивы", null, (s, e) => primitivesController.Toggle());
            viewMenu.DropDownItems.Add("Ресурсы", null, (s, e) => resourcesController.Toggle());
            viewMenu.DropDownItems.Add("Инспектор", null, (s, e) => inspectorController.Toggle());
            viewMenu.DropDownItems.Add("Превью", null, (s, e) => previewController.Toggle());

            menuStrip.Items.Add(viewMenu);
        }
    }
}