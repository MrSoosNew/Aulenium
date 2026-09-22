using Core.Render.Frame;
using Core.Render.Textures;

namespace Core.Render.Graph
{
    public interface IRenderGraph : IDisposable
    {
        public void AddPass(IGraphPass pass);
        public void RemovePass(string passName);
        public void Execute(FrameStorage frameStorage);
        public void Resize();
        public TextureHandle CreateTransientTexture(string name, in TextureDescription description);
        public TextureHandle GetTransientTexture(string name);
        public TextureHandle ImportExternalTexture(string name, ITexture externalTexture);
        public TextureHandle GetExternalTexture(string name);
    }
}