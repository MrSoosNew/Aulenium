using Content.ECS.Components;
using Core.ECS.Components;
using Core.ECS.Entities;
using Core.Render;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Resources;
using Engine.Events;
using Engine.Render.Adapters;

namespace Engine.Render
{
    public class RenderService : IRenderService
    {
        private readonly IRender renderer;
        private readonly IRenderGraph renderGraph;
        private readonly IDataService renderDataService;
        private readonly IResourceService resourceService;

        private readonly List<IFrameCommandCollector> collectors = [];

        private readonly FrameStorage frameStorage;
        private readonly RenderCameraAdapter cameraAdapter = new();

        public RenderService(
            IRender renderer,
            IRenderGraph renderGraph,
            IDataService renderDataService,
            IResourceService resourceService,
            IEnumerable<IFrameCommandCollector> collectors = null,
            FrameStorage frameStorage = null)
        {
            this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
            this.renderGraph = renderGraph ?? throw new ArgumentNullException(nameof(renderGraph));
            this.renderDataService = renderDataService ?? throw new ArgumentNullException(nameof(renderDataService));
            this.resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));

            this.frameStorage = frameStorage ?? new FrameStorage();

            if (collectors != null)
                this.collectors.AddRange(collectors);

            SystemEventService.Instance.Message("RenderService создан", EventCategory.Rendering, "RenderService.ctor");
        }

        public void Update(IEntityDatabase database)
        {
            UpdateFrameDimensions();
            UpdateCamera(database);
            CollectRenderCommands(database);
        }

        public void RegisterCollector(IFrameCommandCollector collector)
        {
            if (collector != null && !collectors.Contains(collector))
                collectors.Add(collector);
        }

        public void Execute()
        {
            renderGraph.Execute(frameStorage);
        }

        private void UpdateFrameDimensions()
        {
            var context = renderer.FrameContext;

            if (context.MainTarget == null)
                return;

            context.RenderWidth = context.MainTarget.Width;
            context.RenderHeight = context.MainTarget.Height;
        }

        private void UpdateCamera(IEntityDatabase database)
        {
            var context = renderer.FrameContext;

            if (context.RenderWidth == 0 || context.RenderHeight == 0)
                return;

            float aspect = (float)context.RenderWidth / context.RenderHeight;

            foreach (var id in database.Query<ActiveCamera, Camera, CameraState>())
            {
                var camera = database.GetComponent<Camera>(id);
                var state = database.GetComponent<CameraState>(id);
                cameraAdapter.Update(camera, state, aspect);
                context.ActiveCamera = cameraAdapter;
                break;
            }
        }

        private void CollectRenderCommands(IEntityDatabase database)
        {
            frameStorage.Clear();

            foreach (var collector in collectors)
                collector.Collect(database, renderDataService, resourceService, frameStorage);
        }
    }
}