using Core.Render.Data.Textures;

namespace Core.Render.Graph
{
    public interface IGraphBuilder
    {
        public TextureHandle ImportExternalTexture(string name, ITexture externalTarget);
        public TextureHandle CreateTransientTexture(string name, in TextureDescription description);
        public TextureHandle Read(TextureHandle handle);
        public TextureHandle Write(TextureHandle handle);
    }
}