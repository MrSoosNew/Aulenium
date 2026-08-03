using Core.ECS.Worlds;
using Core.Render;
using Core.Resources;

namespace Core.Host
{
    public interface IEngineHost : IDisposable
    {
        IResourceManager ResourceManager { get; }
        IRenderManager RenderManager { get; }
        IWorldManager WorldManager { get; }

        void Initialize();
        void Update(float deltaTime);
        void Render();
        void Resize(int width, int height);
    }
}