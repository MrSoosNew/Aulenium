using Core.Render.Data.Textures;
using Core.Render.Frame;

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