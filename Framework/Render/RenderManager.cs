using Core.ECS.Entities;
using Core.Render;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Resources;
using Engine.Events;
using Engine.Render;
using Engine.Render.Data;
using Engine.Render.Data.Textures;
using Engine.Render.Graph;

namespace Framework.Render
{
    public class RenderManager : IRenderManager
    {
        private readonly IRender renderer;
        private readonly IResourceService resourceService;
        private readonly RenderOptions options;
        private readonly List<IGraphPass> passes;
        private readonly List<IFrameCommandCollector> collectors;

        private DataService renderDataService;
        private IRenderGraph renderGraph;
        private RenderService renderService;

        public RenderManager(
            IRender renderer,
            IResourceService resourceService,
            RenderOptions options,
            List<IGraphPass> passes,
            List<IFrameCommandCollector> collectors)
        {
            this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
            this.resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));
            this.options = options ?? new RenderOptions();
            this.passes = passes ?? new List<IGraphPass>();
            this.collectors = collectors ?? new List<IFrameCommandCollector>();
        }

        public void Initialize()
        {
            if (options.WindowHandle == nint.Zero)
                throw new ArgumentException("windowHandle не может быть Zero", nameof(options.WindowHandle));

            try
            {
                renderer.Initialize(options.WindowHandle, options.Width, options.Height);

                renderDataService = new DataService(
                    resourceService,
                    renderer.BufferFactory,
                    renderer.TextureFactory,
                    renderer.MaterialFactory,
                    renderer.ShaderFactory,
                    renderer.MeshFactory,
                    options.ShaderCachePath
                );

                var targetPool = new RenderTargetPool(renderer.TextureFactory);
                renderGraph = new RenderGraph(renderer, targetPool);

                foreach (var pass in passes)
                    renderGraph.AddPass(pass);

                renderService = new RenderService(
                    renderer,
                    renderGraph, 
                    renderDataService,
                    resourceService,
                    collectors
                );

                SystemEventService.Instance.Message("RenderManager успешно инициализирован", EventCategory.Rendering, "RenderManager.Initialize");
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Critical($"Ошибка при инициализации RenderManager: {ex.Message}", EventCategory.Rendering, "RenderManager.Initialize");
                throw;
            }
        }

        public void AddGraphPass(IGraphPass pass)
        {
            ArgumentNullException.ThrowIfNull(pass);
            renderGraph?.AddPass(pass);
        }

        public void Update(IEntityDatabase database)
        {
            renderService?.Update(database);
        }

        public void Render()
        {
            if (renderService == null || renderer == null) return;

            renderer.BeginFrame();
            renderService.Execute();
            renderer.EndFrame();
            renderer.Present((options.VSync ? 1u : 0u));
        }

        public void Resize(int width, int height)
        {
            try
            {
                options.Width = width;
                options.Height = height;
                renderer.Resize(width, height);
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Error($"Ошибка при изменении размера рендера: {ex.Message}", EventCategory.Rendering, "RenderManager.Resize");
            }
        }

        public void Dispose()
        {
            SystemEventService.Instance.Message("Очистка ресурсов RenderManager", EventCategory.Rendering, "RenderManager.Dispose");

            renderDataService?.Dispose();
            renderer?.Dispose();
        }
    }
}