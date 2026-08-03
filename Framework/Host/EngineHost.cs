using Core.ECS.Worlds;
using Core.Host;
using Core.Render;
using Core.Resources;
using Engine.Events;

namespace Framework.Host
{
    public class EngineHost : IEngineHost
    {
        public IResourceManager ResourceManager { get; }
        public IRenderManager RenderManager { get; }
        public IWorldManager WorldManager { get; }

        private int pendingWidth;
        private int pendingHeight;
        private volatile bool resizeRequested;

        public EngineHost(
            IResourceManager resourceManager,
            IRenderManager renderManager,
            IWorldManager worldManager)
        {
            ResourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));
            RenderManager = renderManager ?? throw new ArgumentNullException(nameof(renderManager));
            WorldManager = worldManager ?? throw new ArgumentNullException(nameof(worldManager));
        }

        public void Initialize()
        {
            SystemEventService.Instance.Message("Инициализация EngineHost...", EventCategory.General, "EngineHost.Initialize");
            RenderManager.Initialize();
        }

        public void Update(float deltaTime)
        {
            if (resizeRequested)
            {
                resizeRequested = false;
                RenderManager.Resize(pendingWidth, pendingHeight);
                SystemEventService.Instance.Message($"Ресайз выполнен: {pendingWidth}x{pendingHeight}", EventCategory.Rendering, "EngineHost.Update");
            }

            WorldManager.Update(deltaTime);

            if (WorldManager.ActiveWorld != null)
            {
                RenderManager.Update(WorldManager.ActiveWorld.Database);
            }

            SystemEventService.Instance.ProcessQueue();
        }

        public void Render()
        {
            RenderManager.Render();
        }

        public void Resize(int width, int height)
        {
            if (width <= 0 || height <= 0) return;

            pendingWidth = width;
            pendingHeight = height;
            resizeRequested = true;
        }

        public void Dispose()
        {
            SystemEventService.Instance.Message("Остановка и очистка EngineHost", EventCategory.General, "EngineHost.Dispose");
            RenderManager?.Dispose();
            WorldManager?.Dispose();
            ResourceManager?.Dispose();
        }
    }
}