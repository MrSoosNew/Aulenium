using Core.ECS.Entities;
using Core.Render.Frame;

namespace Core.Render
{
    public interface IRenderService
    {
        public void Execute();
        public void Update(IEntityDatabase database);
        public void RegisterCollector(IFrameCommandCollector collector);
    }
}
