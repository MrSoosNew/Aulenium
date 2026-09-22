using Core.ECS.Entities;
using Core.Host;
using Core.Render;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Resource;
using Core.Resource.Loaders;
using Engine.Render;
using Engine.Render.Graph;

namespace Framework.Host.Plugins
{
    public class RenderPlugin : IEnginePlugin
    {
        private const string DefaultShaderCachePath = "Resources/Data/Shaders/Cache";

        private IRender renderer;
        private readonly List<IGraphPass> passes = [];
        private readonly List<IFrameCommandCollector> collectors = [];
        private readonly List<Action<IEngineConfigurator>> configActions = [];

        private IEngineConfigurator config;
        private IResourceService resourceService;
        private DataService renderDataService;
        private RenderGraph renderGraph;
        private RenderService renderService;

        private int pendingWidth;
        private int pendingHeight;
        private volatile bool resizeRequested;

        public string Name => "Render";

        public IReadOnlyCollection<string> RequiredServiceKeys =>
        [
            ConfiguratorKeys.ResourceService.Key
        ];

        public IReadOnlyCollection<string> ProvidedServiceKeys =>
        [
            ConfiguratorKeys.Render.Key
        ];

        public RenderPlugin SetRenderer(IRender renderer)
        {
            this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
            return this;
        }

        public RenderPlugin SetWindowHandle(nint handle)
        {
            configActions.Add(cfg => cfg.Set(ConfiguratorKeys.WindowHandle, handle));
            return this;
        }

        public RenderPlugin SetWindowSize(int width, int height)
        {
            configActions.Add(cfg =>
            {
                cfg.Set(ConfiguratorKeys.Width, width);
                cfg.Set(ConfiguratorKeys.Height, height);
            });
            return this;
        }

        public RenderPlugin SetShaderCachePath(string path)
        {
            configActions.Add(cfg => cfg.Set(ConfiguratorKeys.ShaderCachePath, path));
            return this;
        }

        public RenderPlugin SetVSync(bool enabled)
        {
            configActions.Add(cfg => cfg.Set(ConfiguratorKeys.VSync, enabled));
            return this;
        }

        public RenderPlugin AddPass(IGraphPass pass)
        {
            ArgumentNullException.ThrowIfNull(pass);
            passes.Add(pass);
            return this;
        }

        public RenderPlugin AddCollector(IFrameCommandCollector collector)
        {
            ArgumentNullException.ThrowIfNull(collector);
            collectors.Add(collector);
            return this;
        }

        public void Configure(IEngineConfigurator config)
        {
            foreach (var action in configActions)
                action(config);
        }

        public void Initialize(IEngineHost engine)
        {
            if (renderer == null)
                throw new InvalidOperationException("RenderPlugin добавлен, но рендер не установлен");

            config = engine.Configurator;

            resourceService = config.Get(ConfiguratorKeys.ResourceService);

            var windowHandle = config.Get<nint>(ConfiguratorKeys.WindowHandle);
            var width = config.Get<int>(ConfiguratorKeys.Width);
            var height = config.Get<int>(ConfiguratorKeys.Height);
            var textLoader = config.Get<ITextLoader>(ConfiguratorKeys.TextLoader);

            renderer.Initialize(windowHandle, width, height, textLoader);

            var shaderCachePath = config.Get(ConfiguratorKeys.ShaderCachePath, DefaultShaderCachePath);

            renderDataService = new DataService(resourceService, renderer.FactoryContext, shaderCachePath);
            renderGraph = new RenderGraph(renderer);

            foreach (var pass in passes)
                renderGraph.AddPass(pass);

            renderService = new RenderService(renderer, renderGraph, renderDataService, resourceService);

            foreach (var collector in collectors)
                renderService.RegisterCollector(collector);

            config.Set(ConfiguratorKeys.Render, renderer);
        }

        public void Shutdown()
        {
            renderDataService?.Dispose();
            renderGraph?.Dispose();
            renderer?.Dispose();

            config = null;
            resourceService = null;
        }

        public void Update(IEntityDatabase database)
        {
            if (database == null)
                return;

            if (renderService == null)
                throw new InvalidOperationException("RenderPlugin не инициализирован");

            if (resizeRequested)
            {
                resizeRequested = false;
                ApplyResize(pendingWidth, pendingHeight);
            }

            renderService.Update(database);
        }

        public void Render()
        {
            if (renderService == null || renderer == null)
                throw new InvalidOperationException("RenderPlugin не инициализирован");

            var vSync = config.Get(ConfiguratorKeys.VSync, true);

            renderer.BeginFrame();
            renderService.Execute();
            renderer.EndFrame();
            renderer.Present(vSync);
        }

        public void Resize(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Размеры должны быть положительными");

            pendingWidth = width;
            pendingHeight = height;
            resizeRequested = true;
        }

        private void ApplyResize(int width, int height)
        {
            config.Set(ConfiguratorKeys.Width, width);
            config.Set(ConfiguratorKeys.Height, height);

            renderGraph?.Resize();
            renderer?.Resize(width, height);
        }
    }
}