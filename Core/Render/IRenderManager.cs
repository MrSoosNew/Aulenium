using Core.ECS.Entities;
using Core.Render.Frame;
using Core.Render.Graph;

namespace Core.Render
{
    public interface IRenderManager : IDisposable
    {
        public void Initialize();
        public void Update(IEntityDatabase database);
        public void Render();
        public void Resize(int width, int height);
        public void AddGraphPass(IGraphPass pass);
        public void AddFrameCollector(IFrameCommandCollector collector);
    }
}