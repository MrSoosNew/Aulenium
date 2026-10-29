using Core.ECS;
using Core.Resource;

namespace Core.Render.Frame
{
    public interface IFrameCommandCollector
    {
        void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage);
    }
}