using Core.Render.Data.Textures;

namespace Core.Render.Graph
{
    public interface IGraphBuilder
    {
        public TextureHandle CreateTransientTexture(string name, in TextureDescription description);
        public TextureHandle GetTransientTexture(string name);
        public TextureHandle ImportExternalTexture(string name, ITexture externalTexture);
        public TextureHandle GetExternalTexture(string name);
        public TextureHandle Read(TextureHandle handle);
        public TextureHandle Write(TextureHandle handle);
        public TextureHandle ReadDepthTarget();
        public TextureHandle WriteDepthTarget();
        public TextureHandle ReadMainTarget();
        public TextureHandle WriteMainTarget();
        public void NeverCull();
    }
}