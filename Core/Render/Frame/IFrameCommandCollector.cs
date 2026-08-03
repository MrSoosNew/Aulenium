using Core.ECS.Entities;
using Core.Render.Data;
using Core.Resources;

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