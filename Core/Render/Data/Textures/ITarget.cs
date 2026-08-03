using Core.Resources.Data.Textures;

namespace Core.Render.Data.Textures
{
    public interface ITarget : IDisposable
    {
        public int Width { get; }
        public int Height { get; }
        public TextureFormat Format { get; }
    }
}