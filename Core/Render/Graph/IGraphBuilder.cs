using Core.Render.Data.Textures;

namespace Core.Render.Graph
{
    public interface IGraphBuilder
    {
        public TextureHandle ImportExternalTarget(string name, ITarget externalTarget);
        public TextureHandle CreateTransientTarget(string name, TargetDescription description);
        public TextureHandle Read(TextureHandle handle);
        public TextureHandle Write(TextureHandle handle);
    }
}