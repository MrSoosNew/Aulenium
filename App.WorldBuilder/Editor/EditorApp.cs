using App.WorldEditor.Editor.Binders;
using App.WorldEditor.Editor.Controllers;
using App.WorldEditor.Editor.Forms;
using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Modules;
using App.WorldEditor.Editor.Panels;
using App.WorldEditor.Editor.Themes;
using App.WorldEditor.Inputs;
using App.WorldEditor.Time;
using Core.Host;
using Framework.Host;
using Framework.Host.Extensions;
using Framework.Host.Plugins;

namespace App.WorldEditor.Editor
{
    public class EditorApp : IDisposable
    {
        private IEngineHost engine;
        private RenderPlugin renderPlugin;
        private WorldPlugin worldPlugin;

        private RenderLoop renderLoop;
        private StopwatchTimeCounter timeCounter;
        private InputService inputService;
        private MainWindow mainWindow;
        private PreviewForm previewForm;

        private PreviewController previewController;
        private HierarchyController hierarchyController;
        private PrimitivesController primitivesController;
        private InspectorController inspectorController;
        private ResourcesController resourcesController;
        private ConsoleController consoleController;

        private EditorContext context;
        private WorldModule worldModule;
        private EntityModule entityModule;
        private ComponentModule componentModule;
        private PrimitiveModule primitiveModule;
        private ResourceModule resourceModule;

        private InputBinder inputBinder;
        private ResourceBinder resourceBinder;
        private PrimitiveBinder primitiveBinder;
        private ComponentBinder componentBinder;
        private EntityBinder entityBinder;
        private WorldBinder worldBinder;
        private MenuBinder menuBinder;

        private List<IControlBinder> controlBinders;

        private Action<string, LogLevel> Logger;

        public EditorApp()
        {
            var theme = new EditorTheme();

            var hierarchyPanel = new HierarchyPanel(theme);
            var primitivesPanel = new PrimitivesPanel(theme);
            var inspectorPanel = new InspectorPanel(theme);
            var resourcesPanel = new ResourcesPanel(theme);
            var consolePanel = new ConsolePanel(theme);

            mainWindow = new MainWindow(
                theme,
                hierarchyPanel,
                primitivesPanel,
                inspectorPanel,
                resourcesPanel,
                consolePanel);

            previewForm = new PreviewForm(theme);

            hierarchyController = new HierarchyController(hierarchyPanel);
            primitivesController = new PrimitivesController(primitivesPanel);
            inspectorController = new InspectorController(inspectorPanel);
            resourcesController = new ResourcesController(resourcesPanel);
            consoleController = new ConsoleController(consolePanel, mainWindow);
            previewController = new PreviewController(previewForm);

            Logger = (msg, level) => consoleController.AddLog(msg, level);

            inputService = new InputService();
            timeCounter = new StopwatchTimeCounter();

            previewController.SizeChanged += Resize;
            mainWindow.Load += OnMainWindowLoaded;
        }

        private void OnMainWindowLoaded(object? sender, EventArgs e)
        {
            previewController.Show();

            mainWindow.BeginInvoke(new Action(() =>
            {
                var (previewHandle, previewWidth, previewHeight) = previewController.GetRenderInfo();

                engine = CreateEngine(previewHandle, previewWidth, previewHeight);

                renderPlugin = engine.GetPlugin<RenderPlugin>();
                worldPlugin = engine.GetPlugin<WorldPlugin>();

                renderLoop = new RenderLoop(
                    timeCounter, Update, Render,
                    ex => Logger.Invoke($"Ошибка отрисовки-обновления: {ex.Message}", LogLevel.Error));

                InitializeModules();
                InitializeBinders();

                resourceBinder.UpdateResources();
            }));
        }

        private void InitializeModules()
        {
            context = new EditorContext(engine);

            worldModule = new WorldModule(context, Logger, renderLoop, inputService);
            entityModule = new EntityModule(context, Logger, new EntityClipboard());
            componentModule = new ComponentModule(context, Logger);
            primitiveModule = new PrimitiveModule(context, Logger);
            resourceModule = new ResourceModule(context, Logger);
        }

        private void InitializeBinders()
        {
            inputBinder = new InputBinder(inputService, previewController);
            resourceBinder = new ResourceBinder(resourceModule, resourcesController, consoleController);
            primitiveBinder = new PrimitiveBinder(primitiveModule, primitivesController);
            componentBinder = new ComponentBinder(componentModule, inspectorController);
            entityBinder = new EntityBinder(entityModule, hierarchyController, componentBinder);
            worldBinder = new WorldBinder(
                worldModule, 
                entityBinder, 
                resourceBinder, 
                previewController, 
                mainWindow);
            menuBinder = new MenuBinder(
                worldBinder, 
                entityBinder, 
                mainWindow, 
                consoleController, 
                hierarchyController, 
                primitivesController,
                resourcesController, 
                inspectorController, 
                previewController);

            controlBinders = ([inputBinder, resourceBinder, primitiveBinder, componentBinder, entityBinder, worldBinder, menuBinder]);

            foreach (var binder in controlBinders)
                binder.BindAll();

            WireCrossBinderEvents();
        }

        private void WireCrossBinderEvents()
        {
            primitiveBinder.EntityCreated += entityBinder.UpdateHierarchy;
            componentBinder.EntityChanged += _ => entityBinder.UpdateHierarchy();
            resourceBinder.LoadWorldRequested += worldBinder.TryLoadWorld;
        }

        public void Run()
        {
            Application.Run(mainWindow);
        }

        public void Resize(int width, int height)
        {
            if (previewController.IsPreviewVisible)
                renderPlugin?.Resize(width, height);
        }

        private void Update(double deltaTime)
        {
            inputService.Update();
            worldPlugin.Update((float)deltaTime);

            if (worldPlugin.ActiveWorld != null && previewController.IsPreviewVisible)
                renderPlugin.Update(worldPlugin.ActiveWorld.Database);

            componentBinder?.RefreshInspectorValues();
        }

        private void Render()
        {
            if (!previewController.IsPreviewVisible)
                return;

            renderPlugin.Render();
        }

        public void Dispose()
        {
            engine?.Dispose();
            mainWindow?.Dispose();

            controlBinders?.Clear();
        }

        private static IEngineHost CreateEngine(nint previewHandle, int width, int height)
        {
            return new EngineBuilder()
                .UseCorePlugin()
                    .WithDefaultEntityDatabase()
                    .WithDefaultLoaders()
                    .WithDefaultComponentRegistry()

                .UseResourcePlugin()
                    .WithDefaultPaths()
                    .WithDefaultProviders()

                .UseWorldPlugin()

                .UsePrimitivesPlugin()

                .UseRenderPlugin()
                    .WithDirectX11()
                    .WithDefaultCollectors()
                    .WithDefaultRenderGraph()
                    .WithWindow(previewHandle, width, height)
                    .WithShaderCachePath("Resources/Data/Shaders/Cache")
                    .WithVSync(false)

                    .Build();
        }
    }
}