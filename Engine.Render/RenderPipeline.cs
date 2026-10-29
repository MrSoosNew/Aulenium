using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Resource;

namespace Engine.Render
{
    public class RenderPipeline(
        IRender renderer,
        IRenderGraph renderGraph,
        IRenderDataCache renderDataService,
        IResourceRegistry resourceService) : IRenderPipeline
    {
        private readonly List<IFrameCommandCollector> collectors = [];
        private readonly FrameStorage frameStorage = new();

        public void Update(IEntityDatabase database)
        {
            CollectRenderCommands(database);
        }

        public void Execute()
        {
            renderGraph.Execute(frameStorage);
        }

        public void RegisterCollector(IFrameCommandCollector collector)
        {
            if (collector != null && !collectors.Contains(collector))
                collectors.Add(collector);
        }

        private void CollectRenderCommands(IEntityDatabase database)
        {
            frameStorage.Clear();

            foreach (var collector in collectors)
                collector.Collect(renderer, database, renderDataService, resourceService, frameStorage);
        }
    }
}