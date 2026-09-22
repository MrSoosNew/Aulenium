using Core.ECS.Entities;
using Core.Resource;

namespace Core.Render.Frame
{
    public interface IFrameCommandCollector
    {
        void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage);
    }
}