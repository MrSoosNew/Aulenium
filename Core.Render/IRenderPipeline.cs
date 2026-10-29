using Core.ECS;
using Core.Render.Frame;

namespace Core.Render
{
    public interface IRenderPipeline
    {
        public void Execute();
        public void Update(IEntityDatabase database);
        public void RegisterCollector(IFrameCommandCollector collector);
    }
}
